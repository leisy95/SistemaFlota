using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFlota.Models.Produccion.PlanosMecanicos.Perforadores
{
    public class DistribucionPerforadorDetalle
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DistribucionPerforadoresId { get; set; }

        [ForeignKey(nameof(DistribucionPerforadoresId))]
        public virtual DistribucionPerforadores? Distribucion { get; set; }

        // Perforador del catálogo
        public int? PerforadorId { get; set; }

        [ForeignKey(nameof(PerforadorId))]
        public virtual Perforador? Perforador { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Tipo { get; set; } = string.Empty;

        // Posiciones relativas: valores entre 0 y 1
        public decimal PosicionX { get; set; }

        public decimal PosicionY { get; set; }

        // Dimensiones físicas del perforador
        public decimal Ancho { get; set; }

        public decimal Alto { get; set; }

        public decimal SeparacionMicro { get; set; } = 0;

        [MaxLength(30)]
        public string MedirDesdeX { get; set; } = "Izquierda";

        [MaxLength(30)]
        public string MedirDesdeY { get; set; } = "Arriba";

        public decimal DistanciaX { get; set; }

        public decimal DistanciaY { get; set; }

        public bool Fija { get; set; } = false;

        [MaxLength(30)]
        public string Orientacion { get; set; } = "Abajo";

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
