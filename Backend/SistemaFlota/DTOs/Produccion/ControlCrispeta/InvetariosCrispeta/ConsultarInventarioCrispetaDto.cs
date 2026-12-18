namespace SistemaFlota.DTOs.Produccion.ControlCrispeta.InvetariosCrispeta
{
    public class ConsultarInventarioCrispetaDto
    {
        public string? Material { get; set; }
        public string? Densidad { get; set; }
        public string? Color { get; set; }
        public string? Estado { get; set; }

        public int Pagina { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
