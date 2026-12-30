import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';

import { Perforador } from '../../../../../../core/models/produccion/planos-mecanicos/Perforadores/perforador.model';
import { OrientacionCurva } from '../../../../../../core/models/produccion/planos-mecanicos/Perforadores/perforacion.model';
import { BordeY } from '../../../../../../core/models/produccion/planos-mecanicos/configuracion-fuelles.model';
import {
  ConfiguracionPatronCircular,
  PatronPlano
} from '../../../../../../core/models/produccion/planos-mecanicos/plano-mecanico-patron.model';

import { CrearPerforador } from '../../../crear-perforador/crear-perforador';

export type BordeX = 'Izquierda' | 'Derecha';

export interface Perforacion {
  id: number;
  perforadorId: number | null;
  nombre: string;
  tipo: 'Circular' | 'Media luna' | 'Microperforado';
  x: number;
  y: number;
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
  selector: 'app-configuracion-perforaciones',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatDialogModule
  ],
  templateUrl: './configuracion-perforaciones.html',
  styleUrl: './configuracion-perforaciones.scss'
})
export class ConfiguracionPerforaciones {

  constructor(
    private dialog: MatDialog,
    private toastr: ToastrService
  ) { }

  mostrarConfiguracion = true;
  mostrarFormularioPatron = false;

  alternarEdicion(): void {
    this.mostrarConfiguracion = !this.mostrarConfiguracion;
  }

  // DATOS RECIBIDOS DEL PADRE

  @Input() perforadores: Perforador[] = [];
  @Input() perforadorSeleccionadoId: number | null = null;
  @Input() perforadorPatronId: number | null = null;
  @Input() tipoPerforacionSeleccionado: string | null = null;
  @Input() tiposPerforacion: string[] = [];
  @Input() cargandoPerforadores = false;

  @Input() perforaciones: Perforacion[] = [];
  @Input() perforacionSeleccionadaId: number | null = null;
  @Input() perforacionSeleccionada: Perforacion | null | undefined = null;

  @Input() perforacionFueraDeBolsa: number[] = [];
  @Input() perforacionesEnConflicto: number[] = [];

  @Input() patrones: PatronPlano[] = [];
  @Input() indicePatronEditando: number | null = null;
  @Input() modoDistribucion: 'Todas' | 'Hibrido' = 'Todas';

  @Input() nombrePatron = 'Distribución circular';
  @Input() distribucionFilas = '2-1-2-1';
  @Input() separacionHorizontalPatron = 20;
  @Input() separacionVerticalPatron = 20;
  @Input() anchoAreaPatron = 100;
  @Input() altoAreaPatron = 100;
  @Input() posicionXPatron = 0;
  @Input() posicionYPatron = 0;
  @Input() margenDerechoPatron = 0;
  @Input() margenInferiorPatron = 0;
  @Input() anchoPerforacionPatron = 12;
  @Input() altoPerforacionPatron = 12;
  @Input() orientacionPatron = 'Abajo';

  @Input() anchoBolsa = 0;
  @Input() largoBolsa = 0;

  // EVENTOS HACIA EL PADRE

  @Output() perforadoresChange = new EventEmitter<Perforador[]>();
  @Output() perforadorSeleccionadoChange = new EventEmitter<number>();
  @Output() nuevoPerforadorSolicitado = new EventEmitter<void>();

  @Output() perforacionesChange = new EventEmitter<Perforacion[]>();
  @Output() perforacionSeleccionadaChange = new EventEmitter<number | null>();

  @Output() patronesChange = new EventEmitter<PatronPlano[]>();
  @Output() perforacionesPatronChange = new EventEmitter<Perforacion[]>();
  @Output() indicePatronEditandoChange = new EventEmitter<number | null>();

  @Output() modoDistribucionChange =
    new EventEmitter<'Todas' | 'Hibrido'>();

