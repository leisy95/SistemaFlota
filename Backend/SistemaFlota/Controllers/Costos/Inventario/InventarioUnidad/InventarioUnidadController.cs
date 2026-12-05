
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaFlota.Authorization;
using SistemaFlota.DTOs.Costos.TrasladoUnidades;
using SistemaFlota.Services.Costos.Inventario.InventarioUnidades;

namespace SistemaFlota.Controllers.Costos.Inventario.InventarioUnidad
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventarioUnidadController : ControllerBase
    {
        private readonly IInventarioUnidadService _inventarioUnidadService;
        private readonly AppDbContext _context;

        public InventarioUnidadController(
            IInventarioUnidadService inventarioUnidadService,
            AppDbContext context)
        {
            _inventarioUnidadService = inventarioUnidadService;
            _context = context;
        }

        // VALIDAR PERMISO PARA VER DATOS NUMÉRICOS

        private async Task<bool> PuedeVerDatosNumericosAsync()
        {
            var username = User.Identity?.Name;

            if (string.IsNullOrWhiteSpace(username))
                return false;

            return await _context.UsuarioPermisos
                .AnyAsync(p =>
                    p.Usuario != null &&
                    p.Usuario.Username == username &&
                    p.Modulo == "inventario" &&
                    p.PuedeVerDatosNumericos);
        }

        // OBTENER INVENTARIO UND

        [HttpGet]
        [Permiso("inventario", "ver")]
        public async Task<IActionResult> Obtener(
            string? search,
            int? proveedorId,
            string? categoria,
            string? color,
            decimal? stockMinimo,
            decimal? stockMaximo,
            int page = 1,
            int pageSize = 20)
        {
            if (stockMinimo.HasValue &&
                stockMaximo.HasValue &&
                stockMinimo.Value > stockMaximo.Value)
            {
                return BadRequest(new
                {
                    mensaje = "El stock mínimo no puede ser mayor que el stock máximo."
                });
            }

            var puedeVerDatosNumericos =
                await PuedeVerDatosNumericosAsync();

            var inventario = await _inventarioUnidadService.ObtenerInventarioAsync(
                search,
                proveedorId,
                categoria,
                color,
                stockMinimo,
                stockMaximo,
                page,
                pageSize,
                puedeVerDatosNumericos);

            return Ok(inventario);
        }

        // OBTENER PROVEEDORES

        [HttpGet("proveedores")]
        [Permiso("inventario", "ver")]
        public async Task<IActionResult> ObtenerProveedores()
        {
            var proveedores = await _inventarioUnidadService
                .ObtenerProveedoresInventarioAsync();

            return Ok(proveedores);
        }

        // OBTENER CATEGORÍAS

        [HttpGet("categorias")]
        [Permiso("inventario", "ver")]
        public async Task<IActionResult> ObtenerCategorias()
        {
            var categorias = await _inventarioUnidadService
                .ObtenerCategoriasInventarioAsync();

            return Ok(categorias);
        }

        // EXPORTAR INVENTARIO UND A EXCEL

        [HttpGet("excel")]
        [Permiso("inventario", "ver")]
        public async Task<IActionResult> ExportarExcel(
            string? search,
            int? proveedorId,
            string? categoria,
            string? color)
        {
            var puedeVerDatosNumericos =
                await PuedeVerDatosNumericosAsync();

            var archivo = await _inventarioUnidadService.ExportarExcelAsync(
                search,
                proveedorId,
                categoria,
                color,
                puedeVerDatosNumericos);

            return File(
                archivo,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Inventario_UND_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        // REGISTRAR SALIDA DE INVENTARIO UND

        [HttpPost("registrar-salida")]
        [Permiso("inventario", "editar")]
        public async Task<IActionResult> RegistrarSalida(
            [FromBody] RegistrarSalidaUnidadDto dto)
        {
            try
            {
                await _inventarioUnidadService.RegistrarSalidaAsync(dto);

                return Ok(new
                {
                    mensaje = "Salida de inventario registrada correctamente."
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

        // CONSULTAR MOVIMIENTOS DE INVENTARIO UND

        [HttpGet("movimientos")]
        [Permiso("inventario", "ver")]
        public async Task<IActionResult> ObtenerMovimientos(
            [FromQuery] FiltroMovimientosInventarioUnidadDto filtros)
        {
            var movimientos = await _inventarioUnidadService
                .ObtenerMovimientosAsync(filtros);

            return Ok(movimientos);
        }
    }
}
