using SistemaFlota.DTOs.InformacionKasoft;

namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos
{
    public class ConsultaOrdenPlanoDto
    {
        public OrdenesProduccionDto Orden { get; set; } = new();

        public string ReferenciaDecodificada { get; set; } = string.Empty;

        public PlanoMecanicoRespuestaDto Plano { get; set; } = new();
    }
}
