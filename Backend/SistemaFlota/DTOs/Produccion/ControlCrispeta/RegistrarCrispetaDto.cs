using System.ComponentModel.DataAnnotations;

namespace SistemaFlota.DTOs.Produccion.ControlCrispeta
{
    public class RegistrarCrispetaDto
    {
        [Required]
        public int InventarioRetalId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Operario { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Bultos { get; set; }

        [Required]
        public decimal Peso { get; set; }

        [Required]
        [MaxLength(30)]
        public string Turno { get; set; } = string.Empty;
    }
}
