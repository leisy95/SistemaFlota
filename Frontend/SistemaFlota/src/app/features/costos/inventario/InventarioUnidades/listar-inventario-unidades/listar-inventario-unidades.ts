import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { ProveedorFiltro } from '../../../../../core/models/costos/inventario/proveedorfiltro.models';
import { EstadoListadoService } from '../../../../../core/services/serviciogeneralcarga/EstadoListadoService';
import { PermisosService } from '../../../../../core/services/permisos.service';
import { InventarioUnidades } from '../../../../../core/models/costos/inventario/inventario-unidad/inventario-unidad.models';
import { InventarioUnidadesService } from '../../../../../core/services/costos/inventario/inventario-unidad/inventario-unidades.service';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { RegistrarSalidaUnidad } from '../registrar-salida-unidad/registrar-salida-unidad';
import { MovimientoInventarioUnidad } from '../movimiento-inventario-unidad/movimiento-inventario-unidad';
import { HistorialInventarioUnidades } from '../historial-inventario-unidades/historial-inventario-unidades';
import { AjusteInventarioUnidades } from '../ajuste-inventario-unidades/ajuste-inventario-unidades';

@Component({
  selector: 'app-listar-inventario-unidades',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatDialogModule
  ],
  templateUrl: './listar-inventario-unidades.html',
  styleUrl: './listar-inventario-unidades.scss',
})
export class ListarInventarioUnidades implements OnInit, OnDestroy {

  private timeoutBusqueda: any;

  materiales: InventarioUnidades[] = [];
  proveedores: ProveedorFiltro[] = [];
  categorias: string[] = [];

  totalItems = 0;
  totalUnidades = 0;
  valorInventario = 0;
  totalRegistros = 0;

  puedeVerDatosNumericos = false;

  buscar = '';
  proveedorId: number | null = null;
  categoria: string | null = null;
  color = '';

  stockMinimo: number | null = null;
  stockMaximo: number | null = null;

  page = 1;
  pageSize = 20;
  pageSizes = [10, 20, 50, 100];

  cargando = false;

  get totalPaginas(): number {
    return Math.ceil(this.totalRegistros / this.pageSize);
  }

  get hastaRegistro(): number {
    return Math.min(this.page * this.pageSize, this.totalRegistros);
  }

  constructor(
    private toastr: ToastrService,
    private inventarioService: InventarioUnidadesService,
    private estado: EstadoListadoService,
    public permisos: PermisosService,
    private dialog: MatDialog
  ) { }

  ngOnInit(): void {

    this.puedeVerDatosNumericos =
      this.permisos.puedeVerDatosNumericos('inventario');

    this.cargarCategorias();
    this.cargarProveedores();

    const estado = this.estado.obtener('inventario-unidades');

    if (estado) {
      this.buscar = estado.buscar ?? '';
      this.proveedorId = estado.proveedorId ?? null;
      this.categoria = estado.categoria ?? null;
      this.color = estado.color ?? '';
      this.stockMinimo = estado.stockMinimo ?? null;
      this.stockMaximo = estado.stockMaximo ?? null;
      this.page = estado.page ?? 1;
      this.pageSize = estado.pageSize ?? 20;
    }

    this.cargarInventario();
  }

  ngOnDestroy(): void {
    clearTimeout(this.timeoutBusqueda);
  }

  private guardarEstado(): void {

    this.estado.guardar('inventario-unidades', {
      buscar: this.buscar,
      proveedorId: this.proveedorId,
      categoria: this.categoria,
      color: this.color,
      stockMinimo: this.stockMinimo,
      stockMaximo: this.stockMaximo,
      page: this.page,
      pageSize: this.pageSize
    });

  }

