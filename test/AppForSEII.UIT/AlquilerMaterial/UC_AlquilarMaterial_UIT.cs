using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.AlquilerMaterial {
    public class UC_AlquilarMaterial_UIT : UC_UIT {

        private ListMaterialesParaAlquilar_PO listMateriales_PO;

        public UC_AlquilarMaterial_UIT(ITestOutputHelper output) : base(output) {
            listMateriales_PO = new ListMaterialesParaAlquilar_PO(_driver, _output);
        }

        //Precondición del caso de uso (apartado 4 del documento de casos de prueba)
        private void Precondition_perform_login() {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        //Paso 1 del flujo básico: login y "Alquilar material" en el menú
        private void InitialStepsForAlquilarMaterial() {
            Precondition_perform_login();
            ClickResistente(By.Id("AlquilarMaterial"));
        }

        // Busca y pulsa el elemento; si Blazor lo ha vuelto a pintar (stale), lo busca de nuevo y reintenta
        private void ClickResistente(By elemento) {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException),
                                      typeof(NoSuchElementException));
            wait.Until(driver => {
                driver.FindElement(elemento).Click();
                return true;
            });
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF3_UC2_11_RealizarAlquilerNoDisponible() {
            //Arrange
            InitialStepsForAlquilarMaterial();

            //Act
            //no se selecciona ningún material

            //Assert
            Assert.True(listMateriales_PO.RealizarAlquilerNoDisponible());
        }
    }
}