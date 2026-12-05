using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.Costos.OrdenCompra;
using SistemaFlota.Migrations;
using SistemaFlota.Models.Costos.OrdenesCompras;
using SistemaFlota.Models.Prov_Materiales.Materiales;
using SistemaFlota.Services.Auditorias;
using SistemaFlota.Services.Auditorias.Base;
using SistemaFlota.Services.Auth;
using SistemaFlota.Services.Consecutivos;
using SistemaFlota.Services.Email;

namespace SistemaFlota.Services.Costos.OrdenCompra
{
    public class OrdenCompraService
            : BaseService, IOrdenCompraService
    {
        private readonly AppDbContext _context;
        private readonly IConsecutivoService _consecutivoService;
        private readonly ICurrentUserService _currentUser;
        private readonly IEmailService _emailService;
        private readonly IOrdenCompraPdfService _ordenCompraPdfService;
        private readonly EmailTemplateService _emailTemplateService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OrdenCompraService(
            AppDbContext context,
            IConsecutivoService consecutivoService,
            ICurrentUserService currentUser,
            IEmailService emailService,
            IOrdenCompraPdfService ordenCompraPdfService,
            EmailTemplateService emailTemplateService,
            IHttpContextAccessor httpContextAccessor,
            SistemaFlota.AuditoriaService auditoria)
            : base(auditoria, currentUser)
        {
            _context = context;
            _consecutivoService = consecutivoService;
            _currentUser = currentUser;
            _emailService = emailService;
            _ordenCompraPdfService = ordenCompraPdfService;
            _emailTemplateService = emailTemplateService;
            _httpContextAccessor = httpContextAccessor;
        }

        private async Task ValidarProveedorAsync(int proveedorId)
        {
            var existe = await _context.Proveedores
                .AnyAsync(x => x.IdProveedor == proveedorId);

            if (!existe)
                throw new Exception("El proveedor seleccionado no existe.");
        }

        private async Task ValidarMaterialesAsync(
            int proveedorId,
            List<CrearOrdenCompraDetalleDto> detalles)
        {
            var ids = detalles
                .Select(x => x.MaterialId)
                .Distinct()
                .ToList();

            var materiales = await _context.Materiales
                .Where(x => ids.Contains(x.IdMaterial))
                .Select(x => new
                {
                    x.IdMaterial,
                    x.IdProveedor
                })
                .ToListAsync();

            var faltantes = ids
                .Except(materiales.Select(x => x.IdMaterial))
                .ToList();

            if (faltantes.Any())
            {
                throw new Exception(
                    $"No existen los materiales: {string.Join(", ", faltantes)}");
            }

            var materialesOtroProveedor = materiales
                .Where(x => x.IdProveedor != proveedorId)
                .Select(x => x.IdMaterial)
                .ToList();

            if (materialesOtroProveedor.Any())
            {
                throw new Exception(
                    "Uno o más materiales no pertenecen al proveedor seleccionado.");
            }
        }

        // Validar fecha entrega
        private void ValidarFechas(DateTime fechaOrden, DateTime? fechaEntrega)
        {
            if (!fechaEntrega.HasValue)
                return;

            if (fechaEntrega.Value.Date < fechaOrden.Date)
            {
                throw new Exception(
                    $"La fecha de entrega no puede ser anterior a la fecha de orden."
                );
            }
        }


        private (
            decimal totalKg,
            decimal totalBultos,
            decimal totalUnidades,
            decimal subtotal,
            decimal valorImpuesto,
            decimal totalPagar)
        CalcularTotales(
            List<CrearOrdenCompraDetalleDto> detalles,
            decimal porcentajeImpuesto)
        {
            decimal totalKg = 0;
            decimal totalBultos = 0;
            decimal totalUnidades = 0;
            decimal subtotal = 0;

            foreach (var item in detalles)
            {
                var unidad = string.IsNullOrWhiteSpace(item.UnidadMedida)
                    ? "KG"
                    : item.UnidadMedida.Trim().ToUpperInvariant();

                if (unidad == "KG")
                {
                    if (item.CantidadKg <= 0 ||
                        item.KgPorBulto <= 0 ||
                        item.CostoKg <= 0)
                    {
                        throw new Exception(
                            "La cantidad en KG, los KG por bulto y el costo por KG deben ser mayores a cero.");
                    }

                    var bultos = Math.Ceiling(
                        item.CantidadKg / item.KgPorBulto);

                    totalKg += item.CantidadKg;
                    totalBultos += bultos;
                    subtotal += item.CantidadKg * item.CostoKg;
                }
                else if (unidad == "UND")
                {
                    if (item.CantidadUnidades <= 0 ||
                        item.CostoUnidad <= 0)
                    {
                        throw new Exception(
                            "La cantidad de unidades y el costo por unidad deben ser mayores a cero.");
                    }

                    totalUnidades += item.CantidadUnidades;
                    subtotal += item.CantidadUnidades * item.CostoUnidad;
                }
                else
                {
                    throw new Exception(
                        "La unidad de medida debe ser KG o UND.");
                }
            }

            var valorImpuesto = subtotal * (porcentajeImpuesto / 100m);
            var totalPagar = subtotal + valorImpuesto;

            return (
                totalKg,
                totalBultos,
                totalUnidades,
                subtotal,
                valorImpuesto,
                totalPagar
            );
        }

        public async Task<OrdenCompraPaginadoDto> ObtenerAsync(
             string? search,
             string? estado,
             int? proveedorId,
             string? formaPago,
             DateTime? fechaInicio,
             DateTime? fechaFin,
             int page,
             int pageSize)
                {
            var query = _context.OrdenesCompra
                .AsNoTracking()
                .Include(x => x.Proveedor)
                .Include(x => x.UsuarioCreacion)
                .Include(x => x.UsuarioActualizacion)
                .AsQueryable();



            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(x => x.Numero.Contains(search) || x.Proveedor.Nombre.Contains(search));

            if (string.IsNullOrWhiteSpace(estado))
            {
                query = query.Where(x =>
                    x.Estado != "Anulada" &&
                    x.Estado != "Confirmada");
            }
            else
            {
                query = query.Where(x => x.Estado == estado);
            }

            if (proveedorId.HasValue)
                query = query.Where(x => x.ProveedorId == proveedorId);

            if (!string.IsNullOrWhiteSpace(formaPago))
                query = query.Where(x => x.FormaPago == formaPago);

            if (fechaInicio.HasValue)
                query = query.Where(x => x.FechaOrden >= fechaInicio.Value);

            if (fechaFin.HasValue)
                query = query.Where(x => x.FechaOrden <= fechaFin.Value);

            var totalRegistros = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.FechaCreacion)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new OrdenCompraDto
                {
                    Id = x.Id,
                    Numero = x.Numero,
                    ProveedorId = x.ProveedorId,
                    Proveedor = x.Proveedor.Nombre,
                    FechaOrden = x.FechaOrden,
                    FechaEntrega = x.FechaEntrega,
                    FormaPago = x.FormaPago,
                    LugarEntrega = x.LugarEntrega,
                    TotalItems = x.TotalItems,
                    TotalKg = x.TotalKg,
                    TotalBultos = x.TotalBultos,
                    TotalUnidades = x.TotalUnidades,
                    TotalPagar = x.TotalPagar,
                    Estado = x.Estado,
                    RecepcionId = x.RecepcionesMercancia
                        .OrderByDescending(r => r.FechaRecepcion)
                        .Select(r => (int?)r.Id)
                        .FirstOrDefault(),
                    Observaciones = x.Observaciones,

                    UsuarioCreacion = x.UsuarioCreacion != null
                        ? x.UsuarioCreacion.Username
                        : "",

                    FechaCreacion = x.FechaCreacion,

                    UsuarioActualizacion = x.UsuarioActualizacion != null
                        ? x.UsuarioActualizacion.Username
                        : "",

                    FechaActualizacion = x.FechaActualizacion,

                    KgRecibidos = _context.RecepcionesMercancias
                        .Where(r => r.OrdenCompraId == x.Id)
                        .SelectMany(r => r.Detalles)
                        .Sum(d => (decimal?)d.CantidadRecibida) ?? 0,

                                        BultosRecibidos = _context.RecepcionesMercancias
                        .Where(r => r.OrdenCompraId == x.Id)
                        .SelectMany(r => r.Detalles)
                        .Sum(d => (decimal?)d.BultosRecibidos) ?? 0
                                    })
                    .ToListAsync();

