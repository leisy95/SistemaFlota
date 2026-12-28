using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFlota.Authorization;
using SistemaFlota.DTOs.Produccion.PlanosMecanicos;
using SistemaFlota.Services.Produccion.PlanosMecanicos;

namespace SistemaFlota.Controllers.Produccion.PlanosMecanicos
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PlanoMecanicoController : ControllerBase
    {
        private readonly IPlanoMecanicoService _service;

        public PlanoMecanicoController(IPlanoMecanicoService service)
        {
            _service = service;
        }

        // BUSCAR REFERENCIAS KASOFT PARA AUTOCOMPLETADO

        [HttpGet("referencias/buscar")]
        [Permiso("planos_mecanicos", "ver")]
        public async Task<IActionResult> BuscarReferencias(
            [FromQuery] string? prefijo)
        {
            var resultado = await _service.BuscarReferenciasAsync(prefijo);

            return Ok(resultado);
        }

        // OBTENER ORDEN DE PRODUCCIÓN POR REFERENCIA

        [HttpGet("referencia/{referencia}")]
        [Permiso("planos_mecanicos", "ver")]
        public async Task<IActionResult> ObtenerPorReferencia(string referencia)
        {
            if (string.IsNullOrWhiteSpace(referencia))
            {
                return BadRequest(new
                {
                    mensaje = "La referencia es obligatoria."
                });
            }

            var resultado = await _service.ObtenerPorReferenciaAsync(referencia);

            if (resultado == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró una orden de producción para esta referencia."
                });
            }

            return Ok(resultado);
        }

        // CREAR PLANO MECÁNICO

        [HttpPost]
        [Permiso("planos_mecanicos", "crear")]
        public async Task<IActionResult> Crear(
            [FromBody] CrearPlanoMecanicoDto dto)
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

        // OBTENER PLANO POR ID

        [HttpGet("{id}")]
        [Permiso("planos_mecanicos", "ver")]
        public async Task<IActionResult> Obtener(int id)
        {
            var resultado = await _service.ObtenerPorIdAsync(id);

            if (resultado == null)
            {
                return NotFound(new
                {
                    mensaje = "Plano mecánico no encontrado."
                });
            }

            return Ok(resultado);
        }

        // LISTAR PLANOS CON FILTROS Y PAGINACIÓN

        [HttpGet]
        [Permiso("planos_mecanicos", "ver")]
        public async Task<IActionResult> ObtenerTodos(
            [FromQuery] string? search,
            [FromQuery] string? estado,
            [FromQuery] string? cliente,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanoPagina = 10)
        {
            var resultado = await _service.ObtenerAsync(
                search,
                estado,
                cliente,
                pagina,
                tamanoPagina
            );

            return Ok(resultado);
        }

        // ACTUALIZAR PLANO

        [HttpPut("{id}")]
        [Permiso("planos_mecanicos", "editar")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] ActualizarPlanoMecanicoDto dto)
        {
            try
            {
                var resultado = await _service.ActualizarAsync(id, dto);

                return Ok(new
                {
                    mensaje = "Plano mecánico actualizado correctamente.",
                    resultado
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // CREAR NUEVA VERSIÓN

        [HttpPost("{id}/version")]
        [Permiso("planos_mecanicos", "crear")]
        public async Task<IActionResult> CrearVersion(int id)
        {
            try
            {
                var resultado = await _service.CrearVersionAsync(id);

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // LIBERAR PLANO

        [HttpPut("{id}/liberar")]
        [Permiso("planos_mecanicos", "editar")]
        public async Task<IActionResult> Liberar(int id)
        {
            try
            {
                var resultado = await _service.LiberarAsync(id);

                return Ok(new
                {
                    mensaje = "Plano mecánico liberado correctamente.",
                    resultado
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // CONSULTAR PLANO POR ORDEN DE PRODUCCIÓN
        [HttpGet("orden/{numeroOrden:int}")]
        [Permiso("planos_mecanicos", "ver")]
        public async Task<IActionResult> ObtenerPlanoPorOrden(int numeroOrden)
        {
            if (numeroOrden <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "El número de orden no es válido."
                });
            }

            var resultado = await _service.ObtenerPlanoPorOrdenAsync(numeroOrden);

            if (resultado == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró la orden o no existe un plano liberado para su referencia."
                });
            }

            return Ok(resultado);
        }

        // CONSULTAR PLANO POR PALABRA CLAVE
        [HttpGet("palabra-clave/{palabraClave}")]
        [Permiso("planos_mecanicos", "ver")]
        public async Task<IActionResult> ObtenerPorPalabraClave(string palabraClave)
        {
            if (string.IsNullOrWhiteSpace(palabraClave))
            {
                return BadRequest(new
                {
                    mensaje = "La palabra clave es obligatoria."
                });
            }

            var resultado = await _service.ObtenerPorPalabraClaveAsync(palabraClave);

            if (resultado == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró un plano liberado con esa palabra clave."
                });
            }

            return Ok(resultado);
        }

        // ELIMINAR PLANO

        [HttpDelete("{id}")]
        [Permiso("planos_mecanicos", "eliminar")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var resultado = await _service.EliminarAsync(id);

                return Ok(new
                {
                    mensaje = "Plano mecánico desactivado correctamente.",
                    resultado
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
