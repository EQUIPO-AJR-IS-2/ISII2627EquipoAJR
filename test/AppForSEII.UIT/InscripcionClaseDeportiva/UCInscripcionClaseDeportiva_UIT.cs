using System.Globalization;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.InscripcionClaseDeportiva;

public class UCInscripcionClaseDeportiva_UIT : UC_UIT
{
    private const string CorreoCliente = "peter@uclm.es";
    private const string Futbol = "Entrenamiento de técnica y posesión";
    private const string Baloncesto = "Iniciación al baloncesto";
    private const string Tenis = "Perfeccionamiento de saque y volea";
    private const string Observacion = "Asistimos dos personas";
    private const string DatosBizum = "600123456";

    private readonly SelectClasesDeportivas_PO _select;
    private readonly CreateInscripcionClaseDeportiva_PO _create;
    private readonly DetailInscripcionClaseDeportiva_PO _detail;

    public UCInscripcionClaseDeportiva_UIT(ITestOutputHelper output)
        : base(output)
    {
        _select = new SelectClasesDeportivas_PO(_driver, _output);
        _create = new CreateInscripcionClaseDeportiva_PO(_driver, _output);
        _detail = new DetailInscripcionClaseDeportiva_PO(_driver, _output);
    }

    [Theory]
    [InlineData("CU4_01", "Bizum", DatosBizum)]
    [InlineData("CU4_02", "Efectivo", "Pago en recepción")]
    [InlineData("CU4_03", "Tarjeta", "4111111111111111")]
    [InlineData("CU4_04", "Transferencia", "REF-PRUEBA-001")]
    [InlineData("CU4_05", "Metálico", "Pago en recepción")]
    public void CU4_01_a_05_FB_InscripcionCorrecta(
        string caso,
        string metodoPago,
        string datosPago)
    {
        // Arrange
        _output.WriteLine(caso);
        AbrirCatalogoComoCliente();

        var fechaFutbol = LeerFechaDeClase(Futbol);
        var fechaBaloncesto = LeerFechaDeClase(Baloncesto);
        var plazasFutbol = _select.LeerPlazasDisponibles(Futbol);
        var plazasBaloncesto = _select.LeerPlazasDisponibles(Baloncesto);

        // Act
        AnadirDosClasesYContinuar();
        _create.RellenarObservaciones(Futbol, Observacion);
        _create.RellenarPago(metodoPago, datosPago);

        // Assert del resumen antes de guardar
        Assert.True(_create.ComprobarResumenDeClases(new List<string[]>
        {
            new[] { Futbol, "Fútbol", "Intermedio", FormatearFecha(fechaFutbol),
                "Carlos Ruiz", "Pista 1", "2", Importe(15m) },
            new[] { Baloncesto, "Baloncesto", "Iniciación",
                FormatearFecha(fechaBaloncesto), "Marta López", "Pista 2",
                "1", Importe(6m) }
        }));

        Assert.Equal(Importe(21m), _create.LeerTotalInscripcion());

        var perfil = _create.LeerDatosDelCliente();
        Assert.Equal(5, perfil.Length);
        Assert.Equal("Peter", perfil[0]);
        Assert.Equal("Jackson", perfil[1]);
        Assert.Equal("12345678B", perfil[2]);
        Assert.Equal(CorreoCliente, perfil[3]);

        // Act: guardar la inscripción
        var antesDeGuardar = DateTime.Now;
        _create.PulsarGuardar();

        // Assert del detalle y del catálogo al volver
        var fechaInscripcion = _detail.LeerFechaInscripcion();
        var minutoInicial = antesDeGuardar.AddTicks(
            -(antesDeGuardar.Ticks % TimeSpan.TicksPerMinute));

        Assert.InRange(fechaInscripcion, minutoInicial, DateTime.Now);
        Assert.Equal(new[]
        {
            "Peter Jackson", perfil[2], perfil[3],
            perfil[4] is "-" or "—" ? string.Empty : perfil[4]
        }, _detail.LeerDatosDelCliente());

        Assert.Equal(metodoPago, _detail.LeerMetodoPago());
        Assert.Equal(Importe(21m), _detail.LeerPrecioTotal());

        Assert.True(_detail.ComprobarClasesInscritas(new List<string[]>
        {
            new[] { Futbol, "Fútbol", FormatearFecha(fechaFutbol),
                "2", Importe(15m), Observacion },
            new[] { Baloncesto, "Baloncesto", FormatearFecha(fechaBaloncesto),
                "1", Importe(6m), "—" }
        }));

        _detail.VolverAClasesDeportivas();

        Assert.Equal(plazasFutbol - 2, _select.LeerPlazasDisponibles(Futbol));
        Assert.Equal(plazasBaloncesto - 1, _select.LeerPlazasDisponibles(Baloncesto));
        Assert.Equal(Importe(0m), _select.LeerTotalCarrito());
        Assert.True(_select.InscribirseEstaDeshabilitado());
    }

