namespace CapaEntidad;

public class Usuario
{
    public const string Administrador = "Administrador";
    public const string Generico = "Generico";
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string TipoUsuario { get; set; } = Generico;
    public string UsuarioNombre => $"{Nombre} {Apellido}".Trim();
}
