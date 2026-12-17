
import { CommonModule } from '@angular/common';
import { Component, Inject } from '@angular/core';

import {
  MAT_DIALOG_DATA,
  MatDialogModule,
  MatDialogRef
} from '@angular/material/dialog';

import { MovimientoRetalService } from '../../../../core/services/produccion/control-retal/movimiento-retal/movimiento-retal.service';

import {
  RegistrarMovimientoRetal
} from '../../../../core/models/produccion/control-retal/MovimientoRetal/movimiento-retal.model';

@Component({
  selector: 'app-informacion-orden-prod',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule
  ],
  templateUrl: './informacion-orden-prod.html',
  styleUrl: './informacion-orden-prod.scss',
})
export class InformacionOrdenProd {

  referencia = '';
  guardando = false;
  errorGuardado = '';

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: any,
    private dialogRef: MatDialogRef<InformacionOrdenProd>,
    private movimientoRetalService: MovimientoRetalService
  ) {
    this.referencia = data.refer ?? data.referencia ?? '';
  }

  // Validar que todos los datos necesarios estén disponibles
  get puedeGuardar(): boolean {
    return !!(
      this.data?.numop &&
      this.data?.proceso &&
      this.referencia &&
      this.data?.referenciaDecodificada?.valida &&
      this.data?.cantidadKg != null &&
      Number(this.data.cantidadKg) > 0 &&
      this.data?.nombreOperario &&
      this.data?.turno
    );
  }

  // Guardar movimiento de retal
  guardarInformacion(): void {

    // Bloquear cualquier intento adicional de guardado
    if (this.guardando || !this.puedeGuardar) {
      return;
    }

    // Bloquear inmediatamente antes de enviar la petición
    this.guardando = true;
    this.errorGuardado = '';

    const ref = this.data.referenciaDecodificada;

    const dto: RegistrarMovimientoRetal = {
      numeroOrden: Number(this.data.numop),
      proceso: this.data.proceso,
      referencia: this.referencia,

      tipo: ref.tipo,
      origen: ref.origen,
      densidad: ref.densidad,

      colorCodigo: ref.colorCodigo,
      colorNombre: ref.colorNombre,

      impreso: ref.impreso,

      ancho: ref.ancho,
      largo: ref.largo,
      calibre: ref.calibre,

      sufijo: ref.sufijo,
      sufijoNombre: ref.sufijoNombre,

      sufijoReconocido: ref.sufijoReconocido,
      esPosconsumo: ref.esPosconsumo,
      esBiodegradable: ref.esBiodegradable,
      esCompostable: ref.esCompostable,

      cantidadKg: Number(this.data.cantidadKg),
      nombreOperario: this.data.nombreOperario,
      turno: this.data.turno
    };

    this.movimientoRetalService.registrarMovimiento(dto).subscribe({
      next: (respuesta) => {

        this.dialogRef.close({
          guardado: true,
          movimiento: respuesta
        });

      },
      error: (error) => {

        this.guardando = false;

        this.errorGuardado =
          error?.error?.mensaje ||
          'No fue posible guardar el movimiento de retal.';

        console.error('Error al guardar movimiento de retal:', error);

      }
    });
  }

  cerrar(): void {
    this.dialogRef.close();
  }
}
