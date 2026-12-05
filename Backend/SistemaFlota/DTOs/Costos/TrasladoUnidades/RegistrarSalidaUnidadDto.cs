using System.ComponentModel.DataAnnotations;

namespace SistemaFlota.DTOs.Costos.TrasladoUnidades
{
    public class RegistrarSalidaUnidadDto
    {
        [Required]
        public int InventarioUnidadId { get; set; }

        [Range(0.01, double.MaxValue,
            ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public decimal Cantidad { get; set; }

        [Required]
        [MaxLength(200)]
        public string Motivo { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Observaciones { get; set; }
    }
}
