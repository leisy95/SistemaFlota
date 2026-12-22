using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFlota.Models.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoPatron
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PlanoMecanicoDetalleId { get; set; }

        [ForeignKey(nameof(PlanoMecanicoDetalleId))]
        public virtual PlanoMecanicoDetalle? PlanoMecanicoDetalle { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Tipo { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Modo { get; set; } = "Automatico";

        [Required]
        public string ConfiguracionJson { get; set; } = "{}";

        public int Orden { get; set; } = 0;

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
