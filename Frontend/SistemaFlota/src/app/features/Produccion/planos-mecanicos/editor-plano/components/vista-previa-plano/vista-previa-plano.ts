import {
  Component,
  ElementRef,
  EventEmitter,
  Input,
  Output,
  ViewChild
} from '@angular/core';

import { CommonModule } from '@angular/common';

import { Perforacion } from '../../../../../../core/models/produccion/planos-mecanicos/Perforadores/perforacion.model';

@Component({
  selector: 'app-vista-previa-plano',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './vista-previa-plano.html',
  styleUrl: './vista-previa-plano.scss',
})
export class VistaPreviaPlano {

  @ViewChild('bolsaLienzo')
  bolsaLienzo!: ElementRef<HTMLDivElement>;

  // ADVERTENCIAS
  @Input() hayAdvertencias = false;

  @Input() etiquetaPerforacion!: (p: Perforacion) => string;

  @Input() perforaciones: Perforacion[] = [];
  @Input() perforacionesPatron: Perforacion[] = [];

  // DIMENSIONES
  @Input() anchoBolsa = 0;
  @Input() largoBolsa = 0;

  // ARTE
  @Input() mostrarArte = false;
  @Input() arteUrl: string | null = null;
  @Input() transparenciaArte = 100;

  // FUELLES
  @Input() fuelleLateral = 0;
  @Input() fuelleSuperior = 0;
  @Input() fuelleFondo = 0;

  // CINTA
  @Input() cinta = 'Sin cinta';
  @Input() ubicacionCinta = 'Arriba';
  @Input() anchoCinta = 0;

  // GANCHO
  @Input() gancho = 'Sin gancho';
  @Input() orientacionGancho = 'Derecha';

  @Input() perforacionSeleccionadaId: number | null = null;
  @Input() perforacionFueraDeBolsa: number[] = [];
  @Input() perforacionesEnConflicto: number[] = [];
  @Input() mostrarVistaPreviaPatrones = false;

  // EVENTOS HACIA EL COMPONENTE PRINCIPAL
  @Output() colocar = new EventEmitter<{ x: number; y: number }>();

  @Output() mover = new EventEmitter<{ x: number; y: number }>();

  @Output() finalizarArrastre = new EventEmitter<void>();

  @Output() iniciarArrastre = new EventEmitter<{
    id: number;
    event: PointerEvent;
  }>();

  @Output() seleccionar = new EventEmitter<{
    id: number;
    event: MouseEvent;
  }>();

  // INICIAR ARRASTRE
  iniciarMovimiento(
    id: number | null | undefined,
    event: PointerEvent
  ): void {
    if (id == null) return;

    event.stopPropagation();

    this.iniciarArrastre.emit({ id, event });
  }

  // SELECCIONAR PERFORACIÓN
  seleccionarPerforacion(
    id: number | null | undefined,
    event: MouseEvent
  ): void {
    if (id == null) return;

    event.stopPropagation();

    this.seleccionar.emit({ id, event });
  }

  // CALCULAR POSICIÓN DEL PUNTERO EN MILÍMETROS
  private obtenerCoordenadas(
    event: MouseEvent | PointerEvent
  ): { x: number; y: number } | null {

    if (
      !this.bolsaLienzo ||
      this.anchoBolsa <= 0 ||
      this.largoBolsa <= 0
    ) {
      return null;
    }

    const rect =
      this.bolsaLienzo.nativeElement.getBoundingClientRect();

    if (!rect.width || !rect.height) {
      return null;
    }

    return {
      x: ((event.clientX - rect.left) / rect.width) * this.anchoBolsa,
      y: ((event.clientY - rect.top) / rect.height) * this.largoBolsa
    };
  }

  // COLOCAR PERFORACIÓN
  colocarPerforacion(event: MouseEvent): void {
    const posicion = this.obtenerCoordenadas(event);

    if (!posicion) return;

    this.colocar.emit(posicion);
  }

  // MOVER PERFORACIÓN
  moverPerforacion(event: PointerEvent): void {
    const posicion = this.obtenerCoordenadas(event);

    if (!posicion) return;

    this.mover.emit(posicion);
  }

  // FINALIZAR ARRASTRE
  terminarArrastre(): void {
    this.finalizarArrastre.emit();
  }

  // POSICIÓN VISUAL DE UNA PERFORACIÓN
  obtenerPosicion(
    p: Perforacion
  ): Record<string, string> {

    if (
      this.anchoBolsa <= 0 ||
      this.largoBolsa <= 0
    ) {
      return {};
    }

    const x = (p.x / this.anchoBolsa) * 100;
    const y = (p.y / this.largoBolsa) * 100;
    const ancho = (p.ancho / this.anchoBolsa) * 100;
    const alto = (p.alto / this.largoBolsa) * 100;

    // Tamaño mínimo solo para el dibujo. No cambia las medidas reales
    // y mantiene el centro de la perforación en su sitio.
    const minimo = '4px';

    return {
      left: `calc(${x}% - max(0px, (${minimo} - ${ancho}%) / 2))`,
      top: `calc(${y}% - max(0px, (${minimo} - ${alto}%) / 2))`,
      width: `max(${ancho}%, ${minimo})`,
      height: `max(${alto}%, ${minimo})`
    };
  }

  // ESTILO DE MICROPERFORADO
  obtenerEstiloMicroperforado(
    p: Perforacion
  ): Record<string, string> {

    if (
      p.tipo !== 'Microperforado' ||
      p.separacionMicro <= 0 ||
      this.anchoBolsa <= 0 ||
      !this.bolsaLienzo
    ) {
      return {};
    }

    const anchoVisual =
      this.bolsaLienzo.nativeElement.clientWidth;

    if (anchoVisual <= 0) return {};

    const separacionPx =
      (p.separacionMicro / this.anchoBolsa) * anchoVisual;

    const separacionFinal = Math.max(
      2,
      Math.min(separacionPx, 30)
    );

    return {
      'background-size':
        `${separacionFinal}px ${separacionFinal}px`
    };
  }

  // CLASES VISUALES DE LAS PERFORACIONES
  obtenerClasePerforacion(
    p: Perforacion
  ): string {

    return [
      p.tipo === 'Circular' ? 'circular' : '',
      p.tipo === 'Media luna' ? 'media-luna' : '',
      p.tipo === 'Microperforado' ? 'microperforado' : '',

      this.perforacionSeleccionadaId === p.id
        ? 'seleccionada'
        : '',

      (
        this.perforacionFueraDeBolsa.includes(p.id) ||
        this.perforacionesEnConflicto.includes(p.id)
      )
        ? 'error'
        : ''
    ]
      .filter(Boolean)
      .join(' ');
  }
}