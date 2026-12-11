import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

export type OrientacionCurva = 'Arriba' | 'Abajo' | 'Izquierda' | 'Derecha';
export type BordeX = 'Izquierda' | 'Derecha';
export type BordeY = 'Arriba' | 'Abajo';
export type TipoAsa = 'Sin asa' | 'Loop' | 'Óvalo' | 'Moneda' | 'Redondo';
export type EstadoDiseno = 'Borrador' | 'Liberado';

interface Perforador {
  id: number;
  nombre: string;
  tipo: 'Circular' | 'Media luna' | 'Microperforado';
  ancho: number; // Diámetro o ancho en mm
  alto: number;  // Alto en mm (para microperforado)
  separacionMicro?: number; // Separación entre microperforaciones en mm
  orientacion?: OrientacionCurva;
}

interface Perforacion {
  id: number;
  perforadorId: number;
  nombre: string;
  tipo: 'Circular' | 'Media luna' | 'Microperforado';
  x: number; // Distancia desde el borde izquierdo en mm (canónica)
  y: number; // Distancia desde el borde superior en mm (canónica)
  medirDesdeX: BordeX;
  distanciaX: number;
  medirDesdeY: BordeY;
  distanciaY: number;
  ancho: number;
  alto: number;
  separacionMicro: number;
  fija: boolean;
  orientacion: OrientacionCurva;
}

@Component({
  selector: 'app-editor-plano',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './editor-plano.html',
  styleUrl: './editor-plano.scss',
})
export class EditorPlano implements OnInit {

  estado: EstadoDiseno = 'Borrador';

  referencia = '4VABL9015.5*051.0*02.70';
  descripcion = 'BOLSA ALMACIGO BAJA DENSIDAD IMPRESO (FL5)';
  unidad: 'CM' | 'MM' = 'CM';

  // Medidas en mm del plano
  anchoBolsa = 155;
  largoBolsa = 510;

  // Características de la bolsa
  fuelleLateral = 5;
  fuelleFondo = 30;
  fuelleSuperior = 0;

  gancho: 'Sin gancho' | OrientacionCurva = 'Arriba';
  orientacionGancho: 'Derecha' | 'Izquierda' | 'Arriba' | 'Abajo' = 'Derecha';
  asa: TipoAsa = 'Loop';
  distanciaAsaBorde = 0;

  cinta: 'Sin cinta' | 'Seguridad' | 'Pega y despega' = 'Pega y despega';
  ubicacionCinta: BordeY = 'Abajo';
  anchoCinta = 8;
  distanciaCinta = 5;

  clientes = ['VIVERO EJEMPLO S.A.S.'];
  nuevoCliente = 'AGRO EJEMPLO LTDA';

  palabraClave = 'VGS';
  observacion = '';

  // Imagen del arte (10% a 100%)
  mostrarArte = true;
  transparenciaArte = 40;
  arteNombre = '';
  arteUrl: string | null = null;

  perforadores: Perforador[] = [
    {
      id: 1,
      nombre: 'Circular 6 mm',
      tipo: 'Circular',
      ancho: 6,
      alto: 6,
      separacionMicro: 0,
      orientacion: 'Abajo'
    },
    {
      id: 2,
      nombre: 'Media luna 8 mm',
      tipo: 'Media luna',
      ancho: 8,
      alto: 8,
      separacionMicro: 0,
      orientacion: 'Abajo'
    },
    {
      id: 3,
      nombre: 'Micro 40 x 10',
      tipo: 'Microperforado',
      ancho: 40,
      alto: 10,
      separacionMicro: 3,
      orientacion: 'Abajo'
    }
  ];

