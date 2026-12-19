using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFlota.Authorization;
using SistemaFlota.DTOs.Produccion.ControlCrispeta.InvetariosCrispeta;
using SistemaFlota.Services.Produccion.ControlCrispeta.InventariosRetal;

namespace SistemaFlota.Controllers.Produccion.ControlCrispeta.InventariosCrispeta
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InventarioCrispetaController : ControllerBase
    {
        private readonly IInventarioCrispetaService _service;

        public InventarioCrispetaController(
            IInventarioCrispetaService service)
        {
            _service = service;
        }

        // CONSULTAR INVENTARIO CON FILTROS Y PAGINACIÓN
        [HttpGet]
        [Permiso("inventario-crispeta", "ver")]
        public async Task<ActionResult<InventarioCrispetaPaginadoDto>>
            ObtenerInventario([FromQuery] ConsultarInventarioCrispetaDto filtros)
        {
            try
            {
                var respuesta = await _service.ObtenerInventarioAsync(filtros);

                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al consultar el inventario de Crispeta.",
                    detalle = ex.Message
                });
            }
        }

        // OBTENER RESUMEN PARA LAS CARDS
        [HttpGet("resumen")]
        [Permiso("inventario-crispeta", "ver")]
        public async Task<ActionResult<ResumenInventarioCrispetaDto>>
            ObtenerResumen([FromQuery] ConsultarInventarioCrispetaDto filtros)
        {
            try
            {
                var respuesta = await _service.ObtenerResumenAsync(filtros);

                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al consultar el resumen del inventario de Crispeta.",
                    detalle = ex.Message
                });
            }
        }

        // OBTENER OPCIONES PARA LOS FILTROS
        [HttpGet("filtros")]
        [Permiso("inventario-crispeta", "ver")]
        public async Task<ActionResult<FiltrosInventarioCrispetaDto>>
            ObtenerFiltros()
        {
            try
            {
                var respuesta = await _service.ObtenerFiltrosAsync();

                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener los filtros del inventario de Crispeta.",
                    detalle = ex.Message
                });
            }
        }
    }
}
