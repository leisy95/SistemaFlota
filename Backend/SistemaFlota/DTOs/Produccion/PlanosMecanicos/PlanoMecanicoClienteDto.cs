namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoClienteDto
    {
        public int Id { get; set; }

        public int PlanoMecanicoId { get; set; }

        public string Cliente { get; set; } = string.Empty;

        public bool Activo { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