    [Fact]
    public void CU4_06_FB_ReservarElMaximoDePlazas()
    {
        // Arrange
        AbrirCatalogoComoCliente();
        var fecha = LeerFechaDeClase(Futbol);
        var plazasIniciales = _select.LeerPlazasDisponibles(Futbol);

        Assert.Equal(new[] { "1", "2", "3" }, _select.LeerOpcionesDePlazas(Futbol));

        // Act
        _select.AnadirClase(Futbol, 3);
        _select.PulsarInscribirse();
        _create.RellenarPago("Bizum", DatosBizum);
        _create.PulsarGuardar();

        // Assert
        Assert.Equal(Importe(22.50m), _detail.LeerPrecioTotal());
        Assert.True(_detail.ComprobarClasesInscritas(new List<string[]>
        {
            new[] { Futbol, "Fútbol", FormatearFecha(fecha),
                "3", Importe(22.50m), "—" }
        }));

        _detail.VolverAClasesDeportivas();
        Assert.Equal(plazasIniciales - 3, _select.LeerPlazasDisponibles(Futbol));
    }

    [Fact]
    public void CU4_07_FA0_SinClasesConPlazas()
    {
        // Preparación: ejecutar con el catálogo de pruebas sin plazas disponibles.
        AbrirCatalogoComoCliente();

        Assert.Equal(
            "No hay clases deportivas disponibles con los filtros seleccionados.",
            _select.LeerAvisoSinResultados());

        Assert.Empty(_driver.FindElements(By.Id("tabla-clases-deportivas")));
    }

    [Theory]
    [InlineData("CU4_08", "Fútbol", "", Futbol, "Fútbol")]
    [InlineData("CU4_09", "", "Marta López", Baloncesto, "Baloncesto")]
    public void CU4_08_09_FA1_FiltrarPorDeporteOMonitor(
        string caso,
        string filtroDeporte,
        string filtroMonitor,
        string claseEsperada,
        string deporteEsperado)
    {
        // Arrange
        _output.WriteLine(caso);
        AbrirCatalogoComoCliente();
        Assert.True(_select.ContarClases() > 1);

        // Act
        _select.FiltrarClases(filtroDeporte, filtroMonitor);

        // Assert
        ComprobarUnaClase(claseEsperada, deporteEsperado);
    }

    [Fact]
    public void CU4_10_FA1_FiltrarPorFecha()
    {
        AbrirCatalogoComoCliente();
        Assert.True(_select.ContarClases() > 1);

        _select.FiltrarClases(fecha: LeerFechaDeClase(Tenis).Date);

        ComprobarUnaClase(Tenis, "Tenis");
    }

    [Fact]
    public void CU4_11_FA1_CombinarFiltros()
    {
        AbrirCatalogoComoCliente();
        Assert.True(_select.ContarClases() > 1);

        _select.FiltrarClases(
            "Fútbol",
            "Carlos Ruiz",
            LeerFechaDeClase(Futbol).Date);

        ComprobarUnaClase(Futbol, "Fútbol");
    }

    [Fact]
    public void CU4_12_FA1_CombinarFiltrosSinCoincidencias()
    {
        AbrirCatalogoComoCliente();

        _select.FiltrarClases(
            "Fútbol",
            "Marta López",
            LeerFechaDeClase(Futbol).Date);

        Assert.Equal(
            "No hay clases deportivas disponibles con los filtros seleccionados.",
            _select.LeerAvisoSinResultados());

        Assert.Empty(_driver.FindElements(By.Id("tabla-clases-deportivas")));
    }

