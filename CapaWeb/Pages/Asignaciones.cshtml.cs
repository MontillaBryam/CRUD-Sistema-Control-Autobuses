using CapaEntidad;
using CapaNegocio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace CapaWeb.Pages;

[Authorize]
public class AsignacionesModel(AsignacionService servicio) : PageModel
{
    [BindProperty] public int IdChofer { get; set; }
    [BindProperty] public int IdAutobus { get; set; }
    [BindProperty] public int IdRuta { get; set; }
    [TempData] public string? Aviso { get; set; }
    public bool Administrador => User.IsInRole(Usuario.Administrador);
    public int? Editar { get; private set; }
    public string? Error { get; private set; }
    public List<Asignacion> Filas { get; private set; } = [];
    public List<Chofer> Choferes { get; private set; } = [];
    public List<Autobus> Autobuses { get; private set; } = [];
    public List<Ruta> Rutas { get; private set; } = [];

    public IActionResult OnGet(int? editar)
    {
        if (editar.HasValue && !Administrador) return Forbid();
        Cargar(editar);
        if (editar is int id)
        {
            var actual = Filas.Find(fila => fila.Id == id);
            if (actual is null) return NotFound();
            IdChofer = actual.IdChofer;
            IdAutobus = actual.IdAutobus;
            IdRuta = actual.IdRuta;
        }
        return Page();
    }

    public IActionResult OnPostGuardar(int? id)
    {
        if (!Administrador) return Forbid();
        return Ejecutar(() =>
        {
            var asignacion = new Asignacion
            {
                Id = id.GetValueOrDefault(), IdChofer = IdChofer, IdAutobus = IdAutobus, IdRuta = IdRuta
            };
            if (id.HasValue) servicio.Actualizar(asignacion);
            else servicio.Insertar(asignacion);
        }, id.HasValue ? "Cambios guardados." : "Asignación creada.", id);
    }

    public IActionResult OnPostFinalizar(int id)
    {
        if (!Administrador) return Forbid();
        return Ejecutar(() => servicio.Finalizar(id), "Asignación finalizada.");
    }

    public IActionResult OnPostEliminar(int id)
    {
        if (!Administrador) return Forbid();
        return Ejecutar(() => servicio.Eliminar(id), "Asignación eliminada.");
    }

    private IActionResult Ejecutar(Action accion, string aviso, int? editar = null)
    {
        try
        {
            accion();
            Aviso = aviso;
            return RedirectToPage();
        }
        catch (ArgumentException ex) { Error = ex.Message; }
        catch (SqlException ex) when (ex.Number is >= 50001 and <= 50003) { Error = ex.Message; }
        Cargar(editar);
        return Page();
    }

    private void Cargar(int? editar)
    {
        Filas = servicio.Listar();
        Editar = editar;
        if (!Administrador) return;
        Choferes = servicio.ChoferesDisponibles(editar);
        Autobuses = servicio.AutobusesDisponibles(editar);
        Rutas = servicio.RutasDisponibles(editar);
    }
}
