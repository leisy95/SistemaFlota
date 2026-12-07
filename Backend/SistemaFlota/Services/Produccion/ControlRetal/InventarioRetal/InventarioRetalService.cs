using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.Produccion.ControlRetal.InventarioRetal;

namespace SistemaFlota.Services.Produccion.ControlRetal.InventarioRetal
{
    public class InventarioRetalService : IInventarioRetalService
    {
        private readonly AppDbContext _context;

        public InventarioRetalService(AppDbContext context)
        {
            _context = context;
        }

        // CONSULTAR INVENTARIO DE RETAL CON FILTROS Y PAGINACIÓN
        public async Task<InventarioRetalPaginadoDto> ObtenerInventarioAsync(
            ConsultarInventarioRetalDto filtros)
        {
            var query = _context.InventariosRetal.AsNoTracking();

            // FILTRO: Material
            if (!string.IsNullOrWhiteSpace(filtros.Material))
            {
                var material = filtros.Material.Trim();

                query = query.Where(x =>
                    x.Material.Contains(material));
            }

            // FILTRO: Densidad
            if (!string.IsNullOrWhiteSpace(filtros.Densidad))
            {
                var densidad = filtros.Densidad.Trim();

                query = query.Where(x =>
                    x.Densidad.Contains(densidad));
            }

            // FILTRO: Color
            if (!string.IsNullOrWhiteSpace(filtros.Color))
            {
                var color = filtros.Color.Trim();

                query = query.Where(x =>
                    x.Color.Contains(color));
            }

            // FILTRO: Estado
            if (!string.IsNullOrWhiteSpace(filtros.Estado))
            {
                var estado = filtros.Estado.Trim();

                query = query.Where(x =>
                    x.Estado == estado);
            }

            // TOTAL DE REGISTROS
            var totalRegistros = await query.CountAsync();

            // PAGINACIÓN
            var pagina = Math.Max(1, filtros.Pagina);
            var pageSize = Math.Clamp(filtros.PageSize, 1, 100);

            var totalPaginas = (int)Math.Ceiling(
                totalRegistros / (double)pageSize
            );

            // CONSULTAR REGISTROS
            var inventario = await query
                .OrderBy(x => x.Material)
                .ThenBy(x => x.Densidad)
                .ThenBy(x => x.Color)
                .Skip((pagina - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new InventarioRetalRespuestaDto
                {
                    Id = x.Id,
                    Material = x.Material,
                    Densidad = x.Densidad,
                    Color = x.Color,

                    TotalEntradasKg = x.TotalEntradasKg,
                    TotalSalidasKg = x.TotalSalidasKg,
                    StockActualKg = x.StockActualKg,

                    StockEnBultos = x.StockEnBultos,
                    Estado = x.Estado
                })
                .ToListAsync();

            // RESPUESTA PAGINADA
            return new InventarioRetalPaginadoDto
            {
                Datos = inventario,
                TotalRegistros = totalRegistros,
                Pagina = pagina,
                PageSize = pageSize,
                TotalPaginas = totalPaginas
            };
        }
    }
}
