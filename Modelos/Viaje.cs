using System;
using System.Collections.Generic;

namespace TaxisSMG.Modelos
{
    /// <summary>
    /// Representa un viaje colectivo programado con múltiples pasajeros.
    /// </summary>
    public class Viaje
    {
        public int Id { get; set; }
        public string Folio { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaProgramada { get; set; }
        public TimeSpan HoraProgramada { get; set; }
        public int TaxistaId { get; set; }
        public string NombreTaxista { get; set; } = string.Empty;
        public int VehiculoId { get; set; }
        public string PlacaVehiculo { get; set; } = string.Empty;
        public string RutaDestinoFinal { get; set; } = string.Empty;
        public decimal Tarifa { get; set; }
        public string ObservacionesGenerales { get; set; } = string.Empty;
        public string Estado { get; set; } = "Programado";
        public TimeSpan? HoraSalida { get; set; }
        public TimeSpan? HoraLlegada { get; set; }
        public List<PasajeroViaje> Pasajeros { get; set; } = new();

        // Campos calculados desde consultas JOIN
        public int TotalPasajeros { get; set; }
        public decimal TotalIngresos { get; set; }

        public int? OperadorId { get; set; }
        public string NombreOperador { get; set; } = string.Empty;

        public bool EsRutaLarga { get; set; }
        public TimeSpan? HoraRegreso { get; set; }

        // DateTime combinado para ordenamiento y visualización
        public DateTime FechaHoraProgramada => FechaProgramada.Date.Add(HoraProgramada);
    }
}
