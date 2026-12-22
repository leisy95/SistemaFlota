using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFlota.DTOs.Produccion.PlanosMecanicos.Perforadores;
using SistemaFlota.Services.Produccion.PlanosMecanicos.Perforadores.DistribucionPerforadores;

namespace SistemaFlota.Controllers.Produccion.PlanosMecanicos.Perforaciones.DistribucionesPerforadores
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DistribucionPerforadoresController : ControllerBase
    {
        private readonly IDistribucionPerforadoresService _service;

        public DistribucionPerforadoresController(
            IDistribucionPerforadoresService service)
        {
            _service = service;
        }

        // OBTENER TODAS LAS DISTRIBUCIONES
        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            var distribuciones = await _service.ObtenerAsync();

            return Ok(distribuciones);
        }

        // OBTENER DISTRIBUCIÓN POR ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var distribucion = await _service.ObtenerPorIdAsync(id);

            if (distribucion == null)
                return NotFound(new
                {
                    mensaje = "No se encontró la distribución solicitada."
                });

            return Ok(distribucion);
        }

        // CREAR DISTRIBUCIÓN
        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] CrearDistribucionPerforadoresDto dto)
        {
            var distribucion = await _service.CrearAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = distribucion.Id },
                distribucion);
        }

        // ACTUALIZAR DISTRIBUCIÓN
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] CrearDistribucionPerforadoresDto dto)
        {
            var distribucion = await _service.ActualizarAsync(id, dto);

            if (distribucion == null)
                return NotFound(new
                {
                    mensaje = "No se encontró la distribución solicitada."
                });

            return Ok(distribucion);
        }

        // ELIMINAR DISTRIBUCIÓN
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _service.EliminarAsync(id);

            if (!eliminado)
                return NotFound(new
                {
                    mensaje = "No se encontró la distribución solicitada."
                });

            return Ok(new
            {
                mensaje = "Distribución eliminada correctamente."
            });
        }
    }
}
