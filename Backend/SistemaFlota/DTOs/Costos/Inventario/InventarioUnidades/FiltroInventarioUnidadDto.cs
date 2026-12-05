namespace SistemaFlota.DTOs.Costos.Inventario.InventarioUnidades
{
    public class FiltroInventarioUnidadDto
    {
        public string? Buscar { get; set; }

        public string? Color { get; set; }

        public decimal? StockMinimo { get; set; }

        public decimal? StockMaximo { get; set; }

        public int Pagina { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