  perforaciones: Perforacion[] = [
    {
      id: 1,
      perforadorId: 1,
      nombre: 'Circular 6 mm',
      tipo: 'Circular',
      x: 17,
      y: 17,
      medirDesdeX: 'Izquierda',
      distanciaX: 17,
      medirDesdeY: 'Arriba',
      distanciaY: 17,
      ancho: 6,
      alto: 6,
      separacionMicro: 0,
      fija: false,
      orientacion: 'Abajo'
    },
    {
      id: 2,
      perforadorId: 1,
      nombre: 'Circular 6 mm',
      tipo: 'Circular',
      x: 132,
      y: 17,
      medirDesdeX: 'Izquierda',
      distanciaX: 132,
      medirDesdeY: 'Arriba',
      distanciaY: 17,
      ancho: 6,
      alto: 6,
      separacionMicro: 0,
      fija: false,
      orientacion: 'Abajo'
    },
    {
      id: 3,
      perforadorId: 1,
      nombre: 'Circular 6 mm',
      tipo: 'Circular',
      x: 17,
      y: 487,
      medirDesdeX: 'Izquierda',
      distanciaX: 17,
      medirDesdeY: 'Arriba',
      distanciaY: 487,
      ancho: 6,
      alto: 6,
      separacionMicro: 0,
      fija: false,
      orientacion: 'Abajo'
    },
    {
      id: 4,
      perforadorId: 1,
      nombre: 'Circular 6 mm',
      tipo: 'Circular',
      x: 132,
      y: 487,
      medirDesdeX: 'Izquierda',
      distanciaX: 132,
      medirDesdeY: 'Arriba',
      distanciaY: 487,
      ancho: 6,
      alto: 6,
      separacionMicro: 0,
      fija: false,
      orientacion: 'Abajo'
    }
  ];

  perforadorSeleccionadoId = 1;
  perforacionSeleccionadaId: number | null = 1;

  nuevoNombrePerforador = '';
  nuevoTipoPerforador: Perforador['tipo'] = 'Circular';
  nuevoAnchoPerforador = 6;
  nuevoAltoPerforador = 6;
  nuevaSeparacionMicro = 3;
  nuevaOrientacionPerforador: OrientacionCurva = 'Abajo';

  private arrastrandoId: number | null = null;

  constructor(
    private router: Router,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.interpretarReferenciaYDescripcion();
    this.perforaciones.forEach(p => this.sincronizarReferenciasDesdeXY(p));
  }

  /**
   * Bolsa automática desde referencia (ej. 4VABL9015.5*051.0*02.70) y descripción (ej. FL5)
   */
  interpretarReferenciaYDescripcion(): void {
    const match = this.referencia.match(/(\d+(?:\.\d+)?)\*(\d+(?:\.\d+)?)/);
    if (match) {
      const anchoRaw = parseFloat(match[1]);
      const largoRaw = parseFloat(match[2]);
      const factor = this.unidad === 'CM' ? 10 : 1;
      this.anchoBolsa = this.redondear(anchoRaw * factor);
      this.largoBolsa = this.redondear(largoRaw * factor);
    }

    const flMatch = this.descripcion.match(/\bFL\s*(\d+(?:\.\d+)?)/i);
    if (flMatch) {
      this.fuelleLateral = this.redondear(parseFloat(flMatch[1]));
    }
  }

  get perforadorSeleccionado(): Perforador | undefined {
    return this.perforadores.find(p => p.id === this.perforadorSeleccionadoId);
  }

  get perforacionSeleccionada(): Perforacion | undefined {
    return this.perforaciones.find(p => p.id === this.perforacionSeleccionadaId);
  }

  get perforacionFueraDeBolsa(): number[] {
    return this.perforaciones
      .filter(p =>
        p.x < 0 ||
        p.y < 0 ||
        p.x + p.ancho > this.anchoBolsa ||
        p.y + p.alto > this.largoBolsa
      )
      .map(p => p.id);
  }

  get perforacionesEnConflicto(): number[] {
    const conflictos = new Set<number>();

    for (let i = 0; i < this.perforaciones.length; i++) {
      for (let j = i + 1; j < this.perforaciones.length; j++) {
        const a = this.perforaciones[i];
        const b = this.perforaciones[j];

        const solapaX = a.x < b.x + b.ancho && a.x + a.ancho > b.x;
        const solapaY = a.y < b.y + b.alto && a.y + a.alto > b.y;

        if (solapaX && solapaY) {
          conflictos.add(a.id);
          conflictos.add(b.id);
        }
      }
    }

    return [...conflictos];
  }

  get hayAdvertencias(): boolean {
    return this.perforacionFueraDeBolsa.length > 0 ||
      this.perforacionesEnConflicto.length > 0;
  }

  getEtiquetaPerforacion(p: Perforacion): string {
    if (p.tipo === 'Circular') return `${p.id} · Ø${p.ancho}`;
    if (p.tipo === 'Media luna') return `${p.id} · ½ Ø${p.ancho}`;
    return `${p.id} · Micro ${p.ancho}×${p.alto}`;
  }

  get etiquetaTipoSeleccionado(): string {
    const p = this.perforacionSeleccionada;
    if (!p) return '';
    return this.getEtiquetaPerforacion(p);
  }

