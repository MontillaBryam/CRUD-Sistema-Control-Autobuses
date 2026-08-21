using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class UsuarioService
    {
        private readonly UsuarioRepository _repo = new UsuarioRepository();

        public Usuario Autenticar(string usuario, string clave)
        {
            var user = _repo.ObtenerPorUsuario(usuario);
            if (user != null && user.Clave == clave)
                return user;
            return null;
        }
    }
}
