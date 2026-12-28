namespace SistemaFlota.DTOs.Costos.Inventario.InventarioUnidades
{
    public class InventarioUnidadAjusteDto
    {
        public int InventarioUnidadId { get; set; }

        public string Material { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public decimal StockActual { get; set; }

        public decimal CostoPromedio { get; set; }
    }
}
