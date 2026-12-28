
using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.Costos.RecepcionMercancia;
using SistemaFlota.Migrations;
using SistemaFlota.Models.Costos.RecepcionMercancias;
using SistemaFlota.Services.Auditorias.Base;
using SistemaFlota.Services.Auth;
using SistemaFlota.Services.Consecutivos;
using SistemaFlota.Services.Costos.Inventario.InventarioKg;
using SistemaFlota.Services.Notificaciones;

namespace SistemaFlota.Services.Costos.RecepcionMercancia
{
    public class RecepcionMercanciaService : BaseService, IRecepcionMercanciaService
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IConsecutivoService _consecutivoService;
        private readonly INotificacionRecepcionService _notificacion;
        private readonly IInventarioService _inventarioService;

        public RecepcionMercanciaService(
            AppDbContext context,
            ICurrentUserService currentUser,
            IConsecutivoService consecutivoService,
            INotificacionRecepcionService notificacion,
            IInventarioService inventarioService,
            SistemaFlota.AuditoriaService auditoria)
            : base(auditoria, currentUser)
        {
            _context = context;
            _currentUser = currentUser;
            _consecutivoService = consecutivoService;
            _notificacion = notificacion;
            _inventarioService = inventarioService;
        }

        // MÉTODO AUXILIAR: IDENTIFICAR UNIDAD DE MEDIDA

        private static string ObtenerUnidad(string? unidadMedida)
        {
            return string.Equals(
                unidadMedida?.Trim(),
                "UND",
                StringComparison.OrdinalIgnoreCase)
                    ? "UND"
                    : "KG";
        }

        // OBTENER RECEPCIONES
        public async Task<RecepcionMercanciaPaginadoDto> ObtenerAsync(
            string? search,
            DateTime? fechaInicio,
            DateTime? fechaFin,
            int? proveedorId,
            int page,
            int pageSize)
        {
            throw new NotImplementedException();
        }

        // OBTENER RECEPCIÓN POR ID
        public async Task<RecepcionMercanciaDto?> ObtenerPorIdAsync(int id)
        {
            var recepcion = await _context.RecepcionesMercancias
                .Include(r => r.OrdenCompra)
                    .ThenInclude(o => o.Proveedor)
                .Include(r => r.Detalles)
                    .ThenInclude(d => d.OrdenCompraDetalle)
                        .ThenInclude(o => o.Material)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recepcion == null)
                return null;

