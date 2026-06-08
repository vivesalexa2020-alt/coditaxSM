namespace TaxisSMG.Modelos
{
    public class Taxista
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Licencia { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? Direccion { get; set; }
        public string? RFC { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public DateTime? FechaVencimientoLicencia { get; set; }
        public string? NumeroEmergencia { get; set; }
        public string? Foto { get; set; }
        public bool Activo { get; set; } = true;

        public string NombreCompleto => $"{Nombre} {Apellidos}".Trim();
        public string EstadoTexto => Activo ? "Activo" : "Inactivo";

        public int Edad
        {
            get
            {
                if (FechaNacimiento == null) return 0;
                var today = DateTime.Today;
                int edad = today.Year - FechaNacimiento.Value.Year;
                if (FechaNacimiento.Value.Date > today.AddYears(-edad)) edad--;
                return edad;
            }
        }

        public override string ToString() => NombreCompleto;
    }
}
