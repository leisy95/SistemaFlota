
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { MovimientoRetalService } from '../../../../core/services/produccion/control-retal/movimiento-retal/movimiento-retal.service';

import {
  ConsultarMovimientosRetal,
  MovimientoRetalRespuesta
} from '../../../../core/models/produccion/control-retal/MovimientoRetal/movimiento-retal.model';

@Component({
  selector: 'app-listar-retal',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './listar-retal.html',
  styleUrl: './listar-retal.scss',
})
export class ListarRetal implements OnInit {

  movimientos: MovimientoRetalRespuesta[] = [];

  cargando = false;
  error = '';

  totalRegistros = 0;
  totalPaginas = 0;
  pagina = 1;
  pageSize = 10;

  totalKilogramos = 0;
  totalOrdenes = 0;
  totalOperarios = 0;

  filtros: ConsultarMovimientosRetal = {
    numeroOrden: undefined,
    proceso: '',
    referencia: '',
    nombreOperario: '',
    turno: '',
    usuarioRegistro: '',
    fechaInicio: '',
    fechaFin: ''
  };

  constructor(
    private movimientoRetalService: MovimientoRetalService
  ) { }

  ngOnInit(): void {
    this.cargarMovimientos();
  }

  cargarMovimientos(): void {
    this.cargando = true;
    this.error = '';

    this.movimientoRetalService.obtenerMovimientos({
      ...this.filtros,
      pagina: this.pagina,
      pageSize: this.pageSize
    }).subscribe({
      next: (respuesta) => {
        this.movimientos = respuesta.datos;
        this.totalRegistros = respuesta.totalRegistros;
        this.totalPaginas = respuesta.totalPaginas;
        this.pagina = respuesta.pagina;

        this.totalKilogramos = respuesta.totalKilogramos;
        this.totalOrdenes = respuesta.totalOrdenes;
        this.totalOperarios = respuesta.totalOperarios;

        this.cargando = false;
      },
      error: (err) => {
        console.error('Error al consultar movimientos:', err);

        this.error = 'No fue posible cargar los movimientos de retal.';
        this.movimientos = [];
        this.totalRegistros = 0;
        this.totalPaginas = 0;

        this.totalKilogramos = 0;
        this.totalOrdenes = 0;
        this.totalOperarios = 0;

        this.cargando = false;
      }
    });
  }

  buscar(): void {
    this.pagina = 1;
    this.cargarMovimientos();
  }

  limpiarFiltros(): void {
    this.filtros = {
      numeroOrden: undefined,
      proceso: '',
      referencia: '',
      nombreOperario: '',
      turno: '',
      usuarioRegistro: '',
      fechaInicio: '',
      fechaFin: ''
    };

    this.pagina = 1;
    this.cargarMovimientos();
  }

  cambiarPagina(nuevaPagina: number): void {
    if (nuevaPagina < 1 || nuevaPagina > this.totalPaginas) {
      return;
    }

    this.pagina = nuevaPagina;
    this.cargarMovimientos();
  }

  cambiarPageSize(): void {
    this.pagina = 1;
    this.cargarMovimientos();
  }

  obtenerRango(): string {
    if (this.totalRegistros === 0) {
      return '0 registros';
    }

    const inicio = (this.pagina - 1) * this.pageSize + 1;
    const fin = Math.min(this.pagina * this.pageSize, this.totalRegistros);

    return `${inicio} - ${fin} de ${this.totalRegistros}`;
  }

  // Exportar moviminetos retal a pdf
  exportarPdf(): void {

    this.movimientoRetalService.exportarPdf(this.filtros)
      .subscribe({
        next: (pdf: Blob) => {

          const url = window.URL.createObjectURL(pdf);

          const enlace = document.createElement('a');
          enlace.href = url;
          enlace.download = 'Movimientos_Retal.pdf';

          enlace.click();

          window.URL.revokeObjectURL(url);
        },
        error: (error) => {
          console.error('Error al exportar PDF:', error);
        }
      });
  }
}
