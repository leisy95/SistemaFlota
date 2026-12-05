using SistemaFlota.DTOs.Costos.Inventario.InventarioKg;

namespace SistemaFlota.Services.Costos.Inventario.InventarioKg.AjustesInventarios
{
    public interface IAjusteInventarioService
    {
        Task<AjusteInventarioDto> CrearAsync(CrearAjusteInventarioDto dto);

        Task<InventarioAjusteDto> ObtenerInventarioAsync(int inventarioId);

        Task<List<AjusteInventarioDto>> ObtenerHistorialAsync(int inventarioId);
    }
}