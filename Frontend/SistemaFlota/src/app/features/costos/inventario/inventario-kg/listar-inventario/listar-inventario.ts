
import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { Inventario_Costos } from '../../../../../core/models/costos/inventario/inventario-costos.models';
import { InventarioService } from '../../../../../core/services/costos/inventario/inventario.service';
import { ProveedorFiltro } from '../../../../../core/models/costos/inventario/proveedorfiltro.models';
import { EstadoListadoService } from '../../../../../core/services/serviciogeneralcarga/EstadoListadoService';
import { MatDialog } from '@angular/material/dialog';
import { CorteInventario } from '../corte-inventario/corte-inventario';
import { AjusteInventario } from '../ajuste-inventario/ajuste-inventario';
import { HistorialInventario } from '../historial-inventario/historial-inventario';
import { HistorialCorteInventario } from '../historial-corte-inventario/historial-corte-inventario';
import { PermisosService } from '../../../../../core/services/permisos.service';

@Component({
  selector: 'app-listar-inventario',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './listar-inventario.html',
  styleUrl: './listar-inventario.scss',
})
export class ListarInventario {

  private timeoutBusqueda: any;

  totalItems = 0;
  totalKg = 0;
  totalBultos = 0;
  valorInventario = 0;

  puedeVerDatosNumericos = false;

  // Filtros
  buscar = '';
  proveedorId: number | null = null;
  material: string | null = null;
  densidad: string | null = null;

  // Opciones de filtros
  proveedores: ProveedorFiltro[] = [];
  opcionesMateriales: string[] = [];
  densidades: string[] = [];

  // Registros del inventario
  materiales: Inventario_Costos[] = [];
  materialSeleccionadoId = 0;

  cpp = {
    stockActual: 0,
    costoActual: 0,
    compraNueva: 0,
    precioNuevo: 0
  };

  mostrarResultado = false;

  resultadoCpp = {
    nuevoCosto: 0,
    valorCompra: 0,
    nuevoInventario: 0,
    nuevoStock: 0
  };

  // Paginación
  page = 1;
  pageSize = 20;
  totalRegistros = 0;

  pageSizes = [10, 20, 50, 100];

  get totalPaginas(): number {
    return Math.ceil(this.totalRegistros / this.pageSize);
  }

  get hastaRegistro(): number {
    return Math.min(this.page * this.pageSize, this.totalRegistros);
  }

  constructor(
    private toastr: ToastrService,
    private inventarioService: InventarioService,
    private estado: EstadoListadoService,
    private dialog: MatDialog,
    public permisos: PermisosService
  ) { }

  ngOnInit(): void {

    this.puedeVerDatosNumericos =
      this.permisos.puedeVerDatosNumericos('inventario');

    this.cargarProveedores();
    this.cargarMateriales();
    this.cargarDensidades();

    // Recuperar filtros y paginación
    const estado: any = this.estado.obtener('inventario');

    if (estado) {
      this.buscar = estado.buscar ?? '';
      this.proveedorId = estado.proveedorId ?? null;
      this.material = estado.material ?? null;
      this.densidad = estado.densidad ?? null;
      this.page = estado.page ?? 1;
      this.pageSize = estado.pageSize ?? 20;
    }

    this.cargarInventario();
  }

  // Guardar estado de los filtros
  private guardarEstado(): void {

    this.estado.guardar('inventario', {
      buscar: this.buscar,
      proveedorId: this.proveedorId,
      material: this.material,
      densidad: this.densidad,
      page: this.page,
      pageSize: this.pageSize
    } as any);

  }

  // Consultar inventario
  cargarInventario(): void {

    this.inventarioService.obtener(
      this.buscar,
      this.proveedorId,
      this.material,
      this.densidad,
      null,
      this.page,
      this.pageSize
    ).subscribe({
      next: (resp) => {

        this.materiales = resp.items ?? [];

        this.totalRegistros = resp.total ?? 0;
        this.totalItems = resp.total ?? 0;

        this.totalKg = resp.totalKg ?? 0;
        this.valorInventario = resp.totalValorInventario ?? 0;

      },
      error: () => {
        this.toastr.error('No fue posible cargar el inventario');
      }
    });

  }

  // Búsqueda general con espera
  buscarInventario(): void {

    clearTimeout(this.timeoutBusqueda);

    this.timeoutBusqueda = setTimeout(() => {

      this.page = 1;
      this.guardarEstado();
      this.cargarInventario();

    }, 400);

  }

  // Aplicar filtros
  filtrar(): void {

    this.page = 1;
    this.guardarEstado();
    this.cargarInventario();

  }

