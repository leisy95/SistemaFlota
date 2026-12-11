import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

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
  palabraClave = '';
  perforaciones: number | null = null;
  diametro = '';
  observacion = '';

  archivo: File | null = null;
  archivoExcel: File | null = null;
  isDragging = false;

  // Simulación: si el backend detecta que ya existe una versión vigente, se muestra la alerta
  versionAnterior: number | null = 3;

  private readonly MAX_SIZE_BYTES = 10 * 1024 * 1024; // 10 MB

  constructor(
    private router: Router,
    private toastr: ToastrService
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
    const extensionesPermitidas = ['.pdf', '.png', '.jpg', '.jpeg', '.dwg', '.dxf'];
    const extension = file.name.substring(file.name.lastIndexOf('.')).toLowerCase();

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
    if (input) input.value = '';
  }

  /* ARCHIVO EXCEL OPCIONAL */
  seleccionarExcel(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    const extensionesExcel = ['.xlsx', '.xls', '.csv'];
    const extension = file.name.substring(file.name.lastIndexOf('.')).toLowerCase();

    if (!extensionesExcel.includes(extension)) {
      this.toastr.error('Solo se permiten archivos Excel (.xlsx, .xls, .csv)');
      input.value = '';
      return;
    }

    this.archivoExcel = file;
  }

  quitarExcel(): void {
    this.archivoExcel = null;
    const input = document.getElementById('archivoExcel') as HTMLInputElement;
    if (input) input.value = '';
  }

  guardarPlano(): void {
    if (this.clientes.length === 0) {
      this.toastr.warning('Debe agregar al menos un cliente');
      return;
    }

    if (!this.medida.trim()) {
      this.toastr.warning('Ingrese la medida del plano');
      return;
    }

    if (!this.palabraClave.trim()) {
      this.toastr.warning('Ingrese la palabra clave o referencia');
      return;
    }

    if (!this.archivo) {
      this.toastr.warning('Debe seleccionar el archivo del plano');
      return;
    }

    const plano = {
      clientes: this.clientes,
      medida: this.medida,
      palabraClave: this.palabraClave,
      perforaciones: this.perforaciones,
      diametro: this.diametro,
      observacion: this.observacion,
      archivo: this.archivo.name,
      archivoExcel: this.archivoExcel?.name || null,
      estado: 'Vigente'
    };

    console.log('Plano registrado:', plano);
    this.toastr.success('Plano validado correctamente. Pendiente de conexión con el backend');
  }

  regresar(): void {
    this.router.navigate(['/produccion/planos-mecanicos']);
  }
}