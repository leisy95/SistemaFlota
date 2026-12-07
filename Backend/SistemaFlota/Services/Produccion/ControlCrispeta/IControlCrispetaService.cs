using SistemaFlota.DTOs.Produccion.ControlCrispeta;

namespace SistemaFlota.Services.Produccion.ControlCrispeta
{
    public interface IControlCrispetaService
    {
        Task<List<InventarioCrispetaDto>> ObtenerInventarioDisponibleAsync();

        Task<bool> RegistrarCrispetaAsync(RegistrarCrispetaDto dto);

        Task<List<CrispetaDto>> ObtenerRegistrosAsync();
    }
}