  @Output() tipoPerforacionChange = new EventEmitter<string | null>();
  @Output() perforadorPatronChange = new EventEmitter<number | null>();
  @Output() solicitarAbrirSeccion = new EventEmitter<string>();

  @Output() nombrePatronChange = new EventEmitter<string>();
  @Output() distribucionFilasChange = new EventEmitter<string>();
  @Output() separacionHorizontalPatronChange = new EventEmitter<number>();
  @Output() separacionVerticalPatronChange = new EventEmitter<number>();
  @Output() anchoAreaPatronChange = new EventEmitter<number>();
  @Output() altoAreaPatronChange = new EventEmitter<number>();
  @Output() posicionXPatronChange = new EventEmitter<number>();
  @Output() posicionYPatronChange = new EventEmitter<number>();
  @Output() margenDerechoPatronChange = new EventEmitter<number>();
  @Output() margenInferiorPatronChange = new EventEmitter<number>();
  @Output() anchoPerforacionPatronChange = new EventEmitter<number>();
  @Output() altoPerforacionPatronChange = new EventEmitter<number>();
  @Output() orientacionPatronChange = new EventEmitter<string>();
  @Output() separacionHorizontalChange = new EventEmitter<number>();
  @Output() separacionVerticalChange = new EventEmitter<number>();
  @Output() anchoAreaChange = new EventEmitter<number>();
  @Output() altoAreaChange = new EventEmitter<number>();
  @Output() posicionXChange = new EventEmitter<number>();
  @Output() posicionYChange = new EventEmitter<number>();
  @Output() vistaPreviaChange = new EventEmitter<boolean>();
  @Output() agregarPatronChange = new EventEmitter<void>();

  // ACTUALIZACIÓN DE ESTADO

  private actualizarPerforaciones(lista: Perforacion[]): void {
    this.perforacionesChange.emit(lista);
  }

  private actualizarPatrones(lista: PatronPlano[]): void {
    this.patronesChange.emit(lista);
  }

  private actualizarUnaPerforacion(
    id: number,
    cambios: Partial<Perforacion>
  ): void {
    const actualizadas = this.perforaciones.map(p =>
      p.id === id && !p.fija ? { ...p, ...cambios } : p
    );

    this.actualizarPerforaciones(actualizadas);
  }

  private redondear(valor: number): number {
    return Math.round(valor * 2) / 2;
  }

  // SELECCIÓN DE PERFORADOR

  get perforadorSeleccionado(): Perforador | undefined {
    return this.perforadores.find(
      p => p.id === this.perforadorSeleccionadoId
    );
  }

  get perforadorPatronSeleccionado(): Perforador | undefined {
    return this.perforadores.find(
      p => p.id === this.perforadorPatronId
    );
  }

  get perforadoresDelTipo(): Perforador[] {
    if (!this.tipoPerforacionSeleccionado) return [];

    return this.perforadores.filter(
      p => p.tipo === this.tipoPerforacionSeleccionado
    );
  }

  seleccionarPerforador(id: number): void {
    this.perforadorSeleccionadoChange.emit(id);

    const perforador = this.perforadores.find(p => p.id === id);

    if (!perforador) {
      this.toastr.warning('No se encontró el perforador seleccionado');
      return;
    }

    if (this.anchoBolsa <= 0 || this.largoBolsa <= 0) {
      this.toastr.warning('Primero configure las dimensiones de la bolsa');
      return;
    }

    const nueva = this.crearPerforacion(perforador,
      this.redondear(Math.max(0, (this.anchoBolsa - perforador.ancho) / 2)),
      this.redondear(Math.max(0, (this.largoBolsa - perforador.alto) / 2))
    );

    this.actualizarPerforaciones([...this.perforaciones, nueva]);
    this.perforacionSeleccionadaChange.emit(nueva.id);
    this.validarPerforacion(nueva);
  }

