import { CommonModule } from '@angular/common';
import { Component, Inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';

export interface DialogConfirmacionData {
  titulo: string;
  mensaje: string;
  textoConfirmar?: string;
  textoCancelar?: string;
  tipo?: 'warning' | 'danger' | 'info';
  label?: string;
  placeholder?: string;
}

@Component({
  selector: 'app-dialog-confirmacion',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './dialog-confirmacion.html',
  styleUrl: './dialog-confirmacion.scss',
})
export class DialogConfirmacion {

  valor = '';

  constructor(
    private dialogRef: MatDialogRef<DialogConfirmacion>,
    @Inject(MAT_DIALOG_DATA) public data: DialogConfirmacionData
  ) { }

  cancelar(): void {
    // Conserva el comportamiento anterior.
    this.dialogRef.close(false);
  }

  confirmar(): void {

    // Si el diálogo solicita un texto, devuelve ese texto.
    if (this.data.label) {

      if (!this.valor.trim()) {
        return;
      }

      this.dialogRef.close(this.valor.trim());
      return;
    }

    // Si no solicita texto, conserva el comportamiento anterior.
    this.dialogRef.close(true);
  }
}