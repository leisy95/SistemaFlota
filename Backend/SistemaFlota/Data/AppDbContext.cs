using Microsoft.EntityFrameworkCore;
using SistemaFlota.Models;
using SistemaFlota.Models.Calidad;
using SistemaFlota.Models.Calidad.FormatoFGC008;
using SistemaFlota.Models.Categorias;
using SistemaFlota.Models.Colores;
using SistemaFlota.Models.ComprasNoFormalizadas.Inventario;
using SistemaFlota.Models.ComprasNoFormalizadas.Inventario.CortesInventario;
using SistemaFlota.Models.ComprasNoFormalizadas.Materiales;
using SistemaFlota.Models.ComprasNoFormalizadas.OrdenesCompras;
using SistemaFlota.Models.ComprasNoFormalizadas.OrdenesTraslado;
using SistemaFlota.Models.ComprasNoFormalizadas.Proveedores;
using SistemaFlota.Models.ComprasNoFormalizadas.RecepcionMercancias;
using SistemaFlota.Models.Consecutivo;
using SistemaFlota.Models.Costos.Inventario.InventarioBultos;
using SistemaFlota.Models.Costos.Inventario.InventarioBultos.CortesInventario;
using SistemaFlota.Models.Costos.Inventario.InventarioUnidad;
using SistemaFlota.Models.Costos.OrdenesCompras;
using SistemaFlota.Models.Costos.OrdenesTraslado;
using SistemaFlota.Models.Costos.RecepcionMercancias;
using SistemaFlota.Models.Costos.TrasladoUnidades;
using SistemaFlota.Models.HistorialVersionOdo;
using SistemaFlota.Models.Idempotencia;
using SistemaFlota.Models.InventariosBodega.Clientes;
using SistemaFlota.Models.InventariosBodega.EntradasBodega;
using SistemaFlota.Models.InventariosBodega.Inventario;
using SistemaFlota.Models.InventariosBodega.SalidasBodega;
using SistemaFlota.Models.Produccion.ControlCrispeta;
using SistemaFlota.Models.Produccion.ControlCrispeta.InventariosCrispeta;
using SistemaFlota.Models.Produccion.ControlRetal;
using SistemaFlota.Models.Produccion.ControlRetal.InventariosRetal;
using SistemaFlota.Models.Produccion.PlanosMecanicos;
using SistemaFlota.Models.Produccion.PlanosMecanicos.Perforadores;
using SistemaFlota.Models.Prov_Materiales.Materiales;
using SistemaFlota.Models.Proveedores;


