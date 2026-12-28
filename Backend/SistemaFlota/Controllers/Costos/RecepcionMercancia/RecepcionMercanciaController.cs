using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFlota.Authorization;
using SistemaFlota.DTOs.Costos.RecepcionMercancia;
using SistemaFlota.Services.Costos.RecepcionMercancia;
using SistemaFlota.Services.ImpresionEtiquetas;
using SistemaFlota.Services.Pdf.RecepcionMercancia;

namespace SistemaFlota.Controllers.Costos.RecepcionMercancia
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RecepcionMercanciaController : ControllerBase
    {
        private readonly IRecepcionMercanciaService _service;
        private readonly IEtiquetasPdfService _etiquetasPdfService;
        private readonly IRecepcionMercanciaPdfService _recepcionMercanciaPdfService;

        public RecepcionMercanciaController(
            IRecepcionMercanciaService service,
            IEtiquetasPdfService etiquetasPdfService,
            IRecepcionMercanciaPdfService recepcionMercanciaPdfService)
        {
            _service = service;
            _etiquetasPdfService = etiquetasPdfService;
            _recepcionMercanciaPdfService = recepcionMercanciaPdfService;
        }

        // Listar Recepciones
        [HttpGet]
        [Permiso("recepcion-mercancia", "ver")]
        public async Task<IActionResult> Obtener(
            [FromQuery] string? search,
            [FromQuery] DateTime? fechaInicio,
            [FromQuery] DateTime? fechaFin,
            [FromQuery] int? proveedorId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var resultado = await _service.ObtenerAsync(
                search,
                fechaInicio,
                fechaFin,
                proveedorId,
                page,
                pageSize);

            return Ok(resultado);
        }

        // Obtener recepcion por ID
        [HttpGet("{id:int}")]
        [Permiso("recepcion-mercancia", "ver")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var recepcion = await _service.ObtenerPorIdAsync(id);

            if (recepcion == null)
                return NotFound();

            return Ok(recepcion);
        }

        // Formulario de recepcion
        [HttpGet("formulario/{ordenCompraId:int}")]
        [Permiso("recepcion-mercancia", "ver")]
        public async Task<IActionResult> ObtenerFormulario(int ordenCompraId)
        {
            try
            {
                var formulario = await _service.ObtenerFormularioAsync(ordenCompraId);

                if (formulario == null)
                    return NotFound();

                return Ok(formulario);
            }
            catch (Exception ex)
            {
                return Conflict(new
                {
                    mensaje = ex.Message
                });
            }
        }

        // Ver PDF de recepción
        [HttpGet("{id:int}/pdf")]
        [Permiso("recepcion-mercancia", "ver")]
        public async Task<IActionResult> ObtenerPdf(int id)
        {
            try
            {
                var pdf = await _recepcionMercanciaPdfService.GenerarPdfAsync(id);

                return File(
                    pdf,
                    "application/pdf",
                    $"Recepcion_{id}.pdf");
            }
            catch (Exception ex)
            {
                return NotFound(new
                {
                    mensaje = ex.Message
                });
            }
        }

        // Imprimir etiquetas
        [HttpGet("{id:int}/etiquetas")]
        [Permiso("recepcion-mercancia", "ver")]
        public async Task<IActionResult> ImprimirEtiquetas(
            int id,
            [FromQuery] int numeroEntrega)
        {
            var pdf = await _etiquetasPdfService.GenerarAsync(
                id);

            return File(
                pdf,
                "application/pdf",
                $"Etiquetas_{id}_Entrega_{numeroEntrega}.pdf");
        }

        // Reimprimir todas las etiquetas de una recepción
        [HttpGet("{id:int}/etiquetas/todas")]
        [Permiso("recepcion-mercancia", "ver")]
        public async Task<IActionResult> ImprimirTodasLasEtiquetas(int id)
        {
            try
            {
                var recepcion = await _service.ObtenerPorIdAsync(id);

                if (recepcion == null)
                {
                    return NotFound(new
                    {
                        mensaje = "La recepción no existe."
                    });
                }

                // Aquí validaremos que la recepción esté confirmada.

                var pdf = await _etiquetasPdfService.GenerarTodasAsync(id);

                return File(
                    pdf,
                    "application/pdf",
                    $"Etiquetas_Completas_{id}.pdf");
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    mensaje = ex.Message
                });
            }
        }

        // Crear recepcion
        [HttpPost]
        [Permiso("recepcion-mercancia", "crear")]
        public async Task<IActionResult> Crear([FromBody] CrearRecepcionMercanciaDto dto)
        {
            try
            {
                var recepcion = await _service.CrearAsync(dto);

                return Ok(recepcion);
            }
            catch (Exception ex)
            {
                return Conflict(new
                {
                    mensaje = ex.Message
                });
            }
        }

        // Confirmar recepcion de mercancia
        [HttpPut("{id}/confirmar")]
        [Permiso("recepcion-mercancia", "editar")]
        public async Task<IActionResult> ConfirmarRecepcion(int id)
        {
            await _service.ConfirmarRecepcionAsync(id);

            return Ok(new
            {
                mensaje = "Recepción confirmada correctamente."
            });
        }

        // Confirmar parcialmente y cerrar orden de compra
        [HttpPut("{id:int}/confirmar-parcialmente")]
        [Permiso("recepcion-mercancia", "editar")]
        public async Task<IActionResult> ConfirmarParcialmente(
            int id,
            [FromBody] ConfirmarParcialmenteDto dto)
        {
            try
            {
                await _service.ConfirmarParcialmenteAsync(id, dto.Motivo);

                return Ok(new
                {
                    mensaje = "Recepción confirmada parcialmente y orden cerrada correctamente."
                });
            }
            catch (Exception ex)
            {
                return Conflict(new
                {
                    mensaje = ex.Message
                });
            }
        }

        // Actualizar Recepcion
        [HttpPut("{id:int}")]
        [Permiso("recepcion-mercancia", "editar")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] ActualizarRecepcionMercanciaDto dto)
        {
            var actualizado = await _service.ActualizarAsync(id, dto);

            if (!actualizado)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Permiso("recepcion-mercancia", "eliminar")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _service.EliminarAsync(id);

            if (!eliminado)
                return NotFound();

            return NoContent();
        }

        // Filtro de recepcion
        [HttpGet("filtros")]
        [Permiso("recepcion-mercancia", "ver")]
        public async Task<IActionResult> ObtenerFiltros()
        {
            var filtros = await _service.ObtenerFiltrosAsync();

            return Ok(filtros);
        }
    }
}