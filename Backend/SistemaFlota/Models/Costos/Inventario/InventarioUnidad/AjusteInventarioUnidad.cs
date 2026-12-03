using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFlota.Models.Costos.Inventario.InventarioUnidad
{
    public class AjusteInventarioUnidad
    {
        public int Id { get; set; }

        public string NumeroAjuste { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int InventarioUnidadId { get; set; }

        public InventarioMaterialesUnidad InventarioUnidad { get; set; } = null!;

        public string Tipo { get; set; } = string.Empty;

        // Cantidad ajustada en unidades
        [Column(TypeName = "decimal(18,2)")]
        public decimal Cantidad { get; set; }

        // Existencias anteriores en unidades
        [Column(TypeName = "decimal(18,2)")]
        public decimal StockAnterior { get; set; }

        // Existencias nuevas en unidades
        [Column(TypeName = "decimal(18,2)")]
        public decimal StockNuevo { get; set; }

        public string Motivo { get; set; } = string.Empty;

        // Costo promedio por unidad
        [Column(TypeName = "decimal(18,4)")]
        public decimal CostoPromedio { get; set; }

        public string? Observaciones { get; set; }

        public int UsuarioId { get; set; }

        public Usuario Usuario { get; set; } = null!;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}