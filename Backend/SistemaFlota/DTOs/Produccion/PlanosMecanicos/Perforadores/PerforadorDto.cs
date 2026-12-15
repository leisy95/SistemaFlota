namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos.Perforadores
{
    public class PerforadorDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public decimal Ancho { get; set; }
        public decimal Alto { get; set; }
        public decimal SeparacionMicro { get; set; }
        public string Orientacion { get; set; } = "Abajo";
        public bool Activo { get; set; }
    }

    public class CrearPerforadorDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public decimal Ancho { get; set; }
        public decimal Alto { get; set; }
        public decimal SeparacionMicro { get; set; }
        public string Orientacion { get; set; } = "Abajo";
    }

    public class ActualizarPerforadorDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public decimal Ancho { get; set; }
        public decimal Alto { get; set; }
        public decimal SeparacionMicro { get; set; }
        public string Orientacion { get; set; } = "Abajo";
    }
}
