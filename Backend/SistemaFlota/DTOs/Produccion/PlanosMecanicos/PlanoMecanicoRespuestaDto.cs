
namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoRespuestaDto
    {
        public int Id { get; set; }

        public string Referencia { get; set; } = string.Empty;

        public string Medida { get; set; } = string.Empty;

        public int CantidadPerforaciones { get; set; }

        public string? Diametro { get; set; }

        public string? Observaciones { get; set; }

        public string? PalabraClave { get; set; }

        public string Estado { get; set; } = string.Empty;

        public int Version { get; set; }

        public int? PlanoMecanicoAnteriorId { get; set; }

        public bool Activo { get; set; }

        public int UsuarioCreacionId { get; set; }

        public int? UsuarioActualizacionId { get; set; }

        public int? UsuarioLiberacionId { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime? FechaActualizacion { get; set; }

        public DateTime? FechaLiberacion { get; set; }

        public List<PlanoMecanicoClienteDto> Clientes { get; set; }
            = new();

        public PlanoMecanicoDetalleDto? Detalle { get; set; }

        public List<PlanoMecanicoArchivoDto> Archivos { get; set; }
            = new();
    }
}
