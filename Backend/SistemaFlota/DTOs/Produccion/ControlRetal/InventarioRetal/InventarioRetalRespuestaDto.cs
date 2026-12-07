namespace SistemaFlota.DTOs.Produccion.ControlRetal.InventarioRetal
{
    public class InventarioRetalRespuestaDto
    {
        public int Id { get; set; }

        public string Material { get; set; } = string.Empty;

        public string Densidad { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public decimal TotalEntradasKg { get; set; }

        public decimal TotalSalidasKg { get; set; }

        public decimal StockActualKg { get; set; }

        public int StockEnBultos { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}