import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { AjusteInventarioUnidad } from '../../../../../core/models/costos/inventario/inventario-unidad/inventario-unidad.models';
import { AjusteInventarioUnidadesService } from '../../../../../core/services/costos/inventario/inventario-unidad/ajuste-inventario-unidades.service';

@Component({
  selector: 'app-historial-inventario-unidades',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './historial-inventario-unidades.html',
  styleUrl: './historial-inventario-unidades.scss',
})
export class HistorialInventarioUnidades implements OnInit {

  historial: AjusteInventarioUnidad[] = [];

  constructor(
    private service: AjusteInventarioUnidadesService,
    private toastr: ToastrService,
    private dialogRef: MatDialogRef<HistorialInventarioUnidades>,
    @Inject(MAT_DIALOG_DATA) public inventarioId: number
  ) { }

  ngOnInit(): void {
    this.cargarHistorial();
  }

  cargarHistorial(): void {
    this.service.obtenerHistorial(this.inventarioId).subscribe({
      next: resp => {
        this.historial = resp;
      },
      error: () => {
        this.toastr.error('No fue posible cargar el historial.');
        this.dialogRef.close();
      }
    });
  }

  cerrar(): void {
    this.dialogRef.close();
  }
}