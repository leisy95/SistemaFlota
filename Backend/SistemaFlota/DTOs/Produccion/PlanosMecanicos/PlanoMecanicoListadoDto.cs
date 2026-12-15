namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoListadoDto
    {
        public int Id { get; set; }

        public string Referencia { get; set; } = string.Empty;

        public string Medida { get; set; } = string.Empty;

        public int CantidadPerforaciones { get; set; }

        public string? Diametro { get; set; }

        public string Estado { get; set; } = string.Empty;

        public int Version { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime? FechaLiberacion { get; set; }

        public List<string> Clientes { get; set; } = new();
    }
}