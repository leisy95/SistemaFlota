using SistemaFlota.DTOs.Produccion.ControlCrispeta.InvetariosCrispeta;

namespace SistemaFlota.Services.Produccion.ControlCrispeta.InventariosRetal
{
    public interface IInventarioCrispetaService
    {
        Task<InventarioCrispetaPaginadoDto> ObtenerInventarioAsync(
            ConsultarInventarioCrispetaDto filtros
        );

        Task<ResumenInventarioCrispetaDto> ObtenerResumenAsync(
            ConsultarInventarioCrispetaDto filtros
        );

        Task<FiltrosInventarioCrispetaDto> ObtenerFiltrosAsync();

        Task DescontarStockAsync(
            string material,
            string densidad,
            string color,
            decimal cantidadKg);
    }
}
