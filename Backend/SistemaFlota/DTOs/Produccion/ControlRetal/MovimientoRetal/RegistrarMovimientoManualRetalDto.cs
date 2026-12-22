using System.ComponentModel.DataAnnotations;

namespace SistemaFlota.DTOs.Produccion.ControlRetal.MovimientoRetal
{
    public class RegistrarMovimientoManualRetalDto
    {

        [MaxLength(50)]
        public string? Tipo { get; set; }

        [Required]
        [MaxLength(50)]
        public string Material { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Densidad { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Color { get; set; } = string.Empty;

        [Required]
        [Range(0.001, 999999999)]
        public decimal CantidadKg { get; set; }

        [Required]
        [MaxLength(100)]
        public string NombreOperario { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Turno { get; set; } = string.Empty;
    }
}
