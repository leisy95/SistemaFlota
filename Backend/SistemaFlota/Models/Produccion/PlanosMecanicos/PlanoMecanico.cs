
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFlota.Models.Produccion.PlanosMecanicos
{
    public class PlanoMecanico
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Referencia { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Medida { get; set; } = string.Empty;

        public int CantidadPerforaciones { get; set; } = 0;

        [MaxLength(50)]
        public string? Diametro { get; set; }

        public string? Observaciones { get; set; }

        [MaxLength(50)]
        public string? PalabraClave { get; set; }

        [Required]
        [MaxLength(30)]
        public string Estado { get; set; } = "Borrador";

        public int Version { get; set; } = 1;

        // Relación con versión anterior
        public int? PlanoMecanicoAnteriorId { get; set; }

        [ForeignKey(nameof(PlanoMecanicoAnteriorId))]
        public virtual PlanoMecanico? PlanoAnterior { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Usuario que crea el plano
        [Required]
        public int UsuarioCreacionId { get; set; }

        [ForeignKey(nameof(UsuarioCreacionId))]
        public virtual Usuario? UsuarioCreacion { get; set; }

        // Usuario que actualiza el plano
        public int? UsuarioActualizacionId { get; set; }

        [ForeignKey(nameof(UsuarioActualizacionId))]
        public virtual Usuario? UsuarioActualizacion { get; set; }

        public DateTime? FechaActualizacion { get; set; }

        // Usuario que libera el plano
        public int? UsuarioLiberacionId { get; set; }

        public DateTime? FechaLiberacion { get; set; }

        // Colecciones relacionadas
        public virtual ICollection<PlanoMecanicoCliente> Clientes { get; set; }
            = new List<PlanoMecanicoCliente>();

        public virtual ICollection<PlanoMecanicoArchivo> Archivos { get; set; }
            = new List<PlanoMecanicoArchivo>();

        // Relación uno a uno con el detalle técnico
        public virtual PlanoMecanicoDetalle? Detalle { get; set; }
    }
}
