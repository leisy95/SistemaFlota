using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.InformacionKasoft;
using SistemaFlota.DTOs.Produccion.PlanosMecanicos;
using SistemaFlota.Models.Produccion.PlanosMecanicos;
using SistemaFlota.Services.Auditorias.Base;
using SistemaFlota.Services.Auth;
using SistemaFlota.Services.InformacionKasoft;
using SistemaFlota.Services.InformacionKasoft.OrdenesProduccionKasoft;
using SistemaFlota.Services.Referencias;

namespace SistemaFlota.Services.Produccion.PlanosMecanicos
{
    public class PlanoMecanicoService : BaseService, IPlanoMecanicoService
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IInformacionKasoftService _informacionKasoft;
        private readonly IReferenciaDecoderService _referenciaDecoder;
        private readonly IDescripcionReferenciaService _descripcionReferencia;
        private readonly IOrdenesProduccionRepository _ordenesRepository;

        public PlanoMecanicoService(
            AppDbContext context,
            ICurrentUserService currentUser,
            SistemaFlota.AuditoriaService auditoria,
            IInformacionKasoftService informacionKasoft,
            IReferenciaDecoderService referenciaDecoder,
            IDescripcionReferenciaService descripcionReferencia,
            IOrdenesProduccionRepository ordenesRepository)
            : base(auditoria, currentUser)
        {
            _context = context;
            _currentUser = currentUser;
            _informacionKasoft = informacionKasoft;
            _referenciaDecoder = referenciaDecoder;
            _descripcionReferencia = descripcionReferencia;
            _ordenesRepository = ordenesRepository;
        }

