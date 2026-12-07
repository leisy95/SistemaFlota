using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.Produccion.ControlCrispeta;
using SistemaFlota.Models.Costos.Inventario;
using SistemaFlota.Models.Costos.Inventario.InventarioBultos;
using SistemaFlota.Models.Produccion.ControlCrispeta;

namespace SistemaFlota.Services.Produccion.ControlCrispeta
{
    public class ControlCrispetaService : IControlCrispetaService
    {
        private readonly AppDbContext _context;

        public ControlCrispetaService(AppDbContext context)
        {
            _context = context;
        }

        // CONSULTAR INVENTARIO DISPONIBLE
        public async Task<List<InventarioCrispetaDto>> ObtenerInventarioDisponibleAsync()
        {
            return await _context.InventariosRetal
                .AsNoTracking()
                .Where(x => x.StockActualKg > 0)
                .OrderBy(x => x.Material)
                .ThenBy(x => x.Densidad)
                .ThenBy(x => x.Color)
                .Select(x => new InventarioCrispetaDto
                {
                    Id = x.Id,
                    Material = x.Material,
                    Densidad = x.Densidad,
                    Color = x.Color,
                    StockActualKg = x.StockActualKg,
                    StockEnBultos = x.StockEnBultos,
                    Estado = x.Estado
                })
                .ToListAsync();
        }

        // REGISTRAR CRISPETA
        public async Task<bool> RegistrarCrispetaAsync(RegistrarCrispetaDto dto)
        {
            var estrategia = _context.Database.CreateExecutionStrategy();

            return await estrategia.ExecuteAsync(async () =>
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                try
                {
                    var inventario = await _context.InventariosRetal
                        .FirstOrDefaultAsync(x => x.Id == dto.InventarioRetalId);

                    if (inventario == null)
                        throw new InvalidOperationException(
                            "El material seleccionado no existe en el inventario.");

                    if (dto.Peso < 0.001m)
                        throw new InvalidOperationException(
                            "El peso debe ser como mínimo 0.001 kg.");

                    if (inventario.StockActualKg < dto.Peso)
                        throw new InvalidOperationException(
                            $"Stock insuficiente. Disponible: {inventario.StockActualKg:N3} kg. " +
                            $"Solicitado: {dto.Peso:N3} kg.");

                    // IDENTIFICAR MATERIAL POST-INDUSTRIAL
                    if (inventario.Material.Contains(
                        "POST-INDUSTRIAL",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        // BUSCAR MATERIAL EN EL CATÁLOGO DE COSTOS
                        var materialCostos = await _context.Materiales
                            .FirstOrDefaultAsync(x =>
                                x.NombreMaterial.ToUpper() ==
                                "CRISPETA POST-INDUSTRIAL");

                        if (materialCostos == null)
                            throw new InvalidOperationException(
                                "No existe Crispeta Post-Industrial en el catálogo de materiales.");

                        // NORMALIZAR COLOR
                        var color = inventario.Color.Trim().ToUpper();

                        // BUSCAR INVENTARIO POR MATERIAL Y COLOR
                        // LA DENSIDAD LA DEFINE EL MATERIAL DEL CATÁLOGO
                        var inventarioCostos = await _context.Inventarios
                            .FirstOrDefaultAsync(x =>
                                x.MaterialId == materialCostos.IdMaterial &&
                                x.Color.ToUpper() == color);

                        // CREAR INVENTARIO SI NO EXISTE
                        if (inventarioCostos == null)
                        {
                            inventarioCostos = new Inventario
                            {
                                MaterialId = materialCostos.IdMaterial,
                                Color = color,
                                StockActual = 0,
                                CostoPromedio = materialCostos.PrecioBaseKg,
                                ValorInventario = 0,
                                FechaCreacion = DateTime.Now,
                                FechaActualizacion = DateTime.Now
                            };

                            _context.Inventarios.Add(inventarioCostos);
                        }

                        // SUMAR PESO AL INVENTARIO DE COSTOS
                        inventarioCostos.StockActual += dto.Peso;

                        // CONSERVAR COSTO PROMEDIO Y RECALCULAR VALOR
                        inventarioCostos.ValorInventario =
                            inventarioCostos.StockActual *
                            inventarioCostos.CostoPromedio;

                        inventarioCostos.FechaActualizacion = DateTime.Now;
                    }

                    // REGISTRAR CRISPETA
                    var registro = new RegistroCrispeta
                    {
                        InventarioRetalId = dto.InventarioRetalId,
                        Operario = dto.Operario.Trim(),
                        Bultos = dto.Bultos,
                        Peso = dto.Peso,
                        Turno = dto.Turno.Trim(),
                        FechaIngreso = DateTime.Now
                    };

                    // DESCONTAR INVENTARIO DE RETAL
                    inventario.StockActualKg -= dto.Peso;
                    inventario.TotalSalidasKg += dto.Peso;

                    // ACTUALIZAR BULTOS Y ESTADO
                    inventario.StockEnBultos = (int)Math.Floor(
                        inventario.StockActualKg / 20m
                    );

                    inventario.Estado = inventario.StockEnBultos >= 10
                        ? "OPTIMO"
                        : inventario.StockEnBultos > 0
                            ? "CRITICO"
                            : "SIN STOCK";

                    _context.RegistrosCrispeta.Add(registro);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return true;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }

        // CONSULTAR REGISTROS
        public async Task<List<CrispetaDto>> ObtenerRegistrosAsync()
        {
            return await _context.RegistrosCrispeta
                .AsNoTracking()
                .OrderByDescending(x => x.FechaIngreso)
                .Select(x => new CrispetaDto
                {
                    Id = x.Id,
                    InventarioRetalId = x.InventarioRetalId,
                    Material = x.InventarioRetal.Material,
                    Densidad = x.InventarioRetal.Densidad,
                    Color = x.InventarioRetal.Color,
                    Operario = x.Operario,
                    Bultos = x.Bultos,
                    Peso = x.Peso,
                    Turno = x.Turno,
                    FechaIngreso = x.FechaIngreso,
                    FechaModificacion = x.FechaModificacion
                })
                .ToListAsync();
        }
    }
}
