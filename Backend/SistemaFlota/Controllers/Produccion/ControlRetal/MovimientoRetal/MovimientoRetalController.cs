using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFlota.Authorization;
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

        // REGISTRAR MOVIMIENTO
        [HttpPost]
        [Permiso("listar-retal", "crear")]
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

        // CONSULTAR MOVIMIENTOS
        [HttpGet]
        [Permiso("listar-retal", "ver")]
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

        // EXPORTAR PDF
        [HttpGet("exportar-pdf")]
        [Permiso("listar-retal", "ver")]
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


        [HttpPost("manual")]
        [Permiso("listar-retal", "crear")]
        public async Task<IActionResult> RegistrarMovimientoManual(
            [FromBody] RegistrarMovimientoManualRetalDto dto)
        {
            try
            {
                var resultado =
                    await _service.RegistrarMovimientoManualAsync(dto);

                return Ok(resultado);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
            catch (Exception ex)
            {
                // Registrar el error para diagnóstico.
                Console.WriteLine(
                    $"Error al registrar movimiento manual: {ex}");

                return StatusCode(500, new
                {
                    mensaje = "Error al registrar el movimiento manual de retal."
                });
            }
        }
    }
}