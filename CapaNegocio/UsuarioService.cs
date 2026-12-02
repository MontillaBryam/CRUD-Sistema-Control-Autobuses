using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio;

public class UsuarioService
{
    public const int LimiteNombre = 50;
    public const int LimiteClave = 128;
    private const int Iteraciones = 600_000;
    private static readonly Regex PatronNombre = new(@"\A\p{L}[\p{L}\p{M}]*(?: +\p{L}[\p{L}\p{M}]*)*\z");
    private static readonly Regex PatronClave = new(@"\A[\p{L}\p{M}0-9@]+\z");
    private readonly UsuarioRepository _repo = new();

    public void Preparar(bool demo) => _repo.Preparar(CrearHash, demo);

    public (Usuario? Usuario, string? Error) Registrar(string? nombre, string? apellido, string? clave)
    {
        nombre = Normalizar(nombre);
        apellido = Normalizar(apellido);
        if (nombre.Length == 0 || apellido.Length == 0 || string.IsNullOrEmpty(clave))
            return (null, "Completa todos los campos.");
        if (nombre.Length > LimiteNombre || apellido.Length > LimiteNombre
            || !PatronNombre.IsMatch(nombre) || !PatronNombre.IsMatch(apellido))
            return (null, "El nombre y el apellido deben tener hasta 50 caracteres y contener solo letras y espacios.");
        if (clave.Length > LimiteClave || !PatronClave.IsMatch(clave))
            return (null, "La contraseña admite hasta 128 caracteres y solo puede contener letras, números y @.");

        var usuario = _repo.Registrar(nombre, apellido, CrearHash(clave), hash => Verificar(clave, hash));
        return usuario is null ? (null, "Usuario ya registrado") : (usuario, null);
    }

    public (Usuario? Usuario, string? Error) Autenticar(string? nombre, string? apellido, string? clave)
    {
        nombre = Normalizar(nombre);
        apellido = Normalizar(apellido);
        bool esAdmin = nombre.Equals("admin", StringComparison.OrdinalIgnoreCase) && apellido.Length == 0;
        if (nombre.Length == 0 || (apellido.Length == 0 && !esAdmin) || string.IsNullOrEmpty(clave))
            return (null, "Completa todos los campos.");
        if (nombre.Length > LimiteNombre || apellido.Length > LimiteNombre || clave.Length > LimiteClave)
            return (null, "Usuario no registrado");

        var usuario = _repo.Autenticar(nombre, apellido, hash => Verificar(clave, hash));
        return usuario is null || (esAdmin && usuario.TipoUsuario != Usuario.Administrador)
            ? (null, "Usuario no registrado")
            : (usuario, null);
    }

    private static string Normalizar(string? texto) => (texto ?? "").Trim().Normalize(NormalizationForm.FormC);

    private static string CrearHash(string clave)
    {
        byte[] sal = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, 32);
        return $"{Iteraciones}.{Convert.ToBase64String(sal)}.{Convert.ToBase64String(hash)}";
    }

    private static bool Verificar(string clave, string almacenado)
    {
        string[] partes = almacenado.Split('.');
        if (partes.Length != 3 || !int.TryParse(partes[0], out int iteraciones)
            || iteraciones is < 100_000 or > 2_000_000)
            return false;
        try
        {
            byte[] sal = Convert.FromBase64String(partes[1]);
            byte[] esperado = Convert.FromBase64String(partes[2]);
            if (sal.Length != 16 || esperado.Length != 32) return false;
            byte[] calculado = Rfc2898DeriveBytes.Pbkdf2(clave, sal, iteraciones, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(calculado, esperado);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
