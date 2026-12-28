namespace SistemaFlota.DTOs.Costos.Inventario.InventarioUnidades
{
    public class CrearAjusteInventarioUnidadDto
    {
        public int InventarioUnidadId { get; set; }

        public string Tipo { get; set; } = string.Empty;

        public decimal Cantidad { get; set; }

        public string Motivo { get; set; } = string.Empty;

        public string? Observaciones { get; set; }
    }
}