  // Limpiar todos los filtros
  limpiarFiltros(): void {

    this.buscar = '';
    this.proveedorId = null;
    this.material = null;
    this.densidad = null;

    this.page = 1;

    this.guardarEstado();
    this.cargarInventario();

  }

  // Cargar proveedores
  cargarProveedores(): void {

    this.inventarioService.obtenerProveedores().subscribe({
      next: resp => {
        this.proveedores = resp ?? [];
      },
      error: () => {
        this.toastr.error('No fue posible cargar los proveedores');
      }
    });

  }

  // Cargar materiales disponibles
  cargarMateriales(): void {

    this.inventarioService.obtenerMateriales().subscribe({
      next: resp => {
        this.opcionesMateriales = resp ?? [];
      },
      error: () => {
        this.toastr.error('No fue posible cargar los materiales');
      }
    });

  }

  // Cargar densidades disponibles
  cargarDensidades(): void {

    this.inventarioService.obtenerDensidades().subscribe({
      next: resp => {
        this.densidades = resp ?? [];
      },
      error: () => {
        this.toastr.error('No fue posible cargar las densidades');
      }
    });

  }

  // Calcular costo promedio ponderado
  calcularCPP(): void {

    if (this.cpp.compraNueva <= 0 || this.cpp.precioNuevo <= 0) {
      this.mostrarResultado = false;
      return;
    }

    const valorActual = this.cpp.stockActual * this.cpp.costoActual;
    const valorCompra = this.cpp.compraNueva * this.cpp.precioNuevo;
    const nuevoStock = this.cpp.stockActual + this.cpp.compraNueva;
    const nuevoInventario = valorActual + valorCompra;
    const nuevoCosto = nuevoInventario / nuevoStock;

    this.resultadoCpp = {
      nuevoCosto,
      valorCompra,
      nuevoInventario,
      nuevoStock
    };

    this.mostrarResultado = true;

  }

  // Seleccionar material para cálculo CPP
  seleccionarMaterial(): void {

    const material = this.materiales.find(
      x => x.id === this.materialSeleccionadoId
    );

    if (!material) return;

    this.cpp.stockActual = material.stockActual ?? 0;
    this.cpp.costoActual = material.costoPromedio ?? 0;
    this.cpp.compraNueva = 0;
    this.cpp.precioNuevo = 0;

    this.mostrarResultado = false;

  }

  // Exportar Excel con los filtros aplicados
  exportarExcel(): void {

    this.inventarioService.exportarExcel(
      this.buscar,
      this.proveedorId,
      this.material,
      this.densidad,
    ).subscribe({

      next: (archivo: Blob) => {

        const blob = new Blob([archivo], {
          type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
        });

        const url = window.URL.createObjectURL(blob);

        const a = document.createElement('a');
        a.href = url;
        a.download = `Inventario_${new Date().toISOString().slice(0, 10)}.xlsx`;
        a.click();

        window.URL.revokeObjectURL(url);

        this.toastr.success(
          'Archivo exportado correctamente.',
          'Inventario'
        );

      },

      error: () => {
        this.toastr.error(
          'No fue posible exportar el inventario.'
        );
      }

    });

  }

  // Realizar corte de mes
  corteMes(): void {

    const dialogRef = this.dialog.open(CorteInventario, {
      width: '1200px',
      maxWidth: '95vw',
      height: 'auto',
      maxHeight: '95vh',
      disableClose: true,
      data: {
        titulo: 'Corte de Mes'
      }
    });

    dialogRef.afterClosed().subscribe(resultado => {

      if (resultado) {
        this.toastr.success(
          'Corte de mes realizado.',
          'Inventario'
        );
      }

    });

  }

  // Imprimir material
  imprimir(material: any): void {

    this.toastr.success(
      `Imprimiendo ${material.tipoProduccion}.`,
      'Inventario'
    );

  }

  // Editar inventario
  editar(material: Inventario_Costos): void {

    const dialogRef = this.dialog.open(AjusteInventario, {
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

  // Consultar historial
  historial(material: Inventario_Costos): void {

    this.dialog.open(HistorialInventario, {
      width: '1100px',
      maxWidth: '95vw',
      maxHeight: '95vh',
      disableClose: true,
      data: material.id
    });

  }

  // Cambiar página
  cambiarPagina(pagina: number): void {

    if (pagina < 1 || pagina > this.totalPaginas) return;

    this.page = pagina;
    this.guardarEstado();
    this.cargarInventario();

  }

  // Cambiar cantidad de registros por página
  cambiarPageSize(): void {

    this.page = 1;
    this.guardarEstado();
    this.cargarInventario();

  }

}
