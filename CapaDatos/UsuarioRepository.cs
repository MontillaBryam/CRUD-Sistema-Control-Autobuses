using System.Data;
using Microsoft.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class UsuarioRepository
    {
        public Usuario ObtenerPorUsuario(string usuario)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Usuario_ObtenerPorUsuario", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Usuario", usuario);

            conn.Open();
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Usuario
                {
                    Id = (int)dr["Id"],
                    UsuarioNombre = dr["Usuario"].ToString(),
                    Clave = dr["Clave"].ToString(),
                    TipoUsuario = dr["TipoUsuario"].ToString()
                };
            }
            return null;
        }
    }
}
