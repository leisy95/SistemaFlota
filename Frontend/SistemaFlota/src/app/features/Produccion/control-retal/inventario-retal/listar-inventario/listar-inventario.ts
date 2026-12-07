import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { InventarioRetal } from '../../../../../core/models/produccion/control-retal/inventario-retal/inventario-retal.model';

import { InventarioRetalService } from '../../../../../core/services/produccion/control-retal/inventario-retal/inventario-retal.service';

import { ConsultarInventarioRetal } from '../../../../../core/models/produccion/control-retal/inventario-retal/inventario-retal.model';

@Component({
  selector: 'app-listar-inventario',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './listar-inventario.html',
  styleUrl: './listar-inventario.scss',
})
export class ListarInventario implements OnInit {

  inventario: InventarioRetal[] = [];

  cargando = false;
  error = '';

  totalRegistros = 0;
  totalPaginas = 0;
  pagina = 1;
  pageSize = 10;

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
    this.cargarInventario();
  }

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
      },
      error: (err) => {
        console.error('Error al consultar inventario:', err);

        this.error = 'No fue posible cargar el inventario de retal.';
        this.inventario = [];
        this.totalRegistros = 0;
        this.totalPaginas = 0;

        this.cargando = false;
      }
    });
  }

  buscar(): void {
    this.pagina = 1;
    this.cargarInventario();
  }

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

  cambiarPagina(nuevaPagina: number): void {
    if (nuevaPagina < 1 || nuevaPagina > this.totalPaginas) {
      return;
    }

    this.pagina = nuevaPagina;
    this.cargarInventario();
  }

  cambiarPageSize(): void {
    this.pagina = 1;
    this.cargarInventario();
  }

  obtenerRango(): string {
    if (this.totalRegistros === 0) {
      return '0 registros';
    }

    const inicio = (this.pagina - 1) * this.pageSize + 1;
    const fin = Math.min(this.pagina * this.pageSize, this.totalRegistros);

    return `${inicio} - ${fin} de ${this.totalRegistros}`;
  }

  // Exportar pdf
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