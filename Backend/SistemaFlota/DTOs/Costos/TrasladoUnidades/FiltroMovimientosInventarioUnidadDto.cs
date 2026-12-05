namespace SistemaFlota.DTOs.Costos.TrasladoUnidades
{
    public class FiltroMovimientosInventarioUnidadDto
    {
        public int? InventarioUnidadId { get; set; }

        public string? TipoMovimiento { get; set; }

        public string? Motivo { get; set; }

        public string? Usuario { get; set; }

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        public int Pagina { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