            return new RecepcionMercanciaDto
            {
                Id = recepcion.Id,
                ConsecutivoEntrada = recepcion.NumeroRecepcion,
                OrdenCompraId = recepcion.OrdenCompraId,
                NumeroOrden = recepcion.OrdenCompra!.Numero,
                Proveedor = recepcion.OrdenCompra.Proveedor!.Nombre,
                FechaRecepcion = recepcion.FechaRecepcion,
                Conductor = recepcion.Conductor,
                Transportadora = recepcion.Transportadora,
                EmbalajeAdecuado = recepcion.EmbalajeAdecuado,

                TotalKg = recepcion.Detalles.Sum(x => x.CantidadRecibida),
                TotalBultos = recepcion.Detalles.Sum(x => x.BultosRecibidos),
                TotalUnidades = recepcion.Detalles.Sum(x => x.UnidadesRecibidas),

                Detalles = recepcion.Detalles.Select(x => new RecepcionDetalleConsultaDto
                {
                    Material = x.OrdenCompraDetalle!.Material!.NombreMaterial,
                    UnidadMedida = ObtenerUnidad(x.OrdenCompraDetalle.UnidadMedida),
                    CantidadRecibida = x.CantidadRecibida,
                    UnidadesRecibidas = x.UnidadesRecibidas,
                    BultosRecibidos = x.BultosRecibidos,
                    LoteProveedor = x.LoteProveedor,
                    EstadoMaterial = x.EstadoMaterial,
                    NumeroEntrega = x.NumeroEntrega,
                    FechaEntrega = x.FechaEntrega,
                    ProcesadoInventario = x.ProcesadoInventario,
                    Observaciones = x.Observaciones
                }).ToList()
            };
        }

        // OBTENER FORMULARIO DE RECEPCIÓN
        public async Task<RecepcionFormularioDto?> ObtenerFormularioAsync(int ordenCompraId)
        {
            var orden = await _context.OrdenesCompra
                .Include(o => o.Proveedor)
                .Include(o => o.Detalles)
                    .ThenInclude(d => d.Material)
                .FirstOrDefaultAsync(o => o.Id == ordenCompraId);

            if (orden == null)
                return null;

            if (orden.Estado?.Equals(
                "Anulada",
                StringComparison.OrdinalIgnoreCase) == true)
            {
                throw new InvalidOperationException(
                    "No se puede registrar una recepción para una orden de compra anulada.");
            }

            var recepcionesAnteriores = await _context.RecepcionesMercancias
                .Where(r => r.OrdenCompraId == ordenCompraId)
                .SelectMany(r => r.Detalles)
                .ToListAsync();

            var items = orden.Detalles
                .Select(d =>
                {
                    var unidad = ObtenerUnidad(d.UnidadMedida);

                    var anteriores = recepcionesAnteriores
                        .Where(r => r.OrdenCompraDetalleId == d.Id)
                        .ToList();

                    var cantidadRecibida = anteriores
                        .Sum(r => r.CantidadRecibida);

                    var unidadesRecibidas = anteriores
                        .Sum(r => r.UnidadesRecibidas);

                    var bultosRecibidos = anteriores
                        .Sum(r => r.BultosRecibidos);

                    var cantidadPendiente = unidad == "KG"
                        ? Math.Max(0, d.CantidadKg - cantidadRecibida)
                        : 0;

                    var unidadesPendientes = unidad == "UND"
                        ? Math.Max(0, d.CantidadUnidades - unidadesRecibidas)
                        : 0;

                    var bultosPendientes = unidad == "KG"
                        ? Math.Max(0, d.Bultos - bultosRecibidos)
                        : 0;

                    return new RecepcionMercanciaDetalleFormularioDto
                    {
                        OrdenCompraDetalleId = d.Id,
                        MaterialId = d.MaterialId,
                        Material = d.Material?.NombreMaterial ?? string.Empty,

                        UnidadMedida = unidad,

                        // Pedido original
                        Cantidad = d.CantidadKg,
                        CantidadUnidades = d.CantidadUnidades,
                        Bultos = d.Bultos,

                        // Acumulado recibido
                        CantidadRecibida = cantidadRecibida,
                        UnidadesRecibidas = unidadesRecibidas,
                        BultosRecibidos = bultosRecibidos,

                        // Pendientes
                        CantidadPendiente = cantidadPendiente,
                        UnidadesPendientes = unidadesPendientes,
                        BultosPendientes = bultosPendientes
                    };
                })
                .Where(x =>
                    x.CantidadPendiente > 0 ||
                    x.UnidadesPendientes > 0 ||
                    x.BultosPendientes > 0)
                .ToList();

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == _currentUser.IdUsuario);

            return new RecepcionFormularioDto
            {
                OrdenCompraId = orden.Id,
                NumeroOrden = orden.Numero,
                Proveedor = orden.Proveedor?.Nombre ?? string.Empty,
                FechaOrden = orden.FechaOrden,
                Recibe = _currentUser.Nombre ?? string.Empty,
                Cargo = usuario?.Cargo ?? string.Empty,
                Items = items
            };
        }

        // CREAR RECEPCIÓN
        public async Task<RecepcionMercanciaDto> CrearAsync(
            CrearRecepcionMercanciaDto dto)
        {
            var usuarioId = _currentUser.IdUsuario;
            var nombreUsuario = _currentUser.Nombre;

            if (usuarioId == null)
            {
                throw new UnauthorizedAccessException(
                    "No se pudo identificar al usuario autenticado.");
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == usuarioId.Value);

            var cargoUsuario = usuario?.Cargo ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                throw new UnauthorizedAccessException(
                    "El usuario autenticado no tiene un nombre configurado.");
            }

            if (dto.Detalles == null || !dto.Detalles.Any())
            {
                throw new InvalidOperationException(
                    "Debe ingresar al menos un lote para registrar la recepción.");
            }

            var orden = await _context.OrdenesCompra
                .Include(o => o.Detalles)
                    .ThenInclude(d => d.Material)
                .Include(o => o.Proveedor)
                .FirstOrDefaultAsync(o => o.Id == dto.OrdenCompraId);

            if (orden == null)
                throw new Exception("La orden de compra no existe.");

            var estadosNoRecepcionables = new[]
            {
                "Anulada",
                "Recepcionada",
                "Confirmada"
            };

            if (estadosNoRecepcionables.Contains(
                orden.Estado ?? string.Empty,
                StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"No se puede registrar una recepción para una orden en estado '{orden.Estado}'.");
            }

            // Una sola recepción por orden de compra.
            var recepcion = await _context.RecepcionesMercancias
                .Include(r => r.Detalles)
                .FirstOrDefaultAsync(r => r.OrdenCompraId == dto.OrdenCompraId);

            if (recepcion == null)
            {
                var numeroRecepcion = await _consecutivoService
                    .GenerarAsync("RecepcionMercancia");

                recepcion = new Models.Costos.RecepcionMercancias.RecepcionMercancia
                {
                    OrdenCompraId = dto.OrdenCompraId,
                    NumeroRecepcion = numeroRecepcion,
                    Conductor = dto.Conductor,
                    Transportadora = dto.Transportadora,
                    TipoDocumento = dto.TipoDocumento,
                    EmbalajeAdecuado = dto.EmbalajeAdecuado,
                    Recibe = nombreUsuario,
                    Cargo = cargoUsuario,
                    Observaciones = dto.Observaciones,
                    FechaRecepcion = DateTime.Now,
                    NumeroUltimaEntrega = 0
                };

                _context.RecepcionesMercancias.Add(recepcion);
            }
            else
            {
                recepcion.Conductor = dto.Conductor;
                recepcion.Transportadora = dto.Transportadora;
                recepcion.TipoDocumento = dto.TipoDocumento;
                recepcion.EmbalajeAdecuado = dto.EmbalajeAdecuado;
                recepcion.Recibe = nombreUsuario;
                recepcion.Cargo = cargoUsuario;
                recepcion.Observaciones = dto.Observaciones;
            }

            var numeroEntrega = recepcion.NumeroUltimaEntrega + 1;
            var fechaEntrega = DateTime.Now;

            // Detalles recibidos anteriormente para esta orden.
            var recepcionesAnteriores = await _context.RecepcionesMercancias
                .Where(r => r.OrdenCompraId == dto.OrdenCompraId)
                .SelectMany(r => r.Detalles)
                .ToListAsync();

            var detallesOrdenIds = orden.Detalles
                .Select(d => d.Id)
                .ToHashSet();

            // VALIDAR CADA LOTE SEGÚN SU UNIDAD

            foreach (var item in dto.Detalles)
            {
                if (!detallesOrdenIds.Contains(item.OrdenCompraDetalleId))
                {
                    throw new InvalidOperationException(
                        $"El detalle {item.OrdenCompraDetalleId} no pertenece a la orden de compra.");
                }

                var detalleOrden = orden.Detalles
                    .First(d => d.Id == item.OrdenCompraDetalleId);

                var unidad = ObtenerUnidad(detalleOrden.UnidadMedida);

                if (unidad == "KG")
                {
                    if (item.CantidadRecibida <= 0)
                    {
                        throw new InvalidOperationException(
                            $"La cantidad recibida de {detalleOrden.Material?.NombreMaterial} debe ser mayor a cero.");
                    }

                    if (item.BultosRecibidos <= 0)
                    {
                        throw new InvalidOperationException(
                            $"Los bultos recibidos de {detalleOrden.Material?.NombreMaterial} deben ser mayores a cero.");
                    }

                    if (item.BultosRecibidos != decimal.Truncate(item.BultosRecibidos))
                    {
                        throw new InvalidOperationException(
                            $"Los bultos recibidos de {detalleOrden.Material?.NombreMaterial} deben ser un número entero.");
                    }

                    if (item.UnidadesRecibidas != 0)
                    {
                        throw new InvalidOperationException(
                            $"El material {detalleOrden.Material?.NombreMaterial} se recibe en KG, no en UND.");
                    }
                }
                else
                {
                    if (item.UnidadesRecibidas <= 0)
                    {
                        throw new InvalidOperationException(
                            $"Las unidades recibidas de {detalleOrden.Material?.NombreMaterial} deben ser mayores a cero.");
                    }

                    if (item.UnidadesRecibidas != decimal.Truncate(item.UnidadesRecibidas))
                    {
                        throw new InvalidOperationException(
                            $"Las unidades recibidas de {detalleOrden.Material?.NombreMaterial} deben ser un número entero.");
                    }

                    if (item.CantidadRecibida != 0 || item.BultosRecibidos != 0)
                    {
                        throw new InvalidOperationException(
                            $"El material {detalleOrden.Material?.NombreMaterial} se recibe en UND, no en KG ni bultos.");
                    }
                }

                if (string.IsNullOrWhiteSpace(item.LoteProveedor))
                {
                    throw new InvalidOperationException(
                        $"Debe ingresar el lote del proveedor para {detalleOrden.Material?.NombreMaterial}.");
                }

                if (string.IsNullOrWhiteSpace(item.EstadoMaterial))
                {
                    throw new InvalidOperationException(
                        $"Debe seleccionar el estado del material {detalleOrden.Material?.NombreMaterial}.");
                }
            }

            // VALIDAR ACUMULADOS DE LOS LOTES CONTRA LA ORDEN
            foreach (var grupo in dto.Detalles.GroupBy(x => x.OrdenCompraDetalleId))
            {
                var detalleOrden = orden.Detalles
                    .First(d => d.Id == grupo.Key);

                var unidad = ObtenerUnidad(detalleOrden.UnidadMedida);

                var anteriores = recepcionesAnteriores
                    .Where(r => r.OrdenCompraDetalleId == grupo.Key)
                    .ToList();

                if (unidad == "KG")
                {
                    var kgAnteriores = anteriores
                        .Sum(x => x.CantidadRecibida);

                    var bultosAnteriores = anteriores
                        .Sum(x => x.BultosRecibidos);

                    var kgNuevos = grupo
                        .Sum(x => x.CantidadRecibida);

                    var bultosNuevos = grupo
                        .Sum(x => x.BultosRecibidos);

                    var kgPendientes = Math.Max(
                        0,
                        detalleOrden.CantidadKg - kgAnteriores);

                    var bultosPendientes = Math.Max(
                        0,
                        detalleOrden.Bultos - bultosAnteriores);

                    if (kgNuevos > kgPendientes)
                    {
                        throw new InvalidOperationException(
                            $"La suma de los lotes de {detalleOrden.Material?.NombreMaterial} " +
                            $"supera los KG pendientes. Pendiente: {kgPendientes:N2} kg. " +
                            $"Ingresado: {kgNuevos:N2} kg.");
                    }

                    if (bultosNuevos > bultosPendientes)
                    {
                        throw new InvalidOperationException(
                            $"La suma de los lotes de {detalleOrden.Material?.NombreMaterial} " +
                            $"supera los bultos pendientes. Pendientes: {bultosPendientes:N0}. " +
                            $"Ingresados: {bultosNuevos:N0}.");
                    }
                }
                else
                {
                    var unidadesAnteriores = anteriores
                        .Sum(x => x.UnidadesRecibidas);

                    var unidadesNuevas = grupo
                        .Sum(x => x.UnidadesRecibidas);

                    var unidadesPendientes = Math.Max(
                        0,
                        detalleOrden.CantidadUnidades - unidadesAnteriores);

                    if (unidadesNuevas > unidadesPendientes)
                    {
                        throw new InvalidOperationException(
                            $"La suma de los lotes de {detalleOrden.Material?.NombreMaterial} " +
                            $"supera las unidades pendientes. Pendientes: {unidadesPendientes:N0}. " +
                            $"Ingresadas: {unidadesNuevas:N0}.");
                    }
                }
            }

            // CREAR UN REGISTRO INDEPENDIENTE POR CADA LOTE
            foreach (var item in dto.Detalles)
            {
                var detalle = new RecepcionMercanciaDetalle
                {
                    OrdenCompraDetalleId = item.OrdenCompraDetalleId,
                    CantidadRecibida = item.CantidadRecibida,
                    BultosRecibidos = item.BultosRecibidos,
                    UnidadesRecibidas = item.UnidadesRecibidas,
                    LoteProveedor = item.LoteProveedor.Trim(),
                    EstadoMaterial = item.EstadoMaterial.Trim(),
                    Observaciones = item.Observaciones,
                    NumeroEntrega = numeroEntrega,
                    FechaEntrega = fechaEntrega,
                    ProcesadoInventario = false
                };

                recepcion.Detalles.Add(detalle);
            }

            var cantidadDetallesNuevos = dto.Detalles.Count;

            recepcion.NumeroUltimaEntrega = numeroEntrega;

            await _context.SaveChangesAsync();

            // CONSULTAR TODOS LOS DETALLES RECIBIDOS

            var todosLosDetallesRecibidos = await _context.RecepcionesMercancias
                .Where(r => r.OrdenCompraId == dto.OrdenCompraId)
                .SelectMany(r => r.Detalles)
                .ToListAsync();

            // DETERMINAR SI LA ORDEN ESTÁ COMPLETA

            var ordenCompleta = orden.Detalles.All(d =>
            {
                var recibidos = todosLosDetallesRecibidos
                    .Where(r => r.OrdenCompraDetalleId == d.Id)
                    .ToList();

                var unidad = ObtenerUnidad(d.UnidadMedida);

                if (unidad == "KG")
                {
                    var kgRecibidos = recibidos
                        .Sum(x => x.CantidadRecibida);

                    var bultosRecibidos = recibidos
                        .Sum(x => x.BultosRecibidos);

                    return kgRecibidos >= d.CantidadKg &&
                           bultosRecibidos >= d.Bultos;
                }

                return recibidos.Sum(x => x.UnidadesRecibidas)
                    >= d.CantidadUnidades;
            });

            orden.Estado = ordenCompleta
                ? "Recepcionada"
                : "Parcial";

            await _context.SaveChangesAsync();

            // AUDITORÍA

            await AuditarAsync(
                "Crear",
                "RecepcionMercancia",
                $"Se registró la recepción {recepcion.NumeroRecepcion} " +
                $"para la orden de compra {orden.Numero}. " +
                $"Proveedor: {orden.Proveedor?.Nombre ?? "No especificado"}. " +
                $"Entrega número: {numeroEntrega}. " +
                $"Cantidad de lotes recibidos en esta entrega: {cantidadDetallesNuevos}. " +
                $"Estado de la orden: {orden.Estado}.",
                recepcion.Id);

            // NOTIFICACIONES

            await _notificacion.EnviarRecepcionMercanciaAsync(
                recepcion.Id,
                dto.Usuarios);

            // RETORNAR TOTALES DE TODA LA RECEPCIÓN

            return new RecepcionMercanciaDto
            {
                Id = recepcion.Id,
                ConsecutivoEntrada = recepcion.NumeroRecepcion,
                OrdenCompraId = recepcion.OrdenCompraId,
                NumeroOrden = orden.Numero,
                Proveedor = orden.Proveedor?.Nombre ?? string.Empty,
                FechaRecepcion = recepcion.FechaRecepcion,
                Conductor = recepcion.Conductor,
                Transportadora = recepcion.Transportadora,
                EmbalajeAdecuado = recepcion.EmbalajeAdecuado,

                TotalKg = todosLosDetallesRecibidos
                    .Sum(x => x.CantidadRecibida),

                TotalBultos = todosLosDetallesRecibidos
                    .Sum(x => x.BultosRecibidos),

                TotalUnidades = todosLosDetallesRecibidos
                    .Sum(x => x.UnidadesRecibidas)
            };
        }

        // CONFIRMAR RECEPCIÓN E INGRESAR AL INVENTARIO
        public async Task ConfirmarRecepcionAsync(int id)
        {
            var recepcion = await _context.RecepcionesMercancias
                .Include(r => r.OrdenCompra)
                    .ThenInclude(o => o.Detalles)
                .Include(r => r.Detalles)
                    .ThenInclude(d => d.OrdenCompraDetalle)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recepcion == null)
                throw new Exception("La recepción no existe.");

            if (recepcion.OrdenCompra == null)
                throw new Exception("La orden de compra no existe.");

            var detallesPendientes = recepcion.Detalles
                .Where(d => !d.ProcesadoInventario)
                .ToList();

            if (!detallesPendientes.Any())
            {
                throw new Exception(
                    "No existen materiales pendientes por ingresar al inventario.");
            }

            // Se conserva el servicio encargado del ingreso al inventario.
            await _inventarioService.ProcesarRecepcionAsync(id);

            var detallesRecibidos = await _context.RecepcionesMercancias
                .Where(r => r.OrdenCompraId == recepcion.OrdenCompraId)
                .SelectMany(r => r.Detalles)
                .ToListAsync();

            // Comprobar la orden según su unidad de medida.
            var ordenCompleta = recepcion.OrdenCompra.Detalles.All(d =>
            {
                var recibidos = detallesRecibidos
                    .Where(x => x.OrdenCompraDetalleId == d.Id)
                    .ToList();

                var unidad = ObtenerUnidad(d.UnidadMedida);

                if (unidad == "KG")
                {
                    var kgRecibidos = recibidos
                        .Sum(x => x.CantidadRecibida);

                    var bultosRecibidos = recibidos
                        .Sum(x => x.BultosRecibidos);

                    return kgRecibidos >= d.CantidadKg &&
                           bultosRecibidos >= d.Bultos;
                }

                return recibidos.Sum(x => x.UnidadesRecibidas)
                    >= d.CantidadUnidades;
            });

            if (ordenCompleta)
            {
                recepcion.OrdenCompra.Estado = "Confirmada";
                recepcion.FechaConfirmacion = DateTime.Now;
                recepcion.UsuarioConfirmacionId =
                    _currentUser.IdUsuario!.Value;
            }
            else
            {
                recepcion.OrdenCompra.Estado = "Parcial";
            }

            await _context.SaveChangesAsync();

            var totalKgProcesados = detallesPendientes
                .Sum(d => d.CantidadRecibida);

            var totalBultosProcesados = detallesPendientes
                .Sum(d => d.BultosRecibidos);

            var totalUnidadesProcesadas = detallesPendientes
                .Sum(d => d.UnidadesRecibidas);

            await AuditarAsync(
                "Confirmar",
                "RecepcionMercancia",
                $"Se confirmó el ingreso al inventario de la recepción " +
                $"{recepcion.NumeroRecepcion}, correspondiente a la orden " +
                $"{recepcion.OrdenCompra.Numero}. " +
                $"Se ingresaron {totalKgProcesados:N2} kg, " +
                $"{totalBultosProcesados:N0} bultos y " +
                $"{totalUnidadesProcesadas:N0} unidades, distribuidos en " +
                $"{detallesPendientes.Count} " +
                $"{(detallesPendientes.Count == 1 ? "detalle" : "detalles")}. " +
                $"Estado final de la orden: {recepcion.OrdenCompra.Estado}.",
                recepcion.Id);
        }

        // CONFIRMAR PARCIALMENTE Y CERRAR ORDEN
        public async Task ConfirmarParcialmenteAsync(int id, string motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
                throw new InvalidOperationException(
                    "Debe ingresar el motivo del cierre parcial.");

            var usuarioId = _currentUser.IdUsuario;

            if (usuarioId == null)
                throw new UnauthorizedAccessException(
                    "No se pudo identificar al usuario autenticado.");

            var recepcion = await _context.RecepcionesMercancias
                .Include(r => r.OrdenCompra)
                    .ThenInclude(o => o.Detalles)
                .Include(r => r.Detalles)
                    .ThenInclude(d => d.OrdenCompraDetalle)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recepcion == null)
                throw new Exception("La recepción no existe.");

            var orden = recepcion.OrdenCompra;

            if (orden == null)
                throw new Exception("La orden de compra no existe.");

            if (string.Equals(orden.Estado, "Anulada",
                StringComparison.OrdinalIgnoreCase) ||
                string.Equals(orden.Estado, "Confirmada",
                StringComparison.OrdinalIgnoreCase) ||
                string.Equals(orden.Estado, "Confirmada parcialmente",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"No se puede cerrar parcialmente una orden en estado '{orden.Estado}'.");
            }

            if (!recepcion.Detalles.Any())
                throw new InvalidOperationException(
                    "No existen materiales recibidos para cerrar la orden.");

            // Verificar que realmente falten cantidades por recibir.
            var ordenCompleta = orden.Detalles.All(d =>
            {
                var recibidos = recepcion.Detalles
                    .Where(x => x.OrdenCompraDetalleId == d.Id)
                    .ToList();

                if (ObtenerUnidad(d.UnidadMedida) == "KG")
                {
                    return recibidos.Sum(x => x.CantidadRecibida) >= d.CantidadKg &&
                           recibidos.Sum(x => x.BultosRecibidos) >= d.Bultos;
                }

                return recibidos.Sum(x => x.UnidadesRecibidas) >= d.CantidadUnidades;
            });

            if (ordenCompleta)
                throw new InvalidOperationException(
                    "La orden está completa. Debe utilizar la confirmación normal.");

            // Ingresar únicamente los lotes que todavía no han sido procesados.
            var detallesPendientes = recepcion.Detalles
                .Where(d => !d.ProcesadoInventario)
                .ToList();

            if (detallesPendientes.Any())
                await _inventarioService.ProcesarRecepcionAsync(id);

            // Cerrar definitivamente la orden.
            orden.Estado = "Confirmada parcialmente";
            orden.MotivoCierreParcial = motivo.Trim();
            orden.FechaCierreParcial = DateTime.Now;
            orden.UsuarioCierreParcialId = usuarioId.Value;

            recepcion.FechaConfirmacion = DateTime.Now;
            recepcion.UsuarioConfirmacionId = usuarioId.Value;

            await _context.SaveChangesAsync();

            await AuditarAsync(
                "Confirmar parcialmente",
                "RecepcionMercancia",
                $"Se confirmó parcialmente y se cerró la orden de compra " +
                $"{orden.Numero}. Motivo: {motivo.Trim()}. " +
                $"Lotes ingresados al inventario: {detallesPendientes.Count}.",
                recepcion.Id);
        }

        public async Task<bool> ActualizarAsync(
            int id,
            ActualizarRecepcionMercanciaDto dto)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> EliminarAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<FiltrosRecepcionMercanciaDto> ObtenerFiltrosAsync()
        {
            throw new NotImplementedException();
        }
    }
}
