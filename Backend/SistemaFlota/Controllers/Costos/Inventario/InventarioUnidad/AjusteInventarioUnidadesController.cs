using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFlota.DTOs.Costos.Inventario.InventarioUnidades;
using SistemaFlota.Services.Costos.Inventario.InventarioUnidades.AjustesInventariosUnidades;

namespace SistemaFlota.Controllers.Costos.Inventario.InventarioUnidad
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AjusteInventarioUnidadesController : ControllerBase
    {
        private readonly IAjusteInventarioUnidades _service;

        public AjusteInventarioUnidadesController(IAjusteInventarioUnidades service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] CrearAjusteInventarioUnidadDto dto)
        {
            try
            {
                var resultado = await _service.CrearAsync(dto);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("inventario/{inventarioUnidadId}")]
        public async Task<IActionResult> ObtenerInventario(int inventarioUnidadId)
        {
            try
            {
                var resultado = await _service.ObtenerInventarioAsync(inventarioUnidadId);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("historial/{inventarioUnidadId}")]
        public async Task<IActionResult> ObtenerHistorial(int inventarioUnidadId)
        {
            try
            {
                var resultado = await _service.ObtenerHistorialAsync(inventarioUnidadId);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}

