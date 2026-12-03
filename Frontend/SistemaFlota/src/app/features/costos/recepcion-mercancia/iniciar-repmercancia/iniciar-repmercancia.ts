import { CommonModule } from '@angular/common';
import { Component, Inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { OrdenCompra } from '../../../../core/models/costos/ordenCompra/ordencompra.model';
import { RecepcionMercanciaService } from '../../../../core/services/costos/recepcionmercancia/recepcionmercancia.service';
import {
  AbstractControl,
  FormArray,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators
} from '@angular/forms';
import { SelectorUsuarios } from '../../../../shared/reutilizable/selector-usuarios/selector-usuarios';
import { PermisosService } from '../../../../core/services/permisos.service';

@Component({
  selector: 'app-iniciar-repmercancia',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './iniciar-repmercancia.html',
  styleUrl: './iniciar-repmercancia.scss',
})
export class IniciarRepmercancia implements OnInit {

  orden!: OrdenCompra;
  form!: FormGroup;

  totalItems = 0;
  totalKg = 0;
  totalBultos = 0;
  totalUnidades = 0;

  guardando = false;

  recepcionGuardadaId: number | null = null;
  etiquetasError = false;

  constructor(
    private fb: FormBuilder,
    private toastr: ToastrService,
    private dialog: MatDialog,
    private dialogRef: MatDialogRef<IniciarRepmercancia>,
    private recepcionService: RecepcionMercanciaService,
    public permisos: PermisosService,
    @Inject(MAT_DIALOG_DATA) public data: OrdenCompra
  ) {
    this.orden = data;
  }

  ngOnInit(): void {
    this.form = this.fb.group({
      conductor: ['', Validators.required],
      transportadora: ['', Validators.required],
      tipoDocumento: ['Factura', Validators.required],
      embalajeAdecuado: [true],
      recibe: ['', Validators.required],
      cargo: ['', Validators.required],
      observaciones: [''],
      detalles: this.fb.array([])
    });

    this.form.valueChanges.subscribe(() => this.calcularResumen());

    this.cargarFormulario();
  }

  // FORM ARRAYS

  get detalles(): FormArray {
    return this.form.get('detalles') as FormArray;
  }

  getLotes(item: AbstractControl): FormArray {
    return item.get('lotes') as FormArray;
  }

  // CREACIÓN DE LOTES

  private crearLote(
    cantidadRecibida: number = 0,
    bultosRecibidos: number = 0,
    unidadesRecibidas: number = 0
  ): FormGroup {

    return this.fb.group({

      loteProveedor: ['', Validators.required],

      cantidadRecibida: [
        cantidadRecibida,
        [
          Validators.required,
          Validators.min(0)
        ]
      ],

      bultosRecibidos: [
        bultosRecibidos,
        [
          Validators.required,
          Validators.min(0),
          Validators.pattern(/^[0-9]+$/)
        ]
      ],

      unidadesRecibidas: [
        unidadesRecibidas,
        [
          Validators.required,
          Validators.min(0),
          Validators.pattern(/^[0-9]+$/)
        ]
      ],

      estadoMaterial: ['Conforme', Validators.required],

      observaciones: ['']

    });
  }

  agregarLote(indiceDetalle: number): void {
    const detalle = this.detalles.at(indiceDetalle) as FormGroup;

    if (!detalle.get('seleccionado')?.value) {
      return;
    }

    this.getLotes(detalle).push(this.crearLote());

    this.getLotes(detalle).updateValueAndValidity();

    this.calcularResumen();
  }

  eliminarLote(indiceDetalle: number, indiceLote: number): void {
    const detalle = this.detalles.at(indiceDetalle) as FormGroup;
    const lotes = this.getLotes(detalle);

    if (lotes.length <= 1) {
      return;
    }

    lotes.removeAt(indiceLote);

    lotes.updateValueAndValidity();

    this.calcularResumen();
  }

  // CARGAR FORMULARIO

  cargarFormulario(): void {

    this.recepcionService.obtenerFormulario(this.orden.id).subscribe({

      next: (data) => {

        this.form.patchValue({
          recibe: data.recibe ?? '',
          cargo: data.cargo ?? ''
        });

        data.items.forEach((x: any) => {

          const unidad = x.unidadMedida === 'UND' ? 'UND' : 'KG';

          const lotes = this.fb.array(
            [
              this.crearLote(
                unidad === 'KG' ? Number(x.cantidadPendiente) : 0,
                unidad === 'KG' ? Number(x.bultosPendientes) : 0,
                unidad === 'UND' ? Number(x.unidadesPendientes) : 0
              )
            ],
            {
              validators: [this.validarDistribucionLotes()]
            }
          );

          const detalle = this.fb.group({

            ordenCompraDetalleId: [x.ordenCompraDetalleId],

            material: [x.material],

            unidadMedida: [unidad],

            cantidadOrdenada: [Number(x.cantidad)],
            bultosOrdenados: [Number(x.bultos)],

            unidadesOrdenadas: [Number(x.cantidadUnidades || 0)],

            cantidadRecibidaAnterior: [Number(x.cantidadRecibida || 0)],
            bultosRecibidosAnterior: [Number(x.bultosRecibidos || 0)],
            unidadesRecibidasAnterior: [Number(x.unidadesRecibidas || 0)],

            cantidadPendiente: [Number(x.cantidadPendiente || 0)],
            bultosPendientes: [Number(x.bultosPendientes || 0)],
            unidadesPendientes: [Number(x.unidadesPendientes || 0)],

            seleccionado: [true],

            lotes: lotes

          });

          detalle.get('seleccionado')?.valueChanges.subscribe(seleccionado => {

            this.actualizarValidadoresDetalle(
              detalle,
              seleccionado === true
            );

          });

          this.detalles.push(detalle);

          this.actualizarValidadoresDetalle(detalle, true);

        });

        this.calcularResumen();
      },

      error: (error) => {

        if (error.status === 409) {
          this.toastr.warning(error.error.mensaje, 'Recepción');
          this.dialogRef.close();
          return;
        }

        this.toastr.error(
          'No fue posible cargar los materiales',
          'Error'
        );

      }

    });
  }

  // VALIDACIONES

  private actualizarValidadoresDetalle(
    detalle: FormGroup,
    seleccionado: boolean
  ): void {

    const lotes = this.getLotes(detalle);
    const unidad = detalle.get('unidadMedida')?.value;

    lotes.controls.forEach(control => {

      const lote = control as FormGroup;

      const cantidad = lote.get('cantidadRecibida');
      const bultos = lote.get('bultosRecibidos');
      const unidades = lote.get('unidadesRecibidas');

      const loteProveedor = lote.get('loteProveedor');
      const estado = lote.get('estadoMaterial');

      if (seleccionado) {

        loteProveedor?.setValidators([Validators.required]);
        estado?.setValidators([Validators.required]);

        if (unidad === 'KG') {

          cantidad?.setValidators([
            Validators.required,
            Validators.min(0.01)
          ]);

          bultos?.setValidators([
            Validators.required,
            Validators.min(1),
            Validators.pattern(/^[0-9]+$/)
          ]);

          unidades?.setValidators([
            Validators.required,
            Validators.min(0)
          ]);

        } else {

          cantidad?.setValidators([
            Validators.required,
            Validators.min(0)
          ]);

          bultos?.setValidators([
            Validators.required,
            Validators.min(0)
          ]);

          unidades?.setValidators([
            Validators.required,
            Validators.min(1),
            Validators.pattern(/^[0-9]+$/)
          ]);

        }

      } else {

        cantidad?.clearValidators();
        bultos?.clearValidators();
        unidades?.clearValidators();

        loteProveedor?.clearValidators();
        estado?.clearValidators();

      }

      cantidad?.updateValueAndValidity({ emitEvent: false });
      bultos?.updateValueAndValidity({ emitEvent: false });
      unidades?.updateValueAndValidity({ emitEvent: false });

      loteProveedor?.updateValueAndValidity({ emitEvent: false });
      estado?.updateValueAndValidity({ emitEvent: false });

    });

    lotes.updateValueAndValidity({ emitEvent: false });

  }

  /**
   * Valida que:
   * - El material seleccionado tenga al menos un lote.
   * - La suma de kg no supere los kg pendientes.
   * - La suma de bultos no supere los bultos pendientes.
   *
   * No obliga a recibir todo el pendiente porque se permiten
   * recepciones parciales.
   */
  private validarDistribucionLotes(): ValidatorFn {

    return (control: AbstractControl): ValidationErrors | null => {

      const detalle = control.parent;

      if (!detalle || detalle.get('seleccionado')?.value !== true) {
        return null;
      }

      const lotes = control as FormArray;

      if (lotes.length === 0) {
        return { sinLotes: true };
      }

      const unidad = detalle.get('unidadMedida')?.value;

      const errores: ValidationErrors = {};

      if (unidad === 'KG') {

        const totalKg = this.calcularTotalLotes(
          detalle,
          'cantidadRecibida'
        );

        const totalBultos = this.calcularTotalLotes(
          detalle,
          'bultosRecibidos'
        );

        const kgPendientes = Number(
          detalle.get('cantidadPendiente')?.value || 0
        );

        const bultosPendientes = Number(
          detalle.get('bultosPendientes')?.value || 0
        );

        if (totalKg > kgPendientes + 0.000001) {
          errores['excesoKg'] = true;
        }

        if (totalBultos > bultosPendientes + 0.000001) {
          errores['excesoBultos'] = true;
        }

      } else {

        const totalUnidades = this.calcularTotalLotes(
          detalle,
          'unidadesRecibidas'
        );

        const unidadesPendientes = Number(
          detalle.get('unidadesPendientes')?.value || 0
        );

        if (totalUnidades > unidadesPendientes) {
          errores['excesoUnidades'] = true;
        }

      }

      return Object.keys(errores).length ? errores : null;

    };

  }

  // TOTALES POR MATERIAL

  calcularTotalLotes(
    item: AbstractControl,
    campo: 'cantidadRecibida' | 'bultosRecibidos' | 'unidadesRecibidas'
  ): number {

    const lotes = this.getLotes(item);

    return lotes.controls.reduce(
      (total, lote) =>
        total + Number(lote.get(campo)?.value || 0),
      0
    );

  }

  // RESUMEN GENERAL

  calcularResumen(): void {

    const itemsSeleccionados = this.detalles.controls.filter(
      item => item.get('seleccionado')?.value === true
    );

    this.totalItems = itemsSeleccionados.length;

    this.totalKg = itemsSeleccionados.reduce(
      (total, item) =>
        total + this.calcularTotalLotes(item, 'cantidadRecibida'),
      0
    );

    this.totalBultos = itemsSeleccionados.reduce(
      (total, item) =>
        total + this.calcularTotalLotes(item, 'bultosRecibidos'),
      0
    );

    this.totalUnidades = itemsSeleccionados.reduce(
      (total, item) =>
        total + this.calcularTotalLotes(item, 'unidadesRecibidas'),
      0
    );

  }

  actualizarResumen(): void {
    this.calcularResumen();
  }

  // FINALIZAR RECEPCIÓN

  finalizarRecepcion(): void {

    if (this.guardando) {
      return;
    }

    const itemsSeleccionados = this.detalles.controls.filter(
      item => item.get('seleccionado')?.value === true
    );

    if (itemsSeleccionados.length === 0) {
      this.toastr.warning(
        'Seleccione al menos un material para recibir.',
        'Validación'
      );
      return;
    }

    this.form.updateValueAndValidity();

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      this.toastr.warning(
        'Revise los campos obligatorios y las cantidades distribuidas entre los lotes.',
        'Validación'
      );

      return;
    }

    const datos = this.form.getRawValue();

    const detallesRecepcion = datos.detalles
      .filter((item: any) => item.seleccionado)
      .flatMap((item: any) =>
        item.lotes.map((lote: any) => ({

          ordenCompraDetalleId: Number(item.ordenCompraDetalleId),

          cantidadRecibida: Number(
            item.unidadMedida === 'KG'
              ? lote.cantidadRecibida
              : 0
          ),

          bultosRecibidos: Number(
            item.unidadMedida === 'KG'
              ? lote.bultosRecibidos
              : 0
          ),

          unidadesRecibidas: Number(
            item.unidadMedida === 'UND'
              ? lote.unidadesRecibidas
              : 0
          ),

          loteProveedor: lote.loteProveedor.trim(),

          estadoMaterial: lote.estadoMaterial,

          observaciones: lote.observaciones || null

        }))
      );

    const recepcion: any = {

      ordenCompraId: this.orden.id,

      conductor: datos.conductor,

      transportadora: datos.transportadora,

      tipoDocumento: datos.tipoDocumento,

      embalajeAdecuado: datos.embalajeAdecuado,

      recibe: datos.recibe,

      cargo: datos.cargo,

      observaciones: datos.observaciones,

      detalles: detallesRecepcion

    };

    this.dialog.open(SelectorUsuarios, {
      width: '90vw',
      maxWidth: '1400px',
      height: '85vh',
      disableClose: true
    }).afterClosed().subscribe(idsUsuarios => {

      if (!idsUsuarios?.length) {

        this.toastr.warning(
          'Seleccione al menos un destinatario.',
          'Correo'
        );

        return;
      }

      this.guardando = true;

      recepcion.usuarios = idsUsuarios;

      this.recepcionService.crear(recepcion).subscribe({

        next: respuesta => {

          // Verificar si entre los materiales recibidos hay alguno en KG.
          const tieneMaterialKg = datos.detalles.some(
            (item: any) =>
              item.seleccionado === true &&
              item.unidadMedida === 'KG'
          );

          // Si la recepción es exclusivamente UND, no generar etiquetas.
          if (!tieneMaterialKg) {

            this.toastr.success(
              `${respuesta.totalUnidades} unidades recibidas correctamente.`,
              'Recepción Finalizada'
            );

            this.dialogRef.close(respuesta);
            return;
          }

          // Si hay materiales KG, conservar la impresión actual.
          this.recepcionService.obtenerEtiquetas(respuesta.id).subscribe({

            next: pdf => {

              const url = URL.createObjectURL(pdf);
              window.open(url, '_blank');

              this.toastr.success(
                `${respuesta.totalBultos} bultos recibidos correctamente.`,
                'Recepción Finalizada'
              );

              this.dialogRef.close(respuesta);

            },

            error: () => {

              this.guardando = false;

              this.recepcionGuardadaId = respuesta.id;
              this.etiquetasError = true;

              this.toastr.warning(
                'La recepción fue guardada correctamente, pero no fue posible generar las etiquetas.',
                'Recepción'
              );

            }

          });

        },

        error: error => {

          this.guardando = false;

          if (error.status === 409) {

            this.toastr.warning(
              error.error?.mensaje ?? 'La solicitud ya está siendo procesada.',
              'Recepción'
            );

            return;
          }

          this.toastr.error(
            'No fue posible guardar la recepción',
            'Error'
          );

        }

      });

    });

  }

  cerrar(): void {

    if (this.guardando) {
      return;
    }

    this.dialogRef.close();

  }

}