using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFlota.Models.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoArchivo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PlanoMecanicoId { get; set; }

        [ForeignKey(nameof(PlanoMecanicoId))]
        public virtual PlanoMecanico? PlanoMecanico { get; set; }

        [Required]
        [MaxLength(30)]
        public string TipoArchivo { get; set; } = "Principal";

        [Required]
        [MaxLength(255)]
        public string NombreOriginal { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string NombreArchivo { get; set; } = string.Empty;

        [Required]
        public string RutaArchivo { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Extension { get; set; } = string.Empty;

        public long TamanoBytes { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
