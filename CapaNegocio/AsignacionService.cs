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
            _repo.Insertar(asignacion);
        }

        public void Finalizar(int id)
        {
            _repo.Finalizar(id);
        }

        public List<Chofer> ChoferesDisponibles()
        {
            return _repo.ChoferesDisponibles();
        }

        public List<Autobus> AutobusesDisponibles()
        {
            return _repo.AutobusesDisponibles();
        }

        public List<Ruta> RutasDisponibles()
        {
            return _repo.RutasDisponibles();
        }
    }
}