  private crearPerforacion(
    perforador: Perforador,
    x: number,
    y: number
  ): Perforacion {
    return {
      id: Date.now(),
      perforadorId: perforador.id,
      nombre: perforador.nombre,
      tipo: perforador.tipo as Perforacion['tipo'],
      x,
      y,
      medirDesdeX: 'Izquierda',
      distanciaX: x,
      medirDesdeY: 'Arriba',
      distanciaY: y,
      ancho: perforador.ancho,
      alto: perforador.alto,
      separacionMicro: perforador.separacionMicro ?? 0,
      fija: false,
      orientacion: 'Abajo'
    };
  }

  mostrarFormularioNuevoPerforador(): void {
    const dialogRef = this.dialog.open(CrearPerforador, {
      width: '500px',
      maxWidth: '95vw',
      disableClose: true,
      autoFocus: false
    });

    dialogRef.afterClosed().subscribe((nuevo: Perforador | undefined) => {
      if (!nuevo) return;

      const lista = [...this.perforadores, nuevo]
        .sort((a, b) => a.nombre.localeCompare(b.nombre));

      this.perforadoresChange.emit(lista);
      this.perforadorSeleccionadoChange.emit(nuevo.id);

      this.toastr.success(
        'Perforador disponible para utilizar en el plano'
      );
    });
  }

  // SELECCIÓN Y EDICIÓN DE PERFORACIONES

  seleccionarPerforacion(id: number): void {
    this.perforacionSeleccionadaChange.emit(id);
  }

  fijarTodas(): void {
    const fijar = this.perforaciones.some(p => !p.fija);

    this.actualizarPerforaciones(
      this.perforaciones.map(p => ({ ...p, fija: fijar }))
    );

    this.toastr.info(
      fijar
        ? 'Todas las perforaciones están fijadas'
        : 'Todas las perforaciones están liberadas'
    );
  }

  fijarPerforacion(p: Perforacion): void {
    this.actualizarPerforaciones(
      this.perforaciones.map(actual =>
        actual.id === p.id
          ? { ...actual, fija: !actual.fija }
          : actual
      )
    );
  }

  cambiarPerforador(p: Perforacion, id: number): void {
    if (p.fija) return;

    const perforador = this.perforadores.find(x => x.id === id);
    if (!perforador) return;

    this.actualizarUnaPerforacion(p.id, {
      perforadorId: perforador.id,
      nombre: perforador.nombre,
      ancho: perforador.ancho,
      alto: perforador.alto,
      tipo: perforador.tipo as Perforacion['tipo'],
      separacionMicro: perforador.separacionMicro ?? 0
    });
  }

  cambiarTipo(p: Perforacion, tipo: Perforacion['tipo']): void {
    if (p.fija) return;

    this.actualizarUnaPerforacion(p.id, {
      tipo,
      separacionMicro: tipo === 'Microperforado' ? p.separacionMicro : 0
    });
  }

  cambiarDimensiones(
    p: Perforacion,
    dimensiones: Partial<Pick<Perforacion, 'ancho' | 'alto'>>
  ): void {
    if (p.fija) return;

    const cambios: Partial<Perforacion> = {};

    if (dimensiones.ancho !== undefined) {
      cambios.ancho = Math.max(0.001, Number(dimensiones.ancho) || 0.001);
    }

    if (dimensiones.alto !== undefined) {
      cambios.alto = Math.max(0.001, Number(dimensiones.alto) || 0.001);
    }

    this.actualizarUnaPerforacion(p.id, cambios);
  }

  cambiarSeparacionMicro(p: Perforacion, valor: number): void {
    if (p.fija) return;

    this.actualizarUnaPerforacion(p.id, {
      separacionMicro: Math.max(0, Number(valor) || 0)
    });
  }

  cambiarOrientacion(p: Perforacion, orientacion: OrientacionCurva): void {
    if (p.fija) return;
    this.actualizarUnaPerforacion(p.id, { orientacion });
  }

