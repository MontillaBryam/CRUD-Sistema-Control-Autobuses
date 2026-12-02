using System.Security.Claims;
using CapaNegocio;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CapaWeb.Pages.Cuenta;

public class CuentaModel(UsuarioService usuarios) : PageModel
{
    [BindProperty] public string? Nombre { get; set; }
    [BindProperty] public string? Apellido { get; set; }
    [BindProperty] public string? Clave { get; set; }
    public string? Error { get; private set; }

    public IActionResult OnGet() => User.Identity?.IsAuthenticated == true ? RedirectToPage("/Index") : Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToPage("/Index");
        bool registro = string.Equals(RouteData.Values["page"] as string, "/Cuenta/Registro", StringComparison.OrdinalIgnoreCase);
        var resultado = registro ? usuarios.Registrar(Nombre, Apellido, Clave) : usuarios.Autenticar(Nombre, Apellido, Clave);
        if (resultado.Usuario is not { } usuario)
        {
            Error = resultado.Error;
            return Page();
        }

        Claim[] claims =
        [
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.UsuarioNombre),
            new(ClaimTypes.Role, usuario.TipoUsuario)
        ];
        await HttpContext.SignInAsync(new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
        return RedirectToPage("/Index");
    }
}
