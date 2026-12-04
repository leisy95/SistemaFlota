namespace SistemaFlota.DTOs.Costos.Inventario.InventarioUnidades
{
    public class InventarioUnidadDto
    {
        public int Id { get; set; }

        public int MaterialId { get; set; }

        public string Material { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public decimal StockActual { get; set; }

        public decimal? CostoPromedio { get; set; }

        public decimal? ValorInventario { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime FechaActualizacion { get; set; }
    }
}
