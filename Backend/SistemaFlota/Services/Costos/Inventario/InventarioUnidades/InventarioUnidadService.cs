
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.Costos.Inventario.InventarioUnidades;
using SistemaFlota.DTOs.Costos.TrasladoUnidades;
using SistemaFlota.Models.Costos.Inventario.InventarioUnidad;
using SistemaFlota.Models.Costos.TrasladoUnidades;
using SistemaFlota.Services.Auditorias.Base;
using SistemaFlota.Services.Auth;

namespace SistemaFlota.Services.Costos.Inventario.InventarioUnidades
{
    public class InventarioUnidadService : BaseService, IInventarioUnidadService
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public InventarioUnidadService(
            AppDbContext context,
            ICurrentUserService currentUser,
            AuditoriaService auditoria)
            : base(auditoria, currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        // LISTAR INVENTARIO UND

        public async Task<ResultadoInventarioUnidadDto> ObtenerInventarioAsync(
            string? search,
            int? proveedorId,
            string? categoria,
            string? color,
            decimal? stockMinimo,
            decimal? stockMaximo,
            int page,
            int pageSize,
            bool puedeVerDatosNumericos)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;

            var query = _context.InventariosUnidades
                .AsNoTracking()
                .Include(i => i.Material)
                    .ThenInclude(m => m!.Proveedor)
                .AsQueryable();

            // BUSCADOR
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(i =>
                    i.Material!.NombreMaterial.Contains(search) ||
                    (i.Material.DescripcionCompra != null &&
                     i.Material.DescripcionCompra.Contains(search)) ||
                    (i.Material.Proveedor != null &&
                     i.Material.Proveedor.Nombre.Contains(search)) ||
                    i.Color.Contains(search) ||
                    i.Material.Categoria.Contains(search) ||
                    (i.Material.TipoProduccion != null &&
                     i.Material.TipoProduccion.Contains(search)));
            }

            // FILTRO PROVEEDOR
            if (proveedorId.HasValue)
            {
                query = query.Where(i =>
                    i.Material!.IdProveedor == proveedorId.Value);
            }

            // FILTRO CATEGORÍA
            if (!string.IsNullOrWhiteSpace(categoria))
            {
                query = query.Where(i =>
                    i.Material!.Categoria == categoria);
            }

            // FILTRO COLOR
            if (!string.IsNullOrWhiteSpace(color))
            {
                query = query.Where(i =>
                    i.Color == color);
            }

            // FILTRO STOCK MÍNIMO
            if (stockMinimo.HasValue)
            {
                query = query.Where(i =>
                    i.StockActual >= stockMinimo.Value);
            }

            // FILTRO STOCK MÁXIMO
            if (stockMaximo.HasValue)
            {
                query = query.Where(i =>
                    i.StockActual <= stockMaximo.Value);
            }

            // TOTAL DE REGISTROS
            var totalRegistros = await query.CountAsync();

            // TOTALES GLOBALES
            decimal? totalUnidades = null;
            decimal? totalValorInventario = null;

            if (puedeVerDatosNumericos)
            {
                totalUnidades = await query.SumAsync(
                    i => (decimal?)i.StockActual) ?? 0m;

                totalValorInventario = await query.SumAsync(
                    i => (decimal?)i.ValorInventario) ?? 0m;
            }

