using SistemaFlota.Models.Produccion.PlanosMecanicos.Perforadores;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFlota.Models.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoPerforacion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PlanoMecanicoDetalleId { get; set; }

        [ForeignKey(nameof(PlanoMecanicoDetalleId))]
        public virtual PlanoMecanicoDetalle? PlanoMecanicoDetalle { get; set; }

        public int? PerforadorId { get; set; }

        [ForeignKey(nameof(PerforadorId))]
        public virtual Perforador? Perforador { get; set; }

        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Tipo { get; set; } = string.Empty;

        public decimal X { get; set; }
        public decimal Y { get; set; }

        [MaxLength(30)]
        public string MedirDesdeX { get; set; } = "Izquierda";

        [MaxLength(30)]
        public string MedirDesdeY { get; set; } = "Arriba";

        public decimal DistanciaX { get; set; }
        public decimal DistanciaY { get; set; }

        public decimal Ancho { get; set; }
        public decimal Alto { get; set; }

        public decimal SeparacionMicro { get; set; } = 0;
        public bool Fija { get; set; } = false;

        [MaxLength(30)]
        public string Orientacion { get; set; } = "Abajo";

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}