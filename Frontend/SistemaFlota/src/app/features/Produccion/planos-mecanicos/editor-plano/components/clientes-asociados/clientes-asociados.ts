import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-clientes-asociados',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './clientes-asociados.html',
  styleUrl: './clientes-asociados.scss',
})
export class ClientesAsociados {

  @Input() clientes: string[] = [];
  @Input() observacion = '';
  @Input() palabraClave = '';
  @Input() abierta = true;

  @Output() clientesChange = new EventEmitter<string[]>();
  @Output() observacionChange = new EventEmitter<string>();
  @Output() palabraClaveChange = new EventEmitter<string>();
  @Output() alternar = new EventEmitter<void>();

  nuevoCliente = '';

  agregarCliente(): void {
    const nombre = this.nuevoCliente.trim();

    if (!nombre) return;

    const existe = this.clientes.some(
      cliente => cliente.toLowerCase() === nombre.toLowerCase()
    );

    if (existe) return;

    this.clientesChange.emit([...this.clientes, nombre]);
    this.nuevoCliente = '';
  }

  eliminarCliente(clienteEliminar: string): void {
    this.clientesChange.emit(
      this.clientes.filter(cliente => cliente !== clienteEliminar)
    );
  }
}