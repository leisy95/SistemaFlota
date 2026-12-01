using System.ComponentModel.DataAnnotations;

namespace SistemaFlota.DTOs.Produccion.ControlRetal.MovimientoRetal
{
    public class ConsultarMovimientosRetalDto
    {
        public int? NumeroOrden { get; set; }

        public string? Proceso { get; set; }

        public string? Referencia { get; set; }

        public string? NombreOperario { get; set; }

        public string? Turno { get; set; }

        public string? UsuarioRegistro { get; set; }

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        [Range(1, int.MaxValue)]
        public int Pagina { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
    }
}