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
    public class AutobusRepository
    {
        public List<Autobus> Listar()
        {
            var lista = new List<Autobus>();
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Autobus_Listar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Autobus
                {
                    Id = (int)dr["Id"],
                    Marca = dr["Marca"].ToString(),
                    Modelo = dr["Modelo"].ToString(),
                    Placa = dr["Placa"].ToString(),
                    Color = dr["Color"].ToString(),
                    Anio = (int)dr["Anio"],
                    Activo = (bool)dr["Activo"]
                });
            }
            return lista;
        }

        public void Insertar(Autobus autobus)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Autobus_Insertar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Marca", autobus.Marca);
            cmd.Parameters.AddWithValue("@Modelo", autobus.Modelo);
            cmd.Parameters.AddWithValue("@Placa", autobus.Placa);
            cmd.Parameters.AddWithValue("@Color", autobus.Color);
            cmd.Parameters.AddWithValue("@Anio", autobus.Anio);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Actualizar(Autobus autobus)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Autobus_Actualizar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", autobus.Id);
            cmd.Parameters.AddWithValue("@Marca", autobus.Marca);
            cmd.Parameters.AddWithValue("@Modelo", autobus.Modelo);
            cmd.Parameters.AddWithValue("@Placa", autobus.Placa);
            cmd.Parameters.AddWithValue("@Color", autobus.Color);
            cmd.Parameters.AddWithValue("@Anio", autobus.Anio);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Autobus_Eliminar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
