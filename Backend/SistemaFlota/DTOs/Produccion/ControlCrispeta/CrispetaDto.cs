namespace SistemaFlota.DTOs.Produccion.ControlCrispeta
{
    public class CrispetaDto
    {
        public int Id { get; set; }

        public int InventarioRetalId { get; set; }

        public string Material { get; set; } = string.Empty;

        public string Densidad { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public string Operario { get; set; } = string.Empty;

        public int Bultos { get; set; }

        public decimal Peso { get; set; }

        public string Turno { get; set; }

        public DateTime FechaIngreso { get; set; }

        public DateTime? FechaModificacion { get; set; }
    }
}
