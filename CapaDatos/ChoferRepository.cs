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
    public class ChoferRepository
    {
        public List<Chofer> Listar()
        {
            var lista = new List<Chofer>();
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Chofer_Listar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Chofer
                {
                    Id = (int)dr["Id"],
                    Nombre = dr["Nombre"].ToString(),
                    Apellido = dr["Apellido"].ToString(),
                    FechaNacimiento = (DateTime)dr["FechaNacimiento"],
                    Cedula = dr["Cedula"].ToString(),
                    Activo = (bool)dr["Activo"]
                });
            }
            return lista;
        }

        public void Insertar(Chofer chofer)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Chofer_Insertar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Nombre", chofer.Nombre);
            cmd.Parameters.AddWithValue("@Apellido", chofer.Apellido);
            cmd.Parameters.AddWithValue("@FechaNacimiento", chofer.FechaNacimiento);
            cmd.Parameters.AddWithValue("@Cedula", chofer.Cedula);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Actualizar(Chofer chofer)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Chofer_Actualizar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", chofer.Id);
            cmd.Parameters.AddWithValue("@Nombre", chofer.Nombre);
            cmd.Parameters.AddWithValue("@Apellido", chofer.Apellido);
            cmd.Parameters.AddWithValue("@FechaNacimiento", chofer.FechaNacimiento);
            cmd.Parameters.AddWithValue("@Cedula", chofer.Cedula);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Chofer_Eliminar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