  cambiarReferencia(
    p: Perforacion,
    referencia: Partial<Pick<
      Perforacion,
      'medirDesdeX' | 'medirDesdeY' | 'distanciaX' | 'distanciaY'
    >>
  ): void {
    if (p.fija) return;

    const cambios = { ...referencia };
    const actualizada = { ...p, ...cambios };

    actualizada.x = actualizada.medirDesdeX === 'Izquierda'
      ? Number(actualizada.distanciaX)
      : this.anchoBolsa - actualizada.ancho - Number(actualizada.distanciaX);

    actualizada.y = actualizada.medirDesdeY === 'Arriba'
      ? Number(actualizada.distanciaY)
      : this.largoBolsa - actualizada.alto - Number(actualizada.distanciaY);

    this.actualizarUnaPerforacion(p.id, {
      ...cambios,
      x: actualizada.x,
      y: actualizada.y
    });
  }

  eliminarPerforacion(id: number): void {
    const restantes = this.perforaciones.filter(p => p.id !== id);
    this.actualizarPerforaciones(restantes);

    if (this.perforacionSeleccionadaId === id) {
      this.perforacionSeleccionadaChange.emit(restantes[0]?.id ?? null);
    }
  }

  // VALIDACIONES

  validarPerforacion(p: Perforacion): void {
    const fuera =
      p.x < 0 ||
      p.y < 0 ||
      p.x + p.ancho > this.anchoBolsa ||
      p.y + p.alto > this.largoBolsa;

    if (fuera) {
      this.toastr.warning(
        'La perforación está fuera de los límites de la bolsa'
      );
    } else if (this.perforacionesEnConflicto.includes(p.id)) {
      this.toastr.warning(
        'La perforación toca o cruza otra perforación'
      );
    }
  }

  // PATRONES

  cambiarTipoPerforacion(tipo: string | null): void {
    this.tipoPerforacionChange.emit(tipo);
    this.perforadorPatronChange.emit(null);
  }

  seleccionarPerforadorPatron(id: number | null): void {
    this.perforadorPatronChange.emit(id);

    const perforador = this.perforadores.find(p => p.id === id);

    if (perforador) {
      this.anchoPerforacionPatronChange.emit(Number(perforador.ancho));
      this.altoPerforacionPatronChange.emit(Number(perforador.alto));
    }
  }

  editarPatron(patron: PatronPlano, indice: number): void {
    try {
      const config = JSON.parse(
        patron.configuracionJson
      ) as ConfiguracionPatronCircular & {
        perforadorId?: number;
        nombrePerforador?: string;
        tipoPerforacion?: Perforacion['tipo'];
        margenDerecho?: number;
        margenInferior?: number;
      };

      this.indicePatronEditandoChange.emit(indice);
      this.nombrePatronChange.emit(patron.nombre);

      this.modoDistribucionChange.emit(
        patron.modo as 'Todas' | 'Hibrido'
      );

      this.distribucionFilasChange.emit(config.distribucionFilas.join('-'));
      this.separacionHorizontalPatronChange.emit(Number(config.separacionHorizontal));
      this.separacionVerticalPatronChange.emit(Number(config.separacionVertical));
      this.anchoAreaPatronChange.emit(Number(config.anchoArea));
      this.altoAreaPatronChange.emit(Number(config.altoArea));
      this.posicionXPatronChange.emit(Number(config.posicionX));
      this.posicionYPatronChange.emit(Number(config.posicionY));
      this.anchoPerforacionPatronChange.emit(Number(config.anchoPerforacion));
      this.altoPerforacionPatronChange.emit(Number(config.altoPerforacion));
      this.margenDerechoPatronChange.emit(
        Number(config.margenDerecho ?? 0)
      );

      this.margenInferiorPatronChange.emit(
        Number(config.margenInferior ?? 0)
      );
      this.orientacionPatronChange.emit(config.orientacion ?? 'Abajo');

      // Recuperar perforador desde el catálogo
      const perforadorId = Number(config.perforadorId);

      const perforador = this.perforadores.find(
        p => Number(p.id) === perforadorId
      );

      const tipo = perforador?.tipo ?? config.tipoPerforacion ?? null;

      // Establecer primero el tipo
      this.tipoPerforacionChange.emit(tipo);

      // Después establecer el perforador
      this.perforadorPatronChange.emit(
        perforador ? perforador.id : perforadorId
      );

      // Cargar perforaciones del patrón
      const perforaciones = this.generarPerforacionesDePatrones();
      this.perforacionesPatronChange.emit(perforaciones);

      this.solicitarAbrirSeccion.emit('distribucion');

      this.toastr.info(
        `Editando el patrón: ${patron.nombre}`,
        'Editar patrón'
      );

      this.mostrarFormularioPatron = true;

    } catch (error) {
      console.error('Error al cargar el patrón:', error);
      this.toastr.error('No fue posible cargar la configuración del patrón.');
    }
  }

