
using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.Produccion.ControlRetal.MovimientoRetal;
using SistemaFlota.Models.Produccion.ControlRetal;
using SistemaFlota.Services.Auth;

namespace SistemaFlota.Services.Produccion.ControlRetal.MovimentoRetal
{
    public class MovimientoRetalService : IMovimientoRetalService
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public MovimientoRetalService(
            AppDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        // REGISTRAR MOVIMIENTO DE RETAL
        public async Task<MovimientoRetalRespuestaDto> RegistrarMovimientoAsync(
            RegistrarMovimientoRetalDto dto)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                try
                {
                    var movimiento = new MovimientoRetal
                    {
                        NumeroOrden = dto.NumeroOrden,
                        Proceso = dto.Proceso,
                        Referencia = dto.Referencia,

                        Tipo = dto.Tipo,
                        Origen = dto.Origen,
                        Densidad = dto.Densidad,
                        ColorCodigo = dto.ColorCodigo,
                        ColorNombre = dto.ColorNombre,

                        Impreso = dto.Impreso,

                        Sufijo = dto.Sufijo,
                        SufijoNombre = dto.SufijoNombre,
                        SufijoReconocido = dto.SufijoReconocido,

                        EsPosconsumo = dto.EsPosconsumo,
                        EsBiodegradable = dto.EsBiodegradable,
                        EsCompostable = dto.EsCompostable,

                        CantidadKg = dto.CantidadKg,
                        NombreOperario = dto.NombreOperario,
                        Turno = dto.Turno,

                        UsuarioRegistro = _currentUserService.Usuario,
                        FechaRegistro = DateTime.Now
                    };

                    _context.MovimientosRetal.Add(movimiento);

                    var clasificacion = ClasificarInventario(dto);

                    if (clasificacion.HasValue)
                    {
                        var inventario = await _context.InventariosRetal
                            .FirstOrDefaultAsync(x =>
                                x.Material == clasificacion.Value.Material &&
                                x.Densidad == clasificacion.Value.Densidad &&
                                x.Color == clasificacion.Value.Color);

                        if (inventario == null)
                        {
                            throw new InvalidOperationException(
                                $"No existe una clasificación de inventario para " +
                                $"{clasificacion.Value.Material}, " +
                                $"{clasificacion.Value.Densidad}, " +
                                $"{clasificacion.Value.Color}.");
                        }

                        inventario.TotalEntradasKg += dto.CantidadKg;

                        inventario.StockActualKg =
                            inventario.TotalEntradasKg - inventario.TotalSalidasKg;

                        inventario.Estado = inventario.StockActualKg >= 200
                            ? "OPTIMO"
                            : inventario.StockActualKg > 0
                                ? "CRITICO"
                                : "SIN STOCK";
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    // Aquí conserva la construcción REAL de tu DTO de respuesta.
                    return new MovimientoRetalRespuestaDto
                    {
                        // Coloca las propiedades de tu respuesta actual.
                    };
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }

        // Clasifica el registro de inventario retal asignado
        private (string Material, string Densidad, string Color)?
            ClasificarInventario(RegistrarMovimientoRetalDto dto)
        {
            bool esExtrusion = string.Equals(
                dto.Proceso?.Trim(),
                "Extrusión",
                StringComparison.OrdinalIgnoreCase);

            // MATERIAL: P tiene prioridad sobre R y V
            bool tieneP = dto.Sufijo?.EndsWith(
                "P", StringComparison.OrdinalIgnoreCase) == true;

            bool esRecuperado =
                string.Equals(dto.Origen?.Trim(), "RECUPERADO",
                    StringComparison.OrdinalIgnoreCase)
                || string.Equals(dto.Origen?.Trim(), "R",
                    StringComparison.OrdinalIgnoreCase);

            bool esOriginal =
                string.Equals(dto.Origen?.Trim(), "ORIGINAL",
                    StringComparison.OrdinalIgnoreCase)
                || string.Equals(dto.Origen?.Trim(), "V",
                    StringComparison.OrdinalIgnoreCase);

            string? material = tieneP
                ? "POSCONSUMO"
                : esRecuperado
                    ? "POSTINDUSTRIAL"
                    : esOriginal
                        ? "ORIGINAL"
                        : null;

            if (material == null)
                return null;

            // DENSIDAD: 0 = BAJA / A = ALTA
            string densidad = dto.Densidad?.Trim().ToUpperInvariant() switch
            {
                "A" or "ALTA" => "ALTA",
                "0" or "BAJA" => "BAJA",
                _ => "BAJA"
            };

            // COLOR
            string codigoColor = dto.ColorCodigo?.Trim().ToUpperInvariant() ?? "";

            bool esBlanco = codigoColor == "BL";
            bool esTransparente = codigoColor == "TR";

            string color;

            if (esBlanco || esTransparente)
            {
                // En Extrusión se conserva el color.
                // En los demás procesos, si está impreso, pasa a NEGRO.
                if (esExtrusion || !dto.Impreso)
                {
                    color = esBlanco ? "BLANCO" : "TRANSPARENTE";
                }
                else
                {
                    color = "NEGRO";
                }
            }
            else
            {
                // Cualquier otro color se clasifica como NEGRO.
                color = "NEGRO";
            }

            return (material, densidad, color);
        }


        // CONSULTAR MOVIMIENTOS CON FILTROS Y PAGINACIÓN
        public async Task<MovimientoRetalPaginadoDto> ObtenerMovimientosAsync(
            ConsultarMovimientosRetalDto filtros)
        {
            var query = _context.MovimientosRetal.AsNoTracking();

            // FILTRO: Número de orden
            if (filtros.NumeroOrden.HasValue)
            {
                query = query.Where(x =>
                    x.NumeroOrden == filtros.NumeroOrden.Value);
            }

            // FILTRO: Proceso
            if (!string.IsNullOrWhiteSpace(filtros.Proceso))
            {
                var proceso = filtros.Proceso.Trim();

                query = query.Where(x =>
                    x.Proceso == proceso);
            }

            // FILTRO: Referencia
            if (!string.IsNullOrWhiteSpace(filtros.Referencia))
            {
                var referencia = filtros.Referencia.Trim();

                query = query.Where(x =>
                    x.Referencia.Contains(referencia));
            }

            // FILTRO: Nombre del operario
            if (!string.IsNullOrWhiteSpace(filtros.NombreOperario))
            {
                var operario = filtros.NombreOperario.Trim();

                query = query.Where(x =>
                    x.NombreOperario.Contains(operario));
            }

            // FILTRO: Turno
            if (!string.IsNullOrWhiteSpace(filtros.Turno))
            {
                var turno = filtros.Turno.Trim();

                query = query.Where(x =>
                    x.Turno == turno);
            }

            // FILTRO: Usuario que registró
            if (!string.IsNullOrWhiteSpace(filtros.UsuarioRegistro))
            {
                var usuario = filtros.UsuarioRegistro.Trim();

                query = query.Where(x =>
                    x.UsuarioRegistro != null &&
                    x.UsuarioRegistro.Contains(usuario));
            }

            // FILTRO: Fecha inicial
            if (filtros.FechaInicio.HasValue)
            {
                var fechaInicio = filtros.FechaInicio.Value.Date;

                query = query.Where(x =>
                    x.FechaRegistro >= fechaInicio);
            }

            // FILTRO: Fecha final
            if (filtros.FechaFin.HasValue)
            {
                var fechaFin = filtros.FechaFin.Value.Date.AddDays(1);

                query = query.Where(x =>
                    x.FechaRegistro < fechaFin);
            }

            // INDICADORES GENERALES DE LOS RESULTADOS FILTRADOS
            var totalRegistros = await query.CountAsync();

            var totalKilogramos = await query
                .SumAsync(x => (decimal?)x.CantidadKg) ?? 0;

            var totalOrdenes = await query
                .Select(x => x.NumeroOrden)
                .Distinct()
                .CountAsync();

            var totalOperarios = await query
                .Where(x => !string.IsNullOrWhiteSpace(x.NombreOperario))
                .Select(x => x.NombreOperario)
                .Distinct()
                .CountAsync();

            // PAGINACIÓN
            var pagina = Math.Max(1, filtros.Pagina);
            var pageSize = Math.Clamp(filtros.PageSize, 1, 100);

            var totalPaginas = (int)Math.Ceiling(
                totalRegistros / (double)pageSize
            );

            // CONSULTAR REGISTROS DE LA PÁGINA
            var movimientos = await query
                .OrderByDescending(x => x.FechaRegistro)
                .ThenByDescending(x => x.Id)
                .Skip((pagina - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new MovimientoRetalRespuestaDto
                {
                    Id = x.Id,
                    NumeroOrden = x.NumeroOrden,
                    Proceso = x.Proceso,
                    Referencia = x.Referencia,

                    Tipo = x.Tipo,
                    Origen = x.Origen,
                    Densidad = x.Densidad,

                    ColorCodigo = x.ColorCodigo,
                    ColorNombre = x.ColorNombre,

                    Impreso = x.Impreso,

                    Ancho = x.Ancho,
                    Largo = x.Largo,
                    Calibre = x.Calibre,

                    Sufijo = x.Sufijo,
                    SufijoNombre = x.SufijoNombre,

                    SufijoReconocido = x.SufijoReconocido,
                    EsPosconsumo = x.EsPosconsumo,
                    EsBiodegradable = x.EsBiodegradable,
                    EsCompostable = x.EsCompostable,

                    CantidadKg = x.CantidadKg,
                    NombreOperario = x.NombreOperario,
                    Turno = x.Turno,

                    FechaRegistro = x.FechaRegistro,
                    UsuarioRegistro = x.UsuarioRegistro
                })
                .ToListAsync();

            return new MovimientoRetalPaginadoDto
            {
                Datos = movimientos,
                TotalRegistros = totalRegistros,
                Pagina = pagina,
                PageSize = pageSize,
                TotalPaginas = totalPaginas,

                TotalKilogramos = totalKilogramos,
                TotalOrdenes = totalOrdenes,
                TotalOperarios = totalOperarios
            };
        }

        public async Task<MovimientoRetalRespuestaDto> RegistrarMovimientoManualAsync(
            RegistrarMovimientoManualRetalDto dto)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                try
                {
                    // NORMALIZAR DATOS
                    var material = dto.Material.Trim().ToUpperInvariant();
                    var densidad = dto.Densidad.Trim().ToUpperInvariant();
                    var color = dto.Color.Trim().ToUpperInvariant();

                    // VALIDAR CLASIFICACIÓN
                    var materialesPermitidos = new[]
                    {
                "ORIGINAL",
                "POSCONSUMO",
                "POSTINDUSTRIAL"
            };

                    var densidadesPermitidas = new[]
                    {
                "ALTA",
                "BAJA"
            };

                    var coloresPermitidos = new[]
                    {
                "BLANCO",
                "NEGRO",
                "TRANSPARENTE"
            };

                    if (!materialesPermitidos.Contains(material))
                    {
                        throw new InvalidOperationException(
                            "El material seleccionado no es válido.");
                    }

                    if (!densidadesPermitidas.Contains(densidad))
                    {
                        throw new InvalidOperationException(
                            "La densidad seleccionada no es válida.");
                    }

                    if (!coloresPermitidos.Contains(color))
                    {
                        throw new InvalidOperationException(
                            "El color seleccionado no es válido.");
                    }

                    if (dto.CantidadKg <= 0)
                    {
                        throw new InvalidOperationException(
                            "La cantidad de kilogramos debe ser mayor que cero.");
                    }

                    // BUSCAR INVENTARIO EXISTENTE
                    var inventario = await _context.InventariosRetal
                        .FirstOrDefaultAsync(x =>
                            x.Material == material &&
                            x.Densidad == densidad &&
                            x.Color == color);

                    if (inventario == null)
                    {
                        throw new InvalidOperationException(
                            $"No existe inventario para {material}, {densidad} y {color}.");
                    }

                    // CREAR MOVIMIENTO
                    var movimiento = new MovimientoRetal
                    {
                        NumeroOrden = 11111,
                        Proceso = "Registro manual de retal",
                        Referencia = "REGISTRO MANUAL DE RETAL",

                        Tipo = dto.Tipo?.Trim(),
                        Origen = material,
                        Densidad = densidad,

                        ColorCodigo = null,
                        ColorNombre = color,

                        Impreso = false,

                        Ancho = null,
                        Largo = null,
                        Calibre = null,

                        Sufijo = null,
                        SufijoNombre = null,

                        SufijoReconocido = false,
                        EsPosconsumo = material == "POSCONSUMO",
                        EsBiodegradable = false,
                        EsCompostable = false,

                        CantidadKg = dto.CantidadKg,
                        NombreOperario = dto.NombreOperario.Trim(),
                        Turno = dto.Turno.Trim(),

                        UsuarioRegistro = _currentUserService.Usuario,
                        FechaRegistro = DateTime.Now
                    };

                    _context.MovimientosRetal.Add(movimiento);

                    // ACTUALIZAR INVENTARIO
                    inventario.TotalEntradasKg += dto.CantidadKg;

                    inventario.StockActualKg =
                        inventario.TotalEntradasKg -
                        inventario.TotalSalidasKg;

                    inventario.Estado = inventario.StockActualKg >= 200
                        ? "OPTIMO"
                        : inventario.StockActualKg > 0
                            ? "CRITICO"
                            : "SIN STOCK";

                    // GUARDAR
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    // RESPUESTA
                    return new MovimientoRetalRespuestaDto
                    {
                        Id = movimiento.Id,

                        NumeroOrden = movimiento.NumeroOrden,
                        Proceso = movimiento.Proceso,
                        Referencia = movimiento.Referencia,

                        Tipo = movimiento.Tipo,
                        Origen = movimiento.Origen,
                        Densidad = movimiento.Densidad,

                        ColorCodigo = movimiento.ColorCodigo,
                        ColorNombre = movimiento.ColorNombre,

                        Impreso = movimiento.Impreso,

                        Ancho = movimiento.Ancho,
                        Largo = movimiento.Largo,
                        Calibre = movimiento.Calibre,

                        Sufijo = movimiento.Sufijo,
                        SufijoNombre = movimiento.SufijoNombre,

                        SufijoReconocido = movimiento.SufijoReconocido,
                        EsPosconsumo = movimiento.EsPosconsumo,
                        EsBiodegradable = movimiento.EsBiodegradable,
                        EsCompostable = movimiento.EsCompostable,

                        CantidadKg = movimiento.CantidadKg,
                        NombreOperario = movimiento.NombreOperario,
                        Turno = movimiento.Turno,

                        FechaRegistro = movimiento.FechaRegistro,
                        UsuarioRegistro = movimiento.UsuarioRegistro
                    };
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }

    }
}
