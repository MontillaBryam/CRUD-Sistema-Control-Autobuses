using CapaDatos;
using CapaEntidad;
using CapaNegocio;
using Microsoft.Data.SqlClient;
using NUnit.Framework;

namespace PruebasSelenium;

[TestFixture, NonParallelizable]
public class Flujos
{
    private const string Clave = "Prueba@123";
    private const string Nombre = "María José";
    private const string Apellido = "Peña";
    private Navegador? _navegador;
    private Navegador Web => _navegador!;
    private ChoferService _choferes = new();
    private AutobusService _autobuses = new();
    private RutaService _rutas = new();

    [OneTimeSetUp]
    public void AbrirNavegador()
    {
        string? cadena = Environment.GetEnvironmentVariable("AUTOBUSES_TEST_SQL");
        string? url = Environment.GetEnvironmentVariable("AUTOBUSES_TEST_URL");
        if (!Uri.TryCreate(url, UriKind.Absolute, out var destino) || !destino.IsLoopback
            || string.IsNullOrWhiteSpace(cadena)
            || !System.Text.RegularExpressions.Regex.IsMatch(new SqlConnectionStringBuilder(cadena).InitialCatalog,
                "^Autobuses_QA_[0-9a-f]{32}$"))
            Assert.Ignore("Usa QA/EjecutarPruebas.ps1 para iniciar el entorno aislado.");

        Conexion.Configurar(cadena!);
        _navegador = new Navegador(url!);
        Web.Abrir("/Cuenta/Login");
    }

    [SetUp]
    public void Preparar()
    {
        LimpiarDatos();
        Web.CerrarSesionDePrueba();
    }

