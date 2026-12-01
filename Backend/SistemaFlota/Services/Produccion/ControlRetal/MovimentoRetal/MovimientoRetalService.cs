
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
            if (string.IsNullOrWhiteSpace(_currentUserService.Usuario))
            {
                throw new UnauthorizedAccessException(
                    "No fue posible identificar al usuario autenticado.");
            }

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

                Ancho = dto.Ancho,
                Largo = dto.Largo,
                Calibre = dto.Calibre,

                Sufijo = dto.Sufijo,
                SufijoNombre = dto.SufijoNombre,

                SufijoReconocido = dto.SufijoReconocido,
                EsPosconsumo = dto.EsPosconsumo,
                EsBiodegradable = dto.EsBiodegradable,
                EsCompostable = dto.EsCompostable,

                CantidadKg = dto.CantidadKg,
                NombreOperario = dto.NombreOperario,
                Turno = dto.Turno,

                FechaRegistro = DateTime.Now,
                UsuarioRegistro = _currentUserService.Usuario
            };

            _context.MovimientosRetal.Add(movimiento);

            await _context.SaveChangesAsync();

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

            // TOTAL DE REGISTROS
            var totalRegistros = await query.CountAsync();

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
                TotalPaginas = totalPaginas
            };
        }
    }
}
