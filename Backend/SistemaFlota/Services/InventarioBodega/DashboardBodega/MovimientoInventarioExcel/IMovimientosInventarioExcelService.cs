using SistemaFlota.DTOs.InventarioBodega.DashboardBodega;

namespace SistemaFlota.Services.InventarioBodega.DashboardBodega.MovimientoInventarioExcel
{
    public interface IMovimientosInventarioExcelService
    {
        Task<byte[]> ExportarExcelAsync(
            MovimientoInventarioFiltroDto filtros);
    }
}
