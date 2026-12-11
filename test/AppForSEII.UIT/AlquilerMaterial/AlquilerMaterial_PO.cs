using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.AlquilerMaterial {
    // Base común de los Page Objects de Alquilar material
    public class AlquilerMaterial_PO : PageObject {

        public AlquilerMaterial_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) {
        }

        // Busca y pulsa el elemento; si Blazor lo ha vuelto a pintar (stale), lo busca de nuevo y reintenta
        public void ClickResistente(By elemento) {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException),
                                      typeof(NoSuchElementException),
                                      typeof(ElementClickInterceptedException));
            wait.Until(driver => {
                driver.FindElement(elemento).Click();
                return true;
            });
        }

                // Pulsa un enlace/botón hasta que aparezca un elemento de la página de destino.
        // Sirve cuando Blazor repinta y el clic se pierde sin dar error.
        public void ClickHastaVer(By elementoAPulsar, By elementoEsperado) {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException),
                                      typeof(NoSuchElementException),
                                      typeof(ElementClickInterceptedException));
            wait.Until(driver => {
                // ¿Ya estamos en la página de destino?
                if (driver.FindElements(elementoEsperado).Any(e => e.Displayed))
                    return true;
                // Si no, pulsamos (otra vez) y volvemos a comprobar en la siguiente vuelta
                driver.FindElement(elementoAPulsar).Click();
                return false;
            });
        }
    }
}