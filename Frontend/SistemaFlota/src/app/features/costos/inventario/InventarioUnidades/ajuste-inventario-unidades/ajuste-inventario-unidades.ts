import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { AjusteInventarioUnidadesService } from '../../../../../core/services/costos/inventario/inventario-unidad/ajuste-inventario-unidades.service';

@Component({
  selector: 'app-ajuste-inventario-unidades',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './ajuste-inventario-unidades.html',
  styleUrl: './ajuste-inventario-unidades.scss',
})
export class AjusteInventarioUnidades implements OnInit {

  inventario: any;
  form!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private service: AjusteInventarioUnidadesService,
    private toastr: ToastrService,
    private dialogRef: MatDialogRef<AjusteInventarioUnidades>,
    @Inject(MAT_DIALOG_DATA) public inventarioId: number
  ) { }

  ngOnInit(): void {

    this.form = this.fb.group({
      tipo: ['', Validators.required],
      cantidad: [null, [Validators.required, Validators.min(0.01)]],
      motivo: ['', Validators.required],
      observaciones: ['']
    });

    this.cargarInventario();
  }

  cargarInventario(): void {
    this.service.obtenerInventario(this.inventarioId).subscribe({
      next: resp => this.inventario = resp,
      error: () => {
        this.toastr.error('No fue posible cargar el inventario.');
        this.dialogRef.close();
      }
    });
  }

  guardar(): void {

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const dto = {
      inventarioUnidadId: this.inventarioId,
      ...this.form.value
    };

    this.service.crear(dto).subscribe({
      next: () => {
        this.toastr.success('Ajuste realizado correctamente.');
        this.dialogRef.close(true);
      },
      error: err => {
        this.toastr.error(
          err.error?.mensaje || 'No fue posible realizar el ajuste.'
        );
      }
    });

  }

  cerrar(): void {
    this.dialogRef.close();
  }

}