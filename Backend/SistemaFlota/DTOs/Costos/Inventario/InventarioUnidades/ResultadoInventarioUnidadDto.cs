namespace SistemaFlota.DTOs.Costos.Inventario.InventarioUnidades
{
    public class ResultadoInventarioUnidadDto
    {
        public List<InventarioUnidadDto> Datos { get; set; } = new();

        public int TotalRegistros { get; set; }

        public int Pagina { get; set; }

        public int PageSize { get; set; }

        public int TotalPaginas { get; set; }

        public decimal? TotalUnidades { get; set; }

        public decimal? TotalValorInventario { get; set; }
    }
}