            // PAGINACIÓN
            var datos = await query
                .OrderBy(i => i.Material!.NombreMaterial)
                .ThenBy(i => i.Color)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new InventarioUnidadDto
                {
                    Id = i.Id,
                    MaterialId = i.MaterialId,
                    Material = i.Material!.NombreMaterial ?? "",
                    Color = i.Color,
                    StockActual = i.StockActual,

                    CostoPromedio = puedeVerDatosNumericos
                        ? i.CostoPromedio
                        : null,

                    ValorInventario = puedeVerDatosNumericos
                        ? i.ValorInventario
                        : null,

                    FechaCreacion = i.FechaCreacion,
                    FechaActualizacion = i.FechaActualizacion
                })
                .ToListAsync();

            var totalPaginas = (int)Math.Ceiling(
                totalRegistros / (double)pageSize);

            return new ResultadoInventarioUnidadDto
            {
                Datos = datos,
                TotalRegistros = totalRegistros,
                Pagina = page,
                PageSize = pageSize,
                TotalPaginas = totalPaginas,
                TotalUnidades = totalUnidades,
                TotalValorInventario = totalValorInventario
            };
        }

        // PROVEEDORES DEL INVENTARIO UND

        public async Task<List<ProveedorFiltroDto>>
            ObtenerProveedoresInventarioAsync()
        {
            return await _context.InventariosUnidades
                .AsNoTracking()
                .Where(i => i.Material != null &&
                            i.Material.Proveedor != null)
                .Select(i => new ProveedorFiltroDto
                {
                    Id = i.Material!.IdProveedor,
                    Nombre = i.Material.Proveedor!.Nombre
                })
                .Distinct()
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        // CATEGORÍAS DEL INVENTARIO UND

        public async Task<List<string>>
            ObtenerCategoriasInventarioAsync()
        {
            return await _context.InventariosUnidades
                .AsNoTracking()
                .Where(i => i.Material != null)
                .Select(i => i.Material!.Categoria)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        // EXPORTAR INVENTARIO UND A EXCEL

        public async Task<byte[]> ExportarExcelAsync(
            string? search,
            int? proveedorId,
            string? categoria,
            string? color,
            bool puedeVerDatosNumericos)
        {
            var query = _context.InventariosUnidades
                .AsNoTracking()
                .Include(i => i.Material)
                    .ThenInclude(m => m!.Proveedor)
                .AsQueryable();

            // BUSCADOR
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(i =>
                    i.Material!.NombreMaterial.Contains(search) ||
                    (i.Material.DescripcionCompra != null &&
                     i.Material.DescripcionCompra.Contains(search)) ||
                    (i.Material.Proveedor != null &&
                     i.Material.Proveedor.Nombre.Contains(search)) ||
                    i.Color.Contains(search) ||
                    i.Material.Categoria.Contains(search) ||
                    (i.Material.TipoProduccion != null &&
                     i.Material.TipoProduccion.Contains(search)));
            }

            // FILTRO PROVEEDOR
            if (proveedorId.HasValue)
            {
                query = query.Where(i =>
                    i.Material!.IdProveedor == proveedorId.Value);
            }

            // FILTRO CATEGORÍA
            if (!string.IsNullOrWhiteSpace(categoria))
            {
                query = query.Where(i =>
                    i.Material!.Categoria == categoria);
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

            var empresa = await _context.ConfiguracionEmpresa
                .FirstOrDefaultAsync();

            var usuarioId = _currentUser.IdUsuario;

            var usuario = usuarioId.HasValue
                ? await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.Id == usuarioId.Value)
                : null;

            using var workbook = new XLWorkbook();

            var ws = workbook.Worksheets.Add("Inventario UND");

            var ultimaColumna = puedeVerDatosNumericos ? "H" : "E";
            var cantidadColumnas = puedeVerDatosNumericos ? 8 : 5;

            // ENCABEZADO EMPRESA
            ws.Range($"A1:{ultimaColumna}1").Merge();
            ws.Cell("A1").Value =
                empresa?.NombreEmpresa ?? "EMPRESA";

            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Font.FontSize = 18;
            ws.Cell("A1").Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            // TÍTULO
            ws.Range($"A2:{ultimaColumna}2").Merge();
            ws.Cell("A2").Value =
                "REPORTE DE INVENTARIO POR UNIDADES";

            ws.Cell("A2").Style.Font.Bold = true;
            ws.Cell("A2").Style.Font.FontSize = 14;
            ws.Cell("A2").Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            // FECHA
            ws.Range($"A3:{ultimaColumna}3").Merge();
            ws.Cell("A3").Value =
                $"Fecha exportación: {DateTime.Now:dd/MM/yyyy HH:mm}";

            // USUARIO
            ws.Range($"A4:{ultimaColumna}4").Merge();
            ws.Cell("A4").Value =
                $"Usuario exportación: {usuario?.Username ?? "Sistema"}";

            // FILTROS
            ws.Range($"A5:{ultimaColumna}5").Merge();
            ws.Cell("A5").Value =
                $"Filtros aplicados: Búsqueda={search ?? "Todos"} | " +
                $"Categoría={categoria ?? "Todas"} | " +
                $"Color={color ?? "Todos"}";

            // COLUMNAS
            var filaInicio = 7;

            var headers = puedeVerDatosNumericos
                ? new[]
                {
                    "Material",
                    "Proveedor",
                    "Categoría",
                    "Color",
                    "Densidad",
                    "Stock Actual (UND)",
                    "Costo Promedio",
                    "Valor Inventario"
                }
                : new[]
                {
                    "Material",
                    "Proveedor",
                    "Categoría",
                    "Color",
                    "Densidad"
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

            // DATOS
            int fila = filaInicio + 1;

            decimal totalStock = 0;
            decimal totalValor = 0;

            foreach (var item in inventario)
            {
                ws.Cell(fila, 1).Value =
                    item.Material?.DescripcionCompra
                    ?? item.Material?.NombreMaterial;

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
            if (fila > filaInicio + 1)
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

                ws.Column(6).Style.NumberFormat.Format = "#,##0";
                ws.Column(7).Style.NumberFormat.Format = "$ #,##0.00";
                ws.Column(8).Style.NumberFormat.Format = "$ #,##0";
            }

            ws.Columns().AdjustToContents();
            ws.SheetView.FreezeRows(filaInicio);

            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            var archivo = stream.ToArray();

            await AuditarAsync(
                "ExportarExcel",
                "InventarioUnidad",
                "Se exportó el reporte de inventario por unidades."
            );

            return archivo;
        }

        // REGISTRAR SALIDA DE INVENTARIO UND

        public async Task RegistrarSalidaAsync(RegistrarSalidaUnidadDto dto)
        {
            if (dto.Cantidad <= 0)
                throw new InvalidOperationException(
                    "La cantidad debe ser mayor que cero.");

            if (string.IsNullOrWhiteSpace(dto.Motivo))
                throw new InvalidOperationException(
                    "Debe especificar el motivo de la salida.");

            var usuarioId = _currentUser.IdUsuario
                ?? throw new InvalidOperationException(
                    "No se pudo identificar al usuario autenticado.");

            var estrategia = _context.Database.CreateExecutionStrategy();

            await estrategia.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database
                    .BeginTransactionAsync(
                        System.Data.IsolationLevel.Serializable);

                var inventario = await _context.InventariosUnidades
                    .FirstOrDefaultAsync(i =>
                        i.Id == dto.InventarioUnidadId);

                if (inventario == null)
                    throw new InvalidOperationException(
                        "No se encontró el inventario seleccionado.");

                if (inventario.StockActual < dto.Cantidad)
                    throw new InvalidOperationException(
                        $"Stock insuficiente. Disponible: {inventario.StockActual} UND.");

                var stockAnterior = inventario.StockActual;

                inventario.StockActual -= dto.Cantidad;

                inventario.ValorInventario =
                    inventario.StockActual * inventario.CostoPromedio;

                inventario.FechaActualizacion = DateTime.Now;

                var movimiento = new MovimientoInventarioUnidad
                {
                    InventarioUnidadId = inventario.Id,
                    TipoMovimiento = "SALIDA",
                    Cantidad = dto.Cantidad,
                    StockAnterior = stockAnterior,
                    StockNuevo = inventario.StockActual,
                    Motivo = dto.Motivo.Trim(),
                    Observaciones = dto.Observaciones?.Trim(),
                    UsuarioId = usuarioId,
                    FechaMovimiento = DateTime.Now
                };

                _context.MovimientosInventarioUnidades.Add(movimiento);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            });

            await AuditarAsync(
                "RegistrarSalida",
                "InventarioUnidad",
                $"Salida de {dto.Cantidad} UND. Motivo: {dto.Motivo}"
            );
        }

        // CONSULTAR HISTORIAL DE MOVIMIENTOS CON FILTROS Y PAGINACIÓN

        public async Task<ResultadoMovimientosInventarioUnidadDto>
            ObtenerMovimientosAsync(FiltroMovimientosInventarioUnidadDto filtros)
        {
            filtros.Pagina = filtros.Pagina < 1 ? 1 : filtros.Pagina;

            filtros.PageSize = filtros.PageSize switch
            {
                10 or 20 or 50 or 100 => filtros.PageSize,
                _ => 10
            };

            var query = _context.MovimientosInventarioUnidades
                .AsNoTracking()
                .AsQueryable();

            // FILTRO INVENTARIO (MATERIAL Y COLOR)
            if (filtros.InventarioUnidadId.HasValue)
            {
                query = query.Where(m =>
                    m.InventarioUnidadId == filtros.InventarioUnidadId.Value);
            }

            // FILTRO TIPO DE MOVIMIENTO
            if (!string.IsNullOrWhiteSpace(filtros.TipoMovimiento))
            {
                var tipo = filtros.TipoMovimiento.Trim().ToUpper();

                query = query.Where(m =>
                    m.TipoMovimiento.ToUpper() == tipo);
            }

            // FILTRO MOTIVO
            if (!string.IsNullOrWhiteSpace(filtros.Motivo))
            {
                var motivo = filtros.Motivo.Trim();

                query = query.Where(m =>
                    m.Motivo.Contains(motivo));
            }

            // FILTRO USUARIO
            if (!string.IsNullOrWhiteSpace(filtros.Usuario))
            {
                var usuario = filtros.Usuario.Trim();

                query = query.Where(m =>
                    m.Usuario.Username.Contains(usuario));
            }

            // FECHA INICIAL
            if (filtros.FechaInicio.HasValue)
            {
                var fechaInicio = filtros.FechaInicio.Value.Date;

                query = query.Where(m =>
                    m.FechaMovimiento >= fechaInicio);
            }

            // FECHA FINAL (INCLUYE TODO EL DÍA)
            if (filtros.FechaFin.HasValue)
            {
                var fechaFin = filtros.FechaFin.Value.Date.AddDays(1);

                query = query.Where(m =>
                    m.FechaMovimiento < fechaFin);
            }

            // TOTAL DE REGISTROS
            var totalRegistros = await query.CountAsync();

            // PAGINACIÓN
            var datos = await query
                .OrderByDescending(m => m.FechaMovimiento)
                .ThenByDescending(m => m.Id)
                .Skip((filtros.Pagina - 1) * filtros.PageSize)
                .Take(filtros.PageSize)
                .Select(m => new MovimientoInventarioUnidadDto
                {
                    Id = m.Id,
                    InventarioUnidadId = m.InventarioUnidadId,

                    Material = m.InventarioUnidad.Material!.NombreMaterial,
                    Color = m.InventarioUnidad.Color,

                    TipoMovimiento = m.TipoMovimiento,
                    Cantidad = m.Cantidad,
                    StockAnterior = m.StockAnterior,
                    StockNuevo = m.StockNuevo,

                    Motivo = m.Motivo,
                    Observaciones = m.Observaciones,

                    UsuarioId = m.UsuarioId,
                    Usuario = m.Usuario.Username,

                    FechaMovimiento = m.FechaMovimiento
                })
                .ToListAsync();

            return new ResultadoMovimientosInventarioUnidadDto
            {
                Datos = datos,
                TotalRegistros = totalRegistros,
                Pagina = filtros.Pagina,
                PageSize = filtros.PageSize,
                TotalPaginas = (int)Math.Ceiling(
                    totalRegistros / (double)filtros.PageSize)
            };
        }
    }
}