  eliminarPatron(indice: number): void {
    if (indice < 0 || indice >= this.patrones.length) return;

    const nombre = this.patrones[indice].nombre;

    const lista = this.patrones
      .filter((_, i) => i !== indice)
      .map((patron, i) => ({ ...patron, orden: i + 1 }));

    this.actualizarPatrones(lista);

    if (this.indicePatronEditando === indice) {
      this.indicePatronEditandoChange.emit(null);
    } else if (
      this.indicePatronEditando !== null &&
      this.indicePatronEditando > indice
    ) {
      this.indicePatronEditandoChange.emit(this.indicePatronEditando - 1);
    }

    const generadas = this.generarPerforacionesDePatrones(lista);
    this.perforacionesPatronChange.emit(generadas);

    this.toastr.success(
      `Se eliminó el patrón "${nombre}".`,
      'Patrón eliminado'
    );
  }

  private construirPatron(): PatronPlano | null {
    if (this.anchoBolsa <= 0 || this.largoBolsa <= 0) {
      this.toastr.warning('Primero debes configurar el ancho y largo de la bolsa.');
      return null;
    }

    const filas = this.distribucionFilas
      .split('-')
      .map(valor => Number(valor.trim()));

    if (
      filas.length === 0 ||
      filas.some(cantidad => !Number.isInteger(cantidad) || cantidad <= 0)
    ) {
      this.toastr.warning('Distribución inválida. Ejemplo: 2-1-2-1');
      return null;
    }

    if (
      this.anchoAreaPatron <= 0 ||
      this.altoAreaPatron <= 0 ||
      this.anchoPerforacionPatron <= 0 ||
      this.altoPerforacionPatron <= 0 ||
      this.separacionHorizontalPatron < 0 ||
      this.separacionVerticalPatron < 0
    ) {
      this.toastr.warning('Verifica las dimensiones y separaciones del patrón.');
      return null;
    }

    if (
      this.posicionXPatron < 0 ||
      this.posicionYPatron < 0 ||
      this.margenDerechoPatron < 0 ||
      this.margenInferiorPatron < 0 ||
      this.posicionXPatron + this.margenDerechoPatron >= this.anchoAreaPatron ||
      this.posicionYPatron + this.margenInferiorPatron >= this.altoAreaPatron
    ) {
      this.toastr.warning('Los márgenes no son válidos para las dimensiones de la bolsa.');
      return null;
    }

    const perforador = this.perforadorPatronSeleccionado;

    if (!perforador) {
      this.toastr.warning('Selecciona un perforador del catálogo.');
      return null;
    }

    const indice = this.indicePatronEditando;
    const existente = indice !== null ? this.patrones[indice] : null;

    const configuracion: ConfiguracionPatronCircular & {
      perforadorId: number;
      nombrePerforador: string;
      tipoPerforacion: Perforacion['tipo'];
      margenDerecho: number;
      margenInferior: number;
    } = {
      cantidadFilas: filas.length,
      distribucionFilas: filas,
      separacionHorizontal: this.separacionHorizontalPatron,
      separacionVertical: this.separacionVerticalPatron,
      anchoArea: this.anchoAreaPatron,
      altoArea: this.altoAreaPatron,
      posicionX: this.posicionXPatron,
      posicionY: this.posicionYPatron,
      anchoPerforacion: Number(perforador.ancho),
      altoPerforacion: Number(perforador.alto),
      orientacion: this.orientacionPatron,
      perforadorId: perforador.id,
      nombrePerforador: perforador.nombre,
      margenDerecho: this.margenDerechoPatron,
      margenInferior: this.margenInferiorPatron,
      tipoPerforacion: perforador.tipo as Perforacion['tipo']
    };

    return {
      id: existente?.id ?? null,
      nombre: this.nombrePatron.trim() || 'Distribución circular',
      tipo: 'Circular',
      modo: this.modoDistribucion,
      configuracionJson: JSON.stringify(configuracion),
      orden: existente?.orden ?? this.patrones.length + 1,
      activo: true
    };
  }

