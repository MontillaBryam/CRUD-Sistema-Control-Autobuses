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
        private const string MensajeDuplicado = "Ya existe un autobús registrado con esa placa.";

        public List<Autobus> Listar()
        {
            return _repo.Listar();
        }

        public void Insertar(Autobus autobus)
        {
            RegistroDuplicadoException.Ejecutar(() => _repo.Insertar(autobus), MensajeDuplicado);
        }

        public void Actualizar(Autobus autobus)
        {
            RegistroDuplicadoException.Ejecutar(() => _repo.Actualizar(autobus), MensajeDuplicado);
        }

        public void Eliminar(int id)
        {
            _repo.Eliminar(id);
        }
    }
}
