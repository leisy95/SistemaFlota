
using SistemaFlota.DTOs.Costos.Inventario.InventarioKg;

namespace SistemaFlota.Services.Costos.Inventario.InventarioKg
{
    public interface IInventarioService
    {
        Task ProcesarRecepcionAsync(int recepcionId);

        Task<InventarioPaginadoDto> ObtenerAsync(
            string? search,
            int? proveedorId,
            string? material,
            string? densidad,
            string? color,
            int page,
            int pageSize,
            bool puedeVerDatosNumericos);

        // Opciones de filtros
        Task<List<ProveedorFiltroDto>> ObtenerProveedoresInventarioAsync();

        Task<List<string>> ObtenerMaterialesInventarioAsync();

        Task<List<string>> ObtenerDensidadesInventarioAsync();

        // Exportación Excel
        Task<byte[]> ExportarExcelAsync(
            string? search,
            int? proveedorId,
            string? material,
            string? densidad,
            string? color,
            bool puedeVerDatosNumericos);
    }
}
