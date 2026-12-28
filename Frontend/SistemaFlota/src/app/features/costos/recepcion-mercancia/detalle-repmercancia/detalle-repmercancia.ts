import { CommonModule } from '@angular/common';
import { Component, Inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { RecepcionMercanciaService } from '../../../../core/services/costos/recepcionmercancia/recepcionmercancia.service';
import { DialogConfirmacion } from '../../../../shared/dialog-confirmacion/dialog-confirmacion';

@Component({
  selector: 'app-detalle-repmercancia',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './detalle-repmercancia.html',
  styleUrl: './detalle-repmercancia.scss',
})
export class DetalleRepmercancia implements OnInit {

  recepcion: any;

  entregas: any[] = [];

  hayEntregasPendientes = false;

  confirmando = false;

  constructor(
    private dialogRef: MatDialogRef<DetalleRepmercancia>,
    @Inject(MAT_DIALOG_DATA) public data: any,
    private recepcionService: RecepcionMercanciaService,
    private toastr: ToastrService,
    private dialog: MatDialog
  ) { }

  ngOnInit(): void {
    this.obtenerRecepcion();
  }

  // OBTENER RECEPCIÓN

  obtenerRecepcion(): void {

    this.recepcionService.obtenerPorId(this.data.id).subscribe({

      next: resp => {

        this.recepcion = resp;

        this.agruparEntregas();

      },

      error: () => {

        this.toastr.error(
          'No fue posible cargar la recepción.'
        );

        this.dialogRef.close();

      }

    });

  }

  agruparEntregas(): void {

    const grupos = new Map<number, any>();

    for (const detalle of this.recepcion.detalles ?? []) {

      if (!grupos.has(detalle.numeroEntrega)) {

        grupos.set(detalle.numeroEntrega, {

          numeroEntrega: detalle.numeroEntrega,

          fechaEntrega: detalle.fechaEntrega,

          procesadoInventario: true,

          detalles: [],

          totalKg: 0,

          totalBultos: 0,

          totalUnidades: 0

        });

      }

      const entrega = grupos.get(detalle.numeroEntrega);

      // Normalizar unidad para compatibilidad con registros antiguos.
      const unidad = detalle.unidadMedida === 'UND' ? 'UND' : 'KG';

      detalle.unidadMedida = unidad;

      entrega.detalles.push(detalle);

      if (unidad === 'KG') {

        entrega.totalKg += Number(detalle.cantidadRecibida || 0);

        entrega.totalBultos += Number(detalle.bultosRecibidos || 0);

      } else {

        entrega.totalUnidades += Number(detalle.unidadesRecibidas || 0);

      }

      if (!detalle.procesadoInventario) {

        entrega.procesadoInventario = false;

      }

    }

    this.entregas = Array.from(grupos.values())
      .sort((a, b) => a.numeroEntrega - b.numeroEntrega);

    this.hayEntregasPendientes = this.entregas.some(
      entrega => !entrega.procesadoInventario
    );

  }

  confirmarRecepcion(): void {

    if (this.confirmando || !this.hayEntregasPendientes) {
      return;
    }

    const dialogRef = this.dialog.open(DialogConfirmacion, {

      width: '450px',

      maxWidth: '90vw',

      disableClose: true,

      data: {

        titulo: '¿Confirmar recepción?',

        mensaje: 'Las entregas pendientes serán ingresadas al inventario. Las entregas que ya fueron procesadas no se volverán a ingresar.',

        textoConfirmar: 'Sí, ingresar a inventario',

        textoCancelar: 'Cancelar',

        tipo: 'warning'

      }

    });

    dialogRef.afterClosed().subscribe(confirmada => {

      if (!confirmada) {
        return;
      }

      this.confirmando = true;

      this.recepcionService.confirmarRecepcion(this.recepcion.id).subscribe({

        next: () => {

          this.toastr.success(

            'Las entregas pendientes fueron ingresadas al inventario.',

            'Recepción'

          );

          this.dialogRef.close(true);

        },

        error: error => {

          this.confirmando = false;

          this.toastr.error(

            error.error?.mensaje ??
            'No fue posible ingresar la recepción al inventario.',

            'Recepción'

          );

        }

      });

    });

  }

  // CONFIRMAR PARCIALMENTE Y CERRAR ORDEN
  confirmarParcialmente(): void {

    if (this.confirmando || !this.hayEntregasPendientes) {
      return;
    }

    const motivoIngresado = window.prompt(
      'Ingrese el motivo por el cual se cerrará la orden con recepción parcial:'
    );

    if (motivoIngresado === null) {
      return;
    }

    const motivo = motivoIngresado.trim();

    if (!motivo) {
      this.toastr.warning(
        'Debe ingresar un motivo para cerrar la orden parcialmente.',
        'Motivo obligatorio'
      );
      return;
    }

    const dialogRef = this.dialog.open(DialogConfirmacion, {

      width: '450px',

      maxWidth: '90vw',

      disableClose: true,

      data: {

        titulo: '¿Confirmar parcialmente y cerrar orden?',

        mensaje: 'Se ingresarán al inventario únicamente las entregas pendientes. La orden quedará cerrada definitivamente y no permitirá registrar nuevas entregas.',

        textoConfirmar: 'Sí, cerrar orden',

        textoCancelar: 'Cancelar',

        tipo: 'warning'

      }

    });

    dialogRef.afterClosed().subscribe(confirmada => {

      if (!confirmada) {
        return;
      }

      this.confirmando = true;

      this.recepcionService.confirmarParcialmente(
        this.recepcion.id,
        { motivo: motivo }
      ).subscribe({

        next: () => {

          this.toastr.success(
            'La recepción fue ingresada al inventario y la orden quedó cerrada parcialmente.',
            'Recepción'
          );

          this.dialogRef.close(true);

        },

        error: error => {

          this.confirmando = false;

          this.toastr.error(
            error.error?.mensaje ??
            'No fue posible cerrar parcialmente la orden.',
            'Recepción'
          );

        }

      });

    });

  }

  cerrar(): void {

    if (this.confirmando) {
      return;
    }

    this.dialogRef.close();

  }

}
