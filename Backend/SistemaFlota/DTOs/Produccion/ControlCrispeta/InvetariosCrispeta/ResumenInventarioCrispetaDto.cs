namespace SistemaFlota.DTOs.Produccion.ControlCrispeta.InvetariosCrispeta
{
    public class ResumenInventarioCrispetaDto
    {
        public int TotalReferencias { get; set; }

        public decimal TotalEntradasKg { get; set; }
        public decimal TotalSalidasKg { get; set; }
        public decimal StockActualKg { get; set; }

        public int Optimos { get; set; }
        public int Criticos { get; set; }
        public int SinStock { get; set; }
    }
}
