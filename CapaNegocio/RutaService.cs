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
        private const string MensajeDuplicado = "Ya existe una ruta registrada con ese nombre.";

        public List<Ruta> Listar()
        {
            return _repo.Listar();
        }

        public void Insertar(Ruta ruta)
        {
            RegistroDuplicadoException.Ejecutar(() => _repo.Insertar(ruta), MensajeDuplicado);
        }

        public void Actualizar(Ruta ruta)
        {
            RegistroDuplicadoException.Ejecutar(() => _repo.Actualizar(ruta), MensajeDuplicado);
        }

        public void Eliminar(int id)
        {
            _repo.Eliminar(id);
        }
    }
}
