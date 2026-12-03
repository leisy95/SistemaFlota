namespace SistemaFlota.DTOs.Costos.Inventario.InventarioKg.CortesInventario
{
    public class HistorialCorteInventarioDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public int CantidadDetalles { get; set; }
    }
}
