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
                    IdChofer = (int)dr["IdChofer"],
                    IdAutobus = (int)dr["IdAutobus"],
                    IdRuta = (int)dr["IdRuta"],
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
            Guardar(asignacion, null);
        }

        public void Actualizar(Asignacion asignacion)
        {
            Guardar(asignacion, asignacion.Id);
        }

        private void Guardar(Asignacion asignacion, int? id)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Asignacion_Guardar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = (object?)id ?? DBNull.Value;
            cmd.Parameters.AddWithValue("@IdChofer", asignacion.IdChofer);
            cmd.Parameters.AddWithValue("@IdAutobus", asignacion.IdAutobus);
            cmd.Parameters.AddWithValue("@IdRuta", asignacion.IdRuta);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Finalizar(int id)
        {
            EjecutarPorId("sp_Asignacion_Finalizar", id);
        }

        public void Eliminar(int id)
        {
            EjecutarPorId("sp_Asignacion_Eliminar", id);
        }

        private static void EjecutarPorId(string procedimiento, int id)
        {
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand(procedimiento, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Chofer> ChoferesDisponibles(int? idAsignacion = null)
        {
            var lista = new List<Chofer>();
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Chofer_Disponibles", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IdAsignacion", SqlDbType.Int).Value = (object?)idAsignacion ?? DBNull.Value;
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

        public List<Autobus> AutobusesDisponibles(int? idAsignacion = null)
        {
            var lista = new List<Autobus>();
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Autobus_Disponibles", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IdAsignacion", SqlDbType.Int).Value = (object?)idAsignacion ?? DBNull.Value;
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

        public List<Ruta> RutasDisponibles(int? idAsignacion = null)
        {
            var lista = new List<Ruta>();
            using var conn = Conexion.ObtenerConexion();
            using var cmd = new SqlCommand("sp_Ruta_Disponibles", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IdAsignacion", SqlDbType.Int).Value = (object?)idAsignacion ?? DBNull.Value;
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
