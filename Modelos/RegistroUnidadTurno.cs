using System;

namespace TaxisSMG.Modelos
{
    public class RegistroUnidadTurno
    {
        public int Id { get; set; }
        public int TurnoId { get; set; }
        public int VehiculoId { get; set; }
        public string PlacaVehiculo { get; set; } = string.Empty;
        public string DescripcionVehiculo { get; set; } = string.Empty;
        public TimeSpan HoraEntrada { get; set; }
        public TimeSpan? HoraSalida { get; set; }
        public string Observaciones { get; set; } = string.Empty;
    }
}
