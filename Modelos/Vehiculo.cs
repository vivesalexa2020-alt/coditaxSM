namespace TaxisSMG.Modelos
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string NumeroEconomico { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Anio { get; set; }
        public string? Color { get; set; }
        public string? NumeroSerie { get; set; }
        public int CapacidadPasajeros { get; set; } = 4;
        public string? TipoCombustible { get; set; } = "Gasolina";
        public string? TarjetaCirculacion { get; set; }
        public string Estado { get; set; } = "Disponible";
        public string EstadoTexto => Estado;
        public string? Propietario { get; set; }
        public string? ConductorAsignado { get; set; }

        public string Descripcion => $"{NumeroEconomico} - {Placa} {Marca} {Modelo} ({Anio})";

        public override string ToString() => Descripcion;
    }
}
