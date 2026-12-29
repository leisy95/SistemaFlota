using Google.Cloud.Vision.V1;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuestPDF.Drawing;
using QuestPDF.Infrastructure;
using SistemaFlota;
using SistemaFlota.Authorization;
using SistemaFlota.Configuracion;
using SistemaFlota.Middlewares;
using SistemaFlota.Models;
using SistemaFlota.Repositories.Calidad;
using SistemaFlota.Services.Auth;
using SistemaFlota.Services.Calidad.FormatoFGC008;
using SistemaFlota.Services.Calidad.FormatoFGC008.FormatosFGC008Pdf;
using SistemaFlota.Services.Calidad.Formatos;
using SistemaFlota.Services.Calidad.Formatos.FormatosGenericos.PdfGenral;
using SistemaFlota.Services.Calidad.Formatos.FormatosGenericos.PdfIndividual;
using SistemaFlota.Services.Calidad.Formatos.FormatosGenericos.SistemaFlota.Services.Calidad.Formatos.FormatosGenericos;
using SistemaFlota.Services.Calidad.GestionSnc;
using SistemaFlota.Services.Calidad.GestionSnc.GestionSncIndividualPdf;
using SistemaFlota.Services.ComprasNoFormalizadas.ImpresionEtiquetasNoFormalizadas;
using SistemaFlota.Services.ComprasNoFormalizadas.Inventario;
using SistemaFlota.Services.ComprasNoFormalizadas.Inventario.AjustesInventarios;
using SistemaFlota.Services.ComprasNoFormalizadas.Inventario.CortesInventario;
using SistemaFlota.Services.ComprasNoFormalizadas.Materiales;
using SistemaFlota.Services.ComprasNoFormalizadas.OrdenesCompras;
using SistemaFlota.Services.ComprasNoFormalizadas.OrdenesTraslado;
using SistemaFlota.Services.ComprasNoFormalizadas.Proveedores;
using SistemaFlota.Services.ComprasNoFormalizadas.RecepcionMercancia;
using SistemaFlota.Services.Consecutivos;
using SistemaFlota.Services.ControlEnvios.CostosFlete;
using SistemaFlota.Services.ControlEnvios.CostosFlete.CostosFletePdf;
using SistemaFlota.Services.ControlEnvios.CostosFletesPdf;
using SistemaFlota.Services.ControlEnvios.Trazabilidad;
using SistemaFlota.Services.ControlEnvios.Trazabilidad.TrazabilidadPdf;
using SistemaFlota.Services.Costos.DashboardEjecutivo;
using SistemaFlota.Services.Costos.HistorialMovimientos;
using SistemaFlota.Services.Costos.Inventario.InventarioKg;
using SistemaFlota.Services.Costos.Inventario.InventarioKg.AjustesInventarios;
using SistemaFlota.Services.Costos.Inventario.InventarioKg.CortesInventario;
using SistemaFlota.Services.Costos.Inventario.InventarioUnidades;
using SistemaFlota.Services.Costos.Materiales;
using SistemaFlota.Services.Costos.OrdenCompra;
using SistemaFlota.Services.Costos.OrdenesTraslado;
using SistemaFlota.Services.Costos.Proveedores;
using SistemaFlota.Services.Costos.RecepcionMercancia;
using SistemaFlota.Services.Email;
using SistemaFlota.Services.Flota.Inspecciones;
using SistemaFlota.Services.Flota.Inspecciones.InspecionPdfGeneral;
using SistemaFlota.Services.Helper.FechaHora;
using SistemaFlota.Services.HistorialVersionOdo;
using SistemaFlota.Services.ImpresionEtiquetas;
using SistemaFlota.Services.InformacionKasoft;
using SistemaFlota.Services.InformacionKasoft.OrdenesProduccion;
using SistemaFlota.Services.InformacionKasoft.OrdenesProduccionKasoft;
using SistemaFlota.Services.InventarioBodega;
using SistemaFlota.Services.InventarioBodega.Clientes;
using SistemaFlota.Services.InventarioBodega.DashboardBodega;
using SistemaFlota.Services.InventarioBodega.DashboardBodega.MovimientoInventarioExcel;
using SistemaFlota.Services.InventarioBodega.DashboardBodega.MovimientosInventarioPdf;
using SistemaFlota.Services.InventarioBodega.EntradasBodega;
using SistemaFlota.Services.InventarioBodega.EntradasBodega.EntradasInventarioPdf;
using SistemaFlota.Services.InventarioBodega.HistorialMovimientos;
using SistemaFlota.Services.InventarioBodega.InventarioBodegaInfo;
using SistemaFlota.Services.InventarioBodega.SalidasBodega;
using SistemaFlota.Services.Notificaciones;
using SistemaFlota.Services.Pdf.RecepcionMercancia;
// Producción
using SistemaFlota.Services.Produccion.ControlCrispeta;
using SistemaFlota.Services.Produccion.ControlCrispeta.InventariosRetal;
using SistemaFlota.Services.Produccion.ControlRetal.ConsultaInformacion;
using SistemaFlota.Services.Produccion.ControlRetal.InventarioRetal;
using SistemaFlota.Services.Produccion.ControlRetal.InventarioRetal.InventarioRetalPdf;
using SistemaFlota.Services.Produccion.ControlRetal.MovimentoRetal;
using SistemaFlota.Services.Produccion.ControlRetal.MovimentoRetal.MovimientosRetalPdf;
using SistemaFlota.Services.Produccion.LecturaImagen;
using SistemaFlota.Services.Produccion.PlanosMecanicos;
using SistemaFlota.Services.Produccion.PlanosMecanicos.Perforadores;
using SistemaFlota.Services.Produccion.PlanosMecanicos.Perforadores.DistribucionPerforadores;