    [TearDown]
    public void Cerrar()
    {
        if (_navegador is null) return;
        try
        {
            string carpeta = Environment.GetEnvironmentVariable("AUTOBUSES_TEST_CAPTURAS")!;
            Directory.CreateDirectory(carpeta);
            string archivo = Path.Combine(carpeta, TestContext.CurrentContext.Test.Name + ".png");
            Web.Capturar(archivo);
            TestContext.AddTestAttachment(archivo, "Último estado del escenario");
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"No se pudo capturar la pantalla: {ex.Message}");
        }
        finally
        {
            LimpiarDatos();
        }
    }

    [OneTimeTearDown]
    public void CerrarNavegador() => _navegador?.Dispose();

    private static void LimpiarDatos()
    {
        using var conexion = Conexion.ObtenerConexion();
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();
        using var consulta = new SqlCommand("""
            DELETE FROM dbo.Asignaciones;
            DELETE FROM dbo.Choferes;
            DELETE FROM dbo.Autobuses;
            DELETE FROM dbo.Rutas;
            DELETE FROM dbo.Usuarios WHERE TipoUsuario = 'Generico';
            """, conexion, transaccion);
        consulta.ExecuteNonQuery();
        transaccion.Commit();
    }

    private void Cuenta(string nombre, string apellido, string clave)
    {
        Web.Escribir("nombre", nombre);
        Web.Escribir("apellido", apellido);
        Web.Escribir("clave", clave);
        Web.Pulsar("guardar");
    }

    private void ComoAdmin()
    {
        Web.Abrir("/Cuenta/Login");
        Cuenta("admin", "", "admin123");
        Assert.That(Web.Texto("panel-rol"), Is.EqualTo("Panel de administración"));
    }

    private void ComoGenerico()
    {
        Web.Abrir("/Cuenta/Registro");
        Cuenta(Nombre, Apellido, Clave);
        Assert.That(Web.Texto("panel-rol"), Is.EqualTo("Panel de consulta"));
    }

    [Test]
    public void CP0101()
    {
        Web.Abrir("/Cuenta/Login");
        Web.Pulsar("alternar-cuenta");
        Assert.That(Web.Elemento("clave").GetDomAttribute("type"), Is.EqualTo("password"));
        Web.Pulsar("alternar-cuenta");
        Assert.That(Web.Texto("guardar"), Is.EqualTo("Iniciar sesión"));
        Web.Pulsar("alternar-cuenta");
        Cuenta(Nombre, Apellido, Clave);
        Assert.That(Web.Texto("panel-rol"), Is.EqualTo("Panel de consulta"));
    }

    [Test]
    public void CP0102()
    {
        ComoGenerico();
        Web.Pulsar("salir");
        Web.Pulsar("alternar-cuenta");
        Cuenta(Nombre, Apellido, Clave);
        Assert.That(Web.Texto("error-cuenta"), Is.EqualTo("Usuario ya registrado"));
        Cuenta(Nombre, Apellido, "Prueba@456");
        Assert.That(Web.Texto("panel-rol"), Is.EqualTo("Panel de consulta"));
    }

    [Test]
    public void CP0103()
    {
        Web.Abrir("/Cuenta/Registro");
        Cuenta(new string('A', 51), Apellido, Clave);
        Assert.That(Web.Texto("error-cuenta"), Does.Contain("50 caracteres"));
        Cuenta(new string('A', 50), Apellido, new string('A', 129));
        Assert.That(Web.Texto("error-cuenta"), Does.Contain("128 caracteres"));
        Cuenta(new string('A', 50), Apellido, new string('A', 128));
        Assert.That(Web.Texto("panel-rol"), Is.EqualTo("Panel de consulta"));
    }

    [Test]
    public void CP0104()
    {
        Web.Abrir("/Cuenta/Registro");
        Cuenta("Ana2", Apellido, Clave);
        Assert.That(Web.Texto("error-cuenta"), Does.Contain("solo letras"));
        Cuenta("Ana", "Peña-", Clave);
        Assert.That(Web.Texto("error-cuenta"), Does.Contain("solo letras"));
        Cuenta("Ana", Apellido, "Prueba!");
        Assert.That(Web.Texto("error-cuenta"), Does.Contain("números y @"));
        Cuenta("Ana", "", Clave);
        Assert.That(Web.Texto("error-cuenta"), Is.EqualTo("Completa todos los campos."));
    }

    [Test]
    public void CP0201()
    {
        ComoAdmin();
        Assert.That(Web.Existe("nav-choferes"), Is.True);
    }

    [Test]
    public void CP0202()
    {
        ComoGenerico();
        Web.Pulsar("salir");
        Cuenta(Nombre, Apellido, Clave);
        Assert.That(Web.Texto("panel-rol"), Is.EqualTo("Panel de consulta"));
    }

    [Test]
    public void CP0203()
    {
        Web.Abrir("/Cuenta/Login");
        Cuenta("admin", "", "incorrecta");
        Assert.That(Web.Texto("error-cuenta"), Is.EqualTo("Usuario no registrado"));
    }

    [Test]
    public void CP0204()
    {
        Web.Abrir("/Cuenta/Login");
        Cuenta("Usuario", "", Clave);
        Assert.That(Web.Texto("error-cuenta"), Is.EqualTo("Completa todos los campos."));
        Cuenta("", Apellido, Clave);
        Assert.That(Web.Texto("error-cuenta"), Is.EqualTo("Completa todos los campos."));
        Cuenta("admin", "", "");
        Assert.That(Web.Texto("error-cuenta"), Is.EqualTo("Completa todos los campos."));
        Cuenta(new string('A', 51), Apellido, Clave);
        Assert.That(Web.Texto("error-cuenta"), Is.EqualTo("Usuario no registrado"));
    }

    private void CrearChofer(string cedula, string fecha = "2000-01-01")
    {
        Web.Escribir("nombre", "Andrea");
        Web.Escribir("apellido", "Mora");
        Web.Escribir("cedula", cedula);
        Web.Escribir("nacimiento", fecha);
        Web.Pulsar("guardar");
    }

    [Test]
    public void CP0301()
    {
        ComoAdmin();
        Web.Pulsar("nav-choferes");
        CrearChofer("CEDULA-QA");
        Assert.That(Web.PrimeraFila, Does.Contain("Andrea"));
        Web.AccionFila("editar");
        Web.Escribir("nombre", "Ana");
        Web.Pulsar("guardar");
        Assert.That(Web.PrimeraFila, Does.Contain("Ana"));
        BorrarFila();
    }

    [Test]
    public void CP0302()
    {
        ComoAdmin();
        Web.Pulsar("nav-choferes");
        CrearChofer("CEDULA-QA");
        CrearChofer("CEDULA-QA");
        Assert.That(Web.Texto("error-catalogo"), Does.Contain("cédula"));
        Assert.That(Web.Filas, Is.EqualTo(1));
    }

    [Test]
    public void CP0303()
    {
        ComoAdmin();
        Web.Pulsar("nav-choferes");
        CrearChofer("LIMITE", DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"));
        Assert.That(Web.Texto("error-catalogo"), Does.Contain("1900 y hoy"));
        CrearChofer("LIMITE", DateTime.Today.ToString("yyyy-MM-dd"));
        Assert.That(Web.PrimeraFila, Does.Contain("LIMITE"));
    }

    private void CrearAutobus(string placa, string anio)
    {
        Web.Escribir("marca", "Marca QA");
        Web.Escribir("modelo", "Modelo QA");
        Web.Escribir("placa", placa);
        Web.Escribir("color", "Blanco");
        Web.Escribir("anio", anio);
        Web.Pulsar("guardar");
    }

    [Test]
    public void CP0401()
    {
        ComoAdmin();
        Web.Pulsar("nav-autobuses");
        CrearAutobus("PLACA-QA", "2020");
        Assert.That(Web.PrimeraFila, Does.Contain("PLACA-QA"));
        Web.AccionFila("editar");
        Web.Escribir("color", "Verde");
        Web.Pulsar("guardar");
        Assert.That(Web.PrimeraFila, Does.Contain("Verde"));
        BorrarFila();
    }

    [Test]
    public void CP0402()
    {
        ComoAdmin();
        Web.Pulsar("nav-autobuses");
        CrearAutobus("PLACA-QA", "2020");
        CrearAutobus("PLACA-QA", "2020");
        Assert.That(Web.Texto("error-catalogo"), Does.Contain("placa"));
        Assert.That(Web.Filas, Is.EqualTo(1));
    }

    [Test]
    public void CP0403()
    {
        ComoAdmin();
        Web.Pulsar("nav-autobuses");
        CrearAutobus("LIMITE", (DateTime.Today.Year + 1).ToString());
        Assert.That(Web.Texto("error-catalogo"), Does.Contain("El año debe estar"));
        CrearAutobus("LIMITE", DateTime.Today.Year.ToString());
        Assert.That(Web.PrimeraFila, Does.Contain("LIMITE"));
    }

    private void CrearRuta(string nombre)
    {
        Web.Escribir("nombre", nombre);
        Web.Pulsar("guardar");
    }

    private void BorrarFila()
    {
        Web.AccionFila("eliminar");
        Web.Pulsar("confirmar-eliminar");
        Assert.That(Web.Texto("sin-registros"), Does.Contain("No hay"));
    }

    [Test]
    public void CP0501()
    {
        ComoAdmin();
        Web.Pulsar("nav-rutas");
        CrearRuta("Churchill QA");
        Assert.That(Web.PrimeraFila, Does.Contain("Churchill QA"));
        Web.AccionFila("editar");
        CrearRuta("Churchill editada");
        Assert.That(Web.PrimeraFila, Does.Contain("Churchill editada"));
        string id = Web.IdPrimeraFila;
        BorrarFila();
        CrearRuta("Churchill editada");
        Assert.That(Web.IdPrimeraFila, Is.EqualTo(id));
        Assert.That(Web.Filas, Is.EqualTo(1));
    }

    [Test]
    public void CP0502()
    {
        ComoAdmin();
        Web.Pulsar("nav-rutas");
        CrearRuta("Churchill QA");
        CrearRuta("Churchill QA");
        Assert.That(Web.Texto("error-catalogo"), Does.Contain("ese nombre"));
        Web.AccionFila("eliminar");
        Web.Pulsar("cancelar-eliminar");
        Assert.That(Web.PrimeraFila, Does.Contain("Churchill QA"));
    }

    [Test]
    public void CP0503()
    {
        ComoAdmin();
        Web.Pulsar("nav-rutas");
        CrearRuta(new string('R', 101));
        Assert.That(Web.Texto("error-catalogo"), Does.Contain("100 caracteres"));
        CrearRuta(new string('R', 100));
        Assert.That(Web.PrimeraFila, Does.Contain(new string('R', 100)));
    }

    private void Recursos()
    {
        _choferes.Insertar(new Chofer
        {
            Nombre = "Andrea", Apellido = "Mora", Cedula = "CEDULA-QA", FechaNacimiento = new DateTime(2000, 1, 1)
        });
        _autobuses.Insertar(new Autobus
        {
            Marca = "Marca QA", Modelo = "Modelo QA", Placa = "PLACA-QA", Anio = 2020, Color = "Blanco"
        });
        _rutas.Insertar(new Ruta { Nombre = "Churchill QA" });
    }

    private (string Chofer, string Autobus, string Ruta) SeleccionarRecursos()
    {
        var ids = (Chofer: Web.Valores("chofer").Single(valor => valor != "0"),
            Autobus: Web.Valores("autobus").Single(valor => valor != "0"),
            Ruta: Web.Valores("ruta").Single(valor => valor != "0"));
        Web.Seleccionar("chofer", ids.Chofer);
        Web.Seleccionar("autobus", ids.Autobus);
        Web.Seleccionar("ruta", ids.Ruta);
        return ids;
    }

    [Test]
    public void CP0601()
    {
        Recursos();
        ComoAdmin();
        Web.Pulsar("nav-asignaciones");
        SeleccionarRecursos();
        Web.Pulsar("guardar");
        Assert.That(Web.PrimeraFila, Does.Contain("Activa"));
        Web.AccionFila("finalizar");
        Assert.That(Web.PrimeraFila, Does.Contain("Finalizada"));
        Assert.That(Web.Valores("ruta"), Has.Length.EqualTo(2));
    }

    [Test]
    public void CP0602()
    {
        Recursos();
        ComoAdmin();
        Web.Pulsar("nav-asignaciones");
        var ids = SeleccionarRecursos();
        Web.Pulsar("guardar");
        Assert.That(Web.Valores("chofer"), Does.Not.Contain(ids.Chofer));
        Assert.That(Web.Valores("autobus"), Does.Not.Contain(ids.Autobus));
        Assert.That(Web.Valores("ruta"), Does.Not.Contain(ids.Ruta));
        Web.SimularSeleccionAnterior("chofer", ids.Chofer);
        Web.SimularSeleccionAnterior("autobus", ids.Autobus);
        Web.SimularSeleccionAnterior("ruta", ids.Ruta);
        Web.Pulsar("guardar");
        Assert.That(Web.Texto("error-asignacion"), Does.Contain("asignación activa"));
        Assert.That(Web.Filas, Is.EqualTo(1));
    }

    [Test]
    public void CP0603()
    {
        ComoAdmin();
        Web.Pulsar("nav-asignaciones");
        Assert.That(Web.Valores("ruta"), Is.EqualTo(new[] { "0" }));
        Web.Pulsar("guardar");
        Assert.That(Web.Texto("error-asignacion"), Does.Contain("Debe seleccionar"));
        Recursos();
        Web.Pulsar("nav-asignaciones");
        SeleccionarRecursos();
        Web.Pulsar("guardar");
        Assert.That(Web.Filas, Is.EqualTo(1));
    }

    [Test]
    public void CP0604()
    {
        Recursos();
        ComoAdmin();
        Web.Pulsar("nav-asignaciones");
        SeleccionarRecursos();
        Web.Pulsar("guardar");
        Web.AccionFila("editar");
        Web.Pulsar("guardar");
        Assert.That(Web.Texto("aviso"), Is.EqualTo("Cambios guardados."));
        Web.AccionFila("eliminar");
        Assert.That(Web.Texto("sin-registros"), Does.Contain("No hay asignaciones"));
        Assert.That(Web.Valores("ruta"), Has.Length.EqualTo(2));
    }

    [Test]
    public void CP0605()
    {
        Recursos();
        ComoAdmin();
        Web.Pulsar("nav-asignaciones");
        SeleccionarRecursos();
        Web.Pulsar("guardar");
        Web.Pulsar("nav-rutas");
        BorrarFila();
        CrearRuta("Churchill QA");
        Web.Pulsar("nav-asignaciones");
        Assert.That(Web.Texto("sin-registros"), Does.Contain("No hay asignaciones"));
        Assert.That(Web.Valores("ruta"), Has.Length.EqualTo(2));
    }

    [Test]
    public void CP0701()
    {
        Recursos();
        var servicio = new AsignacionService();
        servicio.Insertar(new Asignacion
        {
            IdChofer = _choferes.Listar().Single().Id,
            IdAutobus = _autobuses.Listar().Single().Id,
            IdRuta = _rutas.Listar().Single().Id
        });
        ComoGenerico();
        Web.Pulsar("nav-rutas");
        Assert.That(Web.PrimeraFila, Does.Contain("Churchill QA"));
        Web.Pulsar("nav-asignaciones");
        Assert.That(Web.PrimeraFila, Does.Contain("Activa"));
        Assert.That(Web.Existe("guardar"), Is.False);
        Assert.That(Web.Existe("nav-choferes"), Is.False);
    }

    [Test]
    public void CP0702()
    {
        ComoGenerico();
        Web.Abrir("/Catalogo/choferes");
        Assert.That(Web.TextoPagina, Does.Contain("Acceso denegado"));
        Web.Abrir("/Catalogo/rutas?editar=1");
        Assert.That(Web.TextoPagina, Does.Contain("Acceso denegado"));
        Web.Abrir("/Asignaciones");
        Assert.That(Web.IntentarFinalizar("1"), Is.EqualTo(403));
        Web.Abrir("/Asignaciones?editar=1");
        Assert.That(Web.TextoPagina, Does.Contain("Acceso denegado"));
    }

    [Test]
    public void CP0703()
    {
        ComoGenerico();
        Web.Pulsar("nav-asignaciones");
        Assert.That(Web.Texto("sin-registros"), Is.EqualTo("No hay asignaciones."));
        Assert.That(Web.Filas, Is.Zero);
    }
}
