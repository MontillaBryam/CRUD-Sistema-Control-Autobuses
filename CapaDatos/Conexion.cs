using Microsoft.Data.SqlClient;

namespace CapaDatos;

public static class Conexion
{
    private static string? _cadenaDeAplicacion;

    public static void Configurar(string cadena)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cadena);
        _cadenaDeAplicacion = cadena;
    }

    public static SqlConnection ObtenerConexion()
    {
        return new SqlConnection(_cadenaDeAplicacion
            ?? throw new InvalidOperationException("Configura la conexión ConexionDB."));
    }
}
