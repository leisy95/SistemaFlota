import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RegistrarMovimientoManualRetal } from '../../../../core/models/produccion/control-retal/MovimientoRetal/movimiento-retal.model';
import { MovimientoRetalService } from '../../../../core/services/produccion/control-retal/movimiento-retal/movimiento-retal.service';
import { MatDialogRef } from '@angular/material/dialog';

@Component({
  selector: 'app-registrar-movimiento-manual',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './registrar-movimiento-manual.html',
  styleUrl: './registrar-movimiento-manual.scss'
})
export class RegistrarMovimientoManual {

  cargando = false;

  mensajeExito = '';
  mensajeError = '';

  materiales = [
    'ORIGINAL',
    'POSCONSUMO',
    'POSTINDUSTRIAL'
  ];

  densidades = [
    'ALTA',
    'BAJA'
  ];

  colores = [
    'BLANCO',
    'NEGRO',
    'TRANSPARENTE'
  ];

  turnos = [
    'MAÑANA',
    'TARDE',
    'NOCHE'
  ];

  dto: RegistrarMovimientoManualRetal = this.crearFormulario();

  constructor(
    private movimientoRetalService: MovimientoRetalService,
    private dialogRef: MatDialogRef<RegistrarMovimientoManual>
  ) { }

  private crearFormulario(): RegistrarMovimientoManualRetal {
    return {
      tipo: '',
      material: '',
      densidad: '',
      color: '',
      cantidadKg: 0,
      nombreOperario: '',
      turno: ''
    };
  }

  registrarMovimiento(): void {

    this.mensajeExito = '';
    this.mensajeError = '';

    if (
      !this.dto.tipo.trim() ||
      !this.dto.material ||
      !this.dto.densidad ||
      !this.dto.color ||
      !this.dto.nombreOperario.trim() ||
      !this.dto.turno ||
      this.dto.cantidadKg <= 0
    ) {
      this.mensajeError = 'Completa todos los campos y verifica que los kilogramos sean mayores que cero.';
      return;
    }

    const datos: RegistrarMovimientoManualRetal = {
      ...this.dto,
      material: this.dto.material.trim(),
      densidad: this.dto.densidad.trim(),
      color: this.dto.color.trim(),
      nombreOperario: this.dto.nombreOperario.trim(),
      cantidadKg: Number(this.dto.cantidadKg)
    };

    this.cargando = true;

    this.movimientoRetalService
      .registrarMovimientoManual(datos)
      .subscribe({
        next: () => {
          this.mensajeExito = 'Movimiento registrado correctamente y el inventario ha sido actualizado.';

          this.dto = this.crearFormulario();
          this.cargando = false;
        },
        error: (error) => {
          this.mensajeError =
            error.error?.mensaje ||
            'No fue posible registrar el movimiento. Intenta nuevamente.';

          this.cargando = false;
        }
      });
  }

  cerrarDialogo(): void {
    this.dialogRef.close();
  }

  limpiarFormulario(): void {
    this.dto = this.crearFormulario();
    this.mensajeExito = '';
    this.mensajeError = '';
  }
}