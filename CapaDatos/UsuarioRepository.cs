using System.Data;
using CapaEntidad;
using Microsoft.Data.SqlClient;

namespace CapaDatos;

public class UsuarioRepository
{
    public Usuario? Autenticar(string nombre, string apellido, Func<string, bool> verificar)
    {
        using var conexion = Conexion.ObtenerConexion();
        conexion.Open();
        return Buscar(conexion, null, nombre, apellido, verificar);
    }

    public Usuario? Registrar(string nombre, string apellido, string hash, Func<string, bool> verificar)
    {
        using var conexion = Conexion.ObtenerConexion();
        conexion.Open();
        using var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable);
        if (Buscar(conexion, transaccion, nombre, apellido, verificar) != null)
            return null;

        var usuario = Insertar(conexion, transaccion, nombre, apellido, hash, Usuario.Generico);
        transaccion.Commit();
        return usuario;
    }

    public void Preparar(Func<string, string> crearHash, bool demo)
    {
        using var conexion = Conexion.ObtenerConexion();
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();
        Ejecutar(conexion, transaccion, """
            DECLARE @resultado int;
            EXEC @resultado = sys.sp_getapplock @Resource = N'EsquemaUsuariosAutobuses',
                @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;
            IF @resultado < 0 THROW 50010, N'No se pudo actualizar la tabla de usuarios.', 1;
            """);
        using var estado = new SqlCommand("SELECT COL_LENGTH(N'dbo.Usuarios', N'Clave');", conexion, transaccion);
        if (estado.ExecuteScalar() is not DBNull)
            MigrarUsuarios(conexion, transaccion, crearHash);

        if (demo && Buscar(conexion, transaccion, "admin", "", _ => true) is null)
            Insertar(conexion, transaccion, "admin", "", crearHash("admin123"), Usuario.Administrador);

        transaccion.Commit();
    }

    private static Usuario? Buscar(SqlConnection conexion, SqlTransaction? transaccion, string nombre,
        string apellido, Func<string, bool> verificar)
    {
        var consulta = transaccion is null
            ? "SELECT Id, Nombre, Apellido, ClaveHash, TipoUsuario FROM dbo.Usuarios WHERE Nombre = @Nombre AND Apellido = @Apellido ORDER BY Id;"
            : "SELECT Id, Nombre, Apellido, ClaveHash, TipoUsuario FROM dbo.Usuarios WITH (UPDLOCK, HOLDLOCK) WHERE Nombre = @Nombre AND Apellido = @Apellido ORDER BY Id;";
        using var comando = new SqlCommand(consulta, conexion, transaccion);
        Texto(comando, "@Nombre", 50, nombre);
        Texto(comando, "@Apellido", 50, apellido);
        using var reader = comando.ExecuteReader();
        while (reader.Read())
        {
            if (verificar(reader.GetString(3)))
                return new Usuario
                {
                    Id = reader.GetInt32(0), Nombre = reader.GetString(1),
                    Apellido = reader.GetString(2), TipoUsuario = reader.GetString(4)
                };
        }
        return null;
    }

    private static Usuario Insertar(SqlConnection conexion, SqlTransaction transaccion, string nombre,
        string apellido, string hash, string rol)
    {
        using var comando = new SqlCommand("""
            INSERT INTO dbo.Usuarios (Nombre, Apellido, ClaveHash, TipoUsuario)
            OUTPUT INSERTED.Id VALUES (@Nombre, @Apellido, @Hash, @Rol);
            """, conexion, transaccion);
        Texto(comando, "@Nombre", 50, nombre);
        Texto(comando, "@Apellido", 50, apellido);
        Texto(comando, "@Hash", 150, hash);
        Texto(comando, "@Rol", 20, rol);
        return new Usuario { Id = (int)comando.ExecuteScalar()!, Nombre = nombre, Apellido = apellido, TipoUsuario = rol };
    }

    private static void MigrarUsuarios(SqlConnection conexion, SqlTransaction transaccion, Func<string, string> crearHash)
    {
        Ejecutar(conexion, transaccion, """
            ALTER TABLE dbo.Usuarios ADD Nombre NVARCHAR(50) NULL, Apellido NVARCHAR(50) NULL, ClaveHash NVARCHAR(150) NULL;
            """);
        var usuarios = new List<(int Id, string Nombre, string Apellido, string Hash)>();
        using (var comando = new SqlCommand("SELECT Id, Usuario, Clave, TipoUsuario FROM dbo.Usuarios;", conexion, transaccion))
        using (var reader = comando.ExecuteReader())
        {
            while (reader.Read())
            {
                string nombre = reader.GetString(1);
                bool esAdmin = nombre.Equals("admin", StringComparison.OrdinalIgnoreCase)
                    && reader.GetString(3) == Usuario.Administrador;
                usuarios.Add((reader.GetInt32(0), nombre, esAdmin ? "" : "Legado", crearHash(reader.GetString(2))));
            }
        }
        foreach (var usuario in usuarios)
        {
            using var comando = new SqlCommand("""
                UPDATE dbo.Usuarios SET Nombre = @Nombre, Apellido = @Apellido, ClaveHash = @Hash WHERE Id = @Id;
                """, conexion, transaccion);
            Texto(comando, "@Nombre", 50, usuario.Nombre);
            Texto(comando, "@Apellido", 50, usuario.Apellido);
            Texto(comando, "@Hash", 150, usuario.Hash);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = usuario.Id;
            comando.ExecuteNonQuery();
        }
        Ejecutar(conexion, transaccion, """
            DROP PROCEDURE IF EXISTS dbo.sp_Usuario_Insertar, dbo.sp_Usuario_ObtenerPorUsuario;
            DECLARE @restriccion sysname = (
                SELECT kc.name FROM sys.key_constraints kc
                JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
                JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                WHERE kc.parent_object_id = OBJECT_ID(N'dbo.Usuarios') AND kc.type = 'UQ' AND c.name = N'Usuario');
            IF @restriccion IS NOT NULL
            BEGIN
                DECLARE @sql NVARCHAR(400) = N'ALTER TABLE dbo.Usuarios DROP CONSTRAINT ' + QUOTENAME(@restriccion);
                EXEC sys.sp_executesql @sql;
            END;
            ALTER TABLE dbo.Usuarios DROP COLUMN Usuario, Clave;
            ALTER TABLE dbo.Usuarios ALTER COLUMN Nombre NVARCHAR(50) NOT NULL;
            ALTER TABLE dbo.Usuarios ALTER COLUMN Apellido NVARCHAR(50) NOT NULL;
            ALTER TABLE dbo.Usuarios ALTER COLUMN ClaveHash NVARCHAR(150) NOT NULL;
            CREATE INDEX IX_Usuarios_NombreApellido ON dbo.Usuarios (Nombre, Apellido);
            """);
    }

    private static void Ejecutar(SqlConnection conexion, SqlTransaction transaccion, string sql)
    {
        using var comando = new SqlCommand(sql, conexion, transaccion);
        comando.ExecuteNonQuery();
    }

    private static void Texto(SqlCommand comando, string parametro, int limite, string valor)
    {
        comando.Parameters.Add(parametro, SqlDbType.NVarChar, limite).Value = valor;
    }
}
