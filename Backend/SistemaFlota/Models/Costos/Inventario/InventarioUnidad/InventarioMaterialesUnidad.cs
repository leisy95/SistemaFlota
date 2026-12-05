using SistemaFlota.Models.Costos.TrasladoUnidades;
using SistemaFlota.Models.Prov_Materiales.Materiales;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFlota.Models.Costos.Inventario.InventarioUnidad
{
    public class InventarioMaterialesUnidad
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MaterialId { get; set; }

        [ForeignKey(nameof(MaterialId))]
        public virtual Material? Material { get; set; }

        [Required]
        [MaxLength(50)]
        public string Color { get; set; } = string.Empty;

        // Existencias expresadas exclusivamente en unidades
        [Column(TypeName = "decimal(18,2)")]
        public decimal StockActual { get; set; }

        // Costo promedio por unidad
        [Column(TypeName = "decimal(18,4)")]
        public decimal CostoPromedio { get; set; }

        // StockActual * CostoPromedio
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorInventario { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        public ICollection<AjusteInventarioUnidad> AjustesInventarioUnidad { get; set; }
            = new List<AjusteInventarioUnidad>();

        public ICollection<MovimientoInventarioUnidad> Movimientos { get; set; }
            = new List<MovimientoInventarioUnidad>();
    }
}
