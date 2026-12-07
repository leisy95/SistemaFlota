using SistemaFlota.DTOs.Produccion.ControlRetal.MovimientoRetal;

namespace SistemaFlota.Services.Produccion.ControlRetal.MovimentoRetal.MovimientosRetalPdf
{
    public interface IMovimientoRetalPdfService
    {
        Task<byte[]> GenerarPdfAsync(ConsultarMovimientosRetalDto filtros);
    }
}
