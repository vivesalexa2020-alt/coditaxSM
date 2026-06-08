using System;

namespace TaxisSMG.Modelos
{
    public class Pasajero
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public int Edad { get; set; }
        public string Genero { get; set; } = string.Empty;
        public string? Destino { get; set; }
        public TimeSpan? TiempoLlegada { get; set; }
        public string? Tipo { get; set; }
        public string? DireccionOrigen { get; set; }
        public TimeSpan? HoraSolicitud { get; set; }
        public string? PuntoRecogida { get; set; }
        public TimeSpan? HoraReservada { get; set; }
        public int LugaresReservados { get; set; } = 1;
        public DateTime FechaRegistro { get; set; }

        public string NombreCompleto => $"{Nombre} {Apellidos}".Trim();
    }
}
