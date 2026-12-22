using SistemaFlota.DTOs.Produccion.ControlRetal.MovimientoRetal;

namespace SistemaFlota.Services.Produccion.ControlRetal.MovimentoRetal
{
    public interface IMovimientoRetalService
    {
        Task<MovimientoRetalRespuestaDto> RegistrarMovimientoAsync(
            RegistrarMovimientoRetalDto dto
        );

        Task<MovimientoRetalPaginadoDto> ObtenerMovimientosAsync(
            ConsultarMovimientosRetalDto filtros);

        // Para otros procesos

        Task<MovimientoRetalRespuestaDto> RegistrarMovimientoManualAsync(
            RegistrarMovimientoManualRetalDto dto);

    }
}
