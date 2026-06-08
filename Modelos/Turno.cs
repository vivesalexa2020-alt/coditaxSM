using System;

namespace TaxisSMG.Modelos
{
    public class Turno
    {
        public int Id { get; set; }
        public int OperadorId { get; set; }
        public string NombreOperador { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public bool Activo { get; set; } = true;
        public int TotalUnidades { get; set; }
        public decimal TotalIngresos { get; set; }
        public int TotalViajes { get; set; }
        public int TotalPasajeros { get; set; }
        public int TotalPaquetes { get; set; }
    }
}
