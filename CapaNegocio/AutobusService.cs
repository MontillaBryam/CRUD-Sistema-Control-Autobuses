using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class AutobusService
    {
        private readonly AutobusRepository _repo = new AutobusRepository();

        public List<Autobus> Listar()
        {
            return _repo.Listar();
        }

        public void Insertar(Autobus autobus)
        {
            _repo.Insertar(autobus);
        }

        public void Actualizar(Autobus autobus)
        {
            _repo.Actualizar(autobus);
        }

        public void Eliminar(int id)
        {
            _repo.Eliminar(id);
        }
    }
}
