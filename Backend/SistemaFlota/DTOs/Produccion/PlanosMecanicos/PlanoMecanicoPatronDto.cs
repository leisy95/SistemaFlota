namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoPatronDto
    {
        public int? Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        public string Modo { get; set; } = "Automatico";

        public string ConfiguracionJson { get; set; } = "{}";

        public int Orden { get; set; } = 0;

        public bool Activo { get; set; } = true;
    }
}
