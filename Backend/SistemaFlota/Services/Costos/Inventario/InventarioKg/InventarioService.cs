using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.Costos.Inventario.InventarioKg;
using SistemaFlota.Models.Costos.RecepcionMercancias;
using SistemaFlota.Services.Auditorias.Base;
using SistemaFlota.Services.Auth;
using InventarioKgModel =
    SistemaFlota.Models.Costos.Inventario.InventarioBultos.Inventario;

using InventarioUndModel =
    SistemaFlota.Models.Costos.Inventario.InventarioUnidad.InventarioMaterialesUnidad;

namespace SistemaFlota.Services.Costos.Inventario.InventarioKg
{
    public class InventarioService : BaseService, IInventarioService
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public InventarioService(
            AppDbContext context,
            ICurrentUserService currentUser,
            AuditoriaService auditoria)
            : base(auditoria, currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task ProcesarRecepcionAsync(int recepcionId)
        {
            var estrategia = _context.Database.CreateExecutionStrategy();

            await estrategia.ExecuteAsync(async () =>
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                try
                {
                    var recepcion = await ObtenerRecepcionAsync(recepcionId);

                    var detallesPendientes = recepcion.Detalles
                        .Where(d => !d.ProcesadoInventario)
                        .ToList();

                    if (!detallesPendientes.Any())
                    {
                        throw new InvalidOperationException(
                            "No existen materiales pendientes por ingresar al inventario.");
                    }

                    foreach (var detalle in detallesPendientes)
                    {
                        var esUnidad = string.Equals(
                            detalle.OrdenCompraDetalle?.UnidadMedida?.Trim(),
                            "UND",
                            StringComparison.OrdinalIgnoreCase);

                        if (esUnidad)
                        {
                            await ActualizarInventarioUnidadAsync(detalle);
                        }
                        else
                        {
                            await ActualizarInventarioAsync(detalle);
                        }

                        detalle.ProcesadoInventario = true;
                    }

                    await _context.SaveChangesAsync();

                    var totalKgProcesados = detallesPendientes
                        .Where(d => !string.Equals(
                            d.OrdenCompraDetalle?.UnidadMedida?.Trim(),
                            "UND",
                            StringComparison.OrdinalIgnoreCase))
                        .Sum(d => d.CantidadRecibida);

                    var totalUnidadesProcesadas = detallesPendientes
                        .Where(d => string.Equals(
                            d.OrdenCompraDetalle?.UnidadMedida?.Trim(),
                            "UND",
                            StringComparison.OrdinalIgnoreCase))
                        .Sum(d => d.UnidadesRecibidas);

                    var totalBultosProcesados = detallesPendientes
                        .Where(d => !string.Equals(
                            d.OrdenCompraDetalle?.UnidadMedida?.Trim(),
                            "UND",
                            StringComparison.OrdinalIgnoreCase))
                        .Sum(d => d.BultosRecibidos);

                    await AuditarAsync(
                        "ProcesarRecepcion",
                        "Inventario",
                        $"Se procesó la recepción {recepcion.NumeroRecepcion}. " +
                        $"Se ingresaron {totalKgProcesados:N2} kg, " +
                        $"{totalUnidadesProcesadas:N0} unidades y " +
                        $"{totalBultosProcesados:N0} bultos al inventario, " +
                        $"distribuidos en {detallesPendientes.Count} detalles.",
                        recepcionId
                    );

                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }

        private async Task<Models.Costos.RecepcionMercancias.RecepcionMercancia> ObtenerRecepcionAsync(int recepcionId)
        {
            var recepcion = await _context.RecepcionesMercancias
                .Include(r => r.Detalles)
                    .ThenInclude(d => d.OrdenCompraDetalle)
                        .ThenInclude(o => o.Material)
                .FirstOrDefaultAsync(r => r.Id == recepcionId);

            if (recepcion == null)
                throw new Exception("La recepción no existe.");

            return recepcion;
        }

        private async Task ActualizarInventarioAsync(
            RecepcionMercanciaDetalle detalle)
        {
            var ordenDetalle = detalle.OrdenCompraDetalle
                ?? throw new InvalidOperationException(
                    "El detalle no tiene asociada una orden de compra.");

            // Este servicio administra exclusivamente inventario KG.
            if (string.Equals(
                ordenDetalle.UnidadMedida?.Trim(),
                "UND",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Las recepciones en UND deben procesarse en el inventario de unidades.");
            }

            var materialId = ordenDetalle.MaterialId;
            var color = ordenDetalle.Color;

            var cantidadCompra = detalle.CantidadRecibida;
            var costoCompra = ordenDetalle.CostoKg;

            if (cantidadCompra <= 0)
                throw new InvalidOperationException(
                    "La cantidad de KG recibidos debe ser mayor que cero.");

            if (costoCompra < 0)
                throw new InvalidOperationException(
                    "El costo por kilogramo no puede ser negativo.");

            var inventario = await _context.Inventarios
                .FirstOrDefaultAsync(i =>
                    i.MaterialId == materialId &&
                    i.Color == color);

            if (inventario == null)
            {
                inventario = new InventarioKgModel
                {
                    MaterialId = materialId,
                    Color = color,
                    StockActual = cantidadCompra,
                    CostoPromedio = costoCompra,
                    ValorInventario = cantidadCompra * costoCompra,
                    FechaCreacion = DateTime.Now,
                    FechaActualizacion = DateTime.Now
                };

                _context.Inventarios.Add(inventario);
                return;
            }

            var stockAnterior = inventario.StockActual;
            var costoAnterior = inventario.CostoPromedio;

            var nuevoStock = stockAnterior + cantidadCompra;

            var nuevoCostoPromedio =
                ((stockAnterior * costoAnterior) +
                 (cantidadCompra * costoCompra))
                / nuevoStock;

            inventario.StockActual = nuevoStock;
            inventario.CostoPromedio = nuevoCostoPromedio;
            inventario.ValorInventario = nuevoStock * nuevoCostoPromedio;
            inventario.FechaActualizacion = DateTime.Now;
        }

        public async Task<InventarioPaginadoDto> ObtenerAsync(
    string? search,
    int? proveedorId,
    string? material,
    string? densidad,
    string? color,
    int page,
    int pageSize,
    bool puedeVerDatosNumericos)
        {
            var query = _context.Inventarios
                .AsNoTracking()
                .Include(i => i.Material)
                    .ThenInclude(m => m.Proveedor)
                .AsQueryable();

            // BUSCADOR GENERAL
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(i =>
                    i.Material!.NombreMaterial.Contains(search) ||
                    (i.Material.DescripcionCompra != null &&
                     i.Material.DescripcionCompra.Contains(search)) ||
                    i.Material.Proveedor!.Nombre.Contains(search) ||
                    i.Color.Contains(search) ||
                    i.Material.Categoria.Contains(search) ||
                    i.Material.Densidad.Contains(search) ||
                    (i.Material.TipoProduccion != null &&
                     i.Material.TipoProduccion.Contains(search)));
            }

            // FILTRO PROVEEDOR
            if (proveedorId.HasValue)
            {
                query = query.Where(i =>
                    i.Material!.IdProveedor == proveedorId.Value);
            }

            // FILTRO MATERIAL
            if (!string.IsNullOrWhiteSpace(material))
            {
                query = query.Where(i =>
                    i.Material!.NombreMaterial == material);
            }

            // FILTRO DENSIDAD
            if (!string.IsNullOrWhiteSpace(densidad))
            {
                query = query.Where(i =>
                    i.Material!.Densidad == densidad);
            }

            // FILTRO COLOR
            if (!string.IsNullOrWhiteSpace(color))
            {
                query = query.Where(i =>
                    i.Color == color);
            }

            var total = await query.CountAsync();

            decimal? totalKg = null;
            decimal? totalValorInventario = null;

            if (puedeVerDatosNumericos)
            {
                totalKg = await query.SumAsync(i => i.StockActual);

                totalValorInventario = await query.SumAsync(i => i.ValorInventario);
            }

            var items = await query
                .OrderBy(i => i.Material!.NombreMaterial)
                .ThenBy(i => i.Color)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new InventarioDto
                {
                    Id = i.Id,
                    MaterialId = i.MaterialId,
                    Material = i.Material!.NombreMaterial ?? "",
                    Proveedor = i.Material.Proveedor!.Nombre,
                    Categoria = i.Material.Categoria,
                    Color = i.Color,
                    Densidad = i.Material.Densidad,

                    StockActual = i.StockActual,

                    CantidadComprometida = _context.OrdenesTraslado
                        .Where(o =>
                            o.Estado == "Pendiente" ||
                            o.Estado == "Verificando")
                        .SelectMany(o => o.Detalles)
                        .Where(d =>
                            d.MaterialId == i.MaterialId &&
                            d.Color == i.Color)
                        .Sum(d => (decimal?)d.CantidadKg) ?? 0m,

                    StockDisponible = Math.Max(
                        i.StockActual -
                        (_context.OrdenesTraslado
                            .Where(o =>
                                o.Estado == "Pendiente" ||
                                o.Estado == "Verificando")
                            .SelectMany(o => o.Detalles)
                            .Where(d =>
                                d.MaterialId == i.MaterialId &&
                                d.Color == i.Color)
                            .Sum(d => (decimal?)d.CantidadKg) ?? 0m),
                        0m),

                    CostoPromedio = puedeVerDatosNumericos
                        ? i.CostoPromedio
                        : null,

                    ValorInventario = puedeVerDatosNumericos
                        ? i.ValorInventario
                        : null
                })
                .ToListAsync();

            return new InventarioPaginadoDto
            {
                Items = items,
                Total = total,
                Pagina = page,
                PageSize = pageSize,
                TotalKg = totalKg,
                TotalValorInventario = totalValorInventario
            };
        }

        // Actualizar inventario unidad
        private async Task ActualizarInventarioUnidadAsync(
            RecepcionMercanciaDetalle detalle)
        {
            var ordenDetalle = detalle.OrdenCompraDetalle
                ?? throw new InvalidOperationException(
                    "El detalle no tiene asociada una orden de compra.");

            var materialId = ordenDetalle.MaterialId;
            var color = ordenDetalle.Color;

            var cantidadCompra = detalle.UnidadesRecibidas;
            var costoCompra = ordenDetalle.CostoUnidad;

            if (cantidadCompra <= 0)
            {
                throw new InvalidOperationException(
                    "La cantidad de unidades recibidas debe ser mayor que cero.");
            }

            if (cantidadCompra != decimal.Truncate(cantidadCompra))
            {
                throw new InvalidOperationException(
                    "La cantidad de unidades recibidas debe ser un número entero.");
            }

            if (costoCompra < 0)
            {
                throw new InvalidOperationException(
                    "El costo por unidad no puede ser negativo.");
            }

            var inventario = await _context.InventariosUnidades
                .FirstOrDefaultAsync(i =>
                    i.MaterialId == materialId &&
                    i.Color == color);

            if (inventario == null)
            {
                inventario = new InventarioUndModel
                {
                    MaterialId = materialId,
                    Color = color,
                    StockActual = cantidadCompra,
                    CostoPromedio = costoCompra,
                    ValorInventario = cantidadCompra * costoCompra,
                    FechaCreacion = DateTime.Now,
                    FechaActualizacion = DateTime.Now
                };

                _context.InventariosUnidades.Add(inventario);

                return;
            }

            var stockAnterior = inventario.StockActual;
            var costoAnterior = inventario.CostoPromedio;

            var nuevoStock = stockAnterior + cantidadCompra;

            var nuevoCostoPromedio =
                ((stockAnterior * costoAnterior) +
                 (cantidadCompra * costoCompra))
                / nuevoStock;

            inventario.StockActual = nuevoStock;
            inventario.CostoPromedio = nuevoCostoPromedio;
            inventario.ValorInventario = nuevoStock * nuevoCostoPromedio;
            inventario.FechaActualizacion = DateTime.Now;
        }

        public async Task<List<ProveedorFiltroDto>> ObtenerProveedoresInventarioAsync()
        {
            return await _context.Inventarios
                .AsNoTracking()
                .Include(i => i.Material)
                    .ThenInclude(m => m.Proveedor)
                .Select(i => new ProveedorFiltroDto
                {
                    Id = i.Material!.IdProveedor,
                    Nombre = i.Material.Proveedor!.Nombre
                })
                .Distinct()
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<List<string>> ObtenerMaterialesInventarioAsync()
        {
            return await _context.Inventarios
                .AsNoTracking()
                .Select(i => i.Material!.NombreMaterial)
                .Distinct()
                .OrderBy(m => m)
                .ToListAsync();
        }

        public async Task<List<string>> ObtenerDensidadesInventarioAsync()
        {
            return await _context.Inventarios
                .AsNoTracking()
                .Select(i => i.Material!.Densidad)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();
        }

        public async Task<byte[]> ExportarExcelAsync(
    string? search,
    int? proveedorId,
    string? material,
    string? densidad,
    string? color,
    bool puedeVerDatosNumericos)
        {
            var query = _context.Inventarios
                .AsNoTracking()
                .Include(i => i.Material)
                    .ThenInclude(m => m.Proveedor)
                .AsQueryable();

            // BUSCADOR GENERAL
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(i =>
                    i.Material!.NombreMaterial.Contains(search) ||
                    (i.Material.DescripcionCompra != null &&
                     i.Material.DescripcionCompra.Contains(search)) ||
                    i.Material.Proveedor!.Nombre.Contains(search) ||
                    i.Color.Contains(search) ||
                    i.Material.Categoria.Contains(search) ||
                    i.Material.Densidad.Contains(search) ||
                    (i.Material.TipoProduccion != null &&
                     i.Material.TipoProduccion.Contains(search)));
            }

            // FILTRO PROVEEDOR
            if (proveedorId.HasValue)
            {
                query = query.Where(i =>
                    i.Material!.IdProveedor == proveedorId.Value);
            }

            // FILTRO MATERIAL
            if (!string.IsNullOrWhiteSpace(material))
            {
                query = query.Where(i =>
                    i.Material!.NombreMaterial == material);
            }

            // FILTRO DENSIDAD
            if (!string.IsNullOrWhiteSpace(densidad))
            {
                query = query.Where(i =>
                    i.Material!.Densidad == densidad);
            }

            // FILTRO COLOR
            if (!string.IsNullOrWhiteSpace(color))
            {
                query = query.Where(i =>
                    i.Color == color);
            }

            var inventario = await query
                .OrderBy(i => i.Material!.NombreMaterial)
                .ThenBy(i => i.Color)
                .ToListAsync();

            var empresa = await _context.ConfiguracionEmpresa.FirstOrDefaultAsync();

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == _currentUser.IdUsuario);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Reporte Inventario");

            var ultimaColumna = puedeVerDatosNumericos ? "H" : "E";
            var cantidadColumnas = puedeVerDatosNumericos ? 8 : 5;

            // ENCABEZADO
            ws.Range($"A1:{ultimaColumna}1").Merge();
            ws.Cell("A1").Value = empresa?.NombreEmpresa ?? "EMPRESA";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Font.FontSize = 18;
            ws.Cell("A1").Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            ws.Range($"A2:{ultimaColumna}2").Merge();
            ws.Cell("A2").Value = "REPORTE DE INVENTARIO";
            ws.Cell("A2").Style.Font.Bold = true;
            ws.Cell("A2").Style.Font.FontSize = 14;
            ws.Cell("A2").Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            ws.Range($"A3:{ultimaColumna}3").Merge();
            ws.Cell("A3").Value =
                $"Fecha exportación: {DateTime.Now:dd/MM/yyyy HH:mm}";

            ws.Range($"A4:{ultimaColumna}4").Merge();
            ws.Cell("A4").Value =
                $"Usuario exportación: {usuario?.Username ?? "Sistema"}";

            ws.Range($"A5:{ultimaColumna}5").Merge();
            ws.Cell("A5").Value =
                $"Filtros aplicados: Búsqueda={search ?? "Todos"} | " +
                $"Proveedor={proveedorId?.ToString() ?? "Todos"} | " +
                $"Material={material ?? "Todos"} | " +
                $"Densidad={densidad ?? "Todas"} | " +
                $"Color={color ?? "Todos"}";

            // COLUMNAS
            var filaInicio = 7;

            var headers = puedeVerDatosNumericos
                ? new[]
                {
            "Material", "Proveedor", "Categoría", "Color", "Densidad",
            "Stock Actual", "Costo Promedio", "Valor Inventario"
                }
                : new[]
                {
            "Material", "Proveedor", "Categoría", "Color", "Densidad"
                };

            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(filaInicio, i + 1).Value = headers[i];
            }

            var header = ws.Range(
                filaInicio, 1,
                filaInicio, cantidadColumnas);

            header.Style.Fill.BackgroundColor =
                XLColor.FromHtml("#1F4E78");

            header.Style.Font.FontColor = XLColor.White;
            header.Style.Font.Bold = true;
            header.Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            int fila = filaInicio + 1;

            decimal totalStock = 0;
            decimal totalValor = 0;

            foreach (var item in inventario)
            {
                ws.Cell(fila, 1).Value =
                    item.Material?.DescripcionCompra;

                ws.Cell(fila, 2).Value =
                    item.Material?.Proveedor?.Nombre;

                ws.Cell(fila, 3).Value =
                    item.Material?.Categoria;

                ws.Cell(fila, 4).Value = item.Color;

                ws.Cell(fila, 5).Value =
                    item.Material?.Densidad;

                if (puedeVerDatosNumericos)
                {
                    ws.Cell(fila, 6).Value = item.StockActual;
                    ws.Cell(fila, 7).Value = item.CostoPromedio;
                    ws.Cell(fila, 8).Value = item.ValorInventario;

                    totalStock += item.StockActual;
                    totalValor += item.ValorInventario;
                }

                fila++;
            }

            // TABLA
            if (inventario.Any())
            {
                var tabla = ws.Range(
                    filaInicio, 1,
                    fila - 1, cantidadColumnas);

                tabla.CreateTable();
            }

            // TOTALES
            if (puedeVerDatosNumericos)
            {
                ws.Cell(fila + 1, 5).Value = "TOTAL";
                ws.Cell(fila + 1, 5).Style.Font.Bold = true;

                ws.Cell(fila + 1, 6).Value = totalStock;
                ws.Cell(fila + 1, 6).Style.Font.Bold = true;

                ws.Cell(fila + 1, 8).Value = totalValor;
                ws.Cell(fila + 1, 8).Style.Font.Bold = true;

                ws.Column(6).Style.NumberFormat.Format = "#,##0.00";
                ws.Column(7).Style.NumberFormat.Format = "$ #,##0";
                ws.Column(8).Style.NumberFormat.Format = "$ #,##0";
            }

            ws.Columns().AdjustToContents();
            ws.SheetView.FreezeRows(filaInicio);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            var archivo = stream.ToArray();

            await AuditarAsync(
                "ExportarExcel",
                "Inventario",
                "Se exportó el reporte de inventario a Excel."
            );

            return archivo;
        }
    }
}