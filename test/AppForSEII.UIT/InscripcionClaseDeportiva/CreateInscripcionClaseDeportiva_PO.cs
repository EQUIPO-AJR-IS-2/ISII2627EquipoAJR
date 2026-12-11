using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscripcionClaseDeportiva;

public class CreateInscripcionClaseDeportiva_PO : PageObject
{
    private static readonly By TablaResumen = By.Id("tabla-resumen-clases");
    private static readonly By FilasResumen =
        By.CssSelector("#tabla-resumen-clases tbody tr");

    private static readonly By CamposPerfil =
        By.CssSelector("#perfil-cliente dd");

    private static readonly By TotalInscripcion = By.Id("total-inscripcion");
    private static readonly By MetodoPago = By.Id("metodo-pago");
    private static readonly By DatosPago = By.Id("datos-pago");
    private static readonly By GuardarInscripcion = By.Id("guardar-inscripcion");
    private static readonly By ModificarClases = By.Id("modificar-clases");
    private static readonly By ErroresInscripcion = By.Id("errores-inscripcion");

    private static readonly By MensajesError =
        By.CssSelector("#errores-inscripcion li");

    private static readonly By Observaciones =
        By.CssSelector("textarea[id^='observaciones-']");

    private static readonly By BotonQuitar =
        By.CssSelector("button[id^='quitar-']");

    public CreateInscripcionClaseDeportiva_PO(
        IWebDriver driver,
        ITestOutputHelper output)
        : base(driver, output)
    {
    }

    public bool ComprobarResumenDeClases(List<string[]> clasesEsperadas)
    {
        return CheckBodyTable(clasesEsperadas, TablaResumen);
    }

    public string[] LeerDatosDelCliente()
    {
        WaitForBeingVisible(By.Id("perfil-cliente"));

        return _driver.FindElements(CamposPerfil)
            .Select(campo => campo.Text)
            .ToArray();
    }

    public string LeerTotalInscripcion()
    {
        WaitForBeingVisible(TotalInscripcion);
        return _driver.FindElement(TotalInscripcion).Text;
    }

    public void RellenarPago(string metodo, string datos)
    {
        WaitForBeingClickable(MetodoPago);
        var selector = new SelectElement(_driver.FindElement(MetodoPago));
        selector.SelectByValue(metodo);

        RellenarTexto(_driver.FindElement(DatosPago), datos);
    }

    public string LeerMetodoPago()
    {
        WaitForBeingVisible(MetodoPago);
        var selector = new SelectElement(_driver.FindElement(MetodoPago));

        return selector.SelectedOption.GetDomProperty("value") ?? string.Empty;
    }

    public string LeerDatosPago()
    {
        WaitForBeingVisible(DatosPago);
        return _driver.FindElement(DatosPago).GetDomProperty("value")
            ?? string.Empty;
    }

    public void RellenarObservaciones(string descripcion, string texto)
    {
        var fila = BuscarFilaDeClase(descripcion);
        RellenarTexto(fila.FindElement(Observaciones), texto);
    }

    public string LeerObservaciones(string descripcion)
    {
        var fila = BuscarFilaDeClase(descripcion);

        return fila.FindElement(Observaciones).GetDomProperty("value")
            ?? string.Empty;
    }

    public void QuitarClase(string descripcion)
    {
        var fila = BuscarFilaDeClase(descripcion);
        fila.FindElement(BotonQuitar).Click();

        var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        espera.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        espera.Until(driver => !driver.FindElements(FilasResumen)
            .Any(filaActual => LeerDescripcion(filaActual) == descripcion));
    }

    public void PulsarModificarClases()
    {
        WaitForBeingClickable(ModificarClases);
        _driver.FindElement(ModificarClases).Click();
    }

    public void PulsarGuardar()
    {
        WaitForBeingClickable(GuardarInscripcion);
        _driver.FindElement(GuardarInscripcion).Click();
    }

    public string[] LeerErrores()
    {
        WaitForBeingVisible(ErroresInscripcion);

        return _driver.FindElements(MensajesError)
            .Select(error => error.Text)
            .ToArray();
    }

    private IWebElement BuscarFilaDeClase(string descripcion)
    {
        WaitForBeingVisible(TablaResumen);

        return _driver.FindElements(FilasResumen)
            .Single(fila => LeerDescripcion(fila) == descripcion);
    }

    private static string LeerDescripcion(IWebElement fila)
    {
        return fila.FindElement(By.TagName("td")).Text;
    }

    private static void RellenarTexto(IWebElement campo, string texto)
    {
        campo.SendKeys(Keys.Control + "a");

        if (string.IsNullOrEmpty(texto))
        {
            campo.SendKeys(Keys.Backspace);
        }
        else
        {
            campo.SendKeys(texto);
        }
    }
}