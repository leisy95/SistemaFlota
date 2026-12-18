
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ConsultarInventarioCrispeta, InventarioBodegaCrispeta, ResumenInventarioCrispeta } from '../../../../core/models/produccion/control-crispeta/inventarios-crispeta/inventario-crispeta.model';
import { InventarioCrispetaService } from '../../../../core/services/produccion/control-crispeta/inventarios-crispeta/inventario-crispeta.service';

@Component({
  selector: 'app-inventario-crispeta',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './inventario-crispeta.html',
  styleUrl: './inventario-crispeta.scss',
})
export class InventarioCrispeta implements OnInit {

  inventario: InventarioBodegaCrispeta[] = [];
  cargando = false;
  error = '';
  totalRegistros = 0;
  totalPaginas = 0;
  pagina = 1;
  pageSize = 10;

  resumen: ResumenInventarioCrispeta = this.resumenInicial();

  materiales: string[] = [];
  densidades: string[] = [];
  colores: string[] = [];
  estados: string[] = [];

  filtros: ConsultarInventarioCrispeta = {
    material: '', densidad: '', color: '', estado: '', pagina: 1, pageSize: 10
  };

  constructor(
    private inventarioService: InventarioCrispetaService
  ) { }

  ngOnInit(): void {
    this.cargarFiltros();
    this.cargarInventario();
  }

  private resumenInicial(): ResumenInventarioCrispeta {
    return {
      totalReferencias: 0, totalEntradasKg: 0, totalSalidasKg: 0,
      stockActualKg: 0, optimos: 0, criticos: 0, sinStock: 0
    };
  }

  cargarInventario(): void {
    this.cargando = true;
    this.error = '';

    this.inventarioService.obtenerInventario({
      ...this.filtros, pagina: this.pagina, pageSize: this.pageSize
    }).subscribe({
      next: (respuesta) => {
        this.inventario = respuesta.datos;
        this.totalRegistros = respuesta.totalRegistros;
        this.totalPaginas = respuesta.totalPaginas;
        this.pagina = respuesta.pagina;
        this.cargando = false;
        this.cargarResumen();
      },
      error: (err) => {
        console.error('Error al consultar inventario:', err);
        this.error = 'No fue posible cargar el inventario de Crispeta.';
        this.inventario = [];
        this.totalRegistros = 0;
        this.totalPaginas = 0;
        this.resumen = this.resumenInicial();
        this.cargando = false;
      }
    });
  }

  cargarResumen(): void {
    this.inventarioService.obtenerResumen(this.filtros).subscribe({
      next: (respuesta) => this.resumen = respuesta,
      error: (err) => {
        console.error('Error al consultar resumen:', err);
        this.resumen = this.resumenInicial();
      }
    });
  }

  cargarFiltros(): void {
    this.inventarioService.obtenerFiltros().subscribe({
      next: (respuesta) => {
        this.materiales = respuesta.materiales;
        this.densidades = respuesta.densidades;
        this.colores = respuesta.colores;
        this.estados = respuesta.estados;
      },
      error: (err) => console.error('Error al cargar filtros:', err)
    });
  }

  buscarAutomaticamente(): void {
    this.pagina = 1;
    this.cargarInventario();
  }

  buscar(): void {
    this.pagina = 1;
    this.cargarInventario();
  }

  limpiarFiltros(): void {
    this.filtros = {
      material: '', densidad: '', color: '', estado: '', pagina: 1, pageSize: 10
    };
    this.pagina = 1;
    this.pageSize = 10;
    this.cargarInventario();
  }

  cambiarPagina(nuevaPagina: number): void {
    if (nuevaPagina < 1 || nuevaPagina > this.totalPaginas) return;
    this.pagina = nuevaPagina;
    this.cargarInventario();
  }

  cambiarPageSize(): void {
    this.pagina = 1;
    this.cargarInventario();
  }

  obtenerRango(): string {
    if (this.totalRegistros === 0) return '0 registros';
    const inicio = (this.pagina - 1) * this.pageSize + 1;
    const fin = Math.min(this.pagina * this.pageSize, this.totalRegistros);
    return `${inicio} - ${fin} de ${this.totalRegistros}`;
  }

  obtenerClaseEstado(estado: string): string {
    switch (estado?.trim().toUpperCase()) {
      case 'SIN STOCK': return 'sin-stock';
      case 'CRITICO': return 'critico';
      case 'OPTIMO': return 'optimo';
      default: return 'estado-default';
    }
  }
}
