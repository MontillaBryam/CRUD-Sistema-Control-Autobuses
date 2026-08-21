using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class RutaService
    {
        private readonly RutaRepository _repo = new RutaRepository();

        public List<Ruta> Listar()
        {
            return _repo.Listar();
        }

        public void Insertar(Ruta ruta)
        {
            _repo.Insertar(ruta);
        }

        public void Actualizar(Ruta ruta)
        {
            _repo.Actualizar(ruta);
        }

        public void Eliminar(int id)
        {
            _repo.Eliminar(id);
        }
    }
}