  get distanciasRespectoADemas(): Array<{
    etiqueta: string;
    horizontal: number;
    vertical: number;
    entreBordes: number;
  }> {
    const p = this.perforacionSeleccionada;
    if (!p) return [];

    return this.perforaciones
      .filter(otra => otra.id !== p.id)
      .map(otra => {
        const cxA = p.x + p.ancho / 2;
        const cyA = p.y + p.alto / 2;
        const cxB = otra.x + otra.ancho / 2;
        const cyB = otra.y + otra.alto / 2;

        const horizontal = this.redondear(Math.abs(cxA - cxB));
        const vertical = this.redondear(Math.abs(cyA - cyB));

        const dxBorde = Math.max(0, otra.x - (p.x + p.ancho), p.x - (otra.x + otra.ancho));
        const dyBorde = Math.max(0, otra.y - (p.y + p.alto), p.y - (otra.y + otra.alto));
        const entreBordes = this.redondear(Math.hypot(dxBorde, dyBorde));

        return {
          etiqueta: `Perforación ${otra.id}`,
          horizontal,
          vertical,
          entreBordes
        };
      });
  }

  get notasAntesDeMontar(): string[] {
    const notas: string[] = [];

    if (this.gancho !== 'Sin gancho') {
      notas.push(`Gancho: ${this.gancho.toLowerCase()}, con la curva hacia ${this.orientacionGancho.toLowerCase()}.`);
    }

    if (this.asa !== 'Sin asa') {
      notas.push(`Manija / asa: ${this.asa}, a ${this.distanciaAsaBorde} mm del borde superior.`);
    }

    if (this.cinta !== 'Sin cinta') {
      notas.push(
        `${this.cinta} ${this.ubicacionCinta.toLowerCase()}, ${this.anchoCinta} mm de ancho, a ${this.distanciaCinta} mm del borde.`
      );
    }

    if (this.fuelleLateral > 0) {
      notas.push(`Fuelle lateral: ${this.fuelleLateral} mm.`);
    }

    if (this.fuelleFondo > 0) {
      notas.push(`Fuelle de fondo: ${this.fuelleFondo} mm.`);
    }

    if (this.fuelleSuperior > 0) {
      notas.push(`Fuelle superior: ${this.fuelleSuperior} mm.`);
    }

    if (this.observacion.trim()) {
      notas.push(`Observación: ${this.observacion.trim()}`);
    }

    return notas;
  }

  seleccionarPerforador(id: number): void {
    this.perforadorSeleccionadoId = id;
  }

  colocarPerforacion(event: MouseEvent): void {
    if (this.arrastrandoId !== null) return;

    const perforador = this.perforadorSeleccionado;
    if (!perforador) return;

    const elemento = event.currentTarget as HTMLElement;
    const rect = elemento.getBoundingClientRect();

    const xRaw = ((event.clientX - rect.left) / rect.width) * this.anchoBolsa;
    const yRaw = ((event.clientY - rect.top) / rect.height) * this.largoBolsa;

    const x = this.redondear(xRaw - perforador.ancho / 2);
    const y = this.redondear(yRaw - perforador.alto / 2);

    const nueva: Perforacion = {
      id: Date.now(),
      perforadorId: perforador.id,
      nombre: perforador.nombre,
      tipo: perforador.tipo,
      x,
      y,
      medirDesdeX: 'Izquierda',
      distanciaX: x,
      medirDesdeY: 'Arriba',
      distanciaY: y,
      ancho: perforador.ancho,
      alto: perforador.alto,
      separacionMicro: perforador.separacionMicro || 0,
      fija: false,
      orientacion: perforador.orientacion || 'Abajo'
    };

    this.perforaciones.push(nueva);
    this.perforacionSeleccionadaId = nueva.id;
    this.validarPerforacion(nueva);
  }

  seleccionarPerforacion(id: number, event?: Event): void {
    event?.stopPropagation();
    this.perforacionSeleccionadaId = id;
  }

  iniciarArrastre(id: number, event: PointerEvent): void {
    event.stopPropagation();

    const perforacion = this.perforaciones.find(p => p.id === id);
    if (!perforacion || perforacion.fija) return;

    this.perforacionSeleccionadaId = id;
    this.arrastrandoId = id;
  }

