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

        public List<Chofer> Listar()
        {
            return _repo.Listar();
        }

        public void Insertar(Chofer chofer)
        {
            _repo.Insertar(chofer);
        }

        public void Actualizar(Chofer chofer)
        {
            _repo.Actualizar(chofer);
        }

        public void Eliminar(int id)
        {
            _repo.Eliminar(id);
        }
    }
}
