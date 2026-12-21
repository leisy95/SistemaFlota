namespace SistemaFlota.DTOs.Produccion.ControlRetal.InventarioRetal
{
    public class ResumenInventarioRetalDto
    {
        public int TotalReferencias { get; set; }

        public decimal TotalEntradasKg { get; set; }

        public decimal TotalSalidasKg { get; set; }

        public decimal StockActualKg { get; set; }

        public int Disponibles { get; set; }

        public int Agotados { get; set; }
    }
}