  generarVistaPreviaPatron(): void {
    const patron = this.construirPatron();

    if (!patron) return;

    const nuevos = [...this.patrones];

    if (this.indicePatronEditando !== null) {
      nuevos[this.indicePatronEditando] = patron;
    } else {
      nuevos.push(patron);
    }

    const generadas = this.generarPerforacionesDePatrones(nuevos);

    if (generadas.length === 0) {
      this.toastr.warning(
        'No se generaron perforaciones. Verifica la configuración.'
      );
      return;
    }

    this.perforacionesPatronChange.emit(generadas);
    this.vistaPreviaChange.emit(true);

    this.toastr.info(
      `Vista previa generada: ${generadas.length} perforaciones.`,
      'Vista previa'
    );
  }

  volverAlPlanoGuardado(): void {
    this.vistaPreviaChange.emit(false);
    this.toastr.info('Se muestran nuevamente las perforaciones guardadas.');
  }

  private generarPerforacionesDePatrones(
    patrones: PatronPlano[] = this.patrones
  ): Perforacion[] {
    const resultado: Perforacion[] = [];
    let contador = 0;

    patrones.forEach((patron, indice) => {

      if (patron.tipo !== 'Circular') return;

      try {
        const config = JSON.parse(
          patron.configuracionJson
        ) as ConfiguracionPatronCircular & {
          perforadorId?: number;
          nombrePerforador?: string;
          tipoPerforacion?: Perforacion['tipo'];
          margenDerecho?: number;
          margenInferior?: number;
        };

        if (!config || !Array.isArray(config.distribucionFilas)) return;
        if (config.distribucionFilas.length === 0) return;

        const anchoArea = Number(config.anchoArea);
        const altoArea = Number(config.altoArea);
        const ancho = Number(config.anchoPerforacion);
        const alto = Number(config.altoPerforacion);

        const sepH = Number(config.separacionHorizontal);
        const sepV = Number(config.separacionVertical);

        const margenIzquierdo = Number(config.posicionX);
        const margenSuperior = Number(config.posicionY);
        const margenDerecho = Number(config.margenDerecho ?? 0);
        const margenInferior = Number(config.margenInferior ?? 0);

        if (
          anchoArea <= 0 || altoArea <= 0 ||
          ancho <= 0 || alto <= 0 ||
          sepH < 0 || sepV < 0 ||
          margenIzquierdo < 0 || margenSuperior < 0 ||
          margenDerecho < 0 || margenInferior < 0 ||
          ![
            anchoArea, altoArea, ancho, alto,
            sepH, sepV, margenIzquierdo,
            margenSuperior, margenDerecho, margenInferior
          ].every(Number.isFinite)
        ) return;

        const anchoDisponible =
          anchoArea - margenIzquierdo - margenDerecho;

        const altoDisponible =
          altoArea - margenSuperior - margenInferior;

        if (anchoDisponible <= 0 || altoDisponible <= 0) return;

        // Validar las cantidades de perforaciones por fila.
        const cantidades = config.distribucionFilas.map(Number);

        if (
          cantidades.some(cantidad =>
            !Number.isInteger(cantidad) || cantidad <= 0
          )
        ) return;

        // Calcular la fila con mayor cantidad de perforaciones.
        const maximoPorFila = Math.max(...cantidades);

        // Ancho ocupado por la fila más larga.
        const anchoMaximo =
          ancho + (maximoPorFila - 1) * sepH;

        // Comprobar que la fila más larga cabe horizontalmente.
        if (anchoMaximo > anchoDisponible) {
          console.warn(
            `El patrón ${patron.nombre} supera el ancho disponible.`
          );
          return;
        }

        // Comprobar que todas las filas caben verticalmente.
        const ultimaFila = cantidades.length - 1;
        const altoNecesario = alto + ultimaFila * sepV;

        if (altoNecesario > altoDisponible) {
          console.warn(
            `El patrón ${patron.nombre} supera el área vertical disponible.`
          );
          return;
        }

        cantidades.forEach((total, fila) => {

          // Ancho ocupado por esta fila.
          const anchoFila = ancho + (total - 1) * sepH;

          // Centrar respecto a la fila más larga.
          const inicioX =
            margenIzquierdo + (anchoMaximo - anchoFila) / 2;

          const y = this.redondear(
            margenSuperior + fila * sepV
          );

          for (let i = 0; i < total; i++) {

            const x = this.redondear(
              inicioX + i * sepH
            );

            contador++;

            resultado.push({
              id: -((indice + 1) * 100000 + contador),
              perforadorId: config.perforadorId ?? null,
              nombre: config.nombrePerforador ?? patron.nombre,
              tipo: config.tipoPerforacion ?? 'Circular',
              x,
              y,
              medirDesdeX: 'Izquierda',
              distanciaX: x,
              medirDesdeY: 'Arriba',
              distanciaY: y,
              ancho,
              alto,
              separacionMicro: 0,
              fija: true,
              orientacion: (config.orientacion || 'Abajo') as OrientacionCurva
            });
          }
        });

      } catch (error) {
        console.error(
          `No se pudo reconstruir el patrón ${patron.nombre}:`,
          error
        );
      }
    });

    return resultado;
  }

