namespace SistemaFlota.DTOs.Costos.TrasladoUnidades
{
    public class MovimientoInventarioUnidadDto
    {
        public int Id { get; set; }

        public int InventarioUnidadId { get; set; }

        public string Material { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public string TipoMovimiento { get; set; } = string.Empty;

        public decimal Cantidad { get; set; }

        public decimal StockAnterior { get; set; }

        public decimal StockNuevo { get; set; }

        public string Motivo { get; set; } = string.Empty;

        public string? Observaciones { get; set; }

        public int UsuarioId { get; set; }

        public string Usuario { get; set; } = string.Empty;

        public DateTime FechaMovimiento { get; set; }
    }
}
