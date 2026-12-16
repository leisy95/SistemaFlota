
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { InventarioRetalService } from '../../../../../core/services/produccion/control-retal/inventario-retal/inventario-retal.service';
import { ConsultarInventarioRetal, InventarioRetal } from '../../../../../core/models/produccion/control-retal/inventario-retal/inventario-retal.model';

@Component({
  selector: 'app-listar-inventario',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './listar-inventario.html',
  styleUrl: './listar-inventario.scss',
})
export class ListarInventario implements OnInit {

  inventario: InventarioRetal[] = [];

  // RESUMEN GENERAL
  resumen: ResumenInventarioRetal = {
    totalReferencias: 0,
    totalEntradasKg: 0,
    totalSalidasKg: 0,
    stockActualKg: 0,
    disponibles: 0,
    agotados: 0
  };

  cargando = false;
  error = '';

  totalRegistros = 0;
  totalPaginas = 0;
  pagina = 1;
  pageSize = 10;

  // OPCIONES DE LOS FILTROS
  materiales: string[] = [];
  densidades: string[] = [];
  colores: string[] = [];
  estados: string[] = [];

  filtros: ConsultarInventarioRetal = {
    material: '',
    densidad: '',
    color: '',
    estado: '',
    pagina: 1,
    pageSize: 10
  };

  constructor(
    private inventarioService: InventarioRetalService
  ) { }

  ngOnInit(): void {
    this.cargarFiltros();
    this.cargarInventario();
  }

  // CONSULTAR RESUMEN PARA LAS CARDS
  cargarResumen(): void {
    this.inventarioService.obtenerResumen(this.filtros).subscribe({
      next: (respuesta) => {
        this.resumen = respuesta;
      },
      error: (err) => {
        console.error('Error al consultar resumen:', err);

        this.resumen = {
          totalReferencias: 0,
          totalEntradasKg: 0,
          totalSalidasKg: 0,
          stockActualKg: 0,
          disponibles: 0,
          agotados: 0
        };
      }
    });
  }

  // CONSULTAR INVENTARIO
  cargarInventario(): void {
    this.cargando = true;
    this.error = '';

    this.inventarioService.obtenerInventario({
      ...this.filtros,
      pagina: this.pagina,
      pageSize: this.pageSize
    }).subscribe({
      next: (respuesta) => {
        this.inventario = respuesta.datos;
        this.totalRegistros = respuesta.totalRegistros;
        this.totalPaginas = respuesta.totalPaginas;
        this.pagina = respuesta.pagina;

        this.cargando = false;

        // ACTUALIZAR CARDS CON LOS FILTROS ACTUALES
        this.cargarResumen();
      },
      error: (err) => {
        console.error('Error al consultar inventario:', err);

        this.error = 'No fue posible cargar el inventario de retal.';
        this.inventario = [];
        this.totalRegistros = 0;
        this.totalPaginas = 0;

        this.resumen = {
          totalReferencias: 0,
          totalEntradasKg: 0,
          totalSalidasKg: 0,
          stockActualKg: 0,
          disponibles: 0,
          agotados: 0
        };

        this.cargando = false;
      }
    });
  }

  // CARGAR OPCIONES DE LOS FILTROS
  cargarFiltros(): void {
    this.inventarioService.obtenerFiltros().subscribe({
      next: (respuesta) => {
        this.materiales = respuesta.materiales;
        this.densidades = respuesta.densidades;
        this.colores = respuesta.colores;
        this.estados = respuesta.estados;
      },
      error: (err) => {
        console.error('Error al cargar filtros:', err);
      }
    });
  }

  // APLICAR FILTROS AUTOMÁTICAMENTE
  buscarAutomaticamente(): void {
    this.pagina = 1;
    this.cargarInventario();
  }

  // BUSCAR CON FILTROS
  buscar(): void {
    this.pagina = 1;
    this.cargarInventario();
  }

  // LIMPIAR FILTROS
  limpiarFiltros(): void {
    this.filtros = {
      material: '',
      densidad: '',
      color: '',
      estado: '',
      pagina: 1,
      pageSize: 10
    };

    this.pagina = 1;
    this.pageSize = 10;

    this.cargarInventario();
  }

  // CAMBIAR PÁGINA
  cambiarPagina(nuevaPagina: number): void {
    if (nuevaPagina < 1 || nuevaPagina > this.totalPaginas) {
      return;
    }

    this.pagina = nuevaPagina;
    this.cargarInventario();
  }

  // CAMBIAR CANTIDAD DE REGISTROS
  cambiarPageSize(): void {
    this.pagina = 1;
    this.cargarInventario();
  }

  // RANGO DE REGISTROS
  obtenerRango(): string {
    if (this.totalRegistros === 0) {
      return '0 registros';
    }

    const inicio = (this.pagina - 1) * this.pageSize + 1;
    const fin = Math.min(this.pagina * this.pageSize, this.totalRegistros);

    return `${inicio} - ${fin} de ${this.totalRegistros}`;
  }

  // OBTENER ESTADOS
  obtenerClaseEstado(estado: string): string {
    const normalizado = estado?.trim().toUpperCase();

    switch (normalizado) {
      case 'SIN STOCK':
        return 'sin-stock';

      case 'CRITICO':
        return 'critico';

      case 'DISPONIBLE':
        return 'disponible';

      default:
        return 'estado-default';
    }
  }

  // EXPORTAR PDF
  exportarPdf(): void {
    this.inventarioService.exportarPdf(this.filtros)
      .subscribe({
        next: (pdf: Blob) => {
          const url = window.URL.createObjectURL(pdf);

          const enlace = document.createElement('a');
          enlace.href = url;
          enlace.download = 'InventarioRetal.pdf';
          enlace.click();

          window.URL.revokeObjectURL(url);
        },
        error: (error) => {
          console.error('Error al exportar el PDF:', error);
        }
      });
  }
}
