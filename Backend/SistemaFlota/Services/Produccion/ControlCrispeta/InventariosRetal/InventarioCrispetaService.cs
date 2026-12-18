using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.Produccion.ControlCrispeta.InvetariosCrispeta;

namespace SistemaFlota.Services.Produccion.ControlCrispeta.InventariosRetal
{
    public class InventarioCrispetaService : IInventarioCrispetaService
    {
        private readonly AppDbContext _context;

        public InventarioCrispetaService(AppDbContext context)
        {
            _context = context;
        }

        // CONSULTAR INVENTARIO CON FILTROS Y PAGINACIÓN
        public async Task<InventarioCrispetaPaginadoDto> ObtenerInventarioAsync(
            ConsultarInventarioCrispetaDto filtros)
        {
            var query = _context.InventariosCripeta.AsNoTracking();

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
                .Select(x => new InventarioCrispetaRespuestaDto
                {
                    Id = x.Id,
                    Material = x.Material,
                    Densidad = x.Densidad,
                    Color = x.Color,

                    TotalEntradasKg = x.TotalEntradasKg,
                    TotalSalidasKg = x.TotalSalidasKg,
                    StockActualKg = x.StockActualKg,

                    Estado = x.Estado
                })
                .ToListAsync();

            // RESPUESTA PAGINADA
            return new InventarioCrispetaPaginadoDto
            {
                Datos = inventario,
                TotalRegistros = totalRegistros,
                Pagina = pagina,
                PageSize = pageSize,
                TotalPaginas = totalPaginas
            };
        }

        // RESUMEN PARA LAS CARDS
        public async Task<ResumenInventarioCrispetaDto> ObtenerResumenAsync(
            ConsultarInventarioCrispetaDto filtros)
        {
            var query = _context.InventariosCripeta.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filtros.Material))
            {
                var material = filtros.Material.Trim();

                query = query.Where(x =>
                    x.Material.Contains(material));
            }

            if (!string.IsNullOrWhiteSpace(filtros.Densidad))
            {
                var densidad = filtros.Densidad.Trim();

                query = query.Where(x =>
                    x.Densidad.Contains(densidad));
            }

            if (!string.IsNullOrWhiteSpace(filtros.Color))
            {
                var color = filtros.Color.Trim();

                query = query.Where(x =>
                    x.Color.Contains(color));
            }

            if (!string.IsNullOrWhiteSpace(filtros.Estado))
            {
                var estado = filtros.Estado.Trim();

                query = query.Where(x =>
                    x.Estado == estado);
            }

            var resumen = await query
                .GroupBy(x => 1)
                .Select(g => new ResumenInventarioCrispetaDto
                {
                    TotalReferencias = g.Count(),

                    TotalEntradasKg = g.Sum(x => x.TotalEntradasKg),

                    TotalSalidasKg = g.Sum(x => x.TotalSalidasKg),

                    StockActualKg = g.Sum(x => x.StockActualKg),

                    Optimos = g.Count(x => x.Estado == "OPTIMO"),

                    Criticos = g.Count(x => x.Estado == "CRITICO"),

                    SinStock = g.Count(x => x.Estado == "SIN STOCK")
                })
                .FirstOrDefaultAsync();

            return resumen ?? new ResumenInventarioCrispetaDto();
        }

        // OBTENER OPCIONES PARA LOS FILTROS
        public async Task<FiltrosInventarioCrispetaDto> ObtenerFiltrosAsync()
        {
            var query = _context.InventariosCripeta.AsNoTracking();

            var materiales = await query
                .Where(x => !string.IsNullOrEmpty(x.Material))
                .Select(x => x.Material)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            var densidades = await query
                .Where(x => !string.IsNullOrEmpty(x.Densidad))
                .Select(x => x.Densidad)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            var colores = await query
                .Where(x => !string.IsNullOrEmpty(x.Color))
                .Select(x => x.Color)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            var estados = await query
                .Where(x => !string.IsNullOrEmpty(x.Estado))
                .Select(x => x.Estado)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            return new FiltrosInventarioCrispetaDto
            {
                Materiales = materiales,
                Densidades = densidades,
                Colores = colores,
                Estados = estados
            };
        }
        public async Task DescontarStockAsync(
            string material,
            string densidad,
            string color,
            decimal cantidadKg)
        {
            if (cantidadKg <= 0)
                throw new InvalidOperationException(
                    "La cantidad a descontar debe ser mayor a cero.");

            static string Normalizar(string texto)
            {
                return texto
                    .Trim()
                    .ToUpperInvariant()
                    .Replace("-", "")
                    .Replace("_", "")
                    .Replace(" ", "");
            }

            var materialNormalizado = Normalizar(material);
            var densidadNormalizada = Normalizar(densidad);
            var colorNormalizado = Normalizar(color);

            var procedencias = new[]
                    {
                "POSTINDUSTRIAL",
                "POSCONSUMO",
                "ORIGINAL",
                "TORTA"
            };

            var procedencia = procedencias.FirstOrDefault(p =>
                materialNormalizado.EndsWith(p));

            if (procedencia == null)
                throw new InvalidOperationException(
                    $"No fue posible identificar la procedencia del material '{material}'.");

            // BUSCAR Y BLOQUEAR EL INVENTARIO
            var inventariosBloqueados = await _context.InventariosCripeta
                .FromSqlInterpolated($@"
            SELECT *
            FROM inventario_cripeta
            WHERE UPPER(REPLACE(REPLACE(REPLACE(Material, '-', ''), '_', ''), ' ', '')) = {procedencia}
              AND UPPER(REPLACE(REPLACE(REPLACE(Densidad, '-', ''), '_', ''), ' ', '')) = {densidadNormalizada}
              AND UPPER(REPLACE(REPLACE(REPLACE(Color, '-', ''), '_', ''), ' ', '')) = {colorNormalizado}
            FOR UPDATE")
                .ToListAsync();

            var inventario = inventariosBloqueados.FirstOrDefault();

            if (inventario == null)
                throw new InvalidOperationException(
                    $"No existe inventario de Crispeta para '{procedencia}', " +
                    $"densidad '{densidad}' y color '{color}'.");

            if (inventario.StockActualKg < cantidadKg)
                throw new InvalidOperationException(
                    $"Stock insuficiente de Crispeta para '{procedencia}'. " +
                    $"Disponible: {inventario.StockActualKg:N3} KG. " +
                    $"Solicitado: {cantidadKg:N3} KG.");

            inventario.TotalSalidasKg += cantidadKg;
            inventario.StockActualKg -= cantidadKg;

            inventario.Estado = inventario.StockActualKg <= 0
                ? "SIN STOCK"
                : inventario.StockActualKg < 200
                    ? "CRITICO"
                    : "OPTIMO";
        }

    }
}
