using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class ChoferService
    {
        private readonly ChoferRepository _repo = new ChoferRepository();
        private const string MensajeDuplicado = "Ya existe un chofer registrado con esa cédula.";

        public List<Chofer> Listar()
        {
            return _repo.Listar();
        }

        public void Insertar(Chofer chofer)
        {
            RegistroDuplicadoException.Ejecutar(() => _repo.Insertar(chofer), MensajeDuplicado);
        }

        public void Actualizar(Chofer chofer)
        {
            RegistroDuplicadoException.Ejecutar(() => _repo.Actualizar(chofer), MensajeDuplicado);
        }

        public void Eliminar(int id)
        {
            _repo.Eliminar(id);
        }
    }
}
