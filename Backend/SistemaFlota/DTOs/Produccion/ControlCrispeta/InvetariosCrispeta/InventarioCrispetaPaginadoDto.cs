namespace SistemaFlota.DTOs.Produccion.ControlCrispeta.InvetariosCrispeta
{
    public class InventarioCrispetaPaginadoDto
    {
        public List<InventarioCrispetaRespuestaDto> Datos { get; set; } = new();

        public int TotalRegistros { get; set; }
        public int Pagina { get; set; }
        public int PageSize { get; set; }
        public int TotalPaginas { get; set; }
    }
}
