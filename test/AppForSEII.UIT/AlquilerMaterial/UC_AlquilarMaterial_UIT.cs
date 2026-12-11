using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.AlquilerMaterial {
    public class UC_AlquilarMaterial_UIT : UC_UIT {

        private ListMaterialesParaAlquilar_PO listMateriales_PO;

        // Lista de Materiales Disponibles (documento de casos de prueba)
        // Comprueba los IdMaterial con: SELECT IdMaterial, NombreMaterial FROM Materiales;
        private const int idFutbol = 1;
        private const int idBaloncesto = 2;
        private const int idRaqueta = 3;
        private static readonly string[] balonBaloncesto = { "Balón de baloncesto", "Balón", "Baloncesto", "2,50 €", "8" };
        private static readonly string[] balonFutbol = { "Balón de fútbol reglamentario", "Balón", "Fútbol", "3,50 €", "10" };

        public UC_AlquilarMaterial_UIT(ITestOutputHelper output) : base(output) {
            listMateriales_PO = new ListMaterialesParaAlquilar_PO(_driver, _output);
        }

        // Precondición del caso de uso (apartado 4 del documento de casos de prueba)
        private void Precondition_perform_login() {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        // Paso 1 del flujo básico: login y "Alquilar material" en el menú
        private void InitialStepsForAlquilarMaterial() {
            Precondition_perform_login();
            listMateriales_PO.ClickHastaVer(By.Id("AlquilarMaterial"), By.Id("realizarAlquiler"));
        }

        // ---------- AF3 ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF3_UC2_11_RealizarAlquilerNoDisponible() {
            //Arrange
            InitialStepsForAlquilarMaterial();

            //Act
            // (no se selecciona ningún material)

            //Assert
            Assert.True(listMateriales_PO.RealizarAlquilerNoDisponible());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF3_UC2_12_AñadirYQuitarDelCarrito() {
            //Arrange
            InitialStepsForAlquilarMaterial();

            //Act
            listMateriales_PO.AñadirMaterial(idFutbol);
            listMateriales_PO.QuitarMaterial(idFutbol);

            //Assert
            Assert.True(listMateriales_PO.RealizarAlquilerNoDisponible());
        }

        // ---------- AF0 ----------

        // UC2_4, UC2_5, UC2_6: tipo de material, precio y los dos combinados
        public static IEnumerable<object[]> TestCasesFor_UC2_4_5_6_AF0_filtrado() {
            return new List<object[]> {
                new object[] { "Balón", "",  new List<string[]> { balonBaloncesto, balonFutbol } }, // UC2_4
                new object[] { "",      "3", new List<string[]> { balonBaloncesto } },              // UC2_5
                new object[] { "Balón", "3", new List<string[]> { balonBaloncesto } },              // UC2_6
            };
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC2_4_5_6_AF0_filtrado))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF0_UC2_4_5_6_filtrado(string tipoMaterial, string precioMaximo, List<string[]> materialesEsperados) {
            //Arrange
            InitialStepsForAlquilarMaterial();

            //Act
            listMateriales_PO.FiltrarMateriales(tipoMaterial, precioMaximo);

            //Assert
            Assert.True(listMateriales_PO.CheckListaMateriales(materialesEsperados));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF0_UC2_7_sinResultados() {
            //Arrange
            InitialStepsForAlquilarMaterial();

            //Act
            listMateriales_PO.FiltrarMateriales("Raqueta", "3");

            //Assert
            Assert.Equal("No hay materiales disponibles.", listMateriales_PO.GetMensajeNoMateriales());        }

        // ---------- BF (paso 3) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_BF_UC2_18_CarritoActualizaPrecio() {
            //Arrange
            InitialStepsForAlquilarMaterial();

            //Act
            listMateriales_PO.AñadirMaterial(idFutbol);
            listMateriales_PO.AñadirMaterial(idRaqueta);

            //Assert
            Assert.Contains("7,50 €", listMateriales_PO.GetTotalCarrito("7,50 €"));
            Assert.Equal(2, listMateriales_PO.GetNumeroMaterialesCarrito());
            Assert.False(listMateriales_PO.RealizarAlquilerNoDisponible());
        }
    }
}