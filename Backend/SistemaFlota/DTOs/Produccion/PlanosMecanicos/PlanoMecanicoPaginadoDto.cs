namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoPaginadoDto
    {
        public List<PlanoMecanicoListadoDto> Items { get; set; }
            = new();

        public int Total { get; set; }

        public int Pagina { get; set; }

        public int PageSize { get; set; }
    }
}
