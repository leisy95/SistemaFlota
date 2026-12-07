using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFlota.DTOs.Produccion.ControlRetal.InventarioRetal;
using SistemaFlota.Services.Produccion.ControlRetal.InventarioRetal;
using SistemaFlota.Services.Produccion.ControlRetal.InventarioRetal.InventarioRetalPdf;

namespace SistemaFlota.Controllers.Produccion.ControlRetal.InventarioRetal
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventarioRetalController : ControllerBase
    {
        private readonly IInventarioRetalService _service;
        private readonly IInventarioRetalPdfService _pdfService;

        public InventarioRetalController(
            IInventarioRetalService service,
            IInventarioRetalPdfService pdfService)
        {
            _service = service;
            _pdfService = pdfService;
        }

        // CONSULTAR INVENTARIO
        [HttpGet]
        public async Task<IActionResult> ObtenerInventario(
            [FromQuery] ConsultarInventarioRetalDto filtros)
        {
            var resultado = await _service.ObtenerInventarioAsync(filtros);
            return Ok(resultado);
        }

        // EXPORTAR INVENTARIO A PDF
        [HttpGet("pdf")]
        public async Task<IActionResult> GenerarPdf(
            [FromQuery] ConsultarInventarioRetalDto filtros)
        {
            var pdf = await _pdfService.GenerarPdfAsync(filtros);

            return File(
                pdf,
                "application/pdf",
                $"InventarioRetal_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
    }
}