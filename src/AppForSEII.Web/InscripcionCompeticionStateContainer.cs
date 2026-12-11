using AppForSEII.Web.API;

namespace AppForSEII.Web {
    public class InscripcionCompeticionStateContainer {
        public InscripcionForCreateDTO Inscripcion { get; private set; } = new InscripcionForCreateDTO() {
            CompeticionesInscritas = new List<CompeticionInscritaItemDTO>()
        };

        //el InscripcionForCreateDTO no tiene PrecioTotal, lo calculamos aqui
        public double TotalPrice => Inscripcion.CompeticionesInscritas.Sum(ci => ci.Precio);

        public bool CarritoVacio => !Inscripcion.CompeticionesInscritas.Any();

        public void AddCompeticionToInscripcion(CompeticionParaInscripcionDTO competicion) {
            if (!Inscripcion.CompeticionesInscritas.Any(ci => ci.CompeticionId == competicion.Id))
                Inscripcion.CompeticionesInscritas.Add(new CompeticionInscritaItemDTO() {
                    CompeticionId = competicion.Id,
                    Nombre = competicion.Nombre,
                    TipoDeporte = competicion.TipoDeporte,
                    Fecha = competicion.Fecha,
                    Precio = competicion.Precio
                });
            NotifyStateChanged();
        }

        public void RemoveCompeticionInscrita(CompeticionInscritaItemDTO item) {
            Inscripcion.CompeticionesInscritas.Remove(item);
            NotifyStateChanged();
        }

        public void ClearCarrito() {
            Inscripcion.CompeticionesInscritas.Clear();
            NotifyStateChanged();
        }

        public void InscripcionProcessed() {
            //hemos terminado el proceso de inscripcion, creamos un objeto nuevo sin datos
            Inscripcion = new InscripcionForCreateDTO() {
                CompeticionesInscritas = new List<CompeticionInscritaItemDTO>()
            };
            NotifyStateChanged();
        }

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}