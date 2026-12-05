
import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';
import { firstValueFrom } from 'rxjs';
import { InventarioUnidadesService } from '../../../../../core/services/costos/inventario/inventario-unidad/inventario-unidades.service';
import {
  FiltroMovimientosInventarioUnidad,
  MovimientoInventarioUnidad as MovimientoInventarioUnidadModel,
  InventarioUnidades, ResultadoMovimientosInventarioUnidad
} from '../../../../../core/models/costos/inventario/inventario-unidad/inventario-unidad.models';

@Component({
  selector: 'app-movimiento-inventario-unidad',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './movimiento-inventario-unidad.html',
  styleUrl: './movimiento-inventario-unidad.scss',
})
export class MovimientoInventarioUnidad implements OnInit {

  inventarios: InventarioUnidades[] = [];
  movimientos: MovimientoInventarioUnidadModel[] = [];

  inventarioUnidadId: number | null = null;
  tipoMovimiento = '';
  motivo = '';
  usuario = '';
  fechaInicio = '';
  fechaFin = '';

  pagina = 1;
  pageSize = 10;
  totalRegistros = 0;
  totalPaginas = 0;

  cargando = false;
  error = '';

  constructor(
    private inventarioService: InventarioUnidadesService,
    private dialogRef: MatDialogRef<MovimientoInventarioUnidad>
  ) { }

  ngOnInit(): void {
    this.cargarInventarios();
    this.cargarMovimientos();
  }

  async cargarInventarios(): Promise<void> {
    try {
      let paginaActual = 1;
      let totalPaginas = 1;

      do {
        const respuesta = await firstValueFrom(
          this.inventarioService.obtener(
            undefined, undefined, undefined, undefined,
            undefined, undefined, paginaActual, 100
          )
        );

        this.inventarios.push(...respuesta.datos);
        totalPaginas = respuesta.totalPaginas;
        paginaActual++;

      } while (paginaActual <= totalPaginas);

    } catch (error) {
      console.error('Error al cargar inventarios:', error);
    }
  }

  cargarMovimientos(): void {
    this.cargando = true;
    this.error = '';

    const filtros: FiltroMovimientosInventarioUnidad = {
      inventarioUnidadId: this.inventarioUnidadId ?? undefined,
      tipoMovimiento: this.tipoMovimiento || undefined,
      motivo: this.motivo.trim() || undefined,
      usuario: this.usuario.trim() || undefined,
      fechaInicio: this.fechaInicio || undefined,
      fechaFin: this.fechaFin || undefined,
      pagina: this.pagina,
      pageSize: this.pageSize
    };

    this.inventarioService.obtenerMovimientos(filtros).subscribe({
      next: (respuesta: ResultadoMovimientosInventarioUnidad) => {
        this.movimientos = respuesta.datos;
        this.totalRegistros = respuesta.totalRegistros;
        this.pagina = respuesta.pagina;
        this.pageSize = respuesta.pageSize;
        this.totalPaginas = respuesta.totalPaginas;
        this.cargando = false;
      },
      error: (error) => {
        console.error('Error al consultar movimientos:', error);
        this.error = 'No fue posible cargar los movimientos.';
        this.movimientos = [];
        this.totalRegistros = 0;
        this.totalPaginas = 0;
        this.cargando = false;
      }
    });
  }

  filtrar(): void {
    this.pagina = 1;
    this.cargarMovimientos();
  }

  limpiarFiltros(): void {
    this.inventarioUnidadId = null;
    this.tipoMovimiento = '';
    this.motivo = '';
    this.usuario = '';
    this.fechaInicio = '';
    this.fechaFin = '';
    this.pagina = 1;
    this.cargarMovimientos();
  }

  cambiarPageSize(): void {
    this.pagina = 1;
    this.cargarMovimientos();
  }

  paginaAnterior(): void {
    if (this.pagina > 1) {
      this.pagina--;
      this.cargarMovimientos();
    }
  }

  paginaSiguiente(): void {
    if (this.pagina < this.totalPaginas) {
      this.pagina++;
      this.cargarMovimientos();
    }
  }

  cerrar(): void {
    this.dialogRef.close();
  }
}
