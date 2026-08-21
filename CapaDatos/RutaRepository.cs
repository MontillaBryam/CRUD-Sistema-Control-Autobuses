using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class RutaRepository
    {
        public List<Ruta> Listar()
        {
            var lista = new List<Ruta>();
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Ruta_Listar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Ruta
                {
                    Id = (int)dr["Id"],
                    Nombre = dr["Nombre"].ToString(),
                    Activo = (bool)dr["Activo"]
                });
            }
            return lista;
        }

        public void Insertar(Ruta ruta)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Ruta_Insertar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Nombre", ruta.Nombre);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Actualizar(Ruta ruta)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Ruta_Actualizar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", ruta.Id);
            cmd.Parameters.AddWithValue("@Nombre", ruta.Nombre);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Ruta_Eliminar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
