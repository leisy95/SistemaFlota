using SistemaFlota.DTOs.InformacionKasoft;

namespace SistemaFlota.Services.InformacionKasoft.OrdenesProduccionKasoft
{
    public interface IOrdenesProduccionRepository
    {
        Task<OrdenesProduccionDto?> ObtenerPorNumeroAsync(
            int numeroOrden);
        Task<OrdenesProduccionDto?> ObtenerPorReferenciaAsync(string referencia);
    }
}