    [Fact]
    public void CU4_14_FA2_QuitarClaseYRecalcularTotal()
    {
        AbrirCatalogoComoCliente();
        AnadirDosClasesYContinuar();
        Assert.Equal(Importe(21m), _create.LeerTotalInscripcion());

        _create.QuitarClase(Baloncesto);

        Assert.True(_create.ComprobarResumenDeClases(new List<string[]>
        {
            new[] { Futbol, "Fútbol" }
        }));
        Assert.Equal(Importe(15m), _create.LeerTotalInscripcion());
    }

    [Fact]
    public void CU4_15_FA3_NoContinuarConCarritoVacio()
    {
        AbrirCatalogoComoCliente();
        Assert.True(_select.ContarClases() > 0);

        Assert.Equal(Importe(0m), _select.LeerTotalCarrito());
        Assert.True(_select.InscribirseEstaDeshabilitado());
    }

    [Theory]
    [InlineData("CU4_16", "", DatosBizum, "Selecciona un método de pago.")]
    [InlineData("CU4_17", "Bizum", "", "Introduce los datos del pago.")]
    public void CU4_16_17_FA4_ValidarCamposObligatorios(
        string caso,
        string metodo,
        string datos,
        string errorEsperado)
    {
        // Arrange
        _output.WriteLine(caso);
        AbrirCatalogoComoCliente();
        _select.AnadirClase(Futbol, 1);
        _select.PulsarInscribirse();

        // Act
        _create.RellenarPago(metodo, datos);
        _create.PulsarGuardar();

        // Assert
        Assert.Equal(new[] { errorEsperado }, _create.LeerErrores());
        Assert.Equal("/clases-deportivas/create", new Uri(_driver.Url).AbsolutePath);
        Assert.Equal(metodo, _create.LeerMetodoPago());
        Assert.Equal(datos, _create.LeerDatosPago());

        Assert.True(_create.ComprobarResumenDeClases(new List<string[]>
        {
            new[] { Futbol, "Fútbol" }
        }));
    }

    [Fact]
    public void CU4_18_FA5_VolverALaSeleccionConservandoElBorrador()
    {
        // Arrange
        AbrirCatalogoComoCliente();
        _select.AnadirClase(Futbol, 2);
        _select.PulsarInscribirse();
        _create.RellenarPago("Bizum", DatosBizum);
        _create.RellenarObservaciones(Futbol, Observacion);

        // Act
        _create.PulsarModificarClases();
        _select.AnadirClase(Baloncesto, 1);
        _select.PulsarInscribirse();

        // Assert
        Assert.True(_create.ComprobarResumenDeClases(new List<string[]>
        {
            new[] { Futbol, "Fútbol" },
            new[] { Baloncesto, "Baloncesto" }
        }));
        Assert.Equal(Importe(21m), _create.LeerTotalInscripcion());
        Assert.Equal("Bizum", _create.LeerMetodoPago());
        Assert.Equal(DatosBizum, _create.LeerDatosPago());
        Assert.Equal(Observacion, _create.LeerObservaciones(Futbol));
    }

    [Fact]
    public void CU4_19_Precondicion_AccesoSinSesion()
    {
        _driver.Navigate().GoToUrl(new Uri(new Uri(_URI), "clases-deportivas/select"));

        var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        espera.Until(driver =>
            new Uri(driver.Url).AbsolutePath.Equals(
                "/Account/Login",
                StringComparison.OrdinalIgnoreCase));

        Assert.Empty(_driver.FindElements(By.Id("tabla-clases-deportivas")));
    }


