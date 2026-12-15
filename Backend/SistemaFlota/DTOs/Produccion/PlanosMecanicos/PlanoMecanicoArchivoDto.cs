namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoArchivoDto
    {
        public int Id { get; set; }

        public int PlanoMecanicoId { get; set; }

        public string TipoArchivo { get; set; } = string.Empty;

        public string NombreOriginal { get; set; } = string.Empty;

        public string NombreArchivo { get; set; } = string.Empty;

        public string RutaArchivo { get; set; } = string.Empty;

        public string Extension { get; set; } = string.Empty;

        public long TamanoBytes { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
