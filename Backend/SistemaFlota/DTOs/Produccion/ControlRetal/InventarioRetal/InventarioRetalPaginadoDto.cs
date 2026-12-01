namespace SistemaFlota.DTOs.Produccion.ControlRetal.InventarioRetal
{
    public class InventarioRetalPaginadoDto
    {
        public List<InventarioRetalRespuestaDto> Datos { get; set; }
            = new();

        public int TotalRegistros { get; set; }

        public int Pagina { get; set; }

        public int PageSize { get; set; }

        public int TotalPaginas { get; set; }
    }
}
