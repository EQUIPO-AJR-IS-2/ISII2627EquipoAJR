using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.AlquilerMaterial {
    public class UC_AlquilarMaterial_UIT : UC_UIT {

        private ListMaterialesParaAlquilar_PO listMateriales_PO;
        private CrearAlquiler_PO crearAlquiler_PO;

        //Lista de Materiales Disponibles (documento de casos de prueba)
        private const int idFutbol = 1;
        private const int idBaloncesto = 2;
        private const int idRaqueta = 3;
        // Filas del select: Nombre, Tipo, Deporte, Precio, Disponibles
        private static readonly string[] balonBaloncesto = { "Balón de baloncesto", "Balón", "Baloncesto", "2,50 €", "8" };
        private static readonly string[] balonFutbol = { "Balón de fútbol reglamentario", "Balón", "Fútbol", "3,50 €", "10" };
        // Filas del formulario: Nombre, Tipo, Deporte, Precio/ud.
        private static readonly string[] futbolFormulario = { "Balón de fútbol reglamentario", "Balón", "Fútbol", "3,50 €" };
        private static readonly string[] raquetaFormulario = { "Raqueta de tenis", "Raqueta", "Tenis", "4,00 €" };
        private DetalleAlquiler_PO detalleAlquiler_PO;

        public UC_AlquilarMaterial_UIT(ITestOutputHelper output) : base(output) {
            listMateriales_PO = new ListMaterialesParaAlquilar_PO(_driver, _output);
            crearAlquiler_PO = new CrearAlquiler_PO(_driver, _output);
            detalleAlquiler_PO = new DetalleAlquiler_PO(_driver, _output);
        }

        //Precondición del caso de uso (apartado 4 del documento de casos de prueba)
        private void Precondition_perform_login() {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        //Paso 1 del flujo básico: login y "Alquilar material" en el menú
        private void InitialStepsForAlquilarMaterial() {
            Precondition_perform_login();
            listMateriales_PO.ClickHastaVer(By.Id("AlquilarMaterial"), By.Id("realizarAlquiler"));
        }

        //Pasos 1-4: login, seleccionar materiales y pulsar "Realizar alquiler"
        private void IrAlFormularioCon(params int[] idsMateriales) {
            InitialStepsForAlquilarMaterial();
            foreach (var id in idsMateriales)
                listMateriales_PO.AñadirMaterial(id);
            listMateriales_PO.RealizarAlquiler();
        }

        //Página del select
        //AF3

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

        //AF0
        //UC2_4, UC2_5, UC2_6: tipo de material, precio y los dos combinados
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
            Assert.Equal("No hay materiales disponibles.", listMateriales_PO.GetMensajeNoMateriales());
        }

        //BF (paso 3)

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

        //Página del formulario
        //AF2
        public static IEnumerable<object[]> TestCasesFor_UC2_9_10_AF2_fechaAnterior() {
            return new List<object[]> {
                new object[] { DateTime.Today.AddDays(-1), "Bizum" },     // UC2_9: ayer
                new object[] { DateTime.Today.AddDays(-7), "Efectivo" },  // UC2_10: hace una semana
            };
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC2_9_10_AF2_fechaAnterior))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF2_UC2_9_10_fechaAnterior(DateTime fecha, string metodoPago) {
            //Arrange
            IrAlFormularioCon(idFutbol);

            //Act
            crearAlquiler_PO.SetFecha(fecha);
            crearAlquiler_PO.SetMetodoPago(metodoPago);
            crearAlquiler_PO.FinalizarAlquiler();

            //Assert
            Assert.True(crearAlquiler_PO.CheckDialogo("Fecha no válida",
                "La fecha del alquiler no puede ser anterior a la fecha actual."));
        }

        //AF4
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF4_UC2_13_QuitarMaterialEnFormulario() {
            //Arrange
            IrAlFormularioCon(idFutbol, idRaqueta);

            //Act
            crearAlquiler_PO.QuitarMaterial(idRaqueta);

            //Assert
            Assert.True(crearAlquiler_PO.CheckMaterialesSeleccionados(new List<string[]> { futbolFormulario }));
            Assert.Contains("3,50 €", crearAlquiler_PO.GetTotal("3,50 €"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF4_UC2_14_QuitarTodosEnFormulario() {
            //Arrange
            IrAlFormularioCon(idBaloncesto);

            //Act
            crearAlquiler_PO.QuitarMaterial(idBaloncesto);

            //Assert
            Assert.Contains("No tienes ningún material seleccionado.", crearAlquiler_PO.GetMensajeCarritoVacio());
            Assert.True(crearAlquiler_PO.FinalizarNoDisponible());
        }

        //AF5
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF5_UC2_15_CantidadNoValida() {
            //Arrange
            IrAlFormularioCon(idFutbol);

            //Act
            crearAlquiler_PO.SetMetodoPago("Bizum");
            crearAlquiler_PO.SetCantidad(idFutbol, "0");
            crearAlquiler_PO.FinalizarAlquiler();

            //Assert
            Assert.Contains("La cantidad de cada material debe ser al menos 1.", crearAlquiler_PO.GetMensajeError());
        }

        //AF6
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF6_UC2_16_ModificarMaterialesConservaDatos() {
            //Arrange
            IrAlFormularioCon(idFutbol);
            var fecha = DateTime.Today.AddDays(2);
            crearAlquiler_PO.SetFecha(fecha);
            crearAlquiler_PO.SetMetodoPago("Bizum");
            crearAlquiler_PO.SetCantidad(idFutbol, "2");
            crearAlquiler_PO.SetDescripcion(idFutbol, "Partido");

            //Act
            crearAlquiler_PO.ModificarMateriales();
            listMateriales_PO.AñadirMaterial(idRaqueta);
            listMateriales_PO.RealizarAlquiler();

            //Assert
            Assert.Equal(fecha.ToString("yyyy-MM-dd"), crearAlquiler_PO.GetFecha());
            Assert.Equal("Bizum", crearAlquiler_PO.GetMetodoPago());
            Assert.Equal("2", crearAlquiler_PO.GetCantidad(idFutbol));
            Assert.Equal("Partido", crearAlquiler_PO.GetDescripcion(idFutbol));
            Assert.True(crearAlquiler_PO.CheckMaterialesSeleccionados(new List<string[]> { futbolFormulario, raquetaFormulario }));
            Assert.Contains("11,00 €", crearAlquiler_PO.GetTotal("11,00 €"));
        }

        //Flujo básico completo (detalle)
        //Cada material: (id, cantidad, descripción)
        public static IEnumerable<object[]> TestCasesFor_UC2_1_2_3_BF_alquilerCorrecto() {
            return new List<object[]> {
                // UC2_1: Hoy, Bizum, fútbol x2 "Partido del sábado" + raqueta x1 → 11,00 €
                new object[] { 0, "Bizum",
                    new List<(int, string, string)> { (idFutbol, "2", "Partido del sábado"), (idRaqueta, "1", "") },
                    "11,00 €",
                    new List<string[]> {
                        new[] { "Balón de fútbol reglamentario", "Balón", "Fútbol", "2", "3,50 €", "Partido del sábado" },
                        new[] { "Raqueta de tenis", "Raqueta", "Tenis", "1", "4,00 €" } } },
                // UC2_2: Hoy+1, Efectivo, baloncesto x1 "Entrenamiento" → 2,50 €
                new object[] { 1, "Efectivo",
                    new List<(int, string, string)> { (idBaloncesto, "1", "Entrenamiento") },
                    "2,50 €",
                    new List<string[]> {
                        new[] { "Balón de baloncesto", "Balón", "Baloncesto", "1", "2,50 €", "Entrenamiento" } } },
                // UC2_3: Hoy+2, Transferencia, raqueta x3 → 12,00 €
                new object[] { 2, "Transferencia",
                    new List<(int, string, string)> { (idRaqueta, "3", "") },
                    "12,00 €",
                    new List<string[]> {
                        new[] { "Raqueta de tenis", "Raqueta", "Tenis", "3", "4,00 €" } } },
            };
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC2_1_2_3_BF_alquilerCorrecto))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_BF_UC2_1_2_3_alquilerCorrecto(int diasDesdeHoy, string metodoPago,
                List<(int id, string cantidad, string descripcion)> materiales,
                string totalEsperado, List<string[]> filasEsperadas) {
            //Arrange
            IrAlFormularioCon(materiales.Select(m => m.id).ToArray());
            var fecha = DateTime.Today.AddDays(diasDesdeHoy);

            //Act
            crearAlquiler_PO.SetFecha(fecha);
            crearAlquiler_PO.SetMetodoPago(metodoPago);
            foreach (var m in materiales) {
                crearAlquiler_PO.SetCantidad(m.id, m.cantidad);
                if (m.descripcion != "")
                    crearAlquiler_PO.SetDescripcion(m.id, m.descripcion);
            }
            crearAlquiler_PO.FinalizarAlquiler();
            crearAlquiler_PO.ConfirmarAlquiler();

            //Assert
            Assert.Equal("Elena", detalleAlquiler_PO.GetNombre());
            Assert.Equal("Navarro Martínez", detalleAlquiler_PO.GetApellidos());
            Assert.Equal("12345678A", detalleAlquiler_PO.GetDni());
            Assert.Equal(fecha.ToString("dd/MM/yyyy"), detalleAlquiler_PO.GetFecha());
            Assert.Equal(metodoPago, detalleAlquiler_PO.GetMetodoPago());
            Assert.Contains(totalEsperado, detalleAlquiler_PO.GetPrecioTotal());
            Assert.True(detalleAlquiler_PO.CheckMaterialesAlquilados(filasEsperadas));
        }

        [Fact(Skip = "Antes ejecutar dbo.Materiales.RaquetaCantidad0.sql; después ejecutar dbo.Materiales.CantidadInicial.sql")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF1_UC2_8_MaterialSinUnidades() {
            //Arrange
            InitialStepsForAlquilarMaterial();

            //Act
            listMateriales_PO.FiltrarMateriales("", "");   // sin filtros: se muestran todos los disponibles

            //Assert: la raqueta no aparece
            Assert.True(listMateriales_PO.CheckListaMateriales(new List<string[]> { balonBaloncesto, balonFutbol }));
        }

        [Fact(Skip = "Antes ejecutar dbo.Materiales.Cantidad0.sql; después ejecutar dbo.Materiales.CantidadInicial.sql")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF1_UC2_17_NingunMaterialDisponible() {
            //Arrange
            InitialStepsForAlquilarMaterial();

            //Act
            //(no se hace nada: sin materiales disponibles, la lista sale vacía)

            //Assert
            Assert.Equal("No hay materiales disponibles.", listMateriales_PO.GetMensajeNoMateriales());
        }

        [Fact]
        public void UC2_BF_AF1_AF1_AF3_ExamenSprint3()
        {
            InitialStepsForAlquilarMaterial();
            listMateriales_PO.FiltrarMateriales("Raqueta","");
            listMateriales_PO.AñadirMaterial(idRaqueta);
            listMateriales_PO.FiltrarMateriales("","3");
            listMateriales_PO.AñadirMaterial(idBaloncesto);
            listMateriales_PO.RealizarAlquiler();

            crearAlquiler_PO.QuitarMaterial(idRaqueta);
            crearAlquiler_PO.SetFecha(DateTime.Now);
            crearAlquiler_PO.SetMetodoPago("Bizum");
            crearAlquiler_PO.FinalizarAlquiler();
            crearAlquiler_PO.ConfirmarAlquiler();

            Assert.Equal("Elena", detalleAlquiler_PO.GetNombre());
            Assert.Equal("Navarro Martínez", detalleAlquiler_PO.GetApellidos());
            Assert.Equal("12345678A", detalleAlquiler_PO.GetDni());
            Assert.Equal(DateTime.Now.ToString("dd/MM/yyyy"), detalleAlquiler_PO.GetFecha());
            Assert.Equal("Bizum", detalleAlquiler_PO.GetMetodoPago());
            Assert.Contains("2,50 €", detalleAlquiler_PO.GetPrecioTotal());
            Assert.True(detalleAlquiler_PO.CheckMaterialesAlquilados(new List<string[]> {
                        new[] { "Balón de baloncesto", "Balón", "Baloncesto", "1", "2,50 €" } }));

            

        }
    }
}