  moverPerforacion(event: PointerEvent): void {
    if (this.arrastrandoId === null) return;

    const elemento = event.currentTarget as HTMLElement;
    const rect = elemento.getBoundingClientRect();

    const xRaw = ((event.clientX - rect.left) / rect.width) * this.anchoBolsa;
    const yRaw = ((event.clientY - rect.top) / rect.height) * this.largoBolsa;

    const perforacion = this.perforaciones.find(p => p.id === this.arrastrandoId);
    if (!perforacion || perforacion.fija) return;

    perforacion.x = this.redondear(xRaw - perforacion.ancho / 2);
    perforacion.y = this.redondear(yRaw - perforacion.alto / 2);
    this.sincronizarReferenciasDesdeXY(perforacion);
  }

  finalizarArrastre(): void {
    if (this.arrastrandoId !== null) {
      const perforacion = this.perforaciones.find(p => p.id === this.arrastrandoId);
      if (perforacion) {
        this.sincronizarReferenciasDesdeXY(perforacion);
        this.validarPerforacion(perforacion);
      }
    }
    this.arrastrandoId = null;
  }

  /**
   * Actualiza x, y a partir de "medirDesdeX / distanciaX" y "medirDesdeY / distanciaY"
   */
  actualizarPosicionDesdeReferencia(): void {
    const p = this.perforacionSeleccionada;
    if (!p || p.fija) return;

    const distX = this.redondear(Number(p.distanciaX) || 0);
    const distY = this.redondear(Number(p.distanciaY) || 0);

    p.distanciaX = distX;
    p.distanciaY = distY;

    p.x = p.medirDesdeX === 'Izquierda'
      ? distX
      : this.redondear(this.anchoBolsa - p.ancho - distX);

    p.y = p.medirDesdeY === 'Arriba'
      ? distY
      : this.redondear(this.largoBolsa - p.alto - distY);

    this.validarPerforacion(p);
  }

  private sincronizarReferenciasDesdeXY(p: Perforacion): void {
    p.distanciaX = p.medirDesdeX === 'Izquierda'
      ? this.redondear(p.x)
      : this.redondear(this.anchoBolsa - p.x - p.ancho);

    p.distanciaY = p.medirDesdeY === 'Arriba'
      ? this.redondear(p.y)
      : this.redondear(this.largoBolsa - p.y - p.alto);
  }

  validarPerforacion(p: Perforacion): void {
    if (
      p.x < 0 ||
      p.y < 0 ||
      p.x + p.ancho > this.anchoBolsa ||
      p.y + p.alto > this.largoBolsa
    ) {
      this.toastr.warning('La perforación está fuera de los límites de la bolsa');
    } else if (this.perforacionesEnConflicto.includes(p.id)) {
      this.toastr.warning('La perforación toca o cruza otra perforación');
    }
  }

  fijarPerforacion(p: Perforacion): void {
    p.fija = !p.fija;
  }

  fijarTodas(): void {
    const fijar = this.perforaciones.some(p => !p.fija);
    this.perforaciones.forEach(p => (p.fija = fijar));
    this.toastr.info(
      fijar ? 'Todas las perforaciones están fijadas' : 'Todas las perforaciones están liberadas'
    );
  }

  eliminarPerforacion(id: number): void {
    this.perforaciones = this.perforaciones.filter(p => p.id !== id);
    if (this.perforacionSeleccionadaId === id) {
      this.perforacionSeleccionadaId = this.perforaciones[0]?.id ?? null;
    }
  }

  agregarPerforador(): void {
    if (!this.nuevoNombrePerforador.trim()) {
      this.toastr.warning('Ingrese el nombre del perforador');
      return;
    }

    if (this.nuevoAnchoPerforador <= 0 || this.nuevoAltoPerforador <= 0) {
      this.toastr.warning('Las dimensiones deben ser mayores que cero');
      return;
    }

    const esCircular = this.nuevoTipoPerforador === 'Circular';
    const nuevo: Perforador = {
      id: Date.now(),
      nombre: this.nuevoNombrePerforador.trim(),
      tipo: this.nuevoTipoPerforador,
      ancho: this.nuevoAnchoPerforador,
      alto: esCircular ? this.nuevoAnchoPerforador : this.nuevoAltoPerforador,
      separacionMicro: this.nuevoTipoPerforador === 'Microperforado' ? this.nuevaSeparacionMicro : 0,
      orientacion: this.nuevaOrientacionPerforador
    };

    this.perforadores.push(nuevo);
    this.perforadorSeleccionadoId = nuevo.id;
    this.nuevoNombrePerforador = '';

    this.toastr.success('Perforador agregado al catálogo');
  }

  agregarCliente(): void {
    const cliente = this.nuevoCliente.trim();
    if (!cliente) return;

    if (this.clientes.some(c => c.toLowerCase() === cliente.toLowerCase())) {
      this.toastr.warning('El cliente ya está asignado');
      return;
    }

    this.clientes.push(cliente);
    this.nuevoCliente = '';
  }