    [Fact]
    public void CU4_20_FA1_FA1_FA2()
    {
        // Arrange
        string caso = "CU4_020";
        string filtroDeporte = "Fútbol";
        string metodoPago = "Metálico";
        string datosPago = "Pago";
        _output.WriteLine(caso);
        AbrirCatalogoComoCliente();
        Assert.True(_select.ContarClases() > 1);

        var fechaFutbol = LeerFechaDeClase(Futbol);
        var fechaBaloncesto = LeerFechaDeClase(Baloncesto);
        var plazasFutbol = _select.LeerPlazasDisponibles(Futbol);
        var plazasBaloncesto = _select.LeerPlazasDisponibles(Baloncesto);

        // Act
        _select.FiltrarClases(filtroDeporte);

        _select.AnadirClase(Futbol, 1);


        _select.FiltrarClases(fecha: fechaBaloncesto);

        _select.AnadirClase(Baloncesto, 1);

        _select.PulsarInscribirse();

        _create.RellenarPago(metodoPago, datosPago);


        // Assert del resumen antes de guardar
        
        Assert.True(_create.ComprobarResumenDeClases(new List<string[]>
        {
            new[] { Futbol, "Fútbol", "Intermedio", FormatearFecha(fechaFutbol),
                "Carlos Ruiz", "Pista 1", "1", Importe(7.5m) },
            new[] { Baloncesto, "Baloncesto", "Iniciación",
                FormatearFecha(fechaBaloncesto), "Marta López", "Pista 2",
                "1", Importe(6m) }
        }));
        Assert.Equal(Importe(13.5m), _create.LeerTotalInscripcion());


        _create.QuitarClase(Futbol);

        Assert.True(_create.ComprobarResumenDeClases(new List<string[]>
        {
            new[] { Baloncesto, "Baloncesto", "Iniciación",
                FormatearFecha(fechaBaloncesto), "Marta López", "Pista 2",
                "1", Importe(6m) }
        }));

        Assert.Equal(Importe(6m), _create.LeerTotalInscripcion());

        
        
        var perfil = _create.LeerDatosDelCliente();
        Assert.Equal(5, perfil.Length);
        Assert.Equal("Peter", perfil[0]);
        Assert.Equal("Jackson", perfil[1]);
        Assert.Equal("12345678B", perfil[2]);
        Assert.Equal(CorreoCliente, perfil[3]);

        
        var antesDeGuardar = DateTime.Now;
        _create.PulsarGuardar();

        
        var fechaInscripcion = _detail.LeerFechaInscripcion();
        var minutoInicial = antesDeGuardar.AddTicks(
            -(antesDeGuardar.Ticks % TimeSpan.TicksPerMinute));

        Assert.InRange(fechaInscripcion, minutoInicial, DateTime.Now);
        Assert.Equal(new[]
        {
            "Peter Jackson", perfil[2], perfil[3],
            perfil[4] is "-" or "—" ? string.Empty : perfil[4]
        }, _detail.LeerDatosDelCliente());

        Assert.Equal(metodoPago, _detail.LeerMetodoPago());
        Assert.Equal(Importe(6m), _detail.LeerPrecioTotal());

        Assert.True(_detail.ComprobarClasesInscritas(new List<string[]>
        {

            new[] { Baloncesto, "Baloncesto", FormatearFecha(fechaBaloncesto),
                "1", Importe(6m), "—" }
        }));

        _detail.VolverAClasesDeportivas();

        Assert.Equal(plazasBaloncesto - 1, _select.LeerPlazasDisponibles(Baloncesto));
        Assert.Equal(Importe(0m), _select.LeerTotalCarrito());
        Assert.True(_select.InscribirseEstaDeshabilitado());
        
    }



    private void AbrirCatalogoComoCliente()
    {
        const string passwordDePruebas = "OtherPass12$";
        var password = Environment.GetEnvironmentVariable("SEII_UIT_PASSWORD");

        Perform_login(
            CorreoCliente,
            string.IsNullOrWhiteSpace(password) ? passwordDePruebas : password);

        _select.AbrirDesdeMenu();
    }

    private void AnadirDosClasesYContinuar()
    {
        _select.AnadirClase(Futbol, 2);
        _select.AnadirClase(Baloncesto, 1);
        _select.PulsarInscribirse();
    }

    private void ComprobarUnaClase(string descripcion, string deporte)
    {
        Assert.True(_select.ComprobarListaDeClases(new List<string[]>
        {
            new[] { descripcion, deporte }
        }));
    }

    private DateTime LeerFechaDeClase(string descripcion)
    {
        _select.ContarClases();

        var filas = _driver.FindElements(
            By.CssSelector("#tabla-clases-deportivas tbody tr"));

        var celdas = filas
            .Select(fila => fila.FindElements(By.TagName("td")))
            .Single(columnas => columnas[0].Text == descripcion);

        return DateTime.ParseExact(
            celdas[4].Text,
            "dd/MM/yyyy HH:mm",
            CultureInfo.InvariantCulture);
    }

    private static string FormatearFecha(DateTime fecha)
    {
        return fecha.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
    }

    private static string Importe(decimal importe)
    {
        return $"{importe.ToString("0.00", CultureInfo.GetCultureInfo("es-ES"))} €";
    }
}