// Recursos Humanos
using SistemaFlota.Services.RecursosHumanos.RecursosHumanosDetallePdf;
using SistemaFlota.Services.RecursosHumanos.RecursosHumanosPdf;
using SistemaFlota.Services.Referencias;
using System.Text;


if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development" ||
    Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") == "Development")
{
    Environment.SetEnvironmentVariable(
        "ConnectionStrings__DefaultConnection",
        null
    );
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS 
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "https://localhost:4200",
                "https://flota.gecobagsci.com",
                "http://flota.gecobagsci.com"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithExposedHeaders("Content-Disposition");
    });
});


var jwtKey = builder.Configuration["Jwt:Key"];

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey!)
            )
        };

    });

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

// DIAGNÓSTICO TEMPORAL
var prueba = new MySqlConnector.MySqlConnectionStringBuilder(connectionString);

Console.WriteLine("CONEXIÓN FINAL - USUARIO: " + prueba.UserID);
Console.WriteLine("CONEXIÓN FINAL - BASE: " + prueba.Database);

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("Email"));

// MySQL con versión fija — evita AutoDetect en Railway
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 0, 0)),
        mySqlOptions =>
        {
            mySqlOptions.CommandTimeout(30);
            mySqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(5),
                errorNumbersToAdd: null
            );
        }
    )
);

// Servicios

// Flota - Inspecciones
builder.Services.AddScoped<IInspeccionService, InspeccionService>();
builder.Services.AddScoped<IInspeccionPdfService, InspeccionPdfService>();
builder.Services.AddScoped<IInspeccionPdfGeneralService, InspeccionPdfGeneralService>();

// Control de envios
builder.Services.AddScoped<ITrazabilidadService, TrazabilidadService>();
builder.Services.AddScoped<ITrazabilidadPdfService, TrazabilidadPdfService>();
builder.Services.AddScoped<ICostosFletesService, CostosFletesService>();
builder.Services.AddScoped<ICostosFletesPdfService, CostosFletesPdfService>();

// Para calidad con info de kasoft
builder.Services.AddScoped<IInformacionKasoftService, InformacionKasoftService>();
builder.Services.AddScoped<IOrdenesProduccionRepository,
    OrdenesProduccionRepository>();
builder.Services.AddScoped<IOrdenProduccionService, OrdenProduccionService>();
builder.Services.AddScoped<ImportacionExcelOrdenesProduccionService>();
builder.Services.AddScoped<IProveedorOrdenesProduccion, OrdenesProduccionConContingencia>();
builder.Services.AddScoped< IFormatoFGC008Service, FormatoFGC008Service>();
builder.Services.AddScoped<FormatosCalidadService>();
builder.Services.AddScoped<IFGC008PdfService, FGC008PdfService>();
builder.Services.AddScoped<IFormatoCalidadPdfService, FormatoCalidadPdfService>();
builder.Services.AddScoped<IFormatoCalidadPdfIndividualService, FormatoCalidadPdfIndividualService>();
builder.Services.AddScoped<ISalidaNoConformePdfService, SalidaNoConformePdfService>();

// Para auditoria global
builder.Services.AddScoped<AuditoriaService>();

