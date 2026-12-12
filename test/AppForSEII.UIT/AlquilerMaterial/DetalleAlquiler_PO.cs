namespace AppForSEII.UIT.AlquilerMaterial {
    public class DetalleAlquiler_PO : AlquilerMaterial_PO {

        // Localizadores: los id de DetalleAlquiler.razor
        private By nombre = By.Id("nombre");
        private By apellidos = By.Id("apellidos");
        private By dni = By.Id("dni");
        private By fecha = By.Id("fechaAlquiler");
        private By metodoPago = By.Id("metodoPago");
        private By precioTotal = By.Id("precioTotal");
        private By tableMateriales = By.Id("tableMaterialesAlquilados");

        public DetalleAlquiler_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) {
        }

        // Espera a que el dato se vea y devuelve su texto
        private string GetDato(By elemento) {
            WaitForBeingVisible(elemento);
            return _driver.FindElement(elemento).Text;
        }

        public string GetNombre() => GetDato(nombre);
        public string GetApellidos() => GetDato(apellidos);
        public string GetDni() => GetDato(dni);
        public string GetFecha() => GetDato(fecha);
        public string GetMetodoPago() => GetDato(metodoPago);
        public string GetPrecioTotal() => GetDato(precioTotal);

        // Filas: Nombre, Tipo de material, Deporte, Cantidad, Precio, Descripción
        public bool CheckMaterialesAlquilados(List<string[]> esperados) {
            return CheckBodyTable(esperados, tableMateriales);
        }
    }
}