  eliminarCliente(cliente: string): void {
    this.clientes = this.clientes.filter(c => c !== cliente);
  }

  seleccionarArte(event: Event): void {
    const input = event.target as HTMLInputElement;
    const archivo = input.files?.[0];
    if (!archivo) return;

    if (!archivo.type.startsWith('image/')) {
      this.toastr.error('Seleccione una imagen válida');
      input.value = '';
      return;
    }

    if (this.arteUrl) URL.revokeObjectURL(this.arteUrl);

    this.arteNombre = archivo.name;
    this.arteUrl = URL.createObjectURL(archivo);
    this.mostrarArte = true;
  }

  obtenerDistancia(p: Perforacion, borde: 'izquierda' | 'derecha' | 'arriba' | 'abajo'): number {
    switch (borde) {
      case 'izquierda': return this.redondear(p.x);
      case 'derecha': return this.redondear(this.anchoBolsa - p.x - p.ancho);
      case 'arriba': return this.redondear(p.y);
      case 'abajo': return this.redondear(this.largoBolsa - p.y - p.alto);
    }
  }

  obtenerPosicion(p: Perforacion): Record<string, string> {
    return {
      left: `${(p.x / this.anchoBolsa) * 100}%`,
      top: `${(p.y / this.largoBolsa) * 100}%`,
      width: `${(p.ancho / this.anchoBolsa) * 100}%`,
      height: `${(p.alto / this.largoBolsa) * 100}%`
    };
  }

  obtenerClasePerforacion(p: Perforacion): string {
    return [
      p.tipo === 'Circular' ? 'circular' : '',
      p.tipo === 'Media luna' ? 'media-luna' : '',
      p.tipo === 'Microperforado' ? 'microperforado' : '',
      this.perforacionSeleccionadaId === p.id ? 'seleccionada' : '',
      this.perforacionFueraDeBolsa.includes(p.id) ||
        this.perforacionesEnConflicto.includes(p.id) ? 'error' : ''
    ].filter(Boolean).join(' ');
  }

  /**
   * Paso de 0.5 mm
   */
  private redondear(valor: number): number {
    return Math.round(valor * 2) / 2;
  }

  liberarPlano(): void {
    if (!this.validarAntesDeGuardar()) return;
    this.estado = 'Liberado';
    this.toastr.success('Plano liberado y visible para operarios');
  }

  retirarLiberacion(): void {
    this.estado = 'Borrador';
    this.toastr.info('Liberación retirada; el plano volvió a Borrador');
  }

  private validarAntesDeGuardar(): boolean {
    if (this.anchoBolsa <= 0 || this.largoBolsa <= 0) {
      this.toastr.warning('El ancho y largo deben ser mayores que cero');
      return false;
    }

    if (this.perforaciones.length === 0) {
      this.toastr.warning('Agregue al menos una perforación');
      return false;
    }

    if (this.hayAdvertencias) {
      this.toastr.error('Corrija las perforaciones marcadas en rojo antes de continuar');
      return false;
    }

    return true;
  }

  guardarPlano(): void {
    if (!this.validarAntesDeGuardar()) return;

    const plano = {
      estado: this.estado,
      referencia: this.referencia,
      descripcion: this.descripcion,
      medida: {
        ancho: this.anchoBolsa,
        largo: this.largoBolsa,
        unidad: 'mm'
      },
      caracteristicas: {
        fuelleLateral: this.fuelleLateral,
        fuelleFondo: this.fuelleFondo,
        fuelleSuperior: this.fuelleSuperior,
        gancho: this.gancho,
        orientacionGancho: this.orientacionGancho,
        asa: this.asa,
        distanciaAsaBorde: this.distanciaAsaBorde,
        cinta: this.cinta,
        ubicacionCinta: this.ubicacionCinta,
        anchoCinta: this.anchoCinta,
        distanciaCinta: this.distanciaCinta
      },
      clientes: this.clientes,
      palabraClave: this.palabraClave.trim().replace(/^#/, ''),
      observacion: this.observacion,
      notasAntesDeMontar: this.notasAntesDeMontar,
      perforaciones: this.perforaciones
    };

    console.log('Plano guardado:', plano);
    this.toastr.success(`Plano (${this.estado}) validado. Pendiente de conexión con el backend`);
  }

  cancelar(): void {
    this.router.navigate(['/produccion/planos-mecanicos']);
  }
}