builder.Services.AddScoped<IDashboardEjecutivoService,DashboardEjecutivoService>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();
builder.Services.AddScoped<IMaterialesService, MaterialService>();
builder.Services.AddScoped<IOrdenCompraService, OrdenCompraService>();
builder.Services.AddScoped<IOrdenCompraPdfService, OrdenCompraPdfService>();
builder.Services.AddScoped<IConsecutivoService, ConsecutivoService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IRecepcionMercanciaService, RecepcionMercanciaService>();
builder.Services.AddScoped<IEtiquetasPdfService, EtiquetasPdfService>();
builder.Services.AddScoped<IRecepcionMercanciaPdfService, RecepcionMercanciaPdfService>();
builder.Services.AddScoped<IInventarioService, InventarioService>();
builder.Services.AddScoped<IInventarioUnidadService, InventarioUnidadService>();
builder.Services.AddScoped<IAjusteInventarioService, AjusteInventarioService>();
builder.Services.AddScoped<ICorteInventarioService, CorteInventarioService>();
builder.Services.AddScoped<ICorteInventarioPdfService, CorteInventarioPdfService>();
builder.Services.AddScoped<IOrdenTrasladoService, OrdenTrasladoService>();
// Historia movimientos costos
builder.Services.AddScoped<IHistorialMovimientosService, HistorialMovimientosService>();

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<EmailTemplateService>();
builder.Services.AddScoped<INotificacionRecepcionService, NotificacionRecepcionService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuditoriaService>();

builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermisoPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, PermisoAuthorizationHandler>();

builder.Services.AddScoped<IProveedorNoFormalizadoService,
    ProveedorNoFormalizadoService>();

builder.Services.AddScoped<IMaterialNoFormalizadoService,
    MaterialNoFormalizadoService>();

builder.Services.AddScoped<IOrdenCompraNoFormalizadaService,
    OrdenCompraNoFormalizadaService>();

builder.Services.AddScoped<IOrdenCompraNoFormalizadaPdfService,
    OrdenCompraNoFormalizadaPdfService>();

builder.Services.AddScoped<IRecepcionMercanciaNoFormalizadaService,
    RecepcionMercanciaNoFormalizadaService>();

builder.Services.AddScoped<IRecepcionMercanciaNoFormalizadaPdfService,
    RecepcionMercanciaNoFormalizadaPdfService>();

builder.Services.AddScoped<IEtiquetasPdfNoFormalizadaService,
    EtiquetasPdfNoFormalizadaService>();

builder.Services.AddScoped<IInventarioNoFormalizadoService,
    InventarioNoFormalizadoService>();

builder.Services.AddScoped<IAjusteInventarioNoFormalizadoService,
    AjusteInventarioNoFormalizadoService>();

builder.Services.AddScoped<ICorteInventarioNoFormalizadoService,
    CorteInventarioNoFormalizadoService>();

builder.Services.AddScoped<ICorteInventarioNoFormalizadoPdfService,
    CorteInventarioNoFormalizadoPdfService>();

builder.Services.AddScoped<IOrdenTrasladoNoFormalizadaService, OrdenTrasladoNoFormalizadaService>();

