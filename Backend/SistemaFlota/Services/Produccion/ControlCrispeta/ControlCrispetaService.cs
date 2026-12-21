using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.Produccion.ControlCrispeta;
using SistemaFlota.Models.Costos.Inventario;
using SistemaFlota.Models.Costos.Inventario.InventarioBultos;
using SistemaFlota.Models.Produccion.ControlCrispeta;
using SistemaFlota.Models.Produccion.ControlCrispeta.InventariosCrispeta;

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
                    // BLOQUEAR INVENTARIO DE RETAL
                    var retalesBloqueados = await _context.InventariosRetal
                        .FromSqlInterpolated($@"
                    SELECT *
                    FROM inventario_retal
                    WHERE Id = {dto.InventarioRetalId}
                    FOR UPDATE")
                        .ToListAsync();

                    var inventario = retalesBloqueados.FirstOrDefault();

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

                    // IDENTIFICAR PROCEDENCIA
                    var procedencia = NormalizarTexto(inventario.Material);

                    if (procedencia == "POSINDUSTRIAL")
                        procedencia = "POSTINDUSTRIAL";

                    var procedenciasValidas = new[]
                    {
                "ORIGINAL",
                "POSCONSUMO",
                "POSTINDUSTRIAL",
                "TORTA"
            };

                    if (!procedenciasValidas.Contains(procedencia))
                        throw new InvalidOperationException(
                            $"La procedencia '{inventario.Material}' no es válida.");

                    // NORMALIZAR COLOR Y DENSIDAD
                    var color = NormalizarTexto(inventario.Color);
                    var densidad = NormalizarTexto(inventario.Densidad);

                    // VALIDAR COMBINACIONES PERMITIDAS
                    var combinacionValida =
                        (densidad == "ALTA" &&
                         color == "BLANCO" &&
                         (procedencia == "ORIGINAL" ||
                          procedencia == "POSCONSUMO" ||
                          procedencia == "POSTINDUSTRIAL"))

                        || (densidad == "ALTA" &&
                            color == "NEGRO")

                        || (densidad == "ALTA" &&
                            color == "TRANSPARENTE" &&
                            (procedencia == "ORIGINAL" ||
                             procedencia == "POSTINDUSTRIAL"))

                        || (densidad == "BAJA" &&
                            (color == "BLANCO" || color == "NEGRO") &&
                            (procedencia == "ORIGINAL" ||
                             procedencia == "POSCONSUMO" ||
                             procedencia == "POSTINDUSTRIAL"))

                        || (densidad == "BAJA" &&
                            color == "TRANSPARENTE" &&
                            (procedencia == "ORIGINAL" ||
                             procedencia == "POSTINDUSTRIAL"));

                    if (procedencia == "TORTA")
                    {
                        combinacionValida =
                            color == "NEGRO" &&
                            (densidad == "ALTA" || densidad == "BAJA");
                    }

                    if (!combinacionValida)
                        throw new InvalidOperationException(
                            $"La combinación {procedencia} - {densidad} - {color} " +
                            "no está permitida.");

                    // BUSCAR PROVEEDOR PLANTA
                    var proveedorPlanta = await _context.Proveedores
                        .FirstOrDefaultAsync(x =>
                            x.Nombre.Trim().ToUpper() == "PLANTA" &&
                            x.Activo);

                    if (proveedorPlanta == null)
                        throw new InvalidOperationException(
                            "El proveedor PLANTA no existe o está inactivo.");

                    // BUSCAR MATERIAL EN EL CATÁLOGO
                    var nombreEsperado =
                        $"CRISPETA {densidad} {color} {procedencia}";

                    var materiales = await _context.Materiales
                        .Where(x =>
                            x.IdProveedor == proveedorPlanta.IdProveedor &&
                            x.Activo &&
                            x.NombreMaterial.ToUpper().StartsWith("CRISPETA"))
                        .ToListAsync();

                    var coincidencias = materiales
                        .Where(x =>
                            NormalizarTexto(x.NombreMaterial) ==
                                NormalizarTexto(nombreEsperado) &&
                            NormalizarTexto(x.Densidad) == densidad &&
                            NormalizarTexto(x.Color ?? "") == color)
                        .ToList();

                    if (coincidencias.Count == 0)
                        throw new InvalidOperationException(
                            $"El material {nombreEsperado} no existe en el catálogo " +
                            "de materiales del proveedor PLANTA.");

                    if (coincidencias.Count > 1)
                        throw new InvalidOperationException(
                            $"Existen varios registros para {nombreEsperado}. " +
                            "Verifique el catálogo de materiales.");

                    var materialEncontrado = coincidencias.First();

                    // BLOQUEAR MATERIAL
                    var materialesBloqueados = await _context.Materiales
                        .FromSqlInterpolated($@"
                    SELECT *
                    FROM Materiales
                    WHERE IdMaterial = {materialEncontrado.IdMaterial}
                    FOR UPDATE")
                        .ToListAsync();

                    var materialCostos = materialesBloqueados.FirstOrDefault();

                    if (materialCostos == null)
                        throw new InvalidOperationException(
                            "No fue posible encontrar el material en el catálogo.");

                    // BLOQUEAR INVENTARIO DE COSTOS
                    var inventariosBloqueados = await _context.Inventarios
                        .FromSqlInterpolated($@"
                    SELECT *
                    FROM Inventarios
                    WHERE MaterialId = {materialCostos.IdMaterial}
                      AND Color = {color}
                    FOR UPDATE")
                        .ToListAsync();

                    var inventarioCostos = inventariosBloqueados.FirstOrDefault();

                    // Crear inventario de costos si no existe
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

                    // Sumar peso al inventario de costos
                    inventarioCostos.StockActual += dto.Peso;

                    inventarioCostos.ValorInventario =
                        inventarioCostos.StockActual *
                        inventarioCostos.CostoPromedio;

                    inventarioCostos.FechaActualizacion = DateTime.Now;


                    // ACTUALIZAR INVENTARIO ACUMULADO
                    var materialInventario = NormalizarTexto(procedencia);

                    if (materialInventario == "POSINDUSTRIAL")
                    {
                        materialInventario = "POSTINDUSTRIAL";
                    }

                    // Buscar inventario por tipo de material, densidad y color
                    var inventariosCrispetaBloqueados =
                        await _context.InventariosCripeta
                            .FromSqlInterpolated($@"
                                SELECT *
                                FROM inventario_cripeta
                                WHERE Material = {materialInventario}
                                  AND Densidad = {densidad}
                                  AND Color = {color}
                                FOR UPDATE")
                            .ToListAsync();

                    var inventarioCrispeta =
                        inventariosCrispetaBloqueados.FirstOrDefault();

                    // Crear fila si todavía no existe
                    if (inventarioCrispeta == null)
                    {
                        inventarioCrispeta = new InventarioCripeta
                        {
                            Material = materialInventario,
                            Densidad = densidad,
                            Color = color,
                            TotalEntradasKg = 0,
                            TotalSalidasKg = 0,
                            StockActualKg = 0,
                            Estado = "SIN STOCK"
                        };

                        _context.InventariosCripeta.Add(inventarioCrispeta);
                    }

                    // Acumular entrada de Crispeta
                    inventarioCrispeta.TotalEntradasKg += dto.Peso;

                    // Actualizar stock acumulado
                    inventarioCrispeta.StockActualKg += dto.Peso;

                    // Actualizar estado
                    inventarioCrispeta.Estado =
                        inventarioCrispeta.StockActualKg >= 200
                            ? "OPTIMO"
                            : inventarioCrispeta.StockActualKg > 0
                                ? "CRITICO"
                                : "SIN STOCK";


                    // REGISTRAR PRODUCCIÓN INDIVIDUAL
                    var registro = new RegistroCrispeta
                    {
                        InventarioRetalId = dto.InventarioRetalId,
                        Operario = dto.Operario.Trim(),
                        Bultos = dto.Bultos,
                        Peso = dto.Peso,
                        Turno = dto.Turno.Trim(),
                        FechaIngreso = DateTime.Now
                    };

                    _context.RegistrosCrispeta.Add(registro);

                    // 11. DESCONTAR INVENTARIO DE RETAL
                    inventario.StockActualKg -= dto.Peso;
                    inventario.TotalSalidasKg += dto.Peso;

                    inventario.Estado =
                        inventario.StockActualKg >= 200
                            ? "OPTIMO"
                            : inventario.StockActualKg > 0
                                ? "CRITICO"
                                : "SIN STOCK";

                    // GUARDAR TODOS LOS CAMBIOS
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

        // NORMALIZAR TEXTO
        private static string NormalizarTexto(string texto)
        {
            return texto
                .Trim()
                .ToUpperInvariant()
                .Replace("-", "")
                .Replace(" ", "")
                .Replace("_", "");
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
