using System.ComponentModel.DataAnnotations;

namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos.Perforadores
{
    public class CrearDistribucionPerforadoresDto
    {
        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Descripcion { get; set; }

        [Required]
        [Range(typeof(decimal), "0.001", "999999999")]
        public decimal AnchoReferencia { get; set; }

        [Required]
        [Range(typeof(decimal), "0.001", "999999999")]
        public decimal LargoReferencia { get; set; }

        [Required]
        public List<DistribucionPerforadorDetalleDto> Perforaciones
        { get; set; } = new();
    }
}
