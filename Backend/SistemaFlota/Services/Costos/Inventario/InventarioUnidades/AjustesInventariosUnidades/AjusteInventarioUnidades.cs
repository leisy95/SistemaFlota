
using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.Costos.Inventario.InventarioUnidades;
using SistemaFlota.Models.Costos.Inventario.InventarioUnidad;
using SistemaFlota.Services.Auditorias.Base;
using SistemaFlota.Services.Auth;
using SistemaFlota.Services.Consecutivos;

namespace SistemaFlota.Services.Costos.Inventario.InventarioUnidades.AjustesInventariosUnidades
{
    public class AjusteInventarioUnidades : BaseService, IAjusteInventarioUnidades
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IConsecutivoService _consecutivoService;

        public AjusteInventarioUnidades(
            AppDbContext context,
            ICurrentUserService currentUser,
            IConsecutivoService consecutivoService,
            AuditoriaService auditoria)
            : base(auditoria, currentUser)
        {
            _context = context;
            _currentUser = currentUser;
            _consecutivoService = consecutivoService;
        }


        public async Task<AjusteInventarioUnidadDto> CrearAsync(
            CrearAjusteInventarioUnidadDto dto)
        {
            if (dto.Cantidad <= 0)
                throw new Exception("La cantidad debe ser mayor que cero.");

            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            AjusteInventarioUnidad ajuste;
            var inventario = await _context.InventariosUnidades
                .Include(i => i.Material)
                .FirstOrDefaultAsync(i => i.Id == dto.InventarioUnidadId);

            try
            {
                if (inventario == null)
                    throw new Exception(
                        "El material no existe en el inventario de unidades.");

                var stockAnterior = inventario.StockActual;
                var stockNuevo = stockAnterior;

                switch (dto.Tipo)
                {
                    case "Entrada":
                        stockNuevo += dto.Cantidad;
                        break;

                    case "Salida":
                        if (dto.Cantidad > stockAnterior)
                            throw new Exception(
                                "La cantidad supera el stock disponible.");

                        stockNuevo -= dto.Cantidad;
                        break;

                    default:
                        throw new Exception("Tipo de ajuste inválido.");
                }

                var numero = await _consecutivoService.GenerarAsync(
                    "AjusteInventarioUnidad");

                inventario.StockActual = stockNuevo;
                inventario.ValorInventario =
                    stockNuevo * inventario.CostoPromedio;
                inventario.FechaActualizacion = DateTime.Now;

                ajuste = new AjusteInventarioUnidad
                {
                    NumeroAjuste = numero,
                    Fecha = DateTime.Now,
                    InventarioUnidadId = inventario.Id,
                    Tipo = dto.Tipo,
                    Cantidad = dto.Cantidad,
                    StockAnterior = stockAnterior,
                    StockNuevo = stockNuevo,
                    CostoPromedio = inventario.CostoPromedio,
                    Motivo = dto.Motivo,
                    Observaciones = dto.Observaciones,
                    UsuarioId = _currentUser.IdUsuario!.Value
                };

                _context.AjustesInventarioUnidades.Add(ajuste);

                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }

            await AuditarAsync(
                "Crear",
                "AjusteInventarioUnidad",
                $"Se creó el ajuste {ajuste.NumeroAjuste} de tipo " +
                $"{ajuste.Tipo} para el inventario de unidades {inventario!.Id}. " +
                $"Stock anterior: {ajuste.StockAnterior}; " +
                $"stock nuevo: {ajuste.StockNuevo}. " +
                $"Motivo: {ajuste.Motivo}.",
                ajuste.Id
            );

            return new AjusteInventarioUnidadDto
            {
                Id = ajuste.Id,
                NumeroAjuste = ajuste.NumeroAjuste,
                Fecha = ajuste.Fecha,
                Material = inventario!.Material!.DescripcionCompra ?? "",
                Color = inventario.Color,
                Tipo = ajuste.Tipo,
                Cantidad = ajuste.Cantidad,
                StockAnterior = ajuste.StockAnterior,
                StockNuevo = ajuste.StockNuevo,
                Motivo = ajuste.Motivo,
                Observaciones = ajuste.Observaciones
            };
        }


        public async Task<InventarioUnidadAjusteDto> ObtenerInventarioAsync(int inventarioUnidadId)
        {
            var inventario = await _context.InventariosUnidades
                .Include(i => i.Material)
                .FirstOrDefaultAsync(i => i.Id == inventarioUnidadId);

            if (inventario == null)
                throw new Exception("El inventario de unidades no existe.");

            return new InventarioUnidadAjusteDto
            {
                InventarioUnidadId = inventario.Id,
                Material = inventario.Material!.DescripcionCompra ?? "",
                Color = inventario.Color,
                StockActual = inventario.StockActual,
                CostoPromedio = inventario.CostoPromedio
            };
        }

        public async Task<List<AjusteInventarioUnidadDto>> ObtenerHistorialAsync(int inventarioUnidadId)
        {
            return await _context.AjustesInventarioUnidades
                .AsNoTracking()
                .Where(a => a.InventarioUnidadId == inventarioUnidadId)
                .Include(a => a.InventarioUnidad)
                    .ThenInclude(i => i.Material)
                .Include(a => a.Usuario)
                .OrderByDescending(a => a.Fecha)
                .Select(a => new AjusteInventarioUnidadDto
                {
                    Id = a.Id,
                    NumeroAjuste = a.NumeroAjuste,
                    Fecha = a.Fecha,
                    Material = a.InventarioUnidad.Material!.DescripcionCompra ?? "",
                    Color = a.InventarioUnidad.Color,
                    Tipo = a.Tipo,
                    Cantidad = a.Cantidad,
                    StockAnterior = a.StockAnterior,
                    StockNuevo = a.StockNuevo,
                    Motivo = a.Motivo,
                    Observaciones = a.Observaciones,
                    Usuario = a.Usuario.Username
                })
                .ToListAsync();
        }
    }
}