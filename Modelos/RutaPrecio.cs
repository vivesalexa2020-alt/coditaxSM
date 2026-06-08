namespace TaxisSMG.Modelos
{
    public class RutaPrecio
    {
        public int Id { get; set; }
        public string Origen { get; set; } = string.Empty;
        public string Destino { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string Estado { get; set; } = "Activo";
        public string NombreRuta { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Origen} → {Destino} (${Precio:F2})";
        }
    }
}
