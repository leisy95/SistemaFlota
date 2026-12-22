namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos.Perforadores
{
    public class DistribucionPerforadoresDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public decimal AnchoReferencia { get; set; }

        public decimal LargoReferencia { get; set; }

        public bool Activa { get; set; }

        public DateTime FechaCreacion { get; set; }

        public List<DistribucionPerforadorDetalleDto> Perforaciones
        { get; set; } = new();
    }
}
