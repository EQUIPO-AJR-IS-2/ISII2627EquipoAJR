using System.Globalization;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscripcionClaseDeportiva;

public class DetailInscripcionClaseDeportiva_PO : PageObject
{
    private static readonly By DatosInscripcion = By.Id("datos-inscripcion");

    private static readonly By ValoresInscripcion =
        By.CssSelector("#datos-inscripcion dd");

    private static readonly By MetodoPago = By.Id("metodo-pago");
    private static readonly By PrecioTotal = By.Id("precio-total");
    private static readonly By TablaClasesInscritas = By.Id("tabla-clases-inscritas");

    private static readonly By EnlaceVolver =
        By.LinkText("Volver a clases deportivas");

    public DetailInscripcionClaseDeportiva_PO(
        IWebDriver driver,
        ITestOutputHelper output)
        : base(driver, output)
    {
    }

    public string[] LeerDatosDelCliente()
    {
        WaitForBeingVisible(DatosInscripcion);

        return _driver.FindElements(ValoresInscripcion)
            .Take(4)
            .Select(campo => campo.Text)
            .ToArray();
    }

    public DateTime LeerFechaInscripcion()
    {
        WaitForBeingVisible(DatosInscripcion);

        var fecha = _driver.FindElements(ValoresInscripcion)[4].Text;

        return DateTime.ParseExact(
            fecha,
            "dd/MM/yyyy HH:mm",
            CultureInfo.InvariantCulture);
    }

    public string LeerMetodoPago()
    {
        WaitForBeingVisible(MetodoPago);
        return _driver.FindElement(MetodoPago).Text;
    }

    public string LeerPrecioTotal()
    {
        WaitForBeingVisible(PrecioTotal);
        return _driver.FindElement(PrecioTotal).Text;
    }

    public bool ComprobarClasesInscritas(List<string[]> clasesEsperadas)
    {
        return CheckBodyTable(clasesEsperadas, TablaClasesInscritas);
    }

    public void VolverAClasesDeportivas()
    {
        WaitForBeingClickable(EnlaceVolver);
        _driver.FindElement(EnlaceVolver).Click();
    }
}