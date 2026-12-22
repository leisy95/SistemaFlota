namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos.Perforadores
{
    public class DistribucionPerforadorDetalleDto
    {
        public int? PerforadorId { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        // Posiciones relativas entre 0 y 1
        public decimal PosicionX { get; set; }
        public decimal PosicionY { get; set; }

        // Dimensiones físicas del perforador
        public decimal Ancho { get; set; }
        public decimal Alto { get; set; }

        public decimal SeparacionMicro { get; set; }

        public string MedirDesdeX { get; set; } = "Izquierda";
        public string MedirDesdeY { get; set; } = "Arriba";

        public decimal DistanciaX { get; set; }
        public decimal DistanciaY { get; set; }

        public bool Fija { get; set; }

        public string Orientacion { get; set; } = "Abajo";
    }
}
