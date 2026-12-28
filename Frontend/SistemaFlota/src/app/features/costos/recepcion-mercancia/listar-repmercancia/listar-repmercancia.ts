import { CommonModule, DecimalPipe } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { IniciarRepmercancia } from '../iniciar-repmercancia/iniciar-repmercancia';
import { OrdenCompra } from '../../../../core/models/costos/ordenCompra/ordencompra.model';
import { OrdenCompraService } from '../../../../core/services/costos/ordencompra/ordencompra.service';
import { DetalleRepmercancia } from '../detalle-repmercancia/detalle-repmercancia';
import { ProveedorService } from '../../../../core/services/costos/proveedores/proveedor.service';
import { RecepcionMercanciaService } from '../../../../core/services/costos/recepcionmercancia/recepcionmercancia.service';
import { AccionesRecepcionDialog } from '../acciones-recepcion-dialog/acciones-recepcion-dialog';

@Component({
  selector: 'app-listar-repmercancia',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    DecimalPipe
  ],
  templateUrl: './listar-repmercancia.html',
  styleUrl: './listar-repmercancia.scss',
})
export class ListarRepmercancia {

  pagina = 1;
  pageSize = 10;
  total = 0;
  buscar = '';
  estado = '';
  proveedorId?: number;
  formaPago = '';
  fechaInicio?: string;
  fechaFin?: string;
  proveedores: any[] = [];
  estados: string[] = [];
  formasPago: string[] = [];
  ordenSeleccionada: any = null;
  ordenes: OrdenCompra[] = [];

  constructor(
    private toastr: ToastrService,
    private dialog: MatDialog,
    private ordenCompraService: OrdenCompraService,
    private proveedorService: ProveedorService,
    private recepcionService: RecepcionMercanciaService
  ) { }

  ngOnInit(): void {
    this.estados = [
      'Pendiente',
      'Parcial',
      'Recepcionada',
      'Confirmada',
      'Confirmada parcialmente',
      'Anulada'
    ];

    this.cargarProveedores();
    this.cargarOrdenes();
  }

  cargarProveedores(): void {
    this.proveedorService.obtenerParaRecepcion(
      '',
      'Activo',
      '',
      1,
      1000
    ).subscribe({
      next: (respuesta) => {
        this.proveedores = respuesta.datos;
      },
      error: () => {
        this.toastr.error(
          'No fue posible cargar los proveedores.',
          'Recepción'
        );
      }
    });
  }

  cargarOrdenes(): void {
    this.ordenCompraService.obtenerParaRecepcion(
      this.buscar,
      this.estado,
      this.proveedorId,
      this.pagina,
      this.pageSize
    ).subscribe({
      next: (resp) => {
        const resultados = resp.items ?? [];

        this.ordenes = resultados.filter(orden => {
          const estadoOrden = orden.estado?.trim().toLowerCase();

          if (
            estadoOrden === 'confirmada parcialmente' &&
            !this.estado &&
            !this.buscar.trim()
          ) {
            return false;
          }

          return true;
        });

        this.total = resp.total;
      },
      error: () => {
        this.toastr.error(
          'No fue posible cargar las órdenes.',
          'Recepción'
        );
      }
    });
  }

  aplicarFiltros(): void {
    this.pagina = 1;
    this.ordenSeleccionada = null;
    this.cargarOrdenes();
  }

  limpiarFiltros(): void {

    this.buscar = '';
    this.estado = '';
    this.proveedorId = undefined;

    this.pagina = 1;
    this.ordenSeleccionada = null;

    this.cargarOrdenes();
  }


  buscarOrden() {
    this.ordenSeleccionada = null;
    this.cargarOrdenes();
  }

  get totalPaginas(): number {
    return Math.ceil(this.total / this.pageSize);
  }

  cambiarPagina(pagina: number) {

    if (pagina < 1 || pagina > this.totalPaginas) {
      return;
    }

    this.pagina = pagina;
    this.cargarOrdenes();
  }

  abrirOrden(orden: any) {

    this.ordenSeleccionada = orden;

    this.toastr.success(
      `Orden ${orden.numero} seleccionada`,
      'Recepción'
    );

  }

  verRecepcion(orden: any): void {

    this.dialog.open(DetalleRepmercancia, {
      width: '1200px',
      maxWidth: '95vw',
      maxHeight: '95vh',
      disableClose: true,
      data: {
        id: orden.recepcionId
      }
    }).afterClosed().subscribe(resultado => {

      if (resultado) {
        this.cargarOrdenes();
      }
    });
  }

  verPdfRecepcion(orden: OrdenCompra): void {
    if (!orden.recepcionId) {
      this.toastr.warning('No se encontró la recepción asociada.', 'Recepción');
      return;
    }

    this.recepcionService.obtenerPdf(orden.recepcionId).subscribe({
      next: pdf => {
        const url = URL.createObjectURL(pdf);
        window.open(url, '_blank');
      },
      error: () => {
        this.toastr.error('No fue posible generar el PDF de la recepción.', 'Error');
      }
    });
  }

