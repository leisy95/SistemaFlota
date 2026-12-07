using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFlota.DTOs.Produccion.ControlRetal.MovimientoRetal;
using SistemaFlota.Services.Produccion.ControlRetal.MovimentoRetal;
using SistemaFlota.Services.Produccion.ControlRetal.MovimentoRetal.MovimientosRetalPdf;

namespace SistemaFlota.Controllers.Produccion.ControlRetal.MovimientoRetal
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MovimientoRetalController : ControllerBase
    {
        private readonly IMovimientoRetalService _service;
        private readonly IMovimientoRetalPdfService _pdfService;

        public MovimientoRetalController(
            IMovimientoRetalService service,
            IMovimientoRetalPdfService pdfService)
        {
            _service = service;
            _pdfService = pdfService;
        }

        // POST: api/MovimientoRetal
        [HttpPost]
        public async Task<IActionResult> RegistrarMovimiento(
            [FromBody] RegistrarMovimientoRetalDto dto)
        {
            try
            {
                var resultado = await _service.RegistrarMovimientoAsync(dto);

                return CreatedAtAction(
                    nameof(ObtenerMovimientos),
                    new
                    {
                        numeroOrden = resultado.NumeroOrden,
                        pagina = 1,
                        pageSize = 10
                    },
                    resultado
                );
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al registrar el movimiento de retal."
                });
            }
        }

        // GET: api/MovimientoRetal
        [HttpGet]
        public async Task<IActionResult> ObtenerMovimientos(
            [FromQuery] ConsultarMovimientosRetalDto filtros)
        {
            try
            {
                var resultado = await _service.ObtenerMovimientosAsync(filtros);

                return Ok(resultado);
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al consultar los movimientos de retal."
                });
            }
        }

        // GET: api/MovimientoRetal/exportar-pdf
        [HttpGet("exportar-pdf")]
        public async Task<IActionResult> ExportarPdf(
            [FromQuery] ConsultarMovimientosRetalDto filtros)
        {
            try
            {
                var pdf = await _pdfService.GenerarPdfAsync(filtros);

                return File(
                    pdf,
                    "application/pdf",
                    $"Movimientos_Retal_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                );
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al generar el PDF de movimientos de retal."
                });
            }
        }
    }
}