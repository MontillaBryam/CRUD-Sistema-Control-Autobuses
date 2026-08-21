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
    public class AsignacionRepository
    {
        public List<Asignacion> Listar()
        {
            var lista = new List<Asignacion>();
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Asignacion_Listar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Asignacion
                {
                    Id = (int)dr["Id"],
                    Chofer = dr["Chofer"].ToString(),
                    Autobus = dr["Autobus"].ToString(),
                    Ruta = dr["Ruta"].ToString(),
                    FechaAsignacion = (DateTime)dr["FechaAsignacion"],
                    Activa = (bool)dr["Activa"]
                });
            }
            return lista;
        }

        public void Insertar(Asignacion asignacion)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Asignacion_Insertar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdChofer", asignacion.IdChofer);
            cmd.Parameters.AddWithValue("@IdAutobus", asignacion.IdAutobus);
            cmd.Parameters.AddWithValue("@IdRuta", asignacion.IdRuta);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Finalizar(int id)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Asignacion_Finalizar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Chofer> ChoferesDisponibles()
        {
            var lista = new List<Chofer>();
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Chofer_Disponibles", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Chofer
                {
                    Id = (int)dr["Id"],
                    Nombre = dr["Nombre"].ToString(),
                    Apellido = dr["Apellido"].ToString()
                });
            }
            return lista;
        }

        public List<Autobus> AutobusesDisponibles()
        {
            var lista = new List<Autobus>();
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Autobus_Disponibles", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Autobus
                {
                    Id = (int)dr["Id"],
                    Placa = dr["Placa"].ToString()
                });
            }
            return lista;
        }

        public List<Ruta> RutasDisponibles()
        {
            var lista = new List<Ruta>();
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Ruta_Disponibles", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Ruta
                {
                    Id = (int)dr["Id"],
                    Nombre = dr["Nombre"].ToString()
                });
            }
            return lista;
        }
    }
}