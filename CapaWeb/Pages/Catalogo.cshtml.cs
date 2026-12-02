using System.Globalization;
using CapaEntidad;
using CapaNegocio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CapaWeb.Pages;

[Authorize]
public class CatalogoModel(ChoferService choferes, AutobusService autobuses, RutaService rutas) : PageModel
{
    public record Campo(string Clave, string Etiqueta, int Limite = 0, string Tipo = "text");
    public record Fila(int Id, string[] Datos);

    private static readonly Campo[] CamposChoferes =
    [
        new("nombre", "Nombre", 50), new("apellido", "Apellido", 50),
        new("cedula", "Cédula", 20), new("nacimiento", "Fecha de nacimiento", Tipo: "date")
    ];
    private static readonly Campo[] CamposAutobuses =
    [
        new("marca", "Marca", 50), new("modelo", "Modelo", 50), new("placa", "Placa", 20),
        new("color", "Color", 30), new("anio", "Año", Tipo: "number")
    ];
    private static readonly Campo[] CamposRutas = [new("nombre", "Nombre de la ruta", 100)];

    [BindProperty] public Dictionary<string, string> Valores { get; set; } = [];
    [TempData] public string? Aviso { get; set; }
    public bool Administrador => User.IsInRole(Usuario.Administrador);
    public string Modulo { get; private set; } = "";
    public string Titulo { get; private set; } = "";
    public Campo[] Campos { get; private set; } = [];
    public List<Fila> Filas { get; private set; } = [];
    public int? Editar { get; private set; }
    public int? ConfirmarBaja { get; private set; }
    public string? Error { get; private set; }

    public IActionResult OnGet(string tipo, int? editar, int? eliminar)
    {
        if (!ElegirModulo(tipo)) return NotFound();
        if (!Administrador && (tipo != "rutas" || editar.HasValue || eliminar.HasValue)) return Forbid();
        Cargar();
        if ((editar ?? eliminar) is int id)
        {
            var fila = Filas.Find(actual => actual.Id == id);
            if (fila is null) return NotFound();
            if (editar.HasValue)
            {
                Editar = id;
                for (int i = 0; i < Campos.Length; i++)
                    Valores[Campos[i].Clave] = fila.Datos[i];
            }
            else ConfirmarBaja = id;
        }
        return Page();
    }

    public IActionResult OnPostGuardar(string tipo, int? id)
    {
        if (!Administrador) return Forbid();
        if (!ElegirModulo(tipo)) return NotFound();

        Cargar();
        if (id.HasValue && !Filas.Exists(fila => fila.Id == id.Value)) return NotFound();
        Editar = id;
        DateTime fecha = default;
        int anio = 0;
        foreach (var campo in Campos)
        {
            string valor = Valores.GetValueOrDefault(campo.Clave)?.Trim() ?? "";
            Valores[campo.Clave] = valor;
            if (valor.Length == 0)
                return MostrarError($"Completa el campo {campo.Etiqueta}.");
            if (campo.Limite > 0 && valor.Length > campo.Limite)
                return MostrarError($"{campo.Etiqueta} admite hasta {campo.Limite} caracteres.");
            if (campo.Tipo == "date" && (!DateTime.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out fecha) || fecha < new DateTime(1900, 1, 1) || fecha > DateTime.Today))
                return MostrarError("La fecha de nacimiento debe estar entre el 1 de enero de 1900 y hoy.");
            if (campo.Tipo == "number" && (!int.TryParse(valor, NumberStyles.None, CultureInfo.InvariantCulture, out anio)
                || anio < 1900 || anio > DateTime.Today.Year))
                return MostrarError($"El año debe estar entre 1900 y {DateTime.Today.Year}.");
        }

        try
        {
            if (tipo == "rutas")
            {
                var ruta = new Ruta { Id = id.GetValueOrDefault(), Nombre = Valores["nombre"] };
                if (id.HasValue) rutas.Actualizar(ruta);
                else rutas.Insertar(ruta);
            }
            else if (tipo == "choferes")
            {
                var chofer = new Chofer
                {
                    Id = id.GetValueOrDefault(), Nombre = Valores["nombre"], Apellido = Valores["apellido"],
                    Cedula = Valores["cedula"], FechaNacimiento = fecha
                };
                if (id.HasValue) choferes.Actualizar(chofer);
                else choferes.Insertar(chofer);
            }
            else
            {
                var autobus = new Autobus
                {
                    Id = id.GetValueOrDefault(), Marca = Valores["marca"], Modelo = Valores["modelo"],
                    Placa = Valores["placa"], Color = Valores["color"], Anio = anio
                };
                if (id.HasValue) autobuses.Actualizar(autobus);
                else autobuses.Insertar(autobus);
            }
        }
        catch (RegistroDuplicadoException ex)
        {
            return MostrarError(ex.Message);
        }

        Aviso = id.HasValue ? "Cambios guardados." : "Registro guardado.";
        return RedirectToPage(new { tipo });
    }

    public IActionResult OnPostEliminar(string tipo, int id)
    {
        if (!Administrador) return Forbid();
        if (!ElegirModulo(tipo)) return NotFound();
        switch (tipo)
        {
            case "choferes": choferes.Eliminar(id); break;
            case "autobuses": autobuses.Eliminar(id); break;
            case "rutas": rutas.Eliminar(id); break;
        }
        Aviso = "Registro eliminado.";
        return RedirectToPage(new { tipo });
    }

    private IActionResult MostrarError(string texto)
    {
        Error = texto;
        return Page();
    }

    private bool ElegirModulo(string tipo)
    {
        Modulo = tipo;
        (Titulo, Campos) = tipo switch
        {
            "choferes" => ("Choferes", CamposChoferes),
            "autobuses" => ("Autobuses", CamposAutobuses),
            "rutas" => (Administrador ? "Rutas" : "Ver rutas", CamposRutas),
            _ => ("", [])
        };
        return Campos.Length > 0;
    }

    private void Cargar()
    {
        Filas = Modulo switch
        {
            "choferes" => choferes.Listar().Select(c => new Fila(c.Id,
                [c.Nombre, c.Apellido, c.Cedula, c.FechaNacimiento.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)])).ToList(),
            "autobuses" => autobuses.Listar().Select(a => new Fila(a.Id,
                [a.Marca, a.Modelo, a.Placa, a.Color, a.Anio.ToString(CultureInfo.InvariantCulture)])).ToList(),
            "rutas" => rutas.Listar().Select(r => new Fila(r.Id, [r.Nombre])).ToList(),
            _ => []
        };
    }
}
