using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFlota.Models.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoCliente
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PlanoMecanicoId { get; set; }

        [ForeignKey(nameof(PlanoMecanicoId))]
        public virtual PlanoMecanico? PlanoMecanico { get; set; }

        [Required]
        [MaxLength(150)]
        public string Cliente { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
