using System;

namespace TaxisSMG.Modelos
{
    public class Paquete
    {
        public int Id { get; set; }
        public string Remitente { get; set; } = string.Empty;
        public string Destinatario { get; set; } = string.Empty;
        public string? TelefonoDestinatario { get; set; }
        public string? DireccionOrigen { get; set; }
        public string? DireccionDestino { get; set; }
        public string? Descripcion { get; set; }
        public decimal Peso { get; set; }
        public decimal Precio { get; set; }
        public DateTime FechaEnvio { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public int TaxistaId { get; set; }
        public string? NombreTaxista { get; set; }
        public int VehiculoId { get; set; }
        public string? DescripcionVehiculo { get; set; }
    }
}
