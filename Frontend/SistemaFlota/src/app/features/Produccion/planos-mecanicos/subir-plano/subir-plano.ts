
import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { PlanoMecanicoService } from '../../../../core/services/produccion/planos-mecanicos/plano-mecanico-service';
import { CrearPlanoMecanico } from '../../../../core/models/produccion/planos-mecanicos/crear-plano-mecanico.model';

@Component({
  selector: 'app-subir-plano',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './subir-plano.html',
  styleUrl: './subir-plano.scss',
})
export class SubirPlano {

  clientes: string[] = [];
  nuevoCliente = '';

  medida = '';
  referencia = '';
  perforaciones: number | null = null;
  diametro = '';
  observacion = '';

  archivo: File | null = null;
  archivoExcel: File | null = null;
  isDragging = false;

  guardando = false;

  private readonly MAX_SIZE_BYTES = 10 * 1024 * 1024;

  constructor(
    private router: Router,
    private toastr: ToastrService,
    private planoService: PlanoMecanicoService
  ) { }

  agregarCliente(): void {
    const cliente = this.nuevoCliente.trim();

    if (!cliente) {
      this.toastr.warning('Ingrese el nombre del cliente');
      return;
    }

    const existe = this.clientes.some(
      c => c.toLowerCase() === cliente.toLowerCase()
    );

    if (existe) {
      this.toastr.warning('Este cliente ya fue agregado');
      return;
    }

    this.clientes.push(cliente);
    this.nuevoCliente = '';
  }

  eliminarCliente(index: number): void {
    this.clientes.splice(index, 1);
  }

  /* DRAG & DROP */
  onDragOver(event: DragEvent): void {
    event.preventDefault();
    this.isDragging = true;
  }

  onDragLeave(event: DragEvent): void {
    event.preventDefault();
    this.isDragging = false;
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDragging = false;

    const file = event.dataTransfer?.files?.[0];

    if (file) {
      this.procesarArchivoPlano(file);
    }
  }

  seleccionarArchivo(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (file) {
      this.procesarArchivoPlano(file, input);
    }
  }

  private procesarArchivoPlano(file: File, input?: HTMLInputElement): void {
    const extensionesPermitidas = [
      '.pdf', '.png', '.jpg', '.jpeg', '.dwg', '.dxf'
    ];

    const extension = file.name
      .substring(file.name.lastIndexOf('.'))
      .toLowerCase();

    if (!extensionesPermitidas.includes(extension)) {
      this.toastr.error('Formato de archivo no permitido');
      if (input) input.value = '';
      return;
    }

    if (file.size > this.MAX_SIZE_BYTES) {
      this.toastr.error('El archivo supera el límite máximo de 10 MB');
      if (input) input.value = '';
      return;
    }

    this.archivo = file;
  }

  quitarArchivo(): void {
    this.archivo = null;

    const input = document.getElementById('archivoPlano') as HTMLInputElement;

    if (input) {
      input.value = '';
    }
  }

  /* ARCHIVO EXCEL OPCIONAL */
  seleccionarExcel(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) return;

    const extensionesExcel = ['.xlsx', '.xls', '.csv'];

    const extension = file.name
      .substring(file.name.lastIndexOf('.'))
      .toLowerCase();

    if (!extensionesExcel.includes(extension)) {
      this.toastr.error(
        'Solo se permiten archivos Excel (.xlsx, .xls, .csv)'
      );
      input.value = '';
      return;
    }

    this.archivoExcel = file;
  }

  quitarExcel(): void {
    this.archivoExcel = null;

    const input = document.getElementById('archivoExcel') as HTMLInputElement;

    if (input) {
      input.value = '';
    }
  }

  guardarPlano(): void {
    if (this.guardando) return;

    if (this.clientes.length === 0) {
      this.toastr.warning('Debe agregar al menos un cliente');
      return;
    }

    if (!this.medida.trim()) {
      this.toastr.warning('Ingrese la medida del plano');
      return;
    }

    if (!this.referencia.trim()) {
      this.toastr.warning('Ingrese la referencia del plano');
      return;
    }

    const datos: CrearPlanoMecanico = {
      clientes: [...this.clientes],
      medida: this.medida.trim(),
      referencia: this.referencia.trim(),
      diametro: this.diametro.trim() || null,
      observaciones: this.observacion.trim() || null,
      detalle: null
    };

    this.guardando = true;

    this.planoService.crear(datos).subscribe({
      next: () => {
        this.toastr.success('Plano guardado correctamente');
        this.router.navigate(['/produccion/planos-mecanicos']);
      },
      error: (error) => {
        console.error('Error al guardar el plano:', error);

        this.toastr.error(
          error?.error?.message || 'No fue posible guardar el plano'
        );

        this.guardando = false;
      }
    });
  }

  regresar(): void {
    this.router.navigate(['/produccion/planos-mecanicos']);
  }
}
