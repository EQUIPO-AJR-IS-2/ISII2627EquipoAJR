using AppForSEII.Web.API;

namespace AppForSEII.Web;

public class InscripcionClaseDeportivaStateContainer
{
    private readonly Dictionary<int, ClaseDeportivaDTO> fichasDeClases = new();

    public InscripcionClaseDeportivaForCreateDTO Inscripcion { get; private set; } = new();

    public MetodoPago? MetodoPagoSeleccionado { get; set; }

    public decimal PrecioTotal =>
        Inscripcion.ClasesInscritas.Sum(clase => (decimal)clase.Precio);

    public void AgregarClase(ClaseDeportivaDTO clase, int plazas)
    {
        if (plazas < 1 || plazas > Math.Min(3, clase.PlazasDisponibles))
            return;

        if (Inscripcion.ClasesInscritas.Any(item => item.ClaseDeportivaId == clase.Id))
            return;

        Inscripcion.ClasesInscritas.Add(new ClaseInscritaItemDTO
        {
            ClaseDeportivaId = clase.Id,
            Descripcion = clase.Descripcion,
            TipoDeporte = clase.TipoDeporte,
            FechaHora = clase.FechaHora,
            PlazasReservadas = plazas,
            Precio = (double)((decimal)clase.PrecioUnitario * plazas)
        });

        fichasDeClases[clase.Id] = clase;
    }

    public ClaseDeportivaDTO? ObtenerFicha(int id)
    {
        return fichasDeClases.GetValueOrDefault(id);
    }

    public void InscripcionProcesada()
    {
        Inscripcion = new();
        MetodoPagoSeleccionado = null;
        fichasDeClases.Clear();
    }

    public void QuitarClase(ClaseInscritaItemDTO item)
    {
        if (Inscripcion.ClasesInscritas.Remove(item))
        {
            fichasDeClases.Remove(item.ClaseDeportivaId);
        }
    }
}