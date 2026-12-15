using SistemaFlota.DTOs.InformacionKasoft;
using SistemaFlota.Models.Referencias;

namespace SistemaFlota.DTOs.Produccion.PlanosMecanicos
{
    public class ReferenciaInterpretadaDto
    {
        public OrdenesProduccionDto Orden { get; set; } = new();

        public ReferenciaDecodificada ReferenciaDecodificada { get; set; } = new();

        public DescripcionInterpretada DescripcionInterpretada { get; set; } = new();
    }
}
