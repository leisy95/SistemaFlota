using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFlota.DTOs.Produccion.ControlRetal.InventarioRetal;
using SistemaFlota.Services.Produccion.ControlRetal.InventarioRetal;

namespace SistemaFlota.Controllers.Produccion.ControlRetal.InventarioRetal
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventarioRetalController : ControllerBase
    {
        private readonly IInventarioRetalService _service;

        public InventarioRetalController(IInventarioRetalService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerInventario(
            [FromQuery] ConsultarInventarioRetalDto filtros)
        {
            var resultado = await _service.ObtenerInventarioAsync(filtros);
            return Ok(resultado);
        }
    }
}
