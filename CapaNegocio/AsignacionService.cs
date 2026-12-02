using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class AsignacionService
    {
        private readonly AsignacionRepository _repo = new AsignacionRepository();

        public List<Asignacion> Listar()
        {
            return _repo.Listar();
        }

        public void Insertar(Asignacion asignacion)
        {
            Validar(asignacion);
            _repo.Insertar(asignacion);
        }

        public void Actualizar(Asignacion asignacion)
        {
            Validar(asignacion);
            _repo.Actualizar(asignacion);
        }

        private static void Validar(Asignacion asignacion)
        {
            if (asignacion.IdChofer <= 0 || asignacion.IdAutobus <= 0 || asignacion.IdRuta <= 0)
                throw new ArgumentException("Debe seleccionar un chofer, un autobús y una ruta válidos.");
        }

        public void Eliminar(int id)
        {
            _repo.Eliminar(id);
        }

        public void Finalizar(int id)
        {
            _repo.Finalizar(id);
        }

        public List<Chofer> ChoferesDisponibles(int? idAsignacion = null)
        {
            return _repo.ChoferesDisponibles(idAsignacion);
        }

        public List<Autobus> AutobusesDisponibles(int? idAsignacion = null)
        {
            return _repo.AutobusesDisponibles(idAsignacion);
        }

        public List<Ruta> RutasDisponibles(int? idAsignacion = null)
        {
            return _repo.RutasDisponibles(idAsignacion);
        }
    }
}