            foreach (var item in items)
            {
                item.KgRecibidos = Math.Max(0, item.KgRecibidos);
                item.BultosRecibidos = Math.Max(0, item.BultosRecibidos);

                item.KgPendientes = item.Estado == "Parcial"
                    ? Math.Max(0, item.TotalKg - item.KgRecibidos)
                    : 0;

                item.BultosPendientes = item.Estado == "Parcial"
                    ? Math.Max(0, item.TotalBultos - item.BultosRecibidos)
                    : 0;
            }

            foreach (var item in items)
            {
                if (item.KgRecibidos < 0)
                    item.KgRecibidos = 0;

                if (item.BultosRecibidos < 0)
                    item.BultosRecibidos = 0;

                if (item.KgPendientes < 0)
                    item.KgPendientes = 0;

                if (item.BultosPendientes < 0)
                    item.BultosPendientes = 0;
            }

            return new OrdenCompraPaginadoDto
            {
                Items = items,
                Total = totalRegistros,
                Pagina = page,
                PageSize = pageSize
            };
        }


        public async Task<OrdenCompraDto?> ObtenerPorIdAsync(int id)
        {
            return await _context.OrdenesCompra
                .AsNoTracking()
                .Include(x => x.Proveedor)
                .Include(x => x.Detalles)
                    .ThenInclude(d => d.Material)
                .Where(x => x.Id == id)
                .Select(x => new OrdenCompraDto
                {
                    Id = x.Id,
                    Numero = x.Numero,
                    ProveedorId = x.ProveedorId,
                    Proveedor = x.Proveedor.Nombre,
                    FechaOrden = x.FechaOrden,
                    FechaEntrega = x.FechaEntrega,
                    FormaPago = x.FormaPago,
                    LugarEntrega = x.LugarEntrega,

                    TotalItems = x.TotalItems,
                    TotalKg = x.TotalKg,
                    TotalBultos = x.TotalBultos,
                    TotalUnidades = x.TotalUnidades,

                    Subtotal = x.Subtotal,
                    TipoImpuesto = x.TipoImpuesto,
                    PorcentajeImpuesto = x.PorcentajeImpuesto,
                    ValorImpuesto = x.ValorImpuesto,
                    TotalPagar = x.TotalPagar,

                    Estado = x.Estado,
                    Observaciones = x.Observaciones,

                    Detalles = x.Detalles.Select(d => new OrdenCompraDetalleDto
                    {
                        Id = d.Id,
                        MaterialId = d.MaterialId,
                        Material = d.Material != null
                            ? d.Material.DescripcionCompra ?? ""
                            : "",
                        Color = d.Color,

                        UnidadMedida = d.UnidadMedida,

                        CantidadKg = d.CantidadKg,
                        KgPorBulto = d.KgPorBulto,
                        Bultos = d.Bultos,
                        CostoKg = d.CostoKg,

                        CantidadUnidades = d.CantidadUnidades,
                        CostoUnidad = d.CostoUnidad,

                        Subtotal = d.Subtotal
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }


        // Crear una orden de compra
        public async Task<OrdenCompraDto> CrearAsync(CrearOrdenCompraDto dto)
        {
            await ValidarProveedorAsync(dto.ProveedorId);

            await ValidarMaterialesAsync(
                dto.ProveedorId,
                dto.Detalles
            );

            ValidarFechas(dto.FechaOrden, dto.FechaEntrega);

            var (
                totalKg,
                totalBultos,
                totalUnidades,
                subtotal,
                valorImpuesto,
                totalPagar
            ) = CalcularTotales(
                dto.Detalles,
                dto.PorcentajeImpuesto
            );

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                try
                {
                    var numero = await _consecutivoService
                        .GenerarAsync("OrdenCompra");

                    var idUsuario = _currentUser.IdUsuario;

                    if (idUsuario == null)
                    {
                        throw new UnauthorizedAccessException(
                            "No se pudo identificar el usuario.");
                    }

                    var orden = new Models.Costos.OrdenesCompras.OrdenCompra
                    {
                        Numero = numero,
                        ProveedorId = dto.ProveedorId,
                        FechaOrden = dto.FechaOrden,
                        FechaEntrega = dto.FechaEntrega,
                        FormaPago = dto.FormaPago,
                        LugarEntrega = dto.LugarEntrega,
                        Observaciones = dto.Observaciones,

                        Estado = "Pendiente",
                        Activo = true,
                        FechaCreacion = DateTime.Now,
                        UsuarioCreacionId = idUsuario.Value,

                        TotalItems = dto.Detalles.Count,
                        TotalKg = totalKg,
                        TotalBultos = totalBultos,
                        TotalUnidades = totalUnidades,

                        Subtotal = subtotal,

                        TipoImpuesto = dto.TipoImpuesto,
                        PorcentajeImpuesto = dto.PorcentajeImpuesto,
                        ValorImpuesto = valorImpuesto,

                        TotalPagar = totalPagar
                    };

                    foreach (var item in dto.Detalles)
                    {
                        var unidad = string.IsNullOrWhiteSpace(item.UnidadMedida)
                            ? "KG"
                            : item.UnidadMedida.Trim().ToUpperInvariant();

                        decimal cantidadKg = 0;
                        decimal kgPorBulto = 0;
                        decimal bultos = 0;
                        decimal costoKg = 0;

                        decimal cantidadUnidades = 0;
                        decimal costoUnidad = 0;

                        decimal subtotalItem = 0;

                        if (unidad == "KG")
                        {
                            cantidadKg = item.CantidadKg;
                            kgPorBulto = item.KgPorBulto;
                            costoKg = item.CostoKg;

                            bultos = Math.Ceiling(
                                cantidadKg / kgPorBulto
                            );

                            subtotalItem = cantidadKg * costoKg;
                        }
                        else if (unidad == "UND")
                        {
                            cantidadUnidades = item.CantidadUnidades;
                            costoUnidad = item.CostoUnidad;

                            subtotalItem =
                                cantidadUnidades * costoUnidad;
                        }

                        orden.Detalles.Add(new OrdenCompraDetalle
                        {
                            MaterialId = item.MaterialId,
                            Color = item.Color,

                            UnidadMedida = unidad,

                            CantidadKg = cantidadKg,
                            KgPorBulto = kgPorBulto,
                            Bultos = bultos,
                            CostoKg = costoKg,

                            CantidadUnidades = cantidadUnidades,
                            CostoUnidad = costoUnidad,

                            Subtotal = subtotalItem
                        });
                    }

                    _context.OrdenesCompra.Add(orden);

                    await _context.SaveChangesAsync();

                    var detalleAuditoria =
                        $"Orden de compra {orden.Numero} creada exitosamente.";

                    await AuditarAsync(
                        "Crear",
                        "OrdenCompra",
                        detalleAuditoria,
                        orden.Id
                    );

                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return new OrdenCompraDto
                    {
                        Id = orden.Id,
                        Numero = orden.Numero,
                        ProveedorId = orden.ProveedorId,

                        TotalKg = orden.TotalKg,
                        TotalBultos = orden.TotalBultos,
                        TotalUnidades = orden.TotalUnidades,

                        FormaPago = orden.FormaPago,
                        LugarEntrega = orden.LugarEntrega,

                        Subtotal = orden.Subtotal,

                        TipoImpuesto = orden.TipoImpuesto,
                        PorcentajeImpuesto = orden.PorcentajeImpuesto,
                        ValorImpuesto = orden.ValorImpuesto,

                        TotalPagar = orden.TotalPagar,
                        Estado = orden.Estado
                    };
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }


        public async Task<bool> ActualizarAsync(int id, ActualizarOrdenCompraDto dto)
        {
            await ValidarProveedorAsync(dto.ProveedorId);

            await ValidarMaterialesAsync(
                dto.ProveedorId,
                dto.Detalles
            );

            ValidarFechas(dto.FechaOrden, dto.FechaEntrega);

            var orden = await _context.OrdenesCompra
                .Include(x => x.Detalles)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (orden == null)
                throw new Exception("La orden de compra no existe.");

            var idUsuario = _currentUser.IdUsuario;

            if (idUsuario == null)
            {
                throw new UnauthorizedAccessException(
                    "No se pudo identificar el usuario."
                );
            }

            var (
                totalKg,
                totalBultos,
                totalUnidades,
                subtotal,
                valorImpuesto,
                totalPagar
            ) = CalcularTotales(
                dto.Detalles,
                dto.PorcentajeImpuesto
            );

            // Actualizar información general
            orden.ProveedorId = dto.ProveedorId;
            orden.FechaOrden = dto.FechaOrden;
            orden.FechaEntrega = dto.FechaEntrega;
            orden.FormaPago = dto.FormaPago;
            orden.LugarEntrega = dto.LugarEntrega;
            orden.Observaciones = dto.Observaciones;

            // Actualizar totales
            orden.TotalItems = dto.Detalles.Count;
            orden.TotalKg = totalKg;
            orden.TotalBultos = totalBultos;
            orden.TotalUnidades = totalUnidades;

            orden.Subtotal = subtotal;
            orden.TipoImpuesto = dto.TipoImpuesto;
            orden.PorcentajeImpuesto = dto.PorcentajeImpuesto;
            orden.ValorImpuesto = valorImpuesto;
            orden.TotalPagar = totalPagar;

            // Auditoría de actualización
            orden.UsuarioActualizacionId = idUsuario.Value;
            orden.FechaActualizacion = DateTime.Now;

            // Reemplazar detalles anteriores
            _context.OrdenesCompraDetalle.RemoveRange(orden.Detalles);

            foreach (var item in dto.Detalles)
            {
                var unidad = string.IsNullOrWhiteSpace(item.UnidadMedida)
                    ? "KG"
                    : item.UnidadMedida.Trim().ToUpperInvariant();

                decimal cantidadKg = 0;
                decimal kgPorBulto = 0;
                decimal bultos = 0;
                decimal costoKg = 0;

                decimal cantidadUnidades = 0;
                decimal costoUnidad = 0;

                decimal subtotalItem = 0;

                if (unidad == "KG")
                {
                    cantidadKg = item.CantidadKg;
                    kgPorBulto = item.KgPorBulto;
                    costoKg = item.CostoKg;

                    bultos = Math.Ceiling(
                        cantidadKg / kgPorBulto
                    );

                    subtotalItem = cantidadKg * costoKg;
                }
                else if (unidad == "UND")
                {
                    cantidadUnidades = item.CantidadUnidades;
                    costoUnidad = item.CostoUnidad;

                    subtotalItem = cantidadUnidades * costoUnidad;
                }
                else
                {
                    throw new Exception(
                        "La unidad de medida debe ser KG o UND."
                    );
                }

                orden.Detalles.Add(new OrdenCompraDetalle
                {
                    MaterialId = item.MaterialId,
                    Color = item.Color,

                    UnidadMedida = unidad,

                    CantidadKg = cantidadKg,
                    KgPorBulto = kgPorBulto,
                    Bultos = bultos,
                    CostoKg = costoKg,

                    CantidadUnidades = cantidadUnidades,
                    CostoUnidad = costoUnidad,

                    Subtotal = subtotalItem
                });
            }

            await _context.SaveChangesAsync();

            await AuditarAsync(
                "Actualizar",
                "OrdenCompra",
                $"Se actualizó la orden de compra {orden.Numero}.",
                orden.Id
            );

            return true;
        }

        // Enviar correo + pdf
        public async Task<bool> EnviarPorCorreoAsync(int id)
        {
            var orden = await _context.OrdenesCompra
                .Include(x => x.Proveedor)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (orden == null)
                throw new Exception("La orden de compra no existe.");

            if (orden.Estado == "Anulada")
                throw new Exception("No se puede enviar una orden anulada.");

            if (string.IsNullOrWhiteSpace(orden.Proveedor.CorreoElectronico))
                throw new Exception(
                    "El proveedor no tiene un correo configurado.");

            var idUsuario = _currentUser.IdUsuario;

            if (idUsuario == null)
            {
                throw new UnauthorizedAccessException(
                    "No se pudo identificar el usuario que realiza el envío.");
            }

            // Generar PDF
            byte[] pdf = await _ordenCompraPdfService.GenerarPdfAsync(id);

            // Generar HTML del correo
            string html = _emailTemplateService.OrdenCompra(
                orden.Numero,
                orden.Proveedor.Nombre,
                orden.FechaOrden);
                orden.CorreoEnviado = true;
                orden.FechaEnvioCorreo = DateTime.Now;
                orden.UsuarioEnvioCorreoId = idUsuario.Value;

            // Enviar correo con PDF adjunto
            await _emailService.EnviarAsync(
                orden.Proveedor.CorreoElectronico,
                $"Orden de compra {orden.Numero}",
                html,
                pdf,
                $"OrdenCompra-{orden.Numero}.pdf");

            await AuditarAsync(
                "EnviarCorreo",
                "OrdenCompra",
                $"Se envió por correo la orden de compra {orden.Numero} al proveedor {orden.Proveedor.Nombre}.",
                orden.Id);

            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<FiltrosOrdenCompraDto> ObtenerFiltrosAsync()
        {
            var estados = await _context.OrdenesCompra
                .AsNoTracking()
                .Where(x => !string.IsNullOrWhiteSpace(x.Estado))
                .Select(x => x.Estado)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            var proveedores = await _context.OrdenesCompra
                .AsNoTracking()
                .Where(x => x.Proveedor != null)
                .Select(x => new ProveedorOrdenCompraFiltroDto
                {
                    Id = x.ProveedorId,
                    Nombre = x.Proveedor!.Nombre
                })
                .Distinct()
                .OrderBy(x => x.Nombre)
                .ToListAsync();

            var formasPago = await _context.OrdenesCompra
                .AsNoTracking()
                .Where(x => !string.IsNullOrWhiteSpace(x.FormaPago))
                .Select(x => x.FormaPago)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            return new FiltrosOrdenCompraDto
            {
                Estados = estados,
                Proveedores = proveedores,
                FormasPago = formasPago
            };
        }

        // Anular orden 
        public async Task<bool> AnularAsync(int id)
        {
            var orden = await _context.OrdenesCompra
                .FirstOrDefaultAsync(x => x.Id == id);

            if (orden == null)
                throw new KeyNotFoundException("La orden de compra no existe.");

            if (orden.Estado == "Anulada")
                throw new InvalidOperationException("La orden de compra ya se encuentra anulada.");

            var estadosNoAnulables = new[]
            {
                    "Recepcionada",
                    "Parcial",
                    "Confirmada"
                };

            if (estadosNoAnulables.Contains(orden.Estado))
            {
                throw new InvalidOperationException(
                    $"No se puede anular una orden de compra en estado '{orden.Estado}'.");
            }

            var tieneRecepcion = await _context.RecepcionesMercancias
                .AnyAsync(x => x.OrdenCompraId == id);

            if (tieneRecepcion)
            {
                throw new InvalidOperationException(
                    "No se puede anular la orden porque ya tiene una recepción de mercancía asociada.");
            }

            var idUsuario = _currentUser.IdUsuario;

            if (idUsuario == null)
                throw new UnauthorizedAccessException(
                    "No se pudo identificar el usuario que realiza la anulación.");

            orden.Estado = "Anulada";
            orden.Activo = false;
            orden.UsuarioActualizacionId = idUsuario.Value;
            orden.FechaActualizacion = DateTime.Now;

            await _context.SaveChangesAsync();

            await AuditarAsync(
                "Anular",
                "OrdenCompra",
                $"Se anuló la orden de compra {orden.Numero}.",
                orden.Id);

            return true;
        }

        private SistemaFlota.Auditoria CrearAuditoria(
            string accion,
            int registroId,
            string detalle)
        {
            var ip = _httpContextAccessor.HttpContext?
                .Connection.RemoteIpAddress?.ToString() ?? "Desconocida";

            return new SistemaFlota.Auditoria
            {
                Usuario = _currentUser.Usuario
                    ?? _currentUser.Nombre
                    ?? "Desconocido",
                Rol = _currentUser.Rol ?? "Desconocido",
                Accion = accion,
                Modulo = "OrdenCompra",
                Detalle = detalle,
                RegistroId = registroId,
                Fecha = DateTime.Now,
                IpAddress = ip,
                Resultado = "Exitoso"
            };
        }
    }
}