  agregarPatron(): void {
    const patron = this.construirPatron();

    if (!patron) return;

    const estabaEditando = this.indicePatronEditando !== null;
    const nuevos = [...this.patrones];

    if (estabaEditando) {
      nuevos[this.indicePatronEditando!] = patron;
    } else {
      nuevos.push(patron);
    }

    const generadas = this.generarPerforacionesDePatrones(nuevos);

    if (generadas.length === 0) {
      this.toastr.warning('No se generaron perforaciones. Verifica la configuración.');
      return;
    }

    // Actualiza el estado temporal del editor.
    this.actualizarPatrones(nuevos);
    this.perforacionesPatronChange.emit(generadas);
    this.indicePatronEditandoChange.emit(null);

    this.toastr.success(
      estabaEditando
        ? 'El patrón se actualizó correctamente.'
        : 'El patrón se agregó correctamente.',
      'Distribución automática'
    );

    this.mostrarFormularioPatron = false;
  }

  nuevoPatron(): void {
    this.indicePatronEditandoChange.emit(null);

    this.nombrePatronChange.emit('Distribución circular');
    this.distribucionFilasChange.emit('2-1-2-1');

    this.tipoPerforacionChange.emit(null);
    this.perforadorPatronChange.emit(null);

    this.separacionHorizontalPatronChange.emit(20);
    this.separacionVerticalPatronChange.emit(20);

    this.posicionXPatronChange.emit(0);
    this.posicionYPatronChange.emit(0);

    this.margenDerechoPatronChange.emit(0);
    this.margenInferiorPatronChange.emit(0);

    this.orientacionPatronChange.emit('Abajo');

    this.mostrarFormularioPatron = true;
  }
}