import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OrientacionCurva } from '../../../../../../core/models/produccion/planos-mecanicos/Perforadores/perforacion.model';
import { TipoAsa } from '../../../../../../core/models/produccion/planos-mecanicos/configuracion-fuelles.model';

type TipoCinta = 'Sin cinta' | 'Seguridad' | 'Pega y despega';
type BordeY = 'Arriba' | 'Abajo';

@Component({
  selector: 'app-configuracion-fuelles',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './configuracion-fuelles.html',
  styleUrl: './configuracion-fuelles.scss',
})
export class ConfiguracionFuelles {

  @Input() fuelleLateral = 0;
  @Input() fuelleFondo = 0;
  @Input() fuelleSuperior = 0;

  @Input() gancho: 'Sin gancho' | OrientacionCurva = 'Sin gancho';
  @Input() orientacionGancho: OrientacionCurva = 'Derecha';

  @Input() asa: TipoAsa = 'Sin asa';
  @Input() distanciaAsaBorde = 0;

  @Input() cinta: TipoCinta = 'Sin cinta';
  @Input() ubicacionCinta: BordeY = 'Arriba';
  @Input() anchoCinta = 0;
  @Input() distanciaCinta = 0;

  @Input() abierta = true;

  @Output() fuelleLateralChange = new EventEmitter<number>();
  @Output() fuelleFondoChange = new EventEmitter<number>();
  @Output() fuelleSuperiorChange = new EventEmitter<number>();

  @Output() ganchoChange = new EventEmitter<'Sin gancho' | OrientacionCurva>();
  @Output() orientacionGanchoChange = new EventEmitter<OrientacionCurva>();

  @Output() asaChange = new EventEmitter<TipoAsa>();
  @Output() distanciaAsaBordeChange = new EventEmitter<number>();

  @Output() cintaChange = new EventEmitter<TipoCinta>();
  @Output() ubicacionCintaChange = new EventEmitter<BordeY>();
  @Output() anchoCintaChange = new EventEmitter<number>();
  @Output() distanciaCintaChange = new EventEmitter<number>();

  @Output() alternar = new EventEmitter<void>();

  cambiarAsa(valor: TipoAsa): void {
    this.asaChange.emit(valor);
  }

  cambiarCinta(valor: TipoCinta): void {
    this.cintaChange.emit(valor);
  }

  cambiarUbicacionCinta(valor: BordeY): void {
    this.ubicacionCintaChange.emit(valor);
  }
}