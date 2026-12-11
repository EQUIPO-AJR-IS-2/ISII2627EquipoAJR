namespace AppForSEII.UIT.AlquilerMaterial {
    public class ListMaterialesParaAlquilar_PO : AlquilerMaterial_PO {

        // Localizadores: los id de ListMaterialesParaAlquilar.razor
        private By selectTipoMaterial = By.Id("selectTipoMaterial");
        private By inputPrecioMaximo = By.Id("inputPrecioMaximo");
        private By buttonBuscar = By.Id("searchMateriales");
        private By tableMateriales = By.Id("tableMateriales");
        private By mensajeNoMateriales = By.Id("noMateriales");
        private By carrito = By.Id("carrito");
        private By totalCarrito = By.Id("totalPrice");
        private By buttonRealizarAlquiler = By.Id("realizarAlquiler");

        public ListMaterialesParaAlquilar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }

        // AF0: rellena los filtros y pulsa Buscar ("" = sin filtro)
        public void FiltrarMateriales(string tipoMaterial, string precioMaximo) {
            WaitForBeingVisible(tableMateriales);   // espera a que la API haya devuelto los materiales

            var select = new SelectElement(_driver.FindElement(selectTipoMaterial));
            select.SelectByText(tipoMaterial == "" ? "Todos" : tipoMaterial);

            if (precioMaximo != "")
                _driver.FindElement(inputPrecioMaximo).SendKeys(precioMaximo);

            ClickResistente(buttonBuscar);
        }

                // Compara las filas de la tabla con las esperadas (Nombre, Tipo, Deporte, Precio, Disponibles)
        public bool CheckListaMateriales(List<string[]> materialesEsperados) {
            // Tras pulsar Buscar, Blazor tarda en repintar: esperamos a que la tabla tenga las filas esperadas
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            try {
                wait.Until(d => d.FindElement(tableMateriales)
                                 .FindElement(By.TagName("tbody"))
                                 .FindElements(By.TagName("tr")).Count == materialesEsperados.Count);
            }
            catch (WebDriverTimeoutException) {
                // Si no llega al número esperado, CheckBodyTable lo indicará en la salida del test
            }
            return CheckBodyTable(materialesEsperados, tableMateriales);
        }

        public string GetMensajeNoMateriales() {
            WaitForBeingVisible(mensajeNoMateriales);
            return _driver.FindElement(mensajeNoMateriales).Text;
        }

        // Paso 3: añadir un material al carrito
        public void AñadirMaterial(int idMaterial) {
            ClickResistente(By.Id("addMaterial_" + idMaterial));
        }

        // Quitar un material del carrito
        public void QuitarMaterial(int idMaterial) {
            ClickResistente(By.Id("removeMaterial_" + idMaterial));
        }

        // Número de materiales en el carrito (= número de botones "Quitar")
        public int GetNumeroMaterialesCarrito() {
            return _driver.FindElement(carrito).FindElements(By.TagName("button")).Count;
        }

        // Espera a que el total muestre el valor esperado y lo devuelve
        public string GetTotalCarrito(string totalEsperado) {
            WaitForTextToBePresentInElement(totalCarrito, totalEsperado);
            return _driver.FindElement(totalCarrito).Text;
        }

        // AF3: el botón "Realizar alquiler" no se puede pulsar
        public bool RealizarAlquilerNoDisponible() {
            WaitForBeingVisible(buttonRealizarAlquiler);
            return !_driver.FindElement(buttonRealizarAlquiler).Enabled;
        }

        // Paso 4: pulsa "Realizar alquiler" hasta que se vea el formulario
        public void RealizarAlquiler() {
            ClickHastaVer(buttonRealizarAlquiler, By.Id("finalizarAlquiler"));
        }
    }
}