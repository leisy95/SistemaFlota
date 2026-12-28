using System.ComponentModel.DataAnnotations;

namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos
{
    public class ActualizarPlanoMecanicoDto
    {
        [Required]
        [MaxLength(100)]
        public string Referencia { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Medida { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Diametro { get; set; }

        public string? Observaciones { get; set; }

        [MaxLength(50)]
        public string? PalabraClave { get; set; }

        public List<string> Clientes { get; set; } = new();

        public PlanoMecanicoDetalleDto? Detalle { get; set; }
    }
}