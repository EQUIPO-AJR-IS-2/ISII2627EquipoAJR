using AppForSEII.Web.API;

namespace AppForSEII.Web {
    public class AlquilerStateContainer{
        //El alquiler que estamos construyendo (lo que se enviará en el POST).
        public AlquilerForCreateDTO Alquiler { get; private set; } = new AlquilerForCreateDTO() { //Se crea vacio con la lista de materiales inicializada para evitar null reference exceptions.
            FechaAlquiler = DateTime.Today,
            MaterialesAlquilados = new List<AlquilerItemDTO>()
        };

        //Precio total=suma de (precio * cantidad) de cada material del carrito
        public decimal TotalPrice =>
            Convert.ToDecimal(Alquiler.MaterialesAlquilados.Sum(ai => ai.Precio * ai.Cantidad));

        //True si no hay ningún material en el carrito
        public bool CarritoVacio => !Alquiler.MaterialesAlquilados.Any();

        // Añade un material al carrito, sin duplicados
        public void AddMaterialToAlquiler(MaterialForRentalDTO material) {
            if (!Alquiler.MaterialesAlquilados.Any(ai => ai.IdMaterial == material.IdMaterial)) {
                Alquiler.MaterialesAlquilados.Add(new AlquilerItemDTO() {
                    IdMaterial = material.IdMaterial,
                    NombreMaterial = material.NombreMaterial,
                    TipoMaterial = material.TipoMaterial,
                    TipoDeporte = material.TipoDeporte,
                    Precio = material.Precio,
                    Cantidad = 1
                });
            }
        }

        // Quita un material del carrito
        public void RemoveAlquilerItem(AlquilerItemDTO item) {
            Alquiler.MaterialesAlquilados.Remove(item);
        }

        // Vacía el carrito
        public void ClearCarrito() {
            Alquiler.MaterialesAlquilados.Clear();
        }

        //Tras completar el alquiler creamos uno nuevo vacío para limpiar el anterior.
        public void AlquilerProcessed() {
            Alquiler = new AlquilerForCreateDTO() {
                FechaAlquiler = DateTime.Today,
                MaterialesAlquilados = new List<AlquilerItemDTO>()
            };
        }

        
        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        
    }
}