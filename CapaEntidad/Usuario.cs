namespace CapaEntidad
{
    public class Usuario
    {
        public int Id { get; set; }
        public string UsuarioNombre { get; set; }
        public string Clave { get; set; }
        public string TipoUsuario { get; set; } // "Administrador" o "Generico"
    }
}
