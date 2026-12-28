using SistemaFlota.DTOs.InformacionKasoft;
using SistemaFlota.DTOs.Produccion.PlanosMecanicos;

namespace SistemaFlota.Services.Produccion.PlanosMecanicos
{
    public interface IPlanoMecanicoService
    {
        // Referencia Kasoft 
        Task<List<ReferenciasDto>> BuscarReferenciasAsync(string? prefijo);

        Task<ReferenciaInterpretadaDto?> ObtenerPorReferenciaAsync(string referencia);

        Task<PlanoMecanicoPaginadoDto> ObtenerAsync(
            string? search,
            string? estado,
            string? cliente,
            int page,
            int pageSize
        );

        Task<PlanoMecanicoRespuestaDto?> ObtenerPorIdAsync(int id);

        Task<PlanoMecanicoRespuestaDto> CrearAsync(
            CrearPlanoMecanicoDto dto
        );

        Task<bool> ActualizarAsync(
            int id,
            ActualizarPlanoMecanicoDto dto
        );

        Task<PlanoMecanicoRespuestaDto> CrearVersionAsync(int id);

        Task<bool> LiberarAsync(int id);

        Task<bool> EliminarAsync(int id);

        // Para consultar plano mecanico
        Task<ConsultaOrdenPlanoDto?>
            ObtenerPlanoPorOrdenAsync(int numeroOrden);

        // Para consultar palabra clave
        Task<PlanoMecanicoRespuestaDto?> ObtenerPorPalabraClaveAsync( string palabraClave);
    }
}
