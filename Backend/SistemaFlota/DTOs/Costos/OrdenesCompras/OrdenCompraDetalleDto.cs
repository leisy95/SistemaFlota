namespace SistemaFlota.DTOs.Costos.OrdenCompra
{
    public class OrdenCompraDetalleDto
    {
        public int Id { get; set; }

        public int MaterialId { get; set; }

        public string Material { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public string UnidadMedida { get; set; } = "KG";

        public decimal CantidadKg { get; set; }

        public decimal KgPorBulto { get; set; }

        public decimal Bultos { get; set; }

        public decimal CostoKg { get; set; }

        public decimal CantidadUnidades { get; set; }

        public decimal CostoUnidad { get; set; }

        public decimal Subtotal { get; set; }
    }
}
