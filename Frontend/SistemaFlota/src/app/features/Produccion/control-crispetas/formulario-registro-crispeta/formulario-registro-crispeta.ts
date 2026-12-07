
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';

import { ControlCrispetaService } from '../../../../core/services/produccion/control-crispeta/control-crispeta.service';

import { InventarioCrispeta } from '../../../../core/models/produccion/control-crispeta/inventario-crispeta.model';
import { RegistrarCrispeta } from '../../../../core/models/produccion/control-crispeta/registrar-crispeta.model';

@Component({
  selector: 'app-formulario-registro-crispeta',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './formulario-registro-crispeta.html',
  styleUrl: './formulario-registro-crispeta.scss',
})
export class FormularioRegistroCrispeta implements OnInit {

  inventarios: InventarioCrispeta[] = [];
  cargandoInventario = false;
  registrando = false;

  registro: RegistrarCrispeta = this.nuevoRegistro();

  constructor(
    private crispetaService: ControlCrispetaService,
    private toastr: ToastrService,
    private dialogRef: MatDialogRef<FormularioRegistroCrispeta>
  ) { }

  ngOnInit(): void {
    this.cargarInventario();
  }

  private nuevoRegistro(): RegistrarCrispeta {
    return {
      inventarioRetalId: 0,
      operario: '',
      bultos: 0,
      peso: 0,
      turno: ''
    };
  }

  // CARGAR INVENTARIO DISPONIBLE
  cargarInventario(): void {
    this.cargandoInventario = true;

    this.crispetaService.obtenerInventarioDisponible().subscribe({
      next: (respuesta) => {
        this.inventarios = respuesta;
        this.cargandoInventario = false;
      },
      error: (error) => {
        console.error('Error al cargar inventario:', error);

        this.toastr.error(
          'No fue posible cargar el inventario disponible.',
          'Error'
        );

        this.cargandoInventario = false;
      }
    });
  }

  // REGISTRAR CRISPETA
  registrar(): void {
    if (this.registrando) return;

    if (
      this.registro.inventarioRetalId <= 0 ||
      !this.registro.operario.trim() ||
      !this.registro.turno.trim() ||
      this.registro.bultos <= 0 ||
      this.registro.peso <= 0
    ) {
      this.toastr.warning(
        'Completa todos los campos correctamente.',
        'Datos incompletos'
      );
      return;
    }

    this.registrando = true;

    const datos: RegistrarCrispeta = {
      ...this.registro,
      operario: this.registro.operario.trim(),
      turno: this.registro.turno.trim()
    };

    this.crispetaService.registrarCrispeta(datos).subscribe({
      next: (respuesta) => {
        this.toastr.success(
          respuesta?.mensaje || 'Registro realizado correctamente.',
          'Registro exitoso'
        );

        this.dialogRef.close(true);
      },
      error: (error) => {
        console.error('Error al registrar Crispeta:', error);

        this.toastr.error(
          error.error?.mensaje || 'No fue posible registrar Crispeta.',
          'Error al registrar'
        );

        this.registrando = false;
      }
    });
  }

  // LIMPIAR FORMULARIO
  limpiarFormulario(): void {
    if (this.registrando) return;

    this.registro = this.nuevoRegistro();

    this.toastr.info(
      'El formulario se limpió correctamente.',
      'Formulario limpio'
    );
  }

  // CERRAR MODAL
  cerrarFormulario(): void {
    if (this.registrando) return;

    this.dialogRef.close();
  }
}
