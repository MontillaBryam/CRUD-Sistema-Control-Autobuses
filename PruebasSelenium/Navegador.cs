using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace PruebasSelenium;

internal sealed class Navegador : IDisposable
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _espera;
    private readonly string _baseUrl;

    public Navegador(string baseUrl)
    {
        _baseUrl = baseUrl.TrimEnd('/');
        string? ejecutable = Environment.GetEnvironmentVariable("AUTOBUSES_WEBDRIVER");
        bool visible = Environment.GetEnvironmentVariable("AUTOBUSES_BROWSER_VISIBLE") == "1";
        if (Environment.GetEnvironmentVariable("AUTOBUSES_BROWSER") == "chrome")
        {
            var opciones = new ChromeOptions();
            opciones.AddArgument("--window-size=1280,900");
            if (!visible) opciones.AddArgument("--headless=new");
            _driver = string.IsNullOrEmpty(ejecutable) ? new ChromeDriver(opciones)
                : new ChromeDriver(ChromeDriverService.CreateDefaultService(Path.GetDirectoryName(ejecutable)!, Path.GetFileName(ejecutable)), opciones);
        }
        else
        {
            var opciones = new EdgeOptions();
            opciones.AddArgument("--window-size=1280,900");
            if (!visible) opciones.AddArgument("--headless=new");
            _driver = string.IsNullOrEmpty(ejecutable) ? new EdgeDriver(opciones)
                : new EdgeDriver(EdgeDriverService.CreateDefaultService(Path.GetDirectoryName(ejecutable)!, Path.GetFileName(ejecutable)), opciones);
        }
        _espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(8));
    }

    public void Abrir(string ruta) => _driver.Navigate().GoToUrl(_baseUrl + ruta);
    public void CerrarSesionDePrueba() => _driver.Manage().Cookies.DeleteAllCookies();
    public IWebElement Elemento(string id) => _espera.Until(driver => driver.FindElement(By.Id(id)));
    public bool Existe(string id) => _driver.FindElements(By.Id(id)).Count > 0;
    public string Texto(string id) => Elemento(id).Text;
    public int Filas => _driver.FindElements(By.CssSelector("#lista tr[data-id]")).Count;
    public string PrimeraFila => _espera.Until(driver => driver.FindElement(By.CssSelector("#lista tr[data-id]"))).Text;
    public string IdPrimeraFila => _espera.Until(driver => driver.FindElement(By.CssSelector("#lista tr[data-id]"))).GetDomAttribute("data-id")!;
    public string TextoPagina => _driver.FindElement(By.TagName("body")).Text;
    public void Pulsar(string id) => PulsarYEsperarDocumento(Elemento(id));
    public void AccionFila(string accion) => PulsarYEsperarDocumento(_espera.Until(driver =>
        driver.FindElement(By.CssSelector($"#lista [data-accion='{accion}']"))));

    private void PulsarYEsperarDocumento(IWebElement elemento)
    {
        var javascript = (IJavaScriptExecutor)_driver;
        string marcador = Guid.NewGuid().ToString("N");
        javascript.ExecuteScript("window.marcadorPruebaAutobuses = arguments[0];", marcador);
        elemento.Click();
        _espera.Until(_ =>
        {
            try
            {
                return javascript.ExecuteScript("""
                    return window.marcadorPruebaAutobuses !== arguments[0] && document.readyState === 'complete';
                    """, marcador) is true;
            }
            catch (UnknownErrorException)
            {
                // El cambio de contexto durante una navegación puede interrumpir el sondeo.
                return false;
            }
        });
    }

    public void Escribir(string id, string valor)
    {
        var campo = Elemento(id);
        campo.Clear();
        if (campo.GetDomAttribute("type") == "date")
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].value = arguments[1]", campo, valor);
        else if (valor.Length > 0)
            campo.SendKeys(valor);
    }

    public string[] Valores(string id) =>
        new SelectElement(Elemento(id)).Options.Select(option => option.GetDomAttribute("value")!).ToArray();

    public void Seleccionar(string id, string valor) => new SelectElement(Elemento(id)).SelectByValue(valor);

    public void SimularSeleccionAnterior(string id, string valor) =>
        ((IJavaScriptExecutor)_driver).ExecuteScript("""
            const option = new Option('Selección anterior', arguments[1], false, true);
            arguments[0].append(option);
            """, Elemento(id), valor);

    public long IntentarFinalizar(string id) => ((IJavaScriptExecutor)_driver).ExecuteAsyncScript("""
        const listo = arguments[arguments.length - 1];
        const token = document.querySelector('input[name=__RequestVerificationToken]').value;
        const url = '/Asignaciones?handler=Finalizar&id=' + encodeURIComponent(arguments[0]);
        fetch(url, {method: 'POST', body: new URLSearchParams({__RequestVerificationToken: token})})
            .then(response => listo(response.status)).catch(() => listo(0));
        """, id) is long status ? status : 0;

    public void Capturar(string archivo) => ((ITakesScreenshot)_driver).GetScreenshot().SaveAsFile(archivo);
    public void Dispose() => _driver.Dispose();
}
