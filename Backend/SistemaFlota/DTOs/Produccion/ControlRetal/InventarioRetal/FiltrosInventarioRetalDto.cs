namespace SistemaFlota.DTOs.Produccion.ControlRetal.InventarioRetal
{
    public class FiltrosInventarioRetalDto
    {
        public List<string> Materiales { get; set; } = new();
        public List<string> Densidades { get; set; } = new();
        public List<string> Colores { get; set; } = new();
        public List<string> Estados { get; set; } = new();
    }
}
