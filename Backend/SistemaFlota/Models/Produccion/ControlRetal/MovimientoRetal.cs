using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFlota.Models.Produccion.ControlRetal
{
    public class MovimientoRetal
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int NumeroOrden { get; set; }

        [Required]
        [MaxLength(50)]
        public string Proceso { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Referencia { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Tipo { get; set; }

        [MaxLength(50)]
        public string? Origen { get; set; }

        [MaxLength(50)]
        public string? Densidad { get; set; }

        [MaxLength(10)]
        public string? ColorCodigo { get; set; }

        [MaxLength(50)]
        public string? ColorNombre { get; set; }

        public bool Impreso { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Ancho { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Largo { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Calibre { get; set; }

        [MaxLength(10)]
        public string? Sufijo { get; set; }

        [MaxLength(100)]
        public string? SufijoNombre { get; set; }

        public bool SufijoReconocido { get; set; }

        public bool EsPosconsumo { get; set; }

        public bool EsBiodegradable { get; set; }

        public bool EsCompostable { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,3)")]
        public decimal CantidadKg { get; set; }

        [Required]
        [MaxLength(100)]
        public string NombreOperario { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Turno { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string? UsuarioRegistro { get; set; }
    }
}