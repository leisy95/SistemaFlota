using Microsoft.AspNetCore.Mvc;
using SistemaFlota.DTOs.Produccion.PlanosMecanicos.Perforadores;
using SistemaFlota.Services.Produccion.PlanosMecanicos.Perforadores;

namespace SistemaFlota.Controllers.Produccion.PlanosMecanicos.Perforaciones
{
    [Route("api/[controller]")]
    [ApiController]
    public class PerforadorController : ControllerBase
    {
        private readonly IPerforadorService _perforadorService;

        public PerforadorController(IPerforadorService perforadorService)
        {
            _perforadorService = perforadorService;
        }

        // GET: api/Perforador
        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            var perforadores = await _perforadorService.ObtenerAsync();

            return Ok(perforadores);
        }

        // GET: api/Perforador/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var perforador = await _perforadorService.ObtenerPorIdAsync(id);

            if (perforador == null)
                return NotFound(new
                {
                    mensaje = "El perforador no existe."
                });

            return Ok(perforador);
        }

        // POST: api/Perforador
        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] CrearPerforadorDto dto)
        {
            try
            {
                var perforador = await _perforadorService.CrearAsync(dto);

                return CreatedAtAction(
                    nameof(ObtenerPorId),
                    new { id = perforador.Id },
                    perforador
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // PUT: api/Perforador/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] ActualizarPerforadorDto dto)
        {
            try
            {
                await _perforadorService.ActualizarAsync(id, dto);

                return Ok(new
                {
                    mensaje = "Perforador actualizado correctamente."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // DELETE: api/Perforador/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _perforadorService.EliminarAsync(id);

                return Ok(new
                {
                    mensaje = "Perforador desactivado correctamente."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
        }
    }
}