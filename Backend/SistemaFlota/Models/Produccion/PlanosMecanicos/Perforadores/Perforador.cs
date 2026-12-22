using System.ComponentModel.DataAnnotations;

namespace SistemaFlota.Models.Produccion.PlanosMecanicos.Perforadores
{
    public class Perforador
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Tipo { get; set; } = string.Empty;

        public decimal Ancho { get; set; }

        public decimal Alto { get; set; }

        public decimal SeparacionMicro { get; set; } = 0;

        [MaxLength(30)]
        public string Orientacion { get; set; } = "Abajo";

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
