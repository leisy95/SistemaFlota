
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';

import { PerforadorService } from '../../../../core/services/produccion/planos-mecanicos/Perforadores/perforador.service';

@Component({
  selector: 'app-crear-perforador',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatDialogModule
  ],
  templateUrl: './crear-perforador.html',
  styleUrl: './crear-perforador.scss',
})
export class CrearPerforador {

  guardando = false;

  nombre = '';
  tipo: string = 'Circular';
  ancho = 0;
  alto = 0;
  separacionMicro = 0;

  constructor(
    private dialogRef: MatDialogRef<CrearPerforador>,
    private perforadorService: PerforadorService,
    private toastr: ToastrService
  ) { }

  guardar(): void {

    if (!this.nombre.trim()) {
      this.toastr.warning('Ingrese el nombre del perforador');
      return;
    }

    if (this.ancho <= 0) {
      this.toastr.warning(
        this.tipo === 'Microperforado'
          ? 'El ancho debe ser mayor que cero'
          : 'El diámetro debe ser mayor que cero'
      );
      return;
    }

    if (this.tipo === 'Microperforado' && this.alto <= 0) {
      this.toastr.warning('El alto debe ser mayor que cero');
      return;
    }

    if (
      this.tipo === 'Microperforado' &&
      this.separacionMicro < 0
    ) {
      this.toastr.warning('La separación no puede ser negativa');
      return;
    }

    const dto = {
      nombre: this.nombre.trim(),
      tipo: this.tipo,
      ancho: this.ancho,
      alto: this.tipo === 'Microperforado'
        ? this.alto
        : this.ancho,
      separacionMicro: this.tipo === 'Microperforado'
        ? this.separacionMicro
        : 0,
      orientacion: 'Abajo'
    };

    this.guardando = true;

    this.perforadorService.crear(dto).subscribe({
      next: (nuevo) => {
        this.toastr.success('Perforador creado correctamente');
        this.dialogRef.close(nuevo);
      },
      error: (error) => {
        console.error('Error al crear perforador:', error);

        this.guardando = false;

        this.toastr.error(
          error.error?.mensaje ||
          'No fue posible crear el perforador'
        );
      }
    });
  }

  cancelar(): void {
    if (!this.guardando) {
      this.dialogRef.close();
    }
  }
}
