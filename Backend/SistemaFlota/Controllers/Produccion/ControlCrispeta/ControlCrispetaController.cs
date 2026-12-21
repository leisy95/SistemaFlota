using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFlota.Authorization;
using SistemaFlota.DTOs.Produccion.ControlCrispeta;
using SistemaFlota.Services.Produccion.ControlCrispeta;

namespace SistemaFlota.Controllers.Produccion.ControlCrispeta
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ControlCrispetaController : ControllerBase
    {
        private readonly IControlCrispetaService _service;

        public ControlCrispetaController(IControlCrispetaService service)
        {
            _service = service;
        }

        // CONSULTAR INVENTARIO DISPONIBLE
        [HttpGet("inventario-disponible")]
        [Permiso("control-crispetas", "ver")]
        public async Task<IActionResult> ObtenerInventarioDisponible()
        {
            var resultado = await _service.ObtenerInventarioDisponibleAsync();

            return Ok(resultado);
        }

        // REGISTRAR CRISPETA
        [HttpPost("registrar")]
        [Permiso("control-crispetas", "crear")]
        public async Task<IActionResult> RegistrarCrispeta(
            [FromBody] RegistrarCrispetaDto dto)
        {
            try
            {
                await _service.RegistrarCrispetaAsync(dto);

                return Ok(new
                {
                    mensaje = "Registro de Crispeta realizado correctamente."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }

        // CONSULTAR REGISTROS
        [HttpGet("registros")]
        [Permiso("control-crispetas", "ver")]
        public async Task<IActionResult> ObtenerRegistros()
        {
            var resultado = await _service.ObtenerRegistrosAsync();

            return Ok(resultado);
        }
    }
}