  cargarInventario(): void {

    if (
      this.stockMinimo !== null &&
      this.stockMaximo !== null &&
      this.stockMinimo > this.stockMaximo
    ) {
      this.toastr.warning('El stock mínimo no puede ser mayor al máximo.');
      return;
    }

    this.cargando = true;

    this.inventarioService.obtener(
      this.buscar,
      this.proveedorId,
      this.categoria,
      this.color,
      this.stockMinimo,
      this.stockMaximo,
      this.page,
      this.pageSize
    ).subscribe({

      next: (resp) => {

        this.materiales = resp.datos ?? [];

        this.totalRegistros = resp.totalRegistros ?? 0;
        this.totalItems = resp.totalRegistros ?? 0;

        this.totalUnidades = resp.totalUnidades ?? 0;
        this.valorInventario = resp.totalValorInventario ?? 0;

        this.cargando = false;
      },

      error: () => {
        this.toastr.error('No fue posible cargar el inventario UND.');
        this.cargando = false;
      }

    });

  }

  abrirRegistrarSalida(): void {

    const dialogRef = this.dialog.open(RegistrarSalidaUnidad, {
      width: '650px',
      maxWidth: '95vw',
      maxHeight: '92vh',
      disableClose: true
    });

    dialogRef.afterClosed().subscribe(resultado => {
      if (resultado) {
        this.cargarInventario();
      }
    });

  }

  abrirMovimientos(): void {

    this.dialog.open(MovimientoInventarioUnidad, {
      width: '900px',
      maxWidth: '95vw',
      maxHeight: '90vh',
      disableClose: true
    });

  }

  buscarInventario(): void {

    clearTimeout(this.timeoutBusqueda);

    this.timeoutBusqueda = setTimeout(() => {

      this.page = 1;
      this.guardarEstado();
      this.cargarInventario();

    }, 400);

  }

  filtrar(): void {

    this.page = 1;
    this.guardarEstado();
    this.cargarInventario();

  }

  limpiarFiltros(): void {

    this.buscar = '';
    this.proveedorId = null;
    this.categoria = null;
    this.color = '';
    this.stockMinimo = null;
    this.stockMaximo = null;
    this.page = 1;

    this.guardarEstado();
    this.cargarInventario();

  }

  cargarProveedores(): void {

    this.inventarioService.obtenerProveedores().subscribe({
      next: resp => this.proveedores = resp
    });

  }

  // Editar inventario
  editar(material: InventarioUnidades): void {

    const dialogRef = this.dialog.open(AjusteInventarioUnidades, {
      width: '650px',
      maxWidth: '95vw',
      maxHeight: '95vh',
      disableClose: true,
      panelClass: 'ajuste-dialog',
      data: material.id
    });

    dialogRef.afterClosed().subscribe(resultado => {

      if (resultado === true) {
        this.cargarInventario();
      }

    });

  }

  // Consultar movimientos
  historial(material: InventarioUnidades): void {

    this.dialog.open(HistorialInventarioUnidades, {
      width: '1100px',
      maxWidth: '95vw',
      maxHeight: '95vh',
      disableClose: true,
      data: material.id
    });

  }

  cargarCategorias(): void {

    this.inventarioService.obtenerCategorias().subscribe({
      next: resp => this.categorias = resp
    });

  }

  exportarExcel(): void {

    this.inventarioService.exportarExcel(
      this.buscar,
      this.proveedorId,
      this.categoria,
      this.color
    ).subscribe({

      next: (archivo: Blob) => {

        const url = window.URL.createObjectURL(archivo);

        const a = document.createElement('a');
        a.href = url;
        a.download = `Inventario_UND_${new Date().toISOString().slice(0, 10)}.xlsx`;
        a.click();

        window.URL.revokeObjectURL(url);

        this.toastr.success(
          'Archivo exportado correctamente.',
          'Inventario UND'
        );

      },

      error: () => {
        this.toastr.error('No fue posible exportar el inventario UND.');
      }

    });

  }

  cambiarPagina(pagina: number): void {

    if (pagina < 1 || pagina > this.totalPaginas) return;

    this.page = pagina;
    this.guardarEstado();
    this.cargarInventario();

  }

  cambiarPageSize(): void {

    this.page = 1;
    this.guardarEstado();
    this.cargarInventario();

  }

}