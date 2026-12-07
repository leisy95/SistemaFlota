using SistemaFlota.DTOs.Produccion.ControlRetal.InventarioRetal;

namespace SistemaFlota.Services.Produccion.ControlRetal.InventarioRetal.InventarioRetalPdf
{
    public interface IInventarioRetalPdfService
    {
        Task<byte[]> GenerarPdfAsync(
            ConsultarInventarioRetalDto filtros);
    }
}