  generarEtiquetas(orden: OrdenCompra): void {
    if (!orden.recepcionId) {
      this.toastr.warning('No se encontró la recepción asociada.', 'Recepción');
      return;
    }

    this.recepcionService.obtenerEtiquetas(orden.recepcionId).subscribe({
      next: pdf => {
        const url = URL.createObjectURL(pdf);
        window.open(url, '_blank');

        this.toastr.success(
          'Las etiquetas fueron generadas correctamente.',
          'Etiquetas'
        );
      },
      error: () => {
        this.toastr.error('No fue posible generar las etiquetas.', 'Error');
      }
    });
  }

  reimprimirTodasLasEtiquetas(orden: OrdenCompra): void {
    if (!orden.recepcionId) {
      this.toastr.warning('No se encontró la recepción asociada.', 'Recepción');
      return;
    }

    this.recepcionService.reimprimirTodasLasEtiquetas(orden.recepcionId).subscribe({
      next: pdf => {
        const url = URL.createObjectURL(pdf);
        window.open(url, '_blank');
        this.toastr.success('Todas las etiquetas fueron generadas correctamente.', 'Etiquetas');
      },
      error: () => {
        this.toastr.error('No fue posible reimprimir las etiquetas.', 'Error');
      }
    });
  }

  iniciarRecepcion(): void {
    if (!this.ordenSeleccionada) {
      this.toastr.warning('Seleccione una orden.', 'Recepción');
      return;
    }

    const estado = this.ordenSeleccionada.estado?.trim().toLowerCase();

    if (estado === 'anulada') {
      this.toastr.warning(
        'No se puede registrar una recepción para una orden anulada.',
        'Recepción'
      );
      return;
    }

    if (estado === 'confirmada') {
      this.toastr.info(
        'Esta recepción ya fue confirmada.',
        'Recepción'
      );
      return;
    }

    if (estado === 'confirmada parcialmente') {
      this.toastr.info(
        'Esta orden fue cerrada con una confirmación parcial.',
        'Recepción'
      );
      return;
    }

    const dialogRef = this.dialog.open(IniciarRepmercancia, {
      width: '1200px',
      maxWidth: '95vw',
      maxHeight: '95vh',
      disableClose: true,
      autoFocus: false,
      data: this.ordenSeleccionada
    });

    dialogRef.afterClosed().subscribe(resultado => {
      if (!resultado) return;

      this.cargarOrdenes();

      this.toastr.success(
        'Recepción registrada correctamente.',
        'Recepción'
      );
    });
  }

  abrirAcciones(orden: OrdenCompra): void {
    const dialogRef = this.dialog.open(AccionesRecepcionDialog, {
      width: '500px',
      maxWidth: '95vw',
      autoFocus: false,
      restoreFocus: false,
      disableClose: false,
      data: {
        orden: orden
      }
    });

    dialogRef.afterClosed().subscribe((accion: string | undefined) => {
      if (!accion) {
        return;
      }

      switch (accion) {
        case 'pdf':
          this.verPdfRecepcion(orden);
          break;

        case 'etiquetas':
          this.generarEtiquetas(orden);
          break;

        case 'confirmar':
          this.verRecepcion(orden);
          break;

        case 'iniciar':
        case 'continuar':
          this.abrirOrden(orden);
          break;
      }
    });
  }

  getClaseEstado(estado: string): string {
    switch (estado?.toLowerCase()) {
      case 'pendiente': return 'estado-pendiente';
      case 'parcial': return 'estado-parcial';
      case 'recepcionada': return 'estado-recepcionada';
      case 'confirmada': return 'estado-confirmada';
      case 'confirmada parcialmente': return 'estado-confirmada';
      case 'anulada': return 'estado-anulada';
      default: return 'estado-default';
    }
  }

  getIconoEstado(estado: string): string {
    switch (estado?.toLowerCase()) {
      case 'pendiente': return 'fa-clock';
      case 'parcial': return 'fa-truck-ramp-box';
      case 'recepcionada': return 'fa-circle-check';
      case 'confirmada': return 'fa-circle-check';
      case 'confirmada parcialmente': return 'fa-lock';
      case 'anulada': return 'fa-ban';
      default: return 'fa-circle-info';
    }
  }

  getTextoBoton(orden: OrdenCompra): string {
    switch (orden.estado?.toLowerCase()) {
      case 'pendiente': return 'Iniciar Recepción';
      case 'recepcionada': return 'Revisar y Confirmar Recepción';
      case 'confirmada': return 'Recepción Confirmada';
      default: return '';
    }
  }

  getIconoBoton(orden: OrdenCompra): string {
    switch (orden.estado?.toLowerCase()) {
      case 'pendiente': return 'fa-cube';
      case 'recepcionada': return 'fa-clipboard-check';
      case 'confirmada': return 'fa-circle-check';
      default: return '';
    }
  }

  puedeAccionar(orden: OrdenCompra): boolean {
    const estado = orden.estado?.trim().toLowerCase();

    return estado !== 'confirmada' &&
      estado !== 'confirmada parcialmente' &&
      estado !== 'anulada';
  }
}
