using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFlota.Authorization;
using SistemaFlota.DTOs.Costos.Inventario.InventarioKg.CortesInventario;
using SistemaFlota.Services.Costos.Inventario.InventarioKg.CortesInventario;

namespace SistemaFlota.Controllers.Costos.Inventario.InventarioKg.CortesInventario
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CorteInventarioController : ControllerBase
    {
        private readonly ICorteInventarioService _service;
        private readonly ICorteInventarioPdfService _pdfService;
        public CorteInventarioController(
            ICorteInventarioService service,
            ICorteInventarioPdfService pdfService
            )
        {
            _service = service;
            _pdfService = pdfService;
        }

        // Consultar corte actual
        [HttpGet]
        [Permiso("inventario", "ver")]
        public async Task<ActionResult<List<CorteInventarioDto>>> ObtenerCorte()
        {
            var resultado = await _service.ObtenerCorteAsync();

            return Ok(resultado);
        }

        // Guardar Corte
        [HttpPost]
        [Permiso("inventario", "editar")]
        public async Task<IActionResult> GuardarCorte([FromBody] CrearCorteInventarioDto dto)
        {
            try
            {
                await _service.GuardarCorteAsync(dto);
                return Ok(new { mensaje = "Corte de inventario guardado correctamente" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Ocurrió un error al guardar el corte de inventario." });
            }
        }

        // Historial
        [HttpGet("historial")]
        [Permiso("inventario", "ver")]
        public async Task<ActionResult<List<HistorialCorteInventarioDto>>> ObtenerHistorial()
        {
            var resultado = await _service.ObtenerHistorialAsync();
            return Ok(resultado);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HistorialCorteDetalleDto>> ObtenerDetalle(int id)
        {
            var resultado = await _service.ObtenerDetalleAsync(id);

            if (resultado == null)
                return NotFound();

            return Ok(resultado);
        }

        // Imprimir PDF con filtros
        [HttpGet("pdf")]
        [Permiso("inventario", "ver")]
        public async Task<IActionResult> GenerarPdf(
            [FromQuery] string? material,
            [FromQuery] string? proveedor)
        {
            try
            {
                var pdf = await _pdfService.GenerarPdfAsync(
                    material,
                    proveedor
                );

                return File(
                    pdf,
                    "application/pdf",
                    $"CorteInventario-{DateTime.Now:yyyy-MM-dd}.pdf"
                );
            }
            catch (Exception ex)
            {
                // Registrar el error para facilitar el diagnóstico
                Console.Error.WriteLine(
                    $"Error al generar el PDF del corte de inventario: {ex}"
                );

                return StatusCode(500, new
                {
                    mensaje = "No fue posible generar el PDF del corte de inventario."
                });
            }
        }


        // Filtros
        [HttpGet("filtros")]
        [Permiso("inventario", "ver")]
        public async Task<ActionResult<FiltrosCorteInventarioDto>> ObtenerFiltros()
        {
            var resultado = await _service.ObtenerFiltrosAsync();
            return Ok(resultado);
        }
    }
}
