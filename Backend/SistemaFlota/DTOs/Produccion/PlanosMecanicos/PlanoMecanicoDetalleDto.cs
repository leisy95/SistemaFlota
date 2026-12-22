namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoDetalleDto
    {
        public int? Id { get; set; }

        public int PlanoMecanicoId { get; set; }

        public string? Descripcion { get; set; }

        public decimal AnchoBolsa { get; set; }

        public decimal LargoBolsa { get; set; }

        public decimal FuelleLateral { get; set; }

        public decimal FuelleFondo { get; set; }

        public decimal FuelleSuperior { get; set; }

        public string Gancho { get; set; } = "Sin gancho";

        public string OrientacionGancho { get; set; } = "Derecha";

        public string Asa { get; set; } = "Sin asa";

        public decimal DistanciaAsaBorde { get; set; }

        public string Cinta { get; set; } = "Sin cinta";

        public string UbicacionCinta { get; set; } = "Abajo";

        public decimal AnchoCinta { get; set; }

        public decimal DistanciaCinta { get; set; }

        public string? NotasAntesDeMontar { get; set; }

        public List<PlanoMecanicoPerforacionDto> Perforaciones { get; set; }
            = new();
        public List<PlanoMecanicoPatronDto> Patrones { get; set; } = new();
    }
}
