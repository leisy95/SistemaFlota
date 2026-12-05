using SistemaFlota.DTOs.Costos.Inventario.InventarioKg.CortesInventario;

namespace SistemaFlota.Services.Costos.Inventario.InventarioKg.CortesInventario
{
    public interface ICorteInventarioService
    {
        Task<List<CorteInventarioDto>> ObtenerCorteAsync();
        Task<FiltrosCorteInventarioDto> ObtenerFiltrosAsync();
        Task GuardarCorteAsync(CrearCorteInventarioDto dto);
        Task<List<HistorialCorteInventarioDto>> ObtenerHistorialAsync();
        Task<HistorialCorteDetalleDto?> ObtenerDetalleAsync(int id);
    }
}