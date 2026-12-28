using SistemaFlota.DTOs.Costos.Inventario.InventarioUnidades;

namespace SistemaFlota.Services.Costos.Inventario.InventarioUnidades.AjustesInventariosUnidades
{
    public interface IAjusteInventarioUnidades
    {
        Task<AjusteInventarioUnidadDto> CrearAsync(
            CrearAjusteInventarioUnidadDto dto);

        Task<InventarioUnidadAjusteDto> ObtenerInventarioAsync(
            int inventarioUnidadId);

        Task<List<AjusteInventarioUnidadDto>> ObtenerHistorialAsync(
            int inventarioUnidadId);
    }
}