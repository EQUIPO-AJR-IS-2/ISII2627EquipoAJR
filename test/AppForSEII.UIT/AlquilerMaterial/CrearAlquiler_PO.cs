namespace AppForSEII.UIT.AlquilerMaterial {
    public class CrearAlquiler_PO : AlquilerMaterial_PO {

        // Localizadores: los id de CrearAlquiler.razor
        private By tableMateriales = By.Id("tableMaterialesSeleccionados");
        private By totalPrecio = By.Id("totalPrice");
        private By inputFecha = By.Id("fechaAlquiler");
        private By selectMetodoPago = By.Id("metodoPago");
        private By buttonFinalizar = By.Id("finalizarAlquiler");
        private By buttonModificar = By.Id("modificarMateriales");
        private By mensajeErrores = By.Id("errorsShown");
        private By mensajeCarritoVacio = By.Id("carritoVacio");
        private By dialogo = By.ClassName("modal-content");

        public CrearAlquiler_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) {
        }

        // ---------- Rellenar el formulario ----------

        public void SetFecha(DateTime fecha) {
            WaitForBeingVisible(inputFecha);
            InputDateInDatePicker(inputFecha, fecha);   // método de PageObject (Shared)
        }

        public void SetMetodoPago(string metodo) {
            new SelectElement(_driver.FindElement(selectMetodoPago)).SelectByText(metodo);
        }

        public void SetCantidad(int idMaterial, string cantidad) {
            var input = _driver.FindElement(By.Id("cantidad_" + idMaterial));
            input.Clear();
            input.SendKeys(cantidad + Keys.Tab);   // Tab: sale de la casilla para que Blazor guarde el valor
        }

        public void SetDescripcion(int idMaterial, string descripcion) {
            var input = _driver.FindElement(By.Id("descripcion_" + idMaterial));
            input.Clear();
            input.SendKeys(descripcion + Keys.Tab);
        }

        // ---------- Acciones ----------

        public void QuitarMaterial(int idMaterial) {
            ClickResistente(By.Id("removeMaterial_" + idMaterial));
        }

        public void FinalizarAlquiler() {
            ClickResistente(buttonFinalizar);
        }

        // AF6: vuelve al select (espera a que se vea su botón "Realizar alquiler")
        public void ModificarMateriales() {
            ClickHastaVer(buttonModificar, By.Id("realizarAlquiler"));
        }

        // ---------- Leer lo que muestra la página ----------

        // Filas: Nombre, Tipo de material, Deporte, Precio/ud.
        public bool CheckMaterialesSeleccionados(List<string[]> esperados) {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            try {
                wait.Until(d => d.FindElement(tableMateriales).FindElement(By.TagName("tbody"))
                                 .FindElements(By.TagName("tr")).Count == esperados.Count);
            }
            catch (WebDriverTimeoutException) { }
            return CheckBodyTable(esperados, tableMateriales);
        }

        public string GetTotal(string totalEsperado) {
            WaitForTextToBePresentInElement(totalPrecio, totalEsperado);
            return _driver.FindElement(totalPrecio).Text;
        }

        public string GetMensajeError() {
            WaitForBeingVisible(mensajeErrores);
            return _driver.FindElement(mensajeErrores).Text;
        }

        public string GetMensajeCarritoVacio() {
            WaitForBeingVisible(mensajeCarritoVacio);
            return _driver.FindElement(mensajeCarritoVacio).Text;
        }

        public bool FinalizarNoDisponible() {
            return _driver.FindElements(buttonFinalizar).Count == 0;
        }

        // Valores de los campos (para comprobar que se conservan en el AF6)
        public string GetFecha() => _driver.FindElement(inputFecha).GetAttribute("value");   // formato yyyy-MM-dd
        public string GetMetodoPago() => new SelectElement(_driver.FindElement(selectMetodoPago)).SelectedOption.Text;
        public string GetCantidad(int idMaterial) => _driver.FindElement(By.Id("cantidad_" + idMaterial)).GetAttribute("value");
        public string GetDescripcion(int idMaterial) => _driver.FindElement(By.Id("descripcion_" + idMaterial)).GetAttribute("value");

        // AF2: ventana emergente (componente Dialog)
        public bool CheckDialogo(string titulo, string mensaje) {
            return CheckModalTitleText(titulo, dialogo) && CheckModalBodyText(mensaje, dialogo);
        }

        public void ConfirmarAlquiler() {
            ClickResistente(By.Id("Button_DialogOK"));
        }
    }
}