        // BUSCAR REFERENCIAS DESEDE KASOFT PARA EL AUTOCOMPLETADO
        public async Task<List<ReferenciasDto>> BuscarReferenciasAsync(string? prefijo)
        {
            if (string.IsNullOrWhiteSpace(prefijo))
                return new List<ReferenciasDto>();

            prefijo = prefijo.Trim();

            var referencias = await _informacionKasoft.ObtenerReferenciasAsync();

            return referencias
                .Where(x => !string.IsNullOrWhiteSpace(x.Codigo) &&
                            x.Codigo.Trim().StartsWith(
                                prefijo,
                                StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.Codigo)
                .Take(10)
                .ToList();
        }

        // CONSULTAR Y DESCIFRAR REFERENCIA EN KASOFT
        public async Task<ReferenciaInterpretadaDto?> ObtenerPorReferenciaAsync(
            string referencia)
        {
            if (string.IsNullOrWhiteSpace(referencia))
                return null;

            var orden = await _ordenesRepository
                .ObtenerPorReferenciaAsync(referencia.Trim());

            if (orden == null)
                return null;

            // Descifrar el campo refer
            var referenciaDecodificada = _referenciaDecoder
                .Decodificar(orden.Refer);

            // Interpretar el campo descrip
            var descripcionInterpretada = _descripcionReferencia
                .Interpretar(orden.Descrip);

            return new ReferenciaInterpretadaDto
            {
                Orden = orden,
                ReferenciaDecodificada = referenciaDecodificada,
                DescripcionInterpretada = descripcionInterpretada
            };
        }

        // LISTAR PLANOS CON FILTROS Y PAGINACIÓN
        public async Task<PlanoMecanicoPaginadoDto> ObtenerAsync(
            string? search,
            string? estado,
            string? cliente,
            int page,
            int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = _context.PlanosMecanicos
                .AsNoTracking()
                .Where(x => x.Activo)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.Referencia.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(estado))
            {
                estado = estado.Trim();

                query = query.Where(x => x.Estado == estado);
            }

            if (!string.IsNullOrWhiteSpace(cliente))
            {
                cliente = cliente.Trim();

                query = query.Where(x =>
                    x.Clientes.Any(c =>
                        c.Activo &&
                        c.Cliente.Contains(cliente)));
            }

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.FechaCreacion)
                .ThenByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new PlanoMecanicoListadoDto
                {
                    Id = x.Id,
                    Referencia = x.Referencia,
                    Medida = x.Medida,
                    CantidadPerforaciones = x.CantidadPerforaciones,
                    Diametro = x.Diametro,
                    Estado = x.Estado,
                    Version = x.Version,
                    FechaCreacion = x.FechaCreacion,
                    FechaLiberacion = x.FechaLiberacion,

                    Clientes = x.Clientes
                        .Where(c => c.Activo)
                        .Select(c => c.Cliente)
                        .ToList()
                })
                .ToListAsync();

            return new PlanoMecanicoPaginadoDto
            {
                Items = items,
                Total = total,
                Pagina = page,
                PageSize = pageSize
            };
        }

        //CONSULTAR PLANO POR ID
        public async Task<PlanoMecanicoRespuestaDto?> ObtenerPorIdAsync(int id)
        {
            return await _context.PlanosMecanicos
                .AsNoTracking()
                .Where(x => x.Id == id && x.Activo)
                .Select(x => new PlanoMecanicoRespuestaDto
                {
                    Id = x.Id,
                    Referencia = x.Referencia,
                    Medida = x.Medida,
                    CantidadPerforaciones = x.CantidadPerforaciones,
                    Diametro = x.Diametro,
                    PalabraClave = x.PalabraClave,
                    Observaciones = x.Observaciones,
                    Estado = x.Estado,
                    Version = x.Version,
                    PlanoMecanicoAnteriorId = x.PlanoMecanicoAnteriorId,
                    Activo = x.Activo,

                    UsuarioCreacionId = x.UsuarioCreacionId,
                    UsuarioActualizacionId = x.UsuarioActualizacionId,
                    UsuarioLiberacionId = x.UsuarioLiberacionId,

                    FechaCreacion = x.FechaCreacion,
                    FechaActualizacion = x.FechaActualizacion,
                    FechaLiberacion = x.FechaLiberacion,

                    Clientes = x.Clientes
                        .Where(c => c.Activo)
                        .Select(c => new PlanoMecanicoClienteDto
                        {
                            Id = c.Id,
                            PlanoMecanicoId = c.PlanoMecanicoId,
                            Cliente = c.Cliente,
                            Activo = c.Activo,
                            FechaCreacion = c.FechaCreacion
                        })
                        .ToList(),

                    Detalle = x.Detalle == null ? null :
                        new PlanoMecanicoDetalleDto
                        {
                            Id = x.Detalle.Id,
                            PlanoMecanicoId = x.Detalle.PlanoMecanicoId,
                            Descripcion = x.Detalle.Descripcion,
                            AnchoBolsa = x.Detalle.AnchoBolsa,
                            LargoBolsa = x.Detalle.LargoBolsa,
                            FuelleLateral = x.Detalle.FuelleLateral,
                            FuelleFondo = x.Detalle.FuelleFondo,
                            FuelleSuperior = x.Detalle.FuelleSuperior,
                            Gancho = x.Detalle.Gancho,
                            OrientacionGancho = x.Detalle.OrientacionGancho,
                            Asa = x.Detalle.Asa,
                            DistanciaAsaBorde = x.Detalle.DistanciaAsaBorde,
                            Cinta = x.Detalle.Cinta,
                            UbicacionCinta = x.Detalle.UbicacionCinta,
                            AnchoCinta = x.Detalle.AnchoCinta,
                            DistanciaCinta = x.Detalle.DistanciaCinta,
                            NotasAntesDeMontar = x.Detalle.NotasAntesDeMontar,

                            Perforaciones = x.Detalle.Perforaciones
                                .Select(p => new PlanoMecanicoPerforacionDto
                                {
                                    Id = p.Id,
                                    PerforadorId = p.PerforadorId,
                                    Nombre = p.Nombre,
                                    Tipo = p.Tipo,
                                    X = p.X,
                                    Y = p.Y,
                                    MedirDesdeX = p.MedirDesdeX,
                                    MedirDesdeY = p.MedirDesdeY,
                                    DistanciaX = p.DistanciaX,
                                    DistanciaY = p.DistanciaY,
                                    Ancho = p.Ancho,
                                    Alto = p.Alto,
                                    SeparacionMicro = p.SeparacionMicro,
                                    Fija = p.Fija,
                                    Orientacion = p.Orientacion
                                })
                                .ToList(),

                                                        Patrones = x.Detalle.Patrones
                                .Where(p => p.Activo)
                                .OrderBy(p => p.Orden)
                                .Select(p => new PlanoMecanicoPatronDto
                                {
                                    Id = p.Id,
                                    Nombre = p.Nombre,
                                    Tipo = p.Tipo,
                                    Modo = p.Modo,
                                    ConfiguracionJson = p.ConfiguracionJson,
                                    Orden = p.Orden,
                                    Activo = p.Activo
                                })
                                .ToList()
                        },

                    Archivos = x.Archivos
                        .Select(a => new PlanoMecanicoArchivoDto
                        {
                            Id = a.Id,
                            PlanoMecanicoId = a.PlanoMecanicoId,
                            TipoArchivo = a.TipoArchivo,
                            NombreOriginal = a.NombreOriginal,
                            NombreArchivo = a.NombreArchivo,
                            RutaArchivo = a.RutaArchivo,
                            Extension = a.Extension,
                            TamanoBytes = a.TamanoBytes,
                            FechaCreacion = a.FechaCreacion
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        //CREAR PLANO

        public async Task<PlanoMecanicoRespuestaDto> CrearAsync(
            CrearPlanoMecanicoDto dto)
        {
            var idUsuario = _currentUser.IdUsuario;

            if (idUsuario == null)
                throw new UnauthorizedAccessException(
                    "No se pudo identificar el usuario.");

            if (dto.Clientes == null || !dto.Clientes.Any())
                throw new Exception(
                    "Debe asociar al menos un cliente al plano.");

            var referencia = dto.Referencia.Trim();

            var existe = await _context.PlanosMecanicos
                .AnyAsync(x =>
                    x.Activo &&
                    x.Referencia == referencia &&
                    x.Estado == "Liberado");

            if (existe)
                throw new Exception(
                    "Ya existe un plano liberado con esta referencia. Debe crear una nueva versión.");

            var plano = new PlanoMecanico
            {
                Referencia = referencia,
                Medida = dto.Medida.Trim(),
                Diametro = dto.Diametro?.Trim(),
                Observaciones = dto.Observaciones,

                PalabraClave = string.IsNullOrWhiteSpace(dto.PalabraClave)
                    ? null
                    : dto.PalabraClave.Trim().TrimStart('#').ToUpperInvariant(),

                CantidadPerforaciones =
                    dto.Detalle?.Perforaciones?.Count ?? 0,

                Estado = "Borrador",
                Version = 1,
                Activo = true,

                UsuarioCreacionId = idUsuario.Value,
                FechaCreacion = DateTime.UtcNow
            };

            // Asociar clientes directamente al plano.
            foreach (var cliente in dto.Clientes
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                plano.Clientes.Add(new PlanoMecanicoCliente
                {
                    Cliente = cliente,
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow
                });
            }
            // Las perforaciones pertenecen al detalle.
            if (dto.Detalle != null)
            {
                plano.Detalle = CrearDetalle(dto.Detalle);
            }

            _context.PlanosMecanicos.Add(plano);

            await _context.SaveChangesAsync();

            await AuditarAsync(
                "Crear",
                "PlanosMecanicos",
                $"Se creó el plano con referencia {plano.Referencia}, versión {plano.Version}.",
                plano.Id
            );

            return (await ObtenerPorIdAsync(plano.Id))!;
        }

        // DETALLE PLANO
        private PlanoMecanicoDetalle CrearDetalle(
            PlanoMecanicoDetalleDto dto)
        {
            var detalle = new PlanoMecanicoDetalle
            {
                Descripcion = dto.Descripcion,
                AnchoBolsa = dto.AnchoBolsa,
                LargoBolsa = dto.LargoBolsa,
                FuelleLateral = dto.FuelleLateral,
                FuelleFondo = dto.FuelleFondo,
                FuelleSuperior = dto.FuelleSuperior,
                Gancho = dto.Gancho,
                OrientacionGancho = dto.OrientacionGancho,
                Asa = dto.Asa,
                DistanciaAsaBorde = dto.DistanciaAsaBorde,
                Cinta = dto.Cinta,
                UbicacionCinta = dto.UbicacionCinta,
                AnchoCinta = dto.AnchoCinta,
                DistanciaCinta = dto.DistanciaCinta,
                NotasAntesDeMontar = dto.NotasAntesDeMontar,
                FechaCreacion = DateTime.UtcNow
            };

            // Agregar perforaciones individuales
            foreach (var perforacion in dto.Perforaciones)
            {
                detalle.Perforaciones.Add(
                    CrearPerforacion(perforacion));
            }

            // Agregar patrones
            foreach (var patron in dto.Patrones)
            {
                detalle.Patrones.Add(
                    CrearPatron(patron));
            }

            return detalle;
        }

        // ACTUALIZAR PLANO
        public async Task<bool> ActualizarAsync(
            int id,
            ActualizarPlanoMecanicoDto dto)
        {
            var plano = await _context.PlanosMecanicos
                .Include(x => x.Clientes)
                .Include(x => x.Detalle)
                    .ThenInclude(x => x!.Perforaciones)
                .Include(x => x.Detalle)
                    .ThenInclude(x => x!.Patrones)
                .FirstOrDefaultAsync(x => x.Id == id && x.Activo);

            if (plano == null)
                throw new KeyNotFoundException(
                    "El plano mecánico no existe.");

            if (plano.Estado != "Borrador")
                throw new InvalidOperationException(
                    "Solamente se pueden modificar planos en estado Borrador.");

            var idUsuario = _currentUser.IdUsuario;

            if (idUsuario == null)
                throw new UnauthorizedAccessException(
                    "No se pudo identificar el usuario.");

            var referencia = dto.Referencia.Trim();

            var existe = await _context.PlanosMecanicos
                .AnyAsync(x =>
                    x.Id != id &&
                    x.Activo &&
                    x.Referencia == referencia &&
                    x.Estado == "Liberado");

            if (existe)
                throw new Exception(
                    "Ya existe un plano liberado con esta referencia.");

            if (dto.Clientes == null || !dto.Clientes.Any())
                throw new Exception(
                    "Debe asociar al menos un cliente al plano.");

            // Actualizar datos generales
            plano.Referencia = referencia;
            plano.Medida = dto.Medida.Trim();
            plano.Diametro = dto.Diametro?.Trim();
            plano.Observaciones = dto.Observaciones;

            plano.PalabraClave = string.IsNullOrWhiteSpace(dto.PalabraClave)
                    ? null
                    : dto.PalabraClave.Trim().TrimStart('#').ToUpperInvariant();

            plano.UsuarioActualizacionId = idUsuario.Value;
            plano.FechaActualizacion = DateTime.UtcNow;

            // Reemplazar clientes
            _context.PlanosMecanicosClientes.RemoveRange(
                plano.Clientes);

            plano.Clientes.Clear();

            foreach (var cliente in dto.Clientes
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                plano.Clientes.Add(new PlanoMecanicoCliente
                {
                    Cliente = cliente,
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow
                });
            }

            // Actualizar detalle técnico y perforaciones
            if (dto.Detalle != null)
            {
                if (plano.Detalle == null)
                {
                    // Crear detalle si todavía no existe
                    plano.Detalle = CrearDetalle(dto.Detalle);
                }
                else
                {
                    var detalle = plano.Detalle;

                    detalle.Descripcion = dto.Detalle.Descripcion;
                    detalle.AnchoBolsa = dto.Detalle.AnchoBolsa;
                    detalle.LargoBolsa = dto.Detalle.LargoBolsa;
                    detalle.FuelleLateral = dto.Detalle.FuelleLateral;
                    detalle.FuelleFondo = dto.Detalle.FuelleFondo;
                    detalle.FuelleSuperior = dto.Detalle.FuelleSuperior;
                    detalle.Gancho = dto.Detalle.Gancho;
                    detalle.OrientacionGancho = dto.Detalle.OrientacionGancho;
                    detalle.Asa = dto.Detalle.Asa;
                    detalle.DistanciaAsaBorde = dto.Detalle.DistanciaAsaBorde;
                    detalle.Cinta = dto.Detalle.Cinta;
                    detalle.UbicacionCinta = dto.Detalle.UbicacionCinta;
                    detalle.AnchoCinta = dto.Detalle.AnchoCinta;
                    detalle.DistanciaCinta = dto.Detalle.DistanciaCinta;
                    detalle.NotasAntesDeMontar = dto.Detalle.NotasAntesDeMontar;
                    detalle.FechaActualizacion = DateTime.UtcNow;

                    // Reemplazar perforaciones del detalle
                    _context.PlanosMecanicosPerforaciones.RemoveRange(
                        detalle.Perforaciones);

                    detalle.Perforaciones.Clear();

                    foreach (var perforacion in dto.Detalle.Perforaciones)
                    {
                        detalle.Perforaciones.Add(
                            CrearPerforacion(perforacion));
                    }

                    // Desactivar patrones anteriores
                    foreach (var patronExistente in detalle.Patrones
                        .Where(p => p.Activo))
                    {
                        patronExistente.Activo = false;
                    }

                    // Agregar los nuevos patrones
                    foreach (var patron in dto.Detalle.Patrones)
                    {
                        detalle.Patrones.Add(
                            CrearPatron(patron));
                    }
                }
            }

            // Actualizar cantidad de perforaciones
            plano.CantidadPerforaciones =
                plano.Detalle?.Perforaciones.Count ?? 0;

            await _context.SaveChangesAsync();

            await AuditarAsync(
                "Actualizar",
                "PlanosMecanicos",
                $"Se actualizó el plano con referencia {plano.Referencia}, versión {plano.Version}.",
                plano.Id
            );

            return true;
        }

        // CREAR NUEVA VERSIÓN
        public async Task<PlanoMecanicoRespuestaDto> CrearVersionAsync(int id)
        {
            var planoAnterior = await _context.PlanosMecanicos
                .Include(x => x.Clientes)
                .Include(x => x.Detalle)
                    .ThenInclude(x => x!.Perforaciones)
                .Include(x => x.Detalle)
                    .ThenInclude(x => x!.Patrones)
                .FirstOrDefaultAsync(x =>
                    x.Id == id && x.Activo);

            if (planoAnterior == null)
                throw new KeyNotFoundException(
                    "El plano original no existe.");

            if (planoAnterior.Estado != "Liberado")
                throw new InvalidOperationException(
                    "Solamente se puede crear una versión nueva a partir de un plano Liberado.");

            var idUsuario = _currentUser.IdUsuario;

            if (idUsuario == null)
                throw new UnauthorizedAccessException(
                    "No se pudo identificar el usuario.");

            var nuevaVersion = new PlanoMecanico
            {
                Referencia = planoAnterior.Referencia,
                Medida = planoAnterior.Medida,
                CantidadPerforaciones = planoAnterior.CantidadPerforaciones,
                Diametro = planoAnterior.Diametro,
                Observaciones = planoAnterior.Observaciones,
                PalabraClave = planoAnterior.PalabraClave,

                Estado = "Borrador",
                Version = planoAnterior.Version + 1,
                PlanoMecanicoAnteriorId = planoAnterior.Id,

                Activo = true,
                UsuarioCreacionId = idUsuario.Value,
                FechaCreacion = DateTime.UtcNow
            };

            // Copiar clientes
            foreach (var cliente in planoAnterior.Clientes.Where(x => x.Activo))
            {
                nuevaVersion.Clientes.Add(new PlanoMecanicoCliente
                {
                    Cliente = cliente.Cliente,
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow
                });
            }

            // Copiar detalle y perforaciones si existen
            if (planoAnterior.Detalle != null)
            {
                var detalleAnterior = planoAnterior.Detalle;

                var nuevoDetalle = new PlanoMecanicoDetalle
                {
                    Descripcion = detalleAnterior.Descripcion,
                    AnchoBolsa = detalleAnterior.AnchoBolsa,
                    LargoBolsa = detalleAnterior.LargoBolsa,
                    FuelleLateral = detalleAnterior.FuelleLateral,
                    FuelleFondo = detalleAnterior.FuelleFondo,
                    FuelleSuperior = detalleAnterior.FuelleSuperior,
                    Gancho = detalleAnterior.Gancho,
                    OrientacionGancho = detalleAnterior.OrientacionGancho,
                    Asa = detalleAnterior.Asa,
                    DistanciaAsaBorde = detalleAnterior.DistanciaAsaBorde,
                    Cinta = detalleAnterior.Cinta,
                    UbicacionCinta = detalleAnterior.UbicacionCinta,
                    AnchoCinta = detalleAnterior.AnchoCinta,
                    DistanciaCinta = detalleAnterior.DistanciaCinta,
                    NotasAntesDeMontar = detalleAnterior.NotasAntesDeMontar,
                    FechaCreacion = DateTime.UtcNow
                };

                foreach (var perforacion in detalleAnterior.Perforaciones)
                {
                    nuevoDetalle.Perforaciones.Add(
                        new PlanoMecanicoPerforacion
                        {
                            PerforadorId = perforacion.PerforadorId,
                            Nombre = perforacion.Nombre,
                            Tipo = perforacion.Tipo,
                            X = perforacion.X,
                            Y = perforacion.Y,
                            MedirDesdeX = perforacion.MedirDesdeX,
                            MedirDesdeY = perforacion.MedirDesdeY,
                            DistanciaX = perforacion.DistanciaX,
                            DistanciaY = perforacion.DistanciaY,
                            Ancho = perforacion.Ancho,
                            Alto = perforacion.Alto,
                            SeparacionMicro = perforacion.SeparacionMicro,
                            Fija = perforacion.Fija,
                            Orientacion = perforacion.Orientacion,
                            FechaCreacion = DateTime.UtcNow
                        });
                }

                // Copiar patrones activos a la nueva versión
                foreach (var patron in detalleAnterior.Patrones
                    .Where(p => p.Activo))
                {
                    nuevoDetalle.Patrones.Add(
                        new PlanoMecanicoPatron
                        {
                            Nombre = patron.Nombre,
                            Tipo = patron.Tipo,
                            Modo = patron.Modo,
                            ConfiguracionJson = patron.ConfiguracionJson,
                            Orden = patron.Orden,
                            Activo = true,
                            FechaCreacion = DateTime.UtcNow
                        });
                }

                nuevaVersion.Detalle = nuevoDetalle;
            }

            _context.PlanosMecanicos.Add(nuevaVersion);

            await _context.SaveChangesAsync();

            await AuditarAsync(
                "CrearVersion",
                "PlanosMecanicos",
                $"Se creó la versión {nuevaVersion.Version} del plano con referencia {nuevaVersion.Referencia}.",
                nuevaVersion.Id
            );

            return (await ObtenerPorIdAsync(nuevaVersion.Id))!;
        }


        // LIBERAR PLANO

        public async Task<bool> LiberarAsync(int id)
        {
            var plano = await _context.PlanosMecanicos
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.Activo);

            if (plano == null)
                throw new KeyNotFoundException(
                    "El plano mecánico no existe.");

            if (plano.Estado != "Borrador")
                throw new InvalidOperationException(
                    "Solamente se pueden liberar planos en estado Borrador.");

            var idUsuario = _currentUser.IdUsuario;

            if (idUsuario == null)
                throw new UnauthorizedAccessException(
                    "No se pudo identificar el usuario.");

            var estrategia = _context.Database.CreateExecutionStrategy();

            return await estrategia.ExecuteAsync(async () =>
            {
                await using var transaccion =
                    await _context.Database.BeginTransactionAsync();

                try
                {
                    // Buscar versión anterior
                    if (plano.PlanoMecanicoAnteriorId.HasValue)
                    {
                        var anterior = await _context.PlanosMecanicos
                            .FirstOrDefaultAsync(x =>
                                x.Id == plano.PlanoMecanicoAnteriorId.Value);

                        if (anterior == null)
                            throw new Exception(
                                "No se encontró la versión anterior del plano.");

                        if (anterior.Estado != "Liberado")
                            throw new Exception(
                                "La versión anterior no se encuentra Liberada.");

                        anterior.Estado = "Anterior";
                    }

                    plano.Estado = "Liberado";
                    plano.UsuarioLiberacionId = idUsuario.Value;
                    plano.FechaLiberacion = DateTime.UtcNow;

                    await _context.SaveChangesAsync();

                    await AuditarAsync(
                        "Liberar",
                        "PlanosMecanicos",
                        $"Se liberó el plano con palabra clave {plano.Referencia}, versión {plano.Version}.",
                        plano.Id
                    );

                    await _context.SaveChangesAsync();

                    await transaccion.CommitAsync();

                    return true;
                }
                catch
                {
                    await transaccion.RollbackAsync();
                    throw;
                }
            });
        }

        // ELIMINAR (DESACTIVACIÓN LÓGICA)

        public async Task<bool> EliminarAsync(int id)
        {
            var plano = await _context.PlanosMecanicos
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.Activo);

            if (plano == null)
                throw new KeyNotFoundException(
                    "El plano mecánico no existe.");

            if (plano.Estado != "Borrador")
                throw new InvalidOperationException(
                    "Solamente se pueden desactivar planos en estado Borrador.");

            var idUsuario = _currentUser.IdUsuario;

            if (idUsuario == null)
                throw new UnauthorizedAccessException(
                    "No se pudo identificar el usuario.");

            plano.Activo = false;
            plano.UsuarioActualizacionId = idUsuario.Value;
            plano.FechaActualizacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await AuditarAsync(
                "Eliminar",
                "PlanosMecanicos",
                $"Se desactivó el plano con palabra clave {plano.Referencia}, versión {plano.Version}.",
                plano.Id
            );

            return true;
        }

        // CONSTRUIR PERFORACIÓN

        private PlanoMecanicoPerforacion CrearPerforacion(
            PlanoMecanicoPerforacionDto dto)
        {
            return new PlanoMecanicoPerforacion
            {
                PerforadorId = dto.PerforadorId,
                Nombre = dto.Nombre,
                Tipo = dto.Tipo,
                X = dto.X,
                Y = dto.Y,
                MedirDesdeX = dto.MedirDesdeX,
                MedirDesdeY = dto.MedirDesdeY,
                DistanciaX = dto.DistanciaX,
                DistanciaY = dto.DistanciaY,
                Ancho = dto.Ancho,
                Alto = dto.Alto,
                SeparacionMicro = dto.SeparacionMicro,
                Fija = dto.Fija,
                Orientacion = dto.Orientacion,
                FechaCreacion = DateTime.UtcNow
            };
        }

        // CONSTRUIR PATRÓN
        private PlanoMecanicoPatron CrearPatron(
            PlanoMecanicoPatronDto dto)
        {
            return new PlanoMecanicoPatron
            {
                Nombre = dto.Nombre,
                Tipo = dto.Tipo,
                Modo = dto.Modo,
                ConfiguracionJson = dto.ConfiguracionJson,
                Orden = dto.Orden,
                Activo = dto.Activo,
                FechaCreacion = DateTime.UtcNow
            };
        }

        // CONSULTAR ORDEN Y VERIFICAR SI TIENE PLANO LIBERADO
        public async Task<ConsultaOrdenPlanoDto?> ObtenerPlanoPorOrdenAsync(
            int numeroOrden)
        {
            if (numeroOrden <= 0)
                return null;

            // Consultar orden directamente en Kasoft mediante el repositorio
            var orden = await _ordenesRepository
                .ObtenerPorNumeroAsync(numeroOrden);

            if (orden == null)
                return null;

            var referencia = string.IsNullOrWhiteSpace(orden.Refer)
                ? string.Empty
                : orden.Refer.Trim();

            // Buscar plano liberado
            PlanoMecanicoRespuestaDto? plano = null;

            if (!string.IsNullOrWhiteSpace(referencia))
            {
                var planoId = await _context.PlanosMecanicos
                    .AsNoTracking()
                    .Where(x =>
                        x.Activo &&
                        x.Estado == "Liberado" &&
                        x.Referencia == referencia)
                    .OrderByDescending(x => x.Version)
                    .ThenByDescending(x => x.Id)
                    .Select(x => (int?)x.Id)
                    .FirstOrDefaultAsync();

                if (planoId.HasValue)
                {
                    plano = await ObtenerPorIdAsync(planoId.Value);
                }
            }

            return new ConsultaOrdenPlanoDto
            {
                Orden = orden,
                ReferenciaDecodificada = referencia,
                Plano = plano
            };
        }

        // BUSCAR PLANO LIBERADO POR PALABRA CLAVE
        public async Task<PlanoMecanicoRespuestaDto?> ObtenerPorPalabraClaveAsync(
            string palabraClave)
        {
            if (string.IsNullOrWhiteSpace(palabraClave))
                return null;

            palabraClave = palabraClave
                .Trim()
                .TrimStart('#')
                .ToUpperInvariant();

            var planoId = await _context.PlanosMecanicos
                .AsNoTracking()
                .Where(x =>
                    x.Activo &&
                    x.Estado == "Liberado" &&
                    x.PalabraClave == palabraClave)
                .OrderByDescending(x => x.Version)
                .ThenByDescending(x => x.Id)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();

            if (!planoId.HasValue)
                return null;

            return await ObtenerPorIdAsync(planoId.Value);
        }
    }
}
