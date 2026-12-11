using System.Globalization;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscripcionClaseDeportiva;

public class SelectClasesDeportivas_PO : PageObject
{
    private static readonly By EnlaceClases =
        By.CssSelector("a[href='clases-deportivas/select']");

    private static readonly By CampoDeporte = By.Id("deporte");
    private static readonly By CampoMonitor = By.Id("monitor");
    private static readonly By CampoFecha = By.Id("fecha");
    private static readonly By BotonBuscar = By.Id("buscar");
    private static readonly By TablaClases = By.Id("tabla-clases-deportivas");

    private static readonly By FilasClases =
        By.CssSelector("#tabla-clases-deportivas tbody tr");

    private static readonly By AvisoSinResultados = By.Id("sin-resultados");
    private static readonly By TotalCarrito = By.Id("total-carrito");
    private static readonly By BotonInscribirse = By.Id("inscribirse");

    private static readonly By SelectorPlazas =
        By.CssSelector("select[id^='plazas-']");

    private static readonly By BotonAnadir =
        By.CssSelector("button[id^='anadir-']");

    public SelectClasesDeportivas_PO(IWebDriver driver, ITestOutputHelper output)
        : base(driver, output)
    {
    }

    public void AbrirDesdeMenu()
    {
        var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

        espera.Until(driver =>
        {
            var rutaActual = new Uri(driver.Url).AbsolutePath;

            if (rutaActual.Equals("/clases-deportivas/select", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (rutaActual.StartsWith("/Account/Login", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            try
            {
                var enlace = driver.FindElement(EnlaceClases);

                if (!enlace.Displayed || !enlace.Enabled)
                {
                    return false;
                }

                enlace.Click();
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
            catch (UnknownErrorException ex)
                when (ex.Message.Contains("Node with given id does not belong to the document"))
            {
                return false;
            }
        });

        WaitForBeingVisible(CampoDeporte);
    }

    public void FiltrarClases(
        string deporte = "",
        string monitor = "",
        DateTime? fecha = null)
    {
        RellenarFiltro(CampoDeporte, deporte);
        RellenarFiltro(CampoMonitor, monitor);

        var campoFecha = _driver.FindElement(CampoFecha);
        var valorFecha = fecha?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            ?? string.Empty;

        ((IJavaScriptExecutor)_driver).ExecuteScript(
            """
            arguments[0].value = arguments[1];
            arguments[0].dispatchEvent(new Event('change', { bubbles: true }));
            """,
            campoFecha,
            valorFecha);

        WaitForBeingClickable(BotonBuscar);
        _driver.FindElement(BotonBuscar).Click();
    }

    public int ContarClases()
    {
        WaitForBeingVisible(TablaClases);
        return _driver.FindElements(FilasClases).Count;
    }

    public bool ComprobarListaDeClases(List<string[]> clasesEsperadas)
    {
        var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

        espera.Until(driver =>
            driver.FindElements(FilasClases).Count == clasesEsperadas.Count);

        return CheckBodyTable(clasesEsperadas, TablaClases);
    }

    public string LeerAvisoSinResultados()
    {
        WaitForBeingVisible(AvisoSinResultados);
        return _driver.FindElement(AvisoSinResultados).Text;
    }

    public string[] LeerOpcionesDePlazas(string descripcion)
    {
        var fila = BuscarFilaDeClase(descripcion);
        var selector = new SelectElement(fila.FindElement(SelectorPlazas));

        return selector.Options
            .Select(opcion => opcion.Text)
            .ToArray();
    }

    public void AnadirClase(string descripcion, int plazas)
    {
        var fila = BuscarFilaDeClase(descripcion);
        var selector = new SelectElement(fila.FindElement(SelectorPlazas));
        selector.SelectByValue(plazas.ToString(CultureInfo.InvariantCulture));

        fila.FindElement(BotonAnadir).Click();

        var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        espera.Until(_ =>
            BuscarFilaDeClase(descripcion).FindElements(BotonAnadir).Count == 0);
    }

    public int LeerPlazasDisponibles(string descripcion)
    {
        var celdas = BuscarFilaDeClase(descripcion)
            .FindElements(By.TagName("td"));

        return int.Parse(celdas[6].Text, CultureInfo.InvariantCulture);
    }

    public string LeerTotalCarrito()
    {
        WaitForBeingVisible(TotalCarrito);
        return _driver.FindElement(TotalCarrito).Text;
    }

    public bool InscribirseEstaDeshabilitado()
    {
        WaitForBeingVisible(BotonInscribirse);
        return !_driver.FindElement(BotonInscribirse).Enabled;
    }

    public void PulsarInscribirse()
    {
        WaitForBeingClickable(BotonInscribirse);
        _driver.FindElement(BotonInscribirse).Click();
    }

    private void RellenarFiltro(By localizador, string valor)
    {
        WaitForBeingVisible(localizador);

        var campo = _driver.FindElement(localizador);
        campo.Clear();

        if (!string.IsNullOrEmpty(valor))
        {
            campo.SendKeys(valor);
        }

        campo.SendKeys(Keys.Tab);
    }

    private IWebElement BuscarFilaDeClase(string descripcion)
    {
        WaitForBeingVisible(TablaClases);

        return _driver.FindElements(FilasClases).Single(fila =>
            fila.FindElements(By.TagName("td"))[0].Text == descripcion);
    }
}
