import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-informacion-bolsa',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './informacion-bolsa.html',
  styleUrl: './informacion-bolsa.scss',
})
export class InformacionBolsa {

  @Input() descripcion = '';
  @Input() unidad: 'CM' | 'MM' = 'MM';
  @Input() anchoBolsa = 0;
  @Input() largoBolsa = 0;

  @Input() abierta = true;

  @Output() unidadChange = new EventEmitter<'CM' | 'MM'>();
  @Output() anchoBolsaChange = new EventEmitter<number>();
  @Output() largoBolsaChange = new EventEmitter<number>();
  @Output() alternar = new EventEmitter<void>();

  cambiarUnidad(valor: 'CM' | 'MM'): void {
    this.unidadChange.emit(valor);
  }

  cambiarAncho(valor: number): void {
    this.anchoBolsaChange.emit(valor);
  }

  cambiarLargo(valor: number): void {
    this.largoBolsaChange.emit(valor);
  }
}