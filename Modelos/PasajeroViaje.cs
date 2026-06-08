namespace TaxisSMG.Modelos
{
    /// <summary>
    /// Representa a un pasajero individual dentro de un viaje colectivo.
    /// </summary>
    public class PasajeroViaje
    {
        public int Id { get; set; }
        public int ViajeId { get; set; }
        public string NombrePasajero { get; set; } = string.Empty;
        public bool EsMenor { get; set; } = false;
        public string RutaDestino { get; set; } = string.Empty;
        public decimal Precio { get; set; } = 0;
        public string Observacion { get; set; } = string.Empty;
    }
}
