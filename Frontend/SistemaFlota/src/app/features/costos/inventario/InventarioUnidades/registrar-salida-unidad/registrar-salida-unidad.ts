import { CommonModule, formatDate } from '@angular/common';
import { Component, Inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  MAT_DIALOG_DATA,
  MatDialogModule,
  MatDialogRef
} from '@angular/material/dialog';

import { InventarioUnidades } from '../../../../../core/models/costos/inventario/inventario-unidad/inventario-unidad.models';

import { InventarioUnidadesService } from '../../../../../core/services/costos/inventario/inventario-unidad/inventario-unidades.service';

import { RegistrarSalidaUnidad as RegistrarSalidaUnidadDto } from '../../../../../core/models/costos/inventario/inventario-unidad/inventario-unidad.models';

import { ToastrService } from 'ngx-toastr';
import { AuthService } from '../../../../../core/services/auth.service';

@Component({
  selector: 'app-registrar-salida-unidad',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatDialogModule
  ],
  templateUrl: './registrar-salida-unidad.html',
  styleUrl: './registrar-salida-unidad.scss',
})
export class RegistrarSalidaUnidad implements OnInit {

  inventarios: InventarioUnidades[] = [];
  materialSeleccionado: InventarioUnidades | null = null;

  inventarioUnidadId: number | null = null;
  cantidad = 0;
  motivo = '';
  observaciones = '';

  fecha = formatDate(new Date(), 'dd/MM/yyyy HH:mm', 'es-CO');
  usuario = '';

  stockActual = 0;
  cargando = false;
  cargandoInventario = false;

  get cantidadSuperaStock(): boolean {
    return this.cantidad > this.stockActual;
  }

  constructor(
    private inventarioService: InventarioUnidadesService,
    private toastr: ToastrService,
    private dialogRef: MatDialogRef<RegistrarSalidaUnidad>,
    private authService: AuthService,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {
    this.usuario = this.authService.username;
  }

  ngOnInit(): void {
    this.cargarInventarios();
  }

  cargarInventarios(): void {
    this.cargandoInventario = true;

    this.inventarioService.obtener(
      undefined,
      null,
      null,
      null,
      null,
      null,
      1,
      100
    ).subscribe({
      next: resp => {
        this.inventarios = resp.datos ?? [];
        this.cargandoInventario = false;
      },
      error: () => {
        this.toastr.error('No fue posible cargar los materiales.');
        this.cargandoInventario = false;
      }
    });
  }

  seleccionarMaterial(): void {
    this.materialSeleccionado =
      this.inventarios.find(x => x.id === this.inventarioUnidadId) ?? null;

    this.stockActual = this.materialSeleccionado?.stockActual ?? 0;
    this.cantidad = 0;
  }

  registrarSalida(): void {
    if (
      !this.inventarioUnidadId ||
      !this.cantidad ||
      this.cantidad <= 0 ||
      this.cantidadSuperaStock ||
      !this.motivo.trim()
    ) {
      this.toastr.warning('Verifique los datos de la salida.');
      return;
    }

    const dto: RegistrarSalidaUnidadDto = {
      inventarioUnidadId: this.inventarioUnidadId,
      cantidad: this.cantidad,
      motivo: this.motivo.trim(),
      observaciones: this.observaciones.trim()
    };

    this.cargando = true;

    this.inventarioService.registrarSalida(dto).subscribe({
      next: () => {
        this.toastr.success('Salida registrada correctamente.');
        this.dialogRef.close(true);
      },
      error: error => {
        this.toastr.error(
          error.error?.mensaje || 'No fue posible registrar la salida.'
        );
        this.cargando = false;
      }
    });
  }

  cerrar(): void {
    this.dialogRef.close(false);
  }
}