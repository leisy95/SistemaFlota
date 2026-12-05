namespace SistemaFlota.DTOs.Costos.TrasladoUnidades
{
    public class ResultadoMovimientosInventarioUnidadDto
    {
        public List<MovimientoInventarioUnidadDto> Datos { get; set; } = new();

        public int TotalRegistros { get; set; }

        public int Pagina { get; set; }

        public int PageSize { get; set; }

        public int TotalPaginas { get; set; }
    }
}
