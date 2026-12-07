using SistemaFlota.Models.Produccion.ControlRetal.InventariosRetal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFlota.Models.Produccion.ControlCrispeta
{
    public class RegistroCrispeta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int InventarioRetalId { get; set; }

        [ForeignKey(nameof(InventarioRetalId))]
        public InventarioRetal InventarioRetal { get; set; } = null!;

        [Required]
        [MaxLength(150)]
        public string Operario { get; set; } = string.Empty;

        [Required]
        public int Bultos { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,3)")]
        public decimal Peso { get; set; }

        [Required]
        [MaxLength(30)]
        public string Turno { get; set; } = string.Empty;

        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        public DateTime? FechaModificacion { get; set; }
    }
}
