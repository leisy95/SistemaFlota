using SistemaFlota.DTOs.Costos.Inventario.InventarioUnidades;
using SistemaFlota.DTOs.Costos.TrasladoUnidades;

namespace SistemaFlota.Services.Costos.Inventario.InventarioUnidades
{
    public interface IInventarioUnidadService
    {
        Task<ResultadoInventarioUnidadDto> ObtenerInventarioAsync(
            string? search,
            int? proveedorId,
            string? categoria,
            string? color,
            decimal? stockMinimo,
            decimal? stockMaximo,
            int page,
            int pageSize,
            bool puedeVerDatosNumericos);

        Task<List<ProveedorFiltroDto>> ObtenerProveedoresInventarioAsync();

        Task<List<string>> ObtenerCategoriasInventarioAsync();

        Task<byte[]> ExportarExcelAsync(
            string? search,
            int? proveedorId,
            string? categoria,
            string? color,
            bool puedeVerDatosNumericos);

        Task RegistrarSalidaAsync(RegistrarSalidaUnidadDto dto);

        Task<ResultadoMovimientosInventarioUnidadDto> ObtenerMovimientosAsync(
    FiltroMovimientosInventarioUnidadDto filtros);
    }
}