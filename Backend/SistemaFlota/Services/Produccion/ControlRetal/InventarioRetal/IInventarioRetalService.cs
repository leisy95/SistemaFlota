using SistemaFlota.DTOs.Produccion.ControlRetal.InventarioRetal;

namespace SistemaFlota.Services.Produccion.ControlRetal.InventarioRetal
{
    public interface IInventarioRetalService
    {
        Task<InventarioRetalPaginadoDto> ObtenerInventarioAsync(
            ConsultarInventarioRetalDto filtros
        );

        Task<ResumenInventarioRetalDto> ObtenerResumenAsync(
            ConsultarInventarioRetalDto filtros);

        Task<FiltrosInventarioRetalDto> ObtenerFiltrosAsync();
    }
}
