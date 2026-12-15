namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoPerforacionDto
    {
        public int? Id { get; set; }

        public int? PerforadorId { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        public decimal X { get; set; }

        public decimal Y { get; set; }

        public string MedirDesdeX { get; set; } = "Izquierda";

        public string MedirDesdeY { get; set; } = "Arriba";

        public decimal DistanciaX { get; set; }

        public decimal DistanciaY { get; set; }

        public decimal Ancho { get; set; }

        public decimal Alto { get; set; }

        public decimal SeparacionMicro { get; set; } = 0;

        public bool Fija { get; set; } = false;

        public string Orientacion { get; set; } = "Abajo";
    }
}
