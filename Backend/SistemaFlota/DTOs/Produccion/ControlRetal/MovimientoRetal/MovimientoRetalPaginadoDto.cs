namespace SistemaFlota.DTOs.Produccion.ControlRetal.MovimientoRetal
{
    public class MovimientoRetalPaginadoDto
    {
        public List<MovimientoRetalRespuestaDto> Datos { get; set; } = new();

        public int TotalRegistros { get; set; }

        public int Pagina { get; set; }

        public int PageSize { get; set; }

        public int TotalPaginas { get; set; }

        // INDICADORES
        public decimal TotalKilogramos { get; set; }

        public int TotalOrdenes { get; set; }

        public int TotalOperarios { get; set; }

        public bool TienePaginaAnterior => Pagina > 1;

        public bool TienePaginaSiguiente => Pagina < TotalPaginas;
    }
}