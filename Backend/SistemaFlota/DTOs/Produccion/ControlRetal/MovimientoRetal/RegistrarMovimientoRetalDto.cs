
using System.ComponentModel.DataAnnotations;

namespace SistemaFlota.DTOs.Produccion.ControlRetal.MovimientoRetal
{
    public class RegistrarMovimientoRetalDto
    {
        [Required]
        public int NumeroOrden { get; set; }

        [Required]
        [MaxLength(50)]
        public string Proceso { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Referencia { get; set; } = string.Empty;

        public string? Tipo { get; set; }
        public string? Origen { get; set; }
        public string? Densidad { get; set; }

        public string? ColorCodigo { get; set; }
        public string? ColorNombre { get; set; }

        public bool Impreso { get; set; }

        public decimal? Ancho { get; set; }
        public decimal? Largo { get; set; }
        public decimal? Calibre { get; set; }

        public string? Sufijo { get; set; }
        public string? SufijoNombre { get; set; }

        public bool SufijoReconocido { get; set; }
        public bool EsPosconsumo { get; set; }
        public bool EsBiodegradable { get; set; }
        public bool EsCompostable { get; set; }

        [Required]
        [Range(0.001, 999999999)]
        public decimal CantidadKg { get; set; }

        [Required]
        [MaxLength(100)]
        public string NombreOperario { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Turno { get; set; } = string.Empty;

        public string? UsuarioRegistro { get; set; }
    }
}