namespace SistemaFlota
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Conductor> Conductores { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<TipoVehiculo> TiposVehiculo { get; set; }
        public DbSet<ChecklistItem> ChecklistItems { get; set; }
        public DbSet<Inspeccion> Inspecciones { get; set; }
        public DbSet<InspeccionDetalle> InspeccionDetalles { get; set; }
        public DbSet<Autorizacion> Autorizaciones { get; set; }
        public DbSet<UsuarioPermiso> UsuarioPermisos { get; set; }
        public DbSet<Incidente> Incidentes { get; set; }
        public DbSet<ContactoNotificacion> ContactosNotificacion { get; set; }
        public DbSet<ConfiguracionEmpresa> ConfiguracionEmpresa { get; set; }
        public DbSet<Mantenimiento> Mantenimientos { get; set; }
        public DbSet<DocumentoVehiculo> DocumentosVehiculo { get; set; }
        public DbSet<DocumentoGeneral> DocumentosGenerales { get; set; }
        public DbSet<Auditoria> Auditorias { get; set; }
        public DbSet<EncuestaFatiga> EncuestasFatiga { get; set; }
        public DbSet<TrazabilidadFactura> TrazabilidadFacturas { get; set; }
        public DbSet<NotaTrazabilidad> NotasTrazabilidad { get; set; }
        public DbSet<CambioRuta> CambiosRuta { get; set; }
        public DbSet<SolicitudTaller> SolicitudesTaller { get; set; }
        public DbSet<ExamenMedico> ExamenesMedicos { get; set; }
        public DbSet<Capacitacion> Capacitaciones { get; set; }
        public DbSet<InfraccionConductor> Infracciones { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<PedidoReferencia> PedidoReferencias { get; set; }
        public DbSet<SeguimientoRrhh> SeguimientosRrhh { get; set; }
        public DbSet<SeguimientoRrhhFoto> SeguimientosRrhhFotos { get; set; }
        public DbSet<Cajon> Cajones { get; set; }
        public DbSet<CyreleRegistro> CyreleRegistros { get; set; }
        public DbSet<CyreleFoto> CyreleFotos { get; set; }
        public DbSet<InventarioRuta> InventarioRutas { get; set; }
        public DbSet<FormatoFGC008> FormatosFGC008 { get; set; }
        public DbSet<FormatoFGC008Foto> FormatoFGC008Fotos { get; set; }
        public DbSet<NumeroEmergencia> NumerosEmergencia { get; set; }
        public DbSet<CosteFlete> CostosFletes { get; set; }
        public DbSet<VinculacionFlotaChat> VinculacionesFlotaChat { get; set; }
        public DbSet<RespuestaFlotaChat> RespuestasFlotaChat { get; set; }
        public DbSet<OrdenProduccionExterna> OrdenesProduccionExternas { get; set; }
        public DbSet<TipoFormatoCalidad> TiposFormatoCalidad { get; set; }
        public DbSet<CaracteristicaFormato> CaracteristicasFormato { get; set; }
        public DbSet<RegistroFormatoCalidad> RegistrosFormatoCalidad { get; set; }
        public DbSet<RegistroParametrosOperario> RegistrosParametrosOperario { get; set; }
        public DbSet<FormatoCalidadFoto> FormatosCalidadFotos { get; set; }
        public DbSet<OpcionFormulario> OpcionesFormulario { get; set; }
        public DbSet<ConversacionFlotaChat> ConversacionesFlotaChat { get; set; }

        // Idempotencia
        public DbSet<IdempotencyLog> IdempotencyLogs { get; set; }

        //  Costos
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Material> Materiales { get; set; }
        public DbSet<OrdenCompra> OrdenesCompra { get; set; }
        public DbSet<OrdenCompraDetalle> OrdenesCompraDetalle { get; set; }
        public DbSet<RecepcionMercancia> RecepcionesMercancias { get; set; }
        public DbSet<RecepcionMercanciaDetalle> RecepcionesMercanciaDetalle { get; set; }
        public DbSet<Inventario> Inventarios { get; set; }
        public DbSet<AjusteInventario> AjustesInventario { get; set; }

        // Inventario Unidad
        public DbSet<InventarioMaterialesUnidad> InventariosUnidades { get; set; }
        public DbSet<AjusteInventarioUnidad> AjustesInventarioUnidades { get; set; }
        public DbSet<MovimientoInventarioUnidad> MovimientosInventarioUnidades { get; set; }
        public DbSet<CorteInventario> CortesInventario { get; set; }
        public DbSet<OrdenTraslado> OrdenesTraslado { get; set; }
        public DbSet<OrdenTrasladoDetalle> OrdenesTrasladoDetalle { get; set; }
        public DbSet<Consecutivo> Consecutivos { get; set; }
        public DbSet<Color> Colores { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<SalidaNoConforme> SalidasNoConforme { get; set; }
        public DbSet<SalidaNoConformeEvidencia> SalidasNoConformeEvidencias { get; set; }

        //  Compras No Formalizadas
        public DbSet<ProveedorNoFormalizado> ProveedoresNoFormalizados { get; set; }
        public DbSet<MaterialNoFormalizado> MaterialesNoFormalizados { get; set; }
        public DbSet<OrdenCompraNoFormalizada> OrdenesCompraNoFormalizadas { get; set; }
        public DbSet<OrdenCompraDetalleNoFormalizada> OrdenesCompraDetalleNoFormalizadas { get; set; }
        public DbSet<RecepcionMercanciaNoFormalizada> RecepcionesMercanciasNoFormalizadas { get; set; }
        public DbSet<RecepcionMercanciaDetalleNoFormalizada> RecepcionesMercanciaDetalleNoFormalizadas { get; set; }
        public DbSet<InventarioNoFormalizado> InventariosNoFormalizados { get; set; }
        public DbSet<AjusteInventarioNoFormalizado> AjustesInventarioNoFormalizados { get; set; }
        public DbSet<CorteInventarioNoFormalizado> CortesInventarioNoFormalizados { get; set; }
        public DbSet<DetalleCorteInventarioNoFormalizado> DetallesCorteInventarioNoFormalizados { get; set; }
        public DbSet<OrdenTrasladoNoFormalizada> OrdenesTrasladoNoFormalizadas { get; set; }
        public DbSet<OrdenTrasladoDetalleNoFormalizada> OrdenesTrasladoDetalleNoFormalizadas { get; set; }

        // Historial Version Odo
        public DbSet<PedidoCompra> PedidosCompra { get; set; }
        public DbSet<MovimientoProducto> MovimientosProducto { get; set; }

        // Inventario Bodega

        // Clientes Bodega
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<InventarioBodega> InventariosBodega { get; set; }
        public DbSet<InventarioBodegaItem> InventariosBodegaItems { get; set; }
        public DbSet<MovimientoInventarioBodega> MovimientosInventarioBodega { get; set; }

        // Salidas Bodega
        public DbSet<SalidaBodega> SalidasBodega { get; set; }

        public DbSet<SalidaBodegaDetalle> SalidasBodegaDetalles { get; set; }

        // Produccion
        // Control de Retal
        public DbSet<MovimientoRetal> MovimientosRetal { get; set; }
        public DbSet<InventarioRetal> InventariosRetal { get; set; }

        // Control de Crispeta
        public DbSet<RegistroCrispeta> RegistrosCrispeta { get; set; }
        public DbSet<InventarioCripeta> InventariosCripeta { get; set; }

        // Planos Mecánicos
        public DbSet<PlanoMecanico> PlanosMecanicos { get; set; }
        public DbSet<PlanoMecanicoDetalle> PlanosMecanicosDetalles { get; set; }
        public DbSet<PlanoMecanicoCliente> PlanosMecanicosClientes { get; set; }
        public DbSet<PlanoMecanicoArchivo> PlanosMecanicosArchivos { get; set; }
        public DbSet<PlanoMecanicoPerforacion> PlanosMecanicosPerforaciones { get; set; }
        public DbSet<PlanoMecanicoPatron> PlanosMecanicosPatrones { get; set; }

        // Catálogo global de perforadores
        public DbSet<Perforador> Perforadores { get; set; }
        // Distribuciones para reutilizar perforadores
        public DbSet<DistribucionPerforadores> DistribucionesPerforadores { get; set; }
        public DbSet<DistribucionPerforadorDetalle> DistribucionesPerforadoresDetalles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<IdempotencyLog>()
                .HasIndex(x => x.Key)
                .IsUnique();

            modelBuilder.Entity<Material>()
                .HasOne(m => m.Proveedor)
                .WithMany(p => p.Materiales)
                .HasForeignKey(m => m.IdProveedor)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompra>()
                .HasOne(o => o.Proveedor)
                .WithMany()
                .HasForeignKey(o => o.ProveedorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompra>()
                .HasOne(o => o.UsuarioCreacion)
                .WithMany()
                .HasForeignKey(o => o.UsuarioCreacionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompra>()
                .HasOne(o => o.UsuarioActualizacion)
                .WithMany()
                .HasForeignKey(o => o.UsuarioActualizacionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompra>()
                .HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(o => o.UsuarioEnvioCorreoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompraDetalle>()
                .HasOne(d => d.OrdenCompra)
                .WithMany(o => o.Detalles)
                .HasForeignKey(d => d.OrdenCompraId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrdenCompraDetalle>()
                .HasOne(d => d.Material)
                .WithMany()
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecepcionMercancia>()
                .HasOne(r => r.OrdenCompra)
                .WithMany(o => o.RecepcionesMercancia)
                .HasForeignKey(r => r.OrdenCompraId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecepcionMercanciaDetalle>()
                .HasOne(d => d.RecepcionMercancia)
                .WithMany(r => r.Detalles)
                .HasForeignKey(d => d.RecepcionMercanciaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RecepcionMercanciaDetalle>()
                .HasOne(d => d.OrdenCompraDetalle)
                .WithMany()
                .HasForeignKey(d => d.OrdenCompraDetalleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Inventario>()
                .HasOne(i => i.Material)
                .WithMany()
                .HasForeignKey(i => i.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Inventario>()
                .HasIndex(i => new { i.MaterialId, i.Color })
                .IsUnique();

            modelBuilder.Entity<AjusteInventario>()
                .HasOne(a => a.Inventario)
                .WithMany(i => i.AjustesInventario)
                .HasForeignKey(a => a.InventarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AjusteInventario>()
                .HasOne(a => a.Usuario)
                .WithMany()
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // Inventario de unidades (UND)
            modelBuilder.Entity<InventarioMaterialesUnidad>()
                .HasOne(i => i.Material)
                .WithMany()
                .HasForeignKey(i => i.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<InventarioMaterialesUnidad>()
                .HasIndex(i => new { i.MaterialId, i.Color })
                .IsUnique();

            modelBuilder.Entity<AjusteInventarioUnidad>()
                .HasOne(a => a.InventarioUnidad)
                .WithMany(i => i.AjustesInventarioUnidad)
                .HasForeignKey(a => a.InventarioUnidadId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AjusteInventarioUnidad>()
                .HasOne(a => a.Usuario)
                .WithMany()
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<MovimientoInventarioUnidad>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Cantidad)
                    .HasPrecision(18, 2);

                entity.Property(x => x.StockAnterior)
                    .HasPrecision(18, 2);

                entity.Property(x => x.StockNuevo)
                    .HasPrecision(18, 2);

                entity.Property(x => x.TipoMovimiento)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(x => x.Motivo)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Observaciones)
                    .HasMaxLength(500);

                entity.HasOne(x => x.InventarioUnidad)
                    .WithMany(x => x.Movimientos)
                    .HasForeignKey(x => x.InventarioUnidadId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Usuario)
                    .WithMany()
                    .HasForeignKey(x => x.UsuarioId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => x.InventarioUnidadId);
                entity.HasIndex(x => x.FechaMovimiento);
            });

            modelBuilder.Entity<CorteInventario>()
                .HasMany(c => c.Detalles)
                .WithOne(d => d.CorteInventario)
                .HasForeignKey(d => d.CorteInventarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DetalleCorteInventario>()
                .HasOne(d => d.Material)
                .WithMany()
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenTraslado>()
                .HasOne(x => x.Usuario)
                .WithMany()
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenTraslado>()
                .HasOne(x => x.UsuarioVerificacion)
                .WithMany()
                .HasForeignKey(x => x.UsuarioVerificacionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenTraslado>()
                .HasOne(x => x.UsuarioConfirmacion)
                .WithMany()
                .HasForeignKey(x => x.UsuarioConfirmacionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenTraslado>()
                .HasMany(x => x.Detalles)
                .WithOne(x => x.OrdenTraslado)
                .HasForeignKey(x => x.OrdenTrasladoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrdenTrasladoDetalle>()
                .HasOne(x => x.Material)
                .WithMany()
                .HasForeignKey(x => x.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Consecutivo>()
                .HasIndex(x => x.Modulo)
                .IsUnique();

            // Compras no formalizadas
            modelBuilder.Entity<MaterialNoFormalizado>()
                .HasOne(m => m.ProveedorNoFormalizado)
                .WithMany(p => p.Materiales)
                .HasForeignKey(m => m.IdProveedorNoFormalizado)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompraNoFormalizada>()
                .HasOne(o => o.ProveedorNoFormalizado)
                .WithMany()
                .HasForeignKey(o => o.ProveedorNoFormalizadoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompraNoFormalizada>()
                .HasOne(o => o.UsuarioCreacion)
                .WithMany()
                .HasForeignKey(o => o.UsuarioCreacionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompraNoFormalizada>()
                .HasOne(o => o.UsuarioActualizacion)
                .WithMany()
                .HasForeignKey(o => o.UsuarioActualizacionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompraNoFormalizada>()
                .HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(o => o.UsuarioEnvioCorreoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompraDetalleNoFormalizada>()
                .HasOne(d => d.OrdenCompraNoFormalizada)
                .WithMany(o => o.Detalles)
                .HasForeignKey(d => d.OrdenCompraNoFormalizadaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrdenCompraDetalleNoFormalizada>()
                .HasOne(d => d.MaterialNoFormalizado)
                .WithMany()
                .HasForeignKey(d => d.MaterialNoFormalizadoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecepcionMercanciaNoFormalizada>()
                .HasOne(r => r.OrdenCompraNoFormalizada)
                .WithMany(o => o.RecepcionesMercancia)
                .HasForeignKey(r => r.OrdenCompraNoFormalizadaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecepcionMercanciaDetalleNoFormalizada>()
                .HasOne(d => d.RecepcionMercanciaNoFormalizada)
                .WithMany(r => r.Detalles)
                .HasForeignKey(d => d.RecepcionMercanciaNoFormalizadaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RecepcionMercanciaDetalleNoFormalizada>()
                .HasOne(d => d.OrdenCompraDetalleNoFormalizada)
                .WithMany()
                .HasForeignKey(d => d.OrdenCompraDetalleNoFormalizadaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Inventario - Compras No Formalizadas
            modelBuilder.Entity<InventarioNoFormalizado>()
                .HasOne(i => i.Material)
                .WithMany()
                .HasForeignKey(i => i.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<InventarioNoFormalizado>()
                .HasIndex(i => new { i.MaterialId, i.Color })
                .IsUnique();

            modelBuilder.Entity<AjusteInventarioNoFormalizado>()
                .HasOne(a => a.Inventario)
                .WithMany(i => i.AjustesInventario)
                .HasForeignKey(a => a.InventarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AjusteInventarioNoFormalizado>()
                .HasOne(a => a.Usuario)
                .WithMany()
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CorteInventarioNoFormalizado>()
                .HasMany(c => c.Detalles)
                .WithOne(d => d.CorteInventario)
                .HasForeignKey(d => d.CorteInventarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DetalleCorteInventarioNoFormalizado>()
                .HasOne(d => d.Material)
                .WithMany()
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            // Traslados - Compras No Formalizadas
            modelBuilder.Entity<OrdenTrasladoNoFormalizada>()
                .HasOne(x => x.Usuario)
                .WithMany()
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenTrasladoNoFormalizada>()
                .HasOne(x => x.UsuarioVerificacion)
                .WithMany()
                .HasForeignKey(x => x.UsuarioVerificacionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenTrasladoNoFormalizada>()
                .HasOne(x => x.UsuarioConfirmacion)
                .WithMany()
                .HasForeignKey(x => x.UsuarioConfirmacionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenTrasladoNoFormalizada>()
                .HasMany(x => x.Detalles)
                .WithOne(x => x.OrdenTrasladoNoFormalizada)
                .HasForeignKey(x => x.OrdenTrasladoNoFormalizadaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrdenTrasladoDetalleNoFormalizada>()
                .HasOne(x => x.MaterialNoFormalizado)
                .WithMany()
                .HasForeignKey(x => x.MaterialNoFormalizadoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Inventario Bodega 
            modelBuilder.Entity<InventarioBodegaItem>()
                .HasOne(i => i.InventarioBodega)
                .WithMany(i => i.InventarioItems)
                .HasForeignKey(i => i.IdInventarioBodega)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MovimientoInventarioBodega>()
                .HasOne(m => m.Cliente)
                .WithMany()
                .HasForeignKey(m => m.ClienteId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MovimientoInventarioBodega>()
                .HasOne(m => m.InventarioBodega)
                .WithMany(i => i.Movimientos)
                .HasForeignKey(m => m.IdInventarioBodega)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MovimientoInventarioBodega>()
                .HasOne(m => m.InventarioBodegaItem)
                .WithMany(i => i.Movimientos)
                .HasForeignKey(m => m.IdInventarioBodegaItem)
                .OnDelete(DeleteBehavior.Restrict);

            // Índices para consultas rápidas
            modelBuilder.Entity<InventarioBodega>()
                .HasIndex(i => i.ReferenciaNormalizada);

            modelBuilder.Entity<InventarioBodegaItem>()
                .HasIndex(i => i.IdInventarioBodega);

            modelBuilder.Entity<InventarioBodegaItem>()
                .HasIndex(i => new
                {
                    i.Estado,
                    i.FechaRegistroItem
                });

            modelBuilder.Entity<MovimientoInventarioBodega>()
                .HasIndex(m => m.IdInventarioBodega);

            modelBuilder.Entity<MovimientoInventarioBodega>()
                .HasIndex(m => m.IdInventarioBodegaItem);

            modelBuilder.Entity<MovimientoInventarioBodega>()
                .HasIndex(m => m.Fecha);

            // SALIDAS DE BODEGA
            modelBuilder.Entity<SalidaBodega>()
                .HasOne(s => s.Cliente)
                .WithMany(c => c.SalidasBodega)
                .HasForeignKey(s => s.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SalidaBodega>()
                .HasMany(s => s.Detalles)
                .WithOne(d => d.SalidaBodega)
                .HasForeignKey(d => d.SalidaBodegaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación SalidaBodegaDetalle - InventarioBodegaItem
            modelBuilder.Entity<SalidaBodegaDetalle>()
                .HasOne(d => d.InventarioBodegaItem)
                .WithMany()
                .HasForeignKey(d => d.InventarioBodegaItemId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SalidaBodegaDetalle>()
                .HasIndex(d => d.SalidaBodegaId);

            modelBuilder.Entity<SalidaBodegaDetalle>()
                .HasIndex(d => d.InventarioBodegaItemId);

            modelBuilder.Entity<SalidaBodega>()
                .HasIndex(s => s.Estado);

            modelBuilder.Entity<SalidaBodega>()
                .HasIndex(s => s.FechaCreacion);

            // Produccion

            // Control Retal
            modelBuilder.Entity<MovimientoRetal>(entity =>
            {
                entity.HasIndex(x => x.Proceso)
                    .HasDatabaseName("IX_MovimientosRetal_Proceso");

                entity.HasIndex(x => x.FechaRegistro)
                    .HasDatabaseName("IX_MovimientosRetal_FechaRegistro");

                entity.HasIndex(x => new { x.NumeroOrden, x.Proceso })
                    .HasDatabaseName("IX_MovimientosRetal_NumeroOrden_Proceso");

                entity.HasIndex(x => new { x.Proceso, x.FechaRegistro })
                    .HasDatabaseName("IX_MovimientosRetal_Proceso_Fecha");

                entity.HasIndex(x => x.Referencia)
                    .HasDatabaseName("IX_MovimientosRetal_Referencia");
            });

            // Inventario Retal
            modelBuilder.Entity<InventarioRetal>(entity =>
            {
                entity.ToTable("inventario_retal");

                entity.HasIndex(x => new
                {
                    x.Material,
                    x.Densidad,
                    x.Color
                })
                .IsUnique()
                .HasDatabaseName("IX_InventarioRetal_Material_Densidad_Color");
            });

            // Control Crispeta
            modelBuilder.Entity<RegistroCrispeta>(entity =>
            {
                entity.ToTable("registros_crispeta");

                entity.Property(x => x.Peso)
                    .HasPrecision(12, 3);

                entity.Property(x => x.Turno)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.HasOne(x => x.InventarioRetal)
                    .WithMany()
                    .HasForeignKey(x => x.InventarioRetalId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => x.InventarioRetalId);
            });


            // Planos Mecánicos

            modelBuilder.Entity<PlanoMecanico>(entity =>
            {
                entity.ToTable("PlanosMecanicos");

                // Relación con clientes
                entity.HasMany(x => x.Clientes)
                    .WithOne(x => x.PlanoMecanico)
                    .HasForeignKey(x => x.PlanoMecanicoId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relación con archivos
                entity.HasMany(x => x.Archivos)
                    .WithOne(x => x.PlanoMecanico)
                    .HasForeignKey(x => x.PlanoMecanicoId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relación con detalle técnico
                entity.HasOne(x => x.Detalle)
                    .WithOne(x => x.PlanoMecanico)
                    .HasForeignKey<PlanoMecanicoDetalle>(x => x.PlanoMecanicoId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relación con versiones anteriores
                entity.HasOne(x => x.PlanoAnterior)
                    .WithMany()
                    .HasForeignKey(x => x.PlanoMecanicoAnteriorId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Usuario que crea el plano
                entity.HasOne(x => x.UsuarioCreacion)
                    .WithMany()
                    .HasForeignKey(x => x.UsuarioCreacionId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Usuario que actualiza el plano
                entity.HasOne(x => x.UsuarioActualizacion)
                    .WithMany()
                    .HasForeignKey(x => x.UsuarioActualizacionId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Usuario que libera el plano
                entity.HasOne<Usuario>()
                    .WithMany()
                    .HasForeignKey(x => x.UsuarioLiberacionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => x.Referencia);
                entity.HasIndex(x => x.Estado);
            });

            modelBuilder.Entity<PlanoMecanicoCliente>(entity =>
            {
                entity.ToTable("PlanosMecanicosClientes");

                entity.HasIndex(x => x.PlanoMecanicoId);
            });

            modelBuilder.Entity<PlanoMecanicoArchivo>(entity =>
            {
                entity.ToTable("PlanosMecanicosArchivos");

                entity.HasIndex(x => x.PlanoMecanicoId);

                entity.Property(x => x.TamanoBytes)
                    .IsRequired();
            });

            modelBuilder.Entity<PlanoMecanicoDetalle>(entity =>
            {
                entity.ToTable("PlanosMecanicosDetalles");

                entity.HasIndex(x => x.PlanoMecanicoId)
                    .IsUnique();
            });

            // Patrones de perforación de los planos
            modelBuilder.Entity<PlanoMecanicoPatron>(entity =>
            {
                entity.ToTable("PlanosMecanicosPatrones");

                entity.HasIndex(x => x.PlanoMecanicoDetalleId);

                entity.Property(x => x.ConfiguracionJson)
                    .HasColumnType("json")
                    .IsRequired();

                entity.HasOne(x => x.PlanoMecanicoDetalle)
                    .WithMany(x => x.Patrones)
                    .HasForeignKey(x => x.PlanoMecanicoDetalleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PlanoMecanicoPerforacion>(entity =>
            {
                entity.ToTable("PlanosMecanicosPerforaciones");

                entity.HasIndex(x => x.PlanoMecanicoDetalleId);

                entity.Property(x => x.X).HasPrecision(12, 3);
                entity.Property(x => x.Y).HasPrecision(12, 3);
                entity.Property(x => x.DistanciaX).HasPrecision(12, 3);
                entity.Property(x => x.DistanciaY).HasPrecision(12, 3);
                entity.Property(x => x.Ancho).HasPrecision(12, 3);
                entity.Property(x => x.Alto).HasPrecision(12, 3);
                entity.Property(x => x.SeparacionMicro).HasPrecision(12, 3);

                entity.HasOne(x => x.PlanoMecanicoDetalle)
                    .WithMany(x => x.Perforaciones)
                    .HasForeignKey(x => x.PlanoMecanicoDetalleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Catálogo global de perforadores
            modelBuilder.Entity<Perforador>(entity =>
            {
                entity.ToTable("Perforadores");

                entity.Property(x => x.Ancho)
                    .HasPrecision(12, 3);

                entity.Property(x => x.Alto)
                    .HasPrecision(12, 3);

                entity.Property(x => x.SeparacionMicro)
                    .HasPrecision(12, 3);

                entity.HasIndex(x => x.Nombre);
            });

            // Relación perforador - perforaciones de planos
            modelBuilder.Entity<PlanoMecanicoPerforacion>()
                .HasOne(x => x.Perforador)
                .WithMany()
                .HasForeignKey(x => x.PerforadorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // Distribuciones reutilizables de perforadores
            modelBuilder.Entity<DistribucionPerforadores>(entity =>
            {
                entity.ToTable("DistribucionesPerforadores");

                entity.Property(x => x.AnchoReferencia)
                    .HasPrecision(12, 3);

                entity.Property(x => x.LargoReferencia)
                    .HasPrecision(12, 3);

                entity.HasMany(x => x.Perforaciones)
                    .WithOne(x => x.Distribucion)
                    .HasForeignKey(x => x.DistribucionPerforadoresId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => x.Nombre);
            });

            // Detalles de las distribuciones
            modelBuilder.Entity<DistribucionPerforadorDetalle>(entity =>
            {
                entity.ToTable("DistribucionesPerforadoresDetalles");

                entity.Property(x => x.PosicionX).HasPrecision(12, 6);
                entity.Property(x => x.PosicionY).HasPrecision(12, 6);

                entity.Property(x => x.Ancho).HasPrecision(12, 3);
                entity.Property(x => x.Alto).HasPrecision(12, 3);
                entity.Property(x => x.SeparacionMicro).HasPrecision(12, 3);

                entity.Property(x => x.DistanciaX).HasPrecision(12, 3);
                entity.Property(x => x.DistanciaY).HasPrecision(12, 3);

                entity.HasIndex(x => x.DistribucionPerforadoresId);

                entity.HasOne(x => x.Perforador)
                    .WithMany()
                    .HasForeignKey(x => x.PerforadorId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Inventario Crispeta
            modelBuilder.Entity<InventarioCripeta>(entity =>
            {
                entity.ToTable("inventario_cripeta");

                entity.HasIndex(x => new
                {
                    x.Material,
                    x.Densidad,
                    x.Color
                })
                .IsUnique()
                .HasDatabaseName("IX_InventarioCripeta_Material_Densidad_Color");
            });

        }
    }
}
