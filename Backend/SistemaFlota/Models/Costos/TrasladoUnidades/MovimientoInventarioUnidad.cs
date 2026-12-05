using SistemaFlota.Models.Costos.Inventario.InventarioUnidad;

namespace SistemaFlota.Models.Costos.TrasladoUnidades
{
    public class MovimientoInventarioUnidad
    {
        public int Id { get; set; }

        public int InventarioUnidadId { get; set; }
        public InventarioMaterialesUnidad InventarioUnidad { get; set; } = null!;

        public string TipoMovimiento { get; set; } = "SALIDA";

        public decimal Cantidad { get; set; }

        public decimal StockAnterior { get; set; }

        public decimal StockNuevo { get; set; }

        public string Motivo { get; set; } = string.Empty;

        public string? Observaciones { get; set; }

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        public DateTime FechaMovimiento { get; set; } = DateTime.Now;
    }
}
