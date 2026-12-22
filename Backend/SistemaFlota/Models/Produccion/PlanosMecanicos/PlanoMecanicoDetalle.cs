using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFlota.Models.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoDetalle
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PlanoMecanicoId { get; set; }

        [ForeignKey(nameof(PlanoMecanicoId))]
        public virtual PlanoMecanico? PlanoMecanico { get; set; }

        // Información de la bolsa
        [MaxLength(200)]
        public string? Descripcion { get; set; }

        public decimal AnchoBolsa { get; set; }

        public decimal LargoBolsa { get; set; }

        // Características de la bolsa (milímetros)
        public decimal FuelleLateral { get; set; }

        public decimal FuelleFondo { get; set; }

        public decimal FuelleSuperior { get; set; }

        // Gancho
        [MaxLength(30)]
        public string Gancho { get; set; } = "Sin gancho";

        [MaxLength(30)]
        public string OrientacionGancho { get; set; } = "Derecha";

        // Asa
        [MaxLength(30)]
        public string Asa { get; set; } = "Sin asa";

        public decimal DistanciaAsaBorde { get; set; }

        // Cinta
        [MaxLength(50)]
        public string Cinta { get; set; } = "Sin cinta";

        [MaxLength(30)]
        public string UbicacionCinta { get; set; } = "Abajo";

        public decimal AnchoCinta { get; set; }

        public decimal DistanciaCinta { get; set; }

        public string? NotasAntesDeMontar { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public DateTime? FechaActualizacion { get; set; }

        // Perforaciones del diseño
        public virtual ICollection<PlanoMecanicoPerforacion> Perforaciones { get; set; }
            = new List<PlanoMecanicoPerforacion>();
        public virtual ICollection<PlanoMecanicoPatron> Patrones { get; set; }
    = new List<PlanoMecanicoPatron>();
    }
}
