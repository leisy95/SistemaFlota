using SistemaFlota.DTOs.Referencias;

namespace SistemaFlota.DTOs.Produccion.ControlRetal
{
    public class ConsultarOrdenControlRetalDto
    {
        public int Numop { get; set; }

        public string Refer { get; set; } = string.Empty;

        public ReferenciaDecodificadaDto? ReferenciaDecodificada { get; set; }
    }
}
