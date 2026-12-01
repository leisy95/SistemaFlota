
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFlota.DTOs.Produccion.ControlRetal.MovimientoRetal;
using SistemaFlota.Services.Produccion.ControlRetal.MovimentoRetal;

namespace SistemaFlota.Controllers.Produccion.ControlRetal.MovimientoRetal
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MovimientoRetalController : ControllerBase
    {
        private readonly IMovimientoRetalService _service;

        public MovimientoRetalController(
            IMovimientoRetalService service)
        {
            _service = service;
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
                return Unauthorized(new
                {
                    mensaje = ex.Message
                });
            }
            catch (Exception ex)
            {
                // Registrar el detalle en logs del servidor.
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
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al consultar los movimientos de retal."
                });
            }
        }
    }
}
