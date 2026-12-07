using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFlota.Models.Produccion.ControlRetal.InventariosRetal
{
    public class InventarioRetal
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Material { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Densidad { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Color { get; set; } = string.Empty;

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalEntradasKg { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalSalidasKg { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal StockActualKg { get; set; }

        public int StockEnBultos { get; set; }

        [MaxLength(20)]
        public string Estado { get; set; } = "SIN STOCK";
    }
}