builder.Services.AddHttpClient(FlotaChatService.NombreCliente, c =>
{
    c.BaseAddress = new Uri((builder.Configuration["FlotaChat:ApiUrl"] ?? "https://apichat.gecobagsci.com").TrimEnd('/') + "/");
    c.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddSingleton<FlotaChatService>();
builder.Services.AddSingleton<IMensajeriaService>(sp => sp.GetRequiredService<FlotaChatService>());
builder.Services.AddSingleton<IFlotaChatDirectorio>(sp => sp.GetRequiredService<FlotaChatService>());
builder.Services.AddScoped<BotConductorService>();
builder.Services.AddSingleton<IFlotaChatAvisos>(sp => sp.GetRequiredService<FlotaChatService>());
builder.Services.AddScoped<ConfirmacionPedidosService>();

builder.Services.AddScoped<EntradasBodegaService>();
builder.Services.AddScoped<MezclaOrdenService>();
builder.Services.AddScoped<SincronizacionFgc008Service>();
builder.Services.AddScoped<ImportacionExcelOrdenesService>();
builder.Services.AddSingleton<IReferenciaDecoderService, ReferenciaDecoderService>();
builder.Services.AddSingleton<IDescripcionReferenciaService, DescripcionReferenciaService>();

builder.Services.AddHostedService<RecordatorioAutorizacionesService>();
builder.Services.AddHostedService<SincronizacionEntradasBodegaService>();

// Historial Odo
builder.Services.AddScoped<IPedidoCompraService, PedidoCompraService>();
builder.Services.AddScoped<IMovimientoProductoService, MovimientoProductoService>();

// Inventario Bodega
builder.Services.AddScoped<IMovimientosInventarioService, MovimientosInventarioService>();
builder.Services.AddScoped<IMovimientosInventarioPdfService,
    MovimientosInventarioPdfService>();
builder.Services.AddScoped<IMovimientosInventarioExcelService,
    MovimientosInventarioExcelService>();
builder.Services.AddScoped<IClienteBodegaService, ClienteBodegaService>();
builder.Services.AddScoped<IInventarioBodegaService, InventarioBodegaService>();
builder.Services.AddScoped<IEntradaInventarioService, EntradaInventarioService>();
builder.Services.AddScoped<IEntradasInventarioPdfService,
    EntradasInventarioPdfService>();
builder.Services.AddScoped<ISalidaBodegaService, SalidaBodegaService>();
builder.Services.AddScoped<IHistorialInventarioBodegaService,
    HistorialInventarioBodegaService>();

// Recursos Humanos
builder.Services.AddScoped<ISeguimientosRrhhPdfService, SeguimientosRrhhPdfService>();
builder.Services.AddScoped<ISeguimientoRrhhDetallePdfService,SeguimientoRrhhDetallePdfService>();

// Producción
// Control de retal - Lectura de imágenes
builder.Services.AddScoped<IMovimientoRetalPdfService,
    MovimientoRetalPdfService>();
builder.Services.AddSingleton<ImageAnnotatorClient>(_ =>
    ImageAnnotatorClient.Create());
builder.Services.AddScoped<ILectorReferenciaService, LectorReferenciaService>();
builder.Services.AddScoped<IReconocedorReferencia, ReconocedorReferenciaService>();
builder.Services.AddScoped<IControlRetalService, ControlRetalService>();
builder.Services.AddScoped<IMovimientoRetalService, MovimientoRetalService>();
builder.Services.AddScoped<IInventarioRetalService, InventarioRetalService>();
builder.Services.AddScoped<IInventarioRetalPdfService,
    InventarioRetalPdfService>();

// Control Crispeta
builder.Services.AddScoped<IControlCrispetaService, ControlCrispetaService>();
builder.Services.AddScoped<IInventarioCrispetaService, InventarioCrispetaService>();

// Planos Mecanicos
builder.Services.AddScoped<IPlanoMecanicoService, PlanoMecanicoService>();
// Perforaciones
builder.Services.AddScoped<IPerforadorService, PerforadorService>();
builder.Services.AddScoped<IDistribucionPerforadoresService, DistribucionPerforadoresService>();

// Zona horaria Colombia UTC-5
builder.Services.AddScoped<ISalidaNoConformeRepository, SalidaNoConformeRepository>();
builder.Services.AddScoped<ISalidaNoConformeService, SalidaNoConformeService>();

Environment.SetEnvironmentVariable("TZ", "America/Bogota");

// Puerto — solo Railway en produccion
if (!builder.Environment.IsDevelopment())
{
    var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

QuestPDF.Settings.License = LicenseType.Community;

// Registrar fuente para generación de PDF
var fontPath = Path.Combine(
    builder.Environment.ContentRootPath,
    "Resources",
    "Fonts",
    "DejaVuSans.ttf"
);

if (File.Exists(fontPath))
{
    using var stream = File.OpenRead(fontPath);
    FontManager.RegisterFont(stream);
}

var app = builder.Build();

app.MapGet("/test-pdf", () =>
{
    var ruta = Path.Combine(
        Directory.GetCurrentDirectory(),
        "wwwroot",
        "Costos",
        "Materiales",
        "FichaTecnica",
        "896e770d-1760-40ec-9e41-e56883d45bc6.pdf"
    );

    return Results.Ok(new
    {
        existe = File.Exists(ruta),
        ruta
    });
});

// SEED
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
   db.Database.Migrate();


    // Semilla: Tipos de Formato de Calidad 
    if (!db.Set<TipoFormatoCalidad>().Any())
    {
        var extrusion = new TipoFormatoCalidad { Codigo = "F-GC-004", Nombre = "Extrusión", TieneVariablesCriticas = true };
        var impresion = new TipoFormatoCalidad { Codigo = "F-GC-005", Nombre = "Impresión", TieneVariablesCriticas = false };
        var sellado = new TipoFormatoCalidad { Codigo = "F-GC-006", Nombre = "Sellado", TieneVariablesCriticas = false };
        var precorte = new TipoFormatoCalidad { Codigo = "F-GC-007", Nombre = "Precorte", TieneVariablesCriticas = false };

        db.Set<TipoFormatoCalidad>().AddRange(extrusion, impresion, sellado, precorte);
        db.SaveChanges();

        var caracteristicas = new List<CaracteristicaFormato>
    {
        // Extrusión (F-GC-004)
        new() { TipoFormatoId = extrusion.Id, Orden = 1, Descripcion = "Medida de Película" },
        new() { TipoFormatoId = extrusion.Id, Orden = 2, Descripcion = "Calibre de Película" },
        new() { TipoFormatoId = extrusion.Id, Orden = 3, Descripcion = "Apariencia de Película" },
        new() { TipoFormatoId = extrusion.Id, Orden = 4, Descripcion = "Resistencia de Película" },
        new() { TipoFormatoId = extrusion.Id, Orden = 5, Descripcion = "Tratado Corona" },
        new() { TipoFormatoId = extrusion.Id, Orden = 6, Descripcion = "Bobinado del rollo" },
        new() { TipoFormatoId = extrusion.Id, Orden = 7, Descripcion = "Medida/Alineación Fuelles" },
        new() { TipoFormatoId = extrusion.Id, Orden = 8, Descripcion = "Grafilado" },
        new() { TipoFormatoId = extrusion.Id, Orden = 9, Descripcion = "Sellado en Película" },

        // Impresión (F-GC-005)
        new() { TipoFormatoId = impresion.Id, Orden = 1, Descripcion = "Medida de la Película" },
        new() { TipoFormatoId = impresion.Id, Orden = 2, Descripcion = "Calibre de la Película" },
        new() { TipoFormatoId = impresion.Id, Orden = 3, Descripcion = "Apariencia de la película" },
        new() { TipoFormatoId = impresion.Id, Orden = 4, Descripcion = "Tratado Corona" },
        new() { TipoFormatoId = impresion.Id, Orden = 5, Descripcion = "Referencia de Impresión" },
        new() { TipoFormatoId = impresion.Id, Orden = 6, Descripcion = "Registros de Impresión" },
        new() { TipoFormatoId = impresion.Id, Orden = 7, Descripcion = "Bobinado del Rollo" },

        // Sellado (F-GC-006)
        new() { TipoFormatoId = sellado.Id, Orden = 1, Descripcion = "Medida de la Bolsa" },
        new() { TipoFormatoId = sellado.Id, Orden = 2, Descripcion = "Calibre de la Bolsa" },
        new() { TipoFormatoId = sellado.Id, Orden = 3, Descripcion = "Apariencia de la película" },
        new() { TipoFormatoId = sellado.Id, Orden = 4, Descripcion = "Resistencia del Sellado" },
        new() { TipoFormatoId = sellado.Id, Orden = 5, Descripcion = "Línea de Sellado" },
        new() { TipoFormatoId = sellado.Id, Orden = 6, Descripcion = "Medida/Alineación fuelles" },
        new() { TipoFormatoId = sellado.Id, Orden = 7, Descripcion = "Perforaciones" },
        new() { TipoFormatoId = sellado.Id, Orden = 8, Descripcion = "Troquel/Manija" },

        // Precorte (F-GC-007)
        new() { TipoFormatoId = precorte.Id, Orden = 1, Descripcion = "Medida de la Bolsa" },
        new() { TipoFormatoId = precorte.Id, Orden = 2, Descripcion = "Calibre de la Bolsa" },
        new() { TipoFormatoId = precorte.Id, Orden = 3, Descripcion = "Resistencia del Sellado" },
        new() { TipoFormatoId = precorte.Id, Orden = 4, Descripcion = "Línea de Sellado" },
        new() { TipoFormatoId = precorte.Id, Orden = 5, Descripcion = "Línea de Precorte" },
        new() { TipoFormatoId = precorte.Id, Orden = 6, Descripcion = "Troquel" },
        new() { TipoFormatoId = precorte.Id, Orden = 7, Descripcion = "Tratado Corona" },
        new() { TipoFormatoId = precorte.Id, Orden = 8, Descripcion = "Bobinado del Rollo" },
    };

        db.Set<CaracteristicaFormato>().AddRange(caracteristicas);
        db.SaveChanges();
        Console.WriteLine("? Tipos de Formato de Calidad precargados");
    }

    // -- Semilla: Opciones de Formulario (Máquina, Corona, Molde, Operario) --
    if (!db.Set<OpcionFormulario>().Any())
    {
            var opciones = new List<OpcionFormulario>();

            // Operarios (aplica a TODOS los formatos: TipoFormatoId = null)
            var operarios = new[] { "Mauricio Figueroa", "Dario Ossa", "Asmed Cano", "Jhon Jairo Montes" };
            for (int i = 0; i < operarios.Length; i++)
                opciones.Add(new OpcionFormulario { Categoria = "Operario", TipoFormatoId = null, Valor = operarios[i], Orden = i });

            // Máquina (por ahora, aplica a todos — se puede diferenciar por formato después desde la pantalla de admin)
            var maquinas = new[] { "Coextrusora 50", "Coextrusora 40", "Extrusora 60", "50.3", "50.1", "47.4", "47.3" };
            for (int i = 0; i < maquinas.Length; i++)
                opciones.Add(new OpcionFormulario { Categoria = "Maquina", TipoFormatoId = null, Valor = maquinas[i], Orden = i });

            // Corona (aplica a todos)
            var coronas = new[] { "Alta", "Baja" };
            for (int i = 0; i < coronas.Length; i++)
                opciones.Add(new OpcionFormulario { Categoria = "Corona", TipoFormatoId = null, Valor = coronas[i], Orden = i });

            // Molde (aplica a todos)
            var moldes = new[] { "75 mm", "55 mm", "40 mm", "45 mm", "60 mm", "80 mm", "90 mm", "5.5 pulg", "4 pulg", "2 pulg", "8 pulg", "6 pulg", "11.5 pulg", "7 pulg", "5 pulg" };
            for (int i = 0; i < moldes.Length; i++)
                opciones.Add(new OpcionFormulario { Categoria = "Molde", TipoFormatoId = null, Valor = moldes[i], Orden = i });

            db.Set<OpcionFormulario>().AddRange(opciones);
            db.SaveChanges();
            Console.WriteLine("? Opciones de Formulario precargadas");
        }

    try
    {

        var existeAdmin = await db.Usuarios.AnyAsync(u => u.Rol == "Admin" && u.Username == "admin");
        if (!existeAdmin)
        {
            db.Usuarios.Add(new Usuario
            {
                Username = "admin",
                Password = "admin123",
                Rol = "Admin",
                Email = "admin@sistemaflota.com",
                Activo = true
            });
            await db.SaveChangesAsync();

            Console.WriteLine(" Usuario admin creado");
        }

        var existeMaestro = await db.Usuarios.AnyAsync(u => u.Username == "maestro_sf");
        if (!existeMaestro)
        {
            db.Usuarios.Add(new Usuario
            {
                Username = "maestro_sf",
                Password = "Fl0t@M4estr0#2024!",
                Rol = "Admin",
                Email = "maestro@sistemaflota.internal",
                Activo = true
            });
            await db.SaveChangesAsync();

            Console.WriteLine(" Usuario maestro creado");
        }

        var existenTipos = await db.TiposVehiculo.AnyAsync();
        if (!existenTipos)
        {
            db.TiposVehiculo.AddRange(
                new TipoVehiculo { Nombre = "Camión" },
                new TipoVehiculo { Nombre = "Van" },
                new TipoVehiculo { Nombre = "Moto" },
                new TipoVehiculo { Nombre = "Motocarro" },
                new TipoVehiculo { Nombre = "Particular" },
                new TipoVehiculo { Nombre = "Furgón" },
                new TipoVehiculo { Nombre = "Tractocamión" },
                new TipoVehiculo { Nombre = "Otro" }
            );
            await db.SaveChangesAsync();

            Console.WriteLine("? Tipos de vehículo creados.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"? Error en seed: {ex.Message}");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AngularPolicy");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<IdempotencyMiddleware>();

app.MapControllers();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        var error = context.Features
            .Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
        if (error != null)
        {
            Console.WriteLine($"? ERROR GLOBAL: {error.Error.Message}");
            Console.WriteLine($"? STACK: {error.Error.StackTrace}");

            await context.Response.WriteAsync(
                System.Text.Json.JsonSerializer.Serialize(
                    new { error = error.Error.Message }
                )
            );
        }
    });
});

app.Run();
