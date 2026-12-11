using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.AlquilerMaterial {
    public class ListMaterialesParaAlquilar_PO : PageObject {

        //Localizadores: los id en ListMaterialesParaAlquilar.razor
        private By buttonRealizarAlquiler = By.Id("realizarAlquiler");

        public ListMaterialesParaAlquilar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }

        //El botón "Realizar alquiler" no se puede pulsar - AF3
        public bool RealizarAlquilerNoDisponible() {
            WaitForBeingVisible(buttonRealizarAlquiler);
            return !_driver.FindElement(buttonRealizarAlquiler).Enabled;
        }
    }
}