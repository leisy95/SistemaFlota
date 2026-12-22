using System.ComponentModel.DataAnnotations;

namespace SistemaFlota.Models.Produccion.PlanosMecanicos.Perforadores
{
    public class DistribucionPerforadores
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Descripcion { get; set; }

        // Dimensiones de la bolsa con la que se creó la distribución
        public decimal AnchoReferencia { get; set; }

        public decimal LargoReferencia { get; set; }

        public bool Activa { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Perforaciones que componen la distribución
        public virtual ICollection<DistribucionPerforadorDetalle> Perforaciones
        { get; set; } = new List<DistribucionPerforadorDetalle>();
    }
}
