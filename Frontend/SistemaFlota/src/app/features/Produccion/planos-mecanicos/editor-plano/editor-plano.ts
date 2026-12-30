import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy, ViewChild, ElementRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

import { PlanoMecanicoService } from '../../../../core/services/produccion/planos-mecanicos/plano-mecanico-service';

import { PlanoMecanico } from '../../../../core/models/produccion/planos-mecanicos/plano-mecanico.model';
import { CrearPlanoMecanico } from '../../../../core/models/produccion/planos-mecanicos/crear-plano-mecanico.model';
import { ActualizarPlanoMecanico } from '../../../../core/models/produccion/planos-mecanicos/actualizar-plano-mecanico.model';
import { ReferenciaInterpretada } from '../../../../core/models/produccion/planos-mecanicos/referencia-interpretada.model';
import { Perforador } from '../../../../core/models/produccion/planos-mecanicos/Perforadores/perforador.model';
import { PerforadorService } from '../../../../core/services/produccion/planos-mecanicos/Perforadores/perforador.service';
import { ReferenciaKasoft } from '../../../../core/models/produccion/planos-mecanicos/referencia-kasoft.model';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { CrearPerforador } from '../crear-perforador/crear-perforador';
import { ConfiguracionPatronCircular, PatronPlano } from '../../../../core/models/produccion/planos-mecanicos/plano-mecanico-patron.model';
import { VistaPreviaPlano } from './components/vista-previa-plano/vista-previa-plano';
import { InformacionBolsa } from './components/informacion-bolsa/informacion-bolsa';
import { ConfiguracionFuelles } from './components/configuracion-fuelles/configuracion-fuelles';

import { OrientacionCurva } from '../../../../core/models/produccion/planos-mecanicos/Perforadores/perforacion.model';
import { BordeY, TipoAsa, TipoCinta } from '../../../../core/models/produccion/planos-mecanicos/configuracion-fuelles.model';
import { ClientesAsociados } from './components/clientes-asociados/clientes-asociados';
import { ConfiguracionPerforaciones } from './components/configuracion-perforaciones/configuracion-perforaciones';

export type BordeX = 'Izquierda' | 'Derecha';

export type EstadoDiseno = 'Borrador' | 'Liberado';

interface Perforacion {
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
  selector: 'app-editor-plano',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatDialogModule,
    VistaPreviaPlano,
    InformacionBolsa,
    ConfiguracionFuelles,
    ClientesAsociados,
    ConfiguracionPerforaciones
  ],
  templateUrl: './editor-plano.html',
  styleUrl: './editor-plano.scss',
})
export class EditorPlano implements OnInit, OnDestroy {

  // IDENTIFICACIÓN Y MODO

  planoId: number | null = null;
  esEdicion = false;

  // CONTROL DEL FLUJO PROGRESIVO Y DEL ACORDEÓN
  seccionActiva: string | null = null;

  get puedeConfigurar(): boolean {
    return this.esEdicion || this.referenciaConsultada;
  }

  abrirSeccion(seccion: string): void {
    if (!this.puedeConfigurar) return;
    this.seccionActiva = seccion;
  }

  finalizarSeccion(): void {
    this.seccionActiva = null;
  }

  seccionAbierta(seccion: string): boolean {
    return this.seccionActiva === seccion;
  }

  cargando = false;
  guardando = false;

  patrones: PatronPlano[] = [];

  indicePatronEditando: number | null = null;

  estado: EstadoDiseno = 'Borrador';

  // CONSULTA DE REFERENCIA

  consultandoReferencia = false;
  referenciaConsultada = false;

  private ultimaReferenciaConsultada = '';

  referenciaInterpretada: ReferenciaInterpretada | null = null;

  // AUTOCOMPLETADO DE REFERENCIAS KASOFT

  referenciasSugeridas: ReferenciaKasoft[] = [];

  mostrarSugerencias = false;
  buscandoReferencias = false;

  private temporizadorBusqueda: ReturnType<typeof setTimeout> | null = null;
  private numeroBusqueda = 0;

  // DATOS GENERALES

  referencia = '';
  descripcion = '';
  unidad: 'CM' | 'MM' = 'MM';

  // MEDIDAS EN MM

  anchoBolsa = 0;
  largoBolsa = 0;

  // CARACTERÍSTICAS

  fuelleLateral = 0;
  fuelleFondo = 0;
  fuelleSuperior = 0;

  gancho: 'Sin gancho' | OrientacionCurva = 'Sin gancho';

  orientacionGancho:
    | 'Derecha'
    | 'Izquierda'
    | 'Arriba'
    | 'Abajo' = 'Derecha';

  asa: TipoAsa = 'Sin asa';
  distanciaAsaBorde = 0;

  cinta: TipoCinta = 'Sin cinta';

  ubicacionCinta: BordeY = 'Abajo';
  anchoCinta = 0;
  distanciaCinta = 0;

  clientes: string[] = [];
  nuevoCliente = '';

  observacion = '';

  // IMAGEN DEL ARTE

  mostrarArte = false;
  transparenciaArte = 40;
  arteNombre = '';
  arteUrl: string | null = null;

  // CATÁLOGO GLOBAL DE PERFORADORES

  perforadores: Perforador[] = [];

  perforadorSeleccionadoId: number | null = null;

  // PERFORADOR SELECCIONADO PARA EL PATRÓN
  perforadorPatronId: number | null = null;

  tipoPerforacionSeleccionado: string | null = null;

  tiposPerforacion: string[] = [];

  cargandoPerforadores = false;

  // PERFORACIONES MANUALES DEL PLANO

  perforaciones: Perforacion[] = [];

  // PERFORACIONES AUTOMÁTICAMENTE

  perforacionesPatron: Perforacion[] = [];

  perforacionSeleccionadaId: number | null = null;

  private arrastrandoId: number | null = null;

  modoDistribucion: 'Todas' | 'Hibrido' = 'Todas';

  // Configuración del patrón circular
  nombrePatron: string = 'Distribución circular';

  distribucionFilas: string = '2-1-2-1';

  separacionHorizontalPatron: number = 20;
  separacionVerticalPatron: number = 20;

  anchoAreaPatron: number = 100;
  altoAreaPatron: number = 100;

  margenDerechoPatron = 0;
  margenInferiorPatron = 0;

  posicionXPatron: number = 0;
  posicionYPatron: number = 0;

  anchoPerforacionPatron: number = 12;
  altoPerforacionPatron: number = 12;

  orientacionPatron: string = 'Abajo';

  vistaPreviaPatrones = false;
  // Para clientes
  palabraClave = '';


  @ViewChild('bolsaLienzo')
  bolsaLienzo!: ElementRef<HTMLElement>;

  constructor(
    private router: Router,
    private route: ActivatedRoute,
    private toastr: ToastrService,
    private planoService: PlanoMecanicoService,
    private perforadorService: PerforadorService,
    private dialog: MatDialog
  ) { }

  // INICIALIZACIÓN

  ngOnInit(): void {
    this.cargarPerforadores();

    const id = this.route.snapshot.paramMap.get('id');

    if (id && id !== 'nuevo') {
      const idNumerico = Number(id);

      if (!Number.isInteger(idNumerico) || idNumerico <= 0) {
        this.toastr.error('Identificador de plano inválido');
        this.cancelar();
        return;
      }

      this.planoId = idNumerico;
      this.esEdicion = true;

      this.cargarPlano(idNumerico);
    }
  }

  ngOnDestroy(): void {

    if (this.arteUrl) {
      URL.revokeObjectURL(this.arteUrl);
    }

    if (this.temporizadorBusqueda) {
      clearTimeout(this.temporizadorBusqueda);
    }

    this.numeroBusqueda++;
  }

  // CARGAR PLANO PARA EDICIÓN

  cargarPlano(id: number): void {
    this.seccionActiva = null;
    this.cargando = true;

    this.planoService.obtenerPorId(id).subscribe({
      next: (plano: PlanoMecanico) => {
        this.cargarDatosPlano(plano);
        this.cargando = false;
      },
      error: (error) => {
        console.error('Error al consultar el plano:', error);

        this.toastr.error('No fue posible cargar el plano');

        this.cargando = false;
        this.cancelar();
      }
    });
  }

  cambiarUnidad(valor: 'CM' | 'MM'): void {
    this.unidad = valor;
  }

  // CONSULTAR REFERENCIA EN KASOFT

  consultarReferencia(): void {
    const referenciaActual = this.referencia.trim();

    if (!referenciaActual) {
      this.referenciaConsultada = false;
      this.referenciaInterpretada = null;
      return;
    }

    if (
      referenciaActual.toUpperCase() ===
      this.ultimaReferenciaConsultada.toUpperCase()
    ) {
      return;
    }

    if (this.consultandoReferencia) return;

    this.consultandoReferencia = true;
    this.referenciaConsultada = false;

    this.planoService.obtenerPorReferencia(referenciaActual).subscribe({
      next: (respuesta: ReferenciaInterpretada) => {
        const orden = respuesta.orden;
        const decodificada = respuesta.referenciaDecodificada;
        const interpretada = respuesta.descripcionInterpretada;

        this.referenciaInterpretada = respuesta;

        // INFORMACIÓN GENERAL

        this.referencia = orden.refer ?? referenciaActual;
        this.descripcion = orden.descrip ?? '';

        // MEDIDAS

        // MEDIDAS

        this.unidad = 'MM';

        this.anchoBolsa = Number(decodificada.ancho ?? 0) * 10;
        this.largoBolsa = Number(decodificada.largo ?? 0) * 10;

        // FUELLES

        this.fuelleLateral = Number(interpretada.fuelleLateral ?? 0);
        this.fuelleFondo = Number(interpretada.fuelleFondo ?? 0);
        this.fuelleSuperior = Number(interpretada.fuelleSuperior ?? 0);

        // GANCHO

        if (interpretada.troquel === 1) {
          this.gancho = 'Abajo';
        } else {
          this.gancho = 'Sin gancho';
        }

        this.orientacionGancho = 'Derecha';

        // ASA

        if (interpretada.troquel === 2) {
          this.asa = 'Óvalo';
        } else {
          this.asa = 'Sin asa';
        }

        this.distanciaAsaBorde = 0;

        // CINTA

        if (interpretada.cintaSeguridad) {
          this.cinta = 'Seguridad';
        } else if (interpretada.cintaPegaDespega) {
          this.cinta = 'Pega y despega';
        } else {
          this.cinta = 'Sin cinta';
        }

        this.ubicacionCinta = 'Abajo';
        this.anchoCinta = 0;
        this.distanciaCinta = 0;

        // CLIENTE

        const nombreCliente = orden.nombrecliente?.trim();

        if (
          nombreCliente &&
          !this.clientes.some(
            cliente =>
              cliente.toLowerCase() === nombreCliente.toLowerCase()
          )
        ) {
          this.clientes.push(nombreCliente);
        }

        // LIMPIAR PERFORACIONES DEL DISEÑO.
        // NO MODIFICAR EL CATÁLOGO GLOBAL.

        this.perforaciones = [];
        this.perforacionSeleccionadaId = null;

        // FINALIZAR CONSULTA

        this.ultimaReferenciaConsultada = referenciaActual;

        this.referenciaConsultada = true;
        this.consultandoReferencia = false;

        // Al validar la referencia, abrir primero los datos de la bolsa.
        this.abrirSeccion('bolsa');

        this.toastr.success(
          'Se cargaron los datos disponibles de Kasoft.',
          'Referencia consultada'
        );
      },

      error: (error) => {
        console.error('Error al consultar referencia:', error);

        this.consultandoReferencia = false;
        this.referenciaConsultada = false;
        this.referenciaInterpretada = null;
        this.ultimaReferenciaConsultada = '';

        if (error.status === 404) {
          this.toastr.warning(
            'No se encontró una orden de producción con esa referencia.',
            'Referencia no encontrada'
          );
        } else {
          this.toastr.error(
            'No fue posible consultar la referencia.',
            'Error'
          );
        }
      }
    });
  }

  cambioReferencia(): void {
    this.referenciaConsultada = false;
    this.seccionActiva = null;

    this.descripcion = '';
  }

  alternarSeccion(seccion: string): void {
    if (!this.puedeConfigurar) {
      return;
    }

    this.seccionActiva =
      this.seccionActiva === seccion ? null : seccion;
  }

  // BUSCAR REFERENCIAS KASOFT PARA AUTOCOMPLETADO
  buscarReferencias(prefijo: string): void {

    if (this.temporizadorBusqueda) {
      clearTimeout(this.temporizadorBusqueda);
      this.temporizadorBusqueda = null;
    }

    const texto = (prefijo ?? '').trim();

    // Buscar desde la primera letra.
    if (texto.length < 1) {
      this.referenciasSugeridas = [];
      this.mostrarSugerencias = false;
      this.buscandoReferencias = false;
      this.numeroBusqueda++;
      return;
    }

    this.mostrarSugerencias = true;
    this.buscandoReferencias = true;

    const numeroActual = ++this.numeroBusqueda;

    this.temporizadorBusqueda = setTimeout(() => {
      this.planoService.buscarReferencias(texto).subscribe({
        next: (respuesta) => {
          if (numeroActual !== this.numeroBusqueda) return;

          this.referenciasSugeridas = respuesta ?? [];
          this.buscandoReferencias = false;
          this.mostrarSugerencias = true;
        },
        error: (error) => {
          if (numeroActual !== this.numeroBusqueda) return;

          console.error('Error al buscar referencias:', error);
          this.referenciasSugeridas = [];
          this.buscandoReferencias = false;
        }
      });
    }, 300);
  }

  // SELECCIONAR REFERENCIA DE KASOFT
  seleccionarReferencia(referencia: ReferenciaKasoft): void {

    this.referencia = referencia.codigo;

    this.mostrarSugerencias = false;
    this.referenciasSugeridas = [];

    if (this.temporizadorBusqueda) {
      clearTimeout(this.temporizadorBusqueda);
    }

    this.numeroBusqueda++;

    this.consultarReferencia();
  }

  // CERRAR SUGERENCIAS
  cerrarSugerencias(): void {

    setTimeout(() => {
      this.mostrarSugerencias = false;
    }, 150);

  }

  editarPatron(patron: PatronPlano, indice: number): void {

    try {

      const config = JSON.parse(
        patron.configuracionJson
      ) as ConfiguracionPatronCircular & {
        perforadorId?: number;
        nombrePerforador?: string;
        tipoPerforacion?: Perforacion['tipo'];
      };

      this.indicePatronEditando = indice;

      // DATOS GENERALES
      this.nombrePatron = patron.nombre;
      this.modoDistribucion = patron.modo as typeof this.modoDistribucion;

      // DISTRIBUCIÓN
      this.distribucionFilas =
        config.distribucionFilas.join('-');

      // SEPARACIONES
      this.separacionHorizontalPatron =
        Number(config.separacionHorizontal);

      this.separacionVerticalPatron =
        Number(config.separacionVertical);

      // ÁREA
      this.anchoAreaPatron = Number(config.anchoArea);
      this.altoAreaPatron = Number(config.altoArea);

      this.posicionXPatron = Number(config.posicionX);
      this.posicionYPatron = Number(config.posicionY);

      // PERFORACIÓN
      this.anchoPerforacionPatron =
        Number(config.anchoPerforacion);

      this.altoPerforacionPatron =
        Number(config.altoPerforacion);

      this.orientacionPatron =
        config.orientacion ?? 'Abajo';

      // PERFORADOR
      this.perforadorPatronId =
        config.perforadorId ?? null;

      const perforador = this.perforadorPatronSeleccionado;

      this.tipoPerforacionSeleccionado =
        config.tipoPerforacion ?? perforador?.tipo ?? null;

      // Abrir la sección de distribución.
      this.abrirSeccion('distribucion');

      this.toastr.info(
        `Editando el patrón: ${patron.nombre}`,
        'Editar patrón'
      );

    } catch (error) {

      console.error('Error al cargar el patrón:', error);

      this.toastr.error(
        'No fue posible cargar la configuración del patrón.'
      );

    }
  }

  eliminarPatron(indice: number): void {

    if (indice < 0 || indice >= this.patrones.length) {
      return;
    }

    const nombre = this.patrones[indice].nombre;

    this.patrones = this.patrones.filter(
      (_, i) => i !== indice
    );

    // Actualizar el orden de los patrones.
    this.patrones = this.patrones.map((patron, i) => ({
      ...patron,
      orden: i + 1
    }));

    // Si se estaba editando el patrón eliminado,
    // cancelar la edición.
    if (this.indicePatronEditando === indice) {
      this.indicePatronEditando = null;
    } else if (
      this.indicePatronEditando !== null &&
      this.indicePatronEditando > indice
    ) {
      this.indicePatronEditando--;
    }

    // Reconstruir las perforaciones automáticas.
    this.generarPerforacionesDePatrones();

    this.toastr.success(
      `Se eliminó el patrón "${nombre}".`,
      'Patrón eliminado'
    );
  }

  // CARGAR CATÁLOGO GLOBAL

  cargarPerforadores(): void {
    this.cargandoPerforadores = true;

    this.perforadorService.obtener().subscribe({
      next: (respuesta) => {
        this.perforadores = respuesta ?? [];

        this.actualizarTiposPerforacion();

        if (
          !this.perforadores.some(
            p => p.id === this.perforadorSeleccionadoId
          )
        ) {
          this.perforadorSeleccionadoId =
            this.perforadores[0]?.id ?? null;
        }

        // Sincronizar el tipo del patrón si ya existe un perforador.
        const perforadorPatron = this.perforadorPatronSeleccionado;

        if (perforadorPatron) {
          this.tipoPerforacionSeleccionado = perforadorPatron.tipo;
        }

        this.cargandoPerforadores = false;
      },

      error: (error) => {
        console.error('Error al cargar perforadores:', error);

        this.toastr.error(
          'No fue posible cargar el catálogo de perforadores'
        );

        this.cargandoPerforadores = false;
      }
    });
  }

  get perforadoresDelTipo(): Perforador[] {
    if (!this.tipoPerforacionSeleccionado) {
      return [];
    }

    return this.perforadores.filter(
      p => p.tipo === this.tipoPerforacionSeleccionado
    );
  }

  cambiarTipoPerforacion(tipo: string | null): void {
    this.tipoPerforacionSeleccionado = tipo;
    this.perforadorPatronId = null;

    this.anchoPerforacionPatron = 0;
    this.altoPerforacionPatron = 0;
  }

  seleccionarPerforadorPatron(id: number | null): void {
    this.perforadorPatronId = id;

    const perforador = this.perforadorPatronSeleccionado;

    if (!perforador) {
      this.anchoPerforacionPatron = 0;
      this.altoPerforacionPatron = 0;
      return;
    }

    this.anchoPerforacionPatron = Number(perforador.ancho);
    this.altoPerforacionPatron = Number(perforador.alto);
  }

  // CARGAR DATOS DEL PLANO

  private cargarDatosPlano(plano: PlanoMecanico): void {
    this.referencia = plano.referencia ?? '';
    this.observacion = plano.observaciones ?? '';
    this.palabraClave = plano.palabraClave ?? '';

    this.estado = plano.estado as EstadoDiseno;

    this.clientes = (plano.clientes ?? [])
      .filter(c => c.activo)
      .map(c => c.cliente);

    const detalle = plano.detalle;

    if (!detalle) {
      this.descripcion = '';

      this.anchoBolsa = 0;
      this.largoBolsa = 0;

      this.fuelleLateral = 0;
      this.fuelleFondo = 0;
      this.fuelleSuperior = 0;

      this.perforaciones = [];
      this.perforacionSeleccionadaId = null;

      this.patrones = [];
      this.perforacionesPatron = [];

      return;
    }

    // CARGAR CONFIGURACIONES DE PATRONES

    this.patrones = (detalle.patrones ?? [])
      .filter(p => p.activo)
      .sort((a, b) => a.orden - b.orden);

    this.descripcion = detalle.descripcion ?? '';

    this.anchoBolsa = Number(detalle.anchoBolsa ?? 0);
    this.largoBolsa = Number(detalle.largoBolsa ?? 0);
    this.fuelleLateral = Number(detalle.fuelleLateral ?? 0);
    this.fuelleFondo = Number(detalle.fuelleFondo ?? 0);
    this.fuelleSuperior = Number(detalle.fuelleSuperior ?? 0);

    this.gancho = detalle.gancho as typeof this.gancho;

    this.orientacionGancho =
      detalle.orientacionGancho as typeof this.orientacionGancho;

    this.asa = detalle.asa as TipoAsa;

    this.distanciaAsaBorde =
      Number(detalle.distanciaAsaBorde ?? 0);

    this.cinta = detalle.cinta as typeof this.cinta;

    this.ubicacionCinta = detalle.ubicacionCinta as BordeY;

    this.anchoCinta = Number(detalle.anchoCinta ?? 0);

    this.distanciaCinta = Number(detalle.distanciaCinta ?? 0);

    // CARGAR SNAPSHOTS DE LAS PERFORACIONES HISTÓRICAS

    this.perforaciones = (detalle.perforaciones ?? []).map((p, index) => ({
      id: p.id ?? index + 1,

      perforadorId: p.perforadorId ?? null,

      nombre: p.nombre,

      tipo: p.tipo as Perforacion['tipo'],

      x: Number(p.x),
      y: Number(p.y),

      medirDesdeX: p.medirDesdeX as BordeX,
      distanciaX: Number(p.distanciaX),

      medirDesdeY: p.medirDesdeY as BordeY,
      distanciaY: Number(p.distanciaY),

      ancho: Number(p.ancho),
      alto: Number(p.alto),

      separacionMicro: Number(p.separacionMicro ?? 0),

      fija: p.fija ?? false,

      orientacion: p.orientacion as OrientacionCurva
    }));

    this.perforacionSeleccionadaId =
      this.perforaciones[0]?.id ?? null;

    // NO RECONSTRUIR NI REEMPLAZAR EL CATÁLOGO GLOBAL.

    this.perforaciones.forEach(p =>
      this.sincronizarReferenciasDesdeXY(p)
    );
    this.generarPerforacionesDePatrones();
  }

  private generarPerforacionesDePatrones(): void {
    this.perforacionesPatron = [];

    let contador = 0;

    this.patrones.forEach((patron, indicePatron) => {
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

        if (
          !config ||
          !Array.isArray(config.distribucionFilas) ||
          config.distribucionFilas.length === 0
        ) {
          return;
        }

        // Dimensiones reales de la bolsa (milímetros).
        const anchoBolsa = Number(this.anchoBolsa);
        const largoBolsa = Number(this.largoBolsa);

        // Dimensiones de cada perforación.
        const anchoPerforacion = Number(config.anchoPerforacion);
        const altoPerforacion = Number(config.altoPerforacion);

        // Separaciones entre perforaciones.
        const separacionHorizontal = Number(config.separacionHorizontal);
        const separacionVertical = Number(config.separacionVertical);

        // Márgenes.
        const margenIzquierdo = Number(config.posicionX ?? 0);
        const margenSuperior = Number(config.posicionY ?? 0);
        const margenDerecho = Number(config.margenDerecho ?? 0);
        const margenInferior = Number(config.margenInferior ?? 0);

        // Área disponible dentro de la bolsa.
        const anchoDisponible =
          anchoBolsa - margenIzquierdo - margenDerecho;

        const altoDisponible =
          largoBolsa - margenSuperior - margenInferior;

        // Validar dimensiones y separaciones.
        if (
          !Number.isFinite(anchoBolsa) ||
          !Number.isFinite(largoBolsa) ||
          !Number.isFinite(anchoPerforacion) ||
          !Number.isFinite(altoPerforacion) ||
          !Number.isFinite(separacionHorizontal) ||
          !Number.isFinite(separacionVertical) ||
          !Number.isFinite(margenIzquierdo) ||
          !Number.isFinite(margenSuperior) ||
          !Number.isFinite(margenDerecho) ||
          !Number.isFinite(margenInferior) ||
          anchoBolsa <= 0 ||
          largoBolsa <= 0 ||
          anchoPerforacion <= 0 ||
          altoPerforacion <= 0 ||
          separacionHorizontal < 0 ||
          separacionVertical < 0 ||
          margenIzquierdo < 0 ||
          margenSuperior < 0 ||
          margenDerecho < 0 ||
          margenInferior < 0 ||
          anchoDisponible <= 0 ||
          altoDisponible <= 0
        ) {
          console.warn(
            `Configuración inválida del patrón: ${patron.nombre}`
          );
          return;
        }

        // Preparar las coordenadas sin modificar todavía las perforaciones.
        const perforacionesTemporales: Perforacion[] = [];

        let patronValido = true;

        config.distribucionFilas.forEach((cantidad, indiceFila) => {
          if (!patronValido) return;

          const cantidadPerforaciones = Number(cantidad);

          if (
            !Number.isInteger(cantidadPerforaciones) ||
            cantidadPerforaciones <= 0
          ) {
            patronValido = false;
            return;
          }

          // Calcular el ancho total que ocupa esta fila.
          const anchoFila =
            anchoPerforacion +
            (cantidadPerforaciones - 1) * separacionHorizontal;

          // Calcular la altura ocupada por esta fila.
          const altoFila = altoPerforacion;

          // Comprobar que la fila cabe horizontalmente.
          if (anchoFila > anchoDisponible) {
            patronValido = false;
            return;
          }

          // Centrar horizontalmente cada fila en el área disponible.
          const inicioX = margenIzquierdo;

          // Posicionar cada fila desde el margen superior.
          const y =
            margenSuperior +
            indiceFila * separacionVertical;

          // Comprobar que la fila cabe verticalmente.
          if (y + altoFila > largoBolsa - margenInferior) {
            patronValido = false;
            return;
          }

          for (let i = 0; i < cantidadPerforaciones; i++) {
            const x = this.redondear(
              inicioX + i * separacionHorizontal
            );

            const yFinal = this.redondear(y);

            // Validación adicional de límites.
            if (
              x < margenIzquierdo ||
              yFinal < margenSuperior ||
              x + anchoPerforacion > anchoBolsa - margenDerecho ||
              yFinal + altoPerforacion > largoBolsa - margenInferior
            ) {
              patronValido = false;
              return;
            }

            const perforacion: Perforacion = {
              id: -(
                (indicePatron + 1) * 100000 +
                contador +
                perforacionesTemporales.length +
                1
              ),

              perforadorId: config.perforadorId ?? null,

              nombre: config.nombrePerforador ?? patron.nombre,

              tipo: config.tipoPerforacion ?? 'Circular',

              x,
              y: yFinal,

              medirDesdeX: 'Izquierda',
              distanciaX: x,

              medirDesdeY: 'Arriba',
              distanciaY: yFinal,

              ancho: anchoPerforacion,
              alto: altoPerforacion,

              separacionMicro: 0,

              fija: true,

              orientacion:
                (config.orientacion || 'Abajo') as OrientacionCurva
            };

            perforacionesTemporales.push(perforacion);
          }
        });

        // Solo agregar el patrón completo si todas las filas son válidas.
        if (!patronValido) {
          console.warn(
            `El patrón "${patron.nombre}" no cabe dentro de las dimensiones de la bolsa.`
          );
          return;
        }

        contador += perforacionesTemporales.length;

        this.perforacionesPatron.push(...perforacionesTemporales);

      } catch (error) {
        console.error(
          `No se pudo reconstruir el patrón ${patron.nombre}:`,
          error
        );
      }
    });
  }

  generarVistaPreviaPatron(): void {

    // 1. Validar dimensiones de la bolsa.
    if (this.anchoBolsa <= 0 || this.largoBolsa <= 0) {
      this.toastr.warning(
        'Primero debes configurar el ancho y largo de la bolsa.'
      );
      return;
    }

    // 2. Obtener distribución de filas.
    const filas = this.distribucionFilas
      .split('-')
      .map(valor => Number(valor.trim()));

    if (
      filas.length === 0 ||
      filas.some(cantidad =>
        !Number.isInteger(cantidad) || cantidad <= 0
      )
    ) {
      this.toastr.warning(
        'Distribución inválida. Ejemplo: 2-1-2-1'
      );
      return;
    }

    // 3. Obtener perforador seleccionado.
    const perforador = this.perforadorPatronSeleccionado;

    if (!perforador) {
      this.toastr.warning(
        'Selecciona un perforador del catálogo.'
      );
      return;
    }

    // 4. Actualizar dimensiones según el perforador.
    const anchoPerforacion = Number(perforador.ancho);
    const altoPerforacion = Number(perforador.alto);

    this.anchoPerforacionPatron = anchoPerforacion;
    this.altoPerforacionPatron = altoPerforacion;

    // 5. Obtener separaciones y márgenes.
    const separacionHorizontal = Number(
      this.separacionHorizontalPatron
    );

    const separacionVertical = Number(
      this.separacionVerticalPatron
    );

    const margenIzquierdo = Number(this.posicionXPatron);
    const margenSuperior = Number(this.posicionYPatron);
    const margenDerecho = Number(this.margenDerechoPatron);
    const margenInferior = Number(this.margenInferiorPatron);

    // 6. Calcular área disponible.
    const anchoDisponible =
      this.anchoBolsa - margenIzquierdo - margenDerecho;

    const altoDisponible =
      this.largoBolsa - margenSuperior - margenInferior;

    // 7. Validar valores.
    if (
      !Number.isFinite(anchoPerforacion) ||
      !Number.isFinite(altoPerforacion) ||
      !Number.isFinite(separacionHorizontal) ||
      !Number.isFinite(separacionVertical) ||
      !Number.isFinite(margenIzquierdo) ||
      !Number.isFinite(margenSuperior) ||
      !Number.isFinite(margenDerecho) ||
      !Number.isFinite(margenInferior) ||
      anchoPerforacion <= 0 ||
      altoPerforacion <= 0 ||
      separacionHorizontal < 0 ||
      separacionVertical < 0 ||
      margenIzquierdo < 0 ||
      margenSuperior < 0 ||
      margenDerecho < 0 ||
      margenInferior < 0 ||
      anchoDisponible <= 0 ||
      altoDisponible <= 0
    ) {
      this.toastr.warning(
        'Verifica las dimensiones, separaciones y márgenes del patrón.'
      );
      return;
    }

    const altoOcupado =
      altoPerforacion +
      (filas.length - 1) * separacionVertical;

    if (altoOcupado > altoDisponible) {
      this.toastr.warning(
        'El patrón supera el largo disponible de la bolsa.'
      );
      return;
    }

    // 8. Validar que todas las filas quepan dentro de la bolsa.
    for (let indiceFila = 0; indiceFila < filas.length; indiceFila++) {

      const cantidadPerforaciones = filas[indiceFila];

      const anchoFila =
        anchoPerforacion +
        (cantidadPerforaciones - 1) * separacionHorizontal;

      if (anchoFila > anchoDisponible) {
        this.toastr.warning(
          `La fila ${indiceFila + 1} supera el ancho disponible de la bolsa.`
        );
        return;
      }
    }

    // 9. Construir configuración del patrón.
    const configuracion: ConfiguracionPatronCircular & {
      perforadorId: number;
      nombrePerforador: string;
      tipoPerforacion: Perforacion['tipo'];
      margenDerecho: number;
      margenInferior: number;
    } = {

      cantidadFilas: filas.length,
      distribucionFilas: filas,

      separacionHorizontal,
      separacionVertical,

      // Se conservan estos campos por compatibilidad.
      anchoArea: this.anchoBolsa,
      altoArea: this.largoBolsa,

      posicionX: margenIzquierdo,
      posicionY: margenSuperior,

      margenDerecho,
      margenInferior,

      anchoPerforacion,
      altoPerforacion,

      orientacion: this.orientacionPatron,

      perforadorId: perforador.id,
      nombrePerforador: perforador.nombre,
      tipoPerforacion: perforador.tipo as Perforacion['tipo']
    };

    // 10. Crear patrón temporal.
    const patronTemporal: PatronPlano = {
      id: this.indicePatronEditando !== null
        ? this.patrones[this.indicePatronEditando]?.id ?? null
        : null,

      nombre: this.nombrePatron.trim() || 'Distribución circular',
      tipo: 'Circular',
      modo: this.modoDistribucion,

      configuracionJson: JSON.stringify(configuracion),

      orden: this.indicePatronEditando !== null
        ? this.patrones[this.indicePatronEditando]?.orden ?? this.patrones.length + 1
        : this.patrones.length + 1,

      activo: true
    };

    // 11. Conservar estado anterior.
    const patronesAnteriores = [...this.patrones];

    if (this.indicePatronEditando !== null) {

      this.patrones = [...this.patrones];

      this.patrones[this.indicePatronEditando] = patronTemporal;

    } else {

      this.patrones = [...this.patrones, patronTemporal];

    }

    // 12. Generar perforaciones.
    this.generarPerforacionesDePatrones();

    // 13. Comprobar resultado.
    if (this.perforacionesPatron.length === 0) {

      this.patrones = patronesAnteriores;

      this.generarPerforacionesDePatrones();

      this.toastr.warning(
        'No se generaron perforaciones. Verifica la configuración.'
      );

      return;
    }

    // 14. Finalizar.
    const estabaEditando = this.indicePatronEditando !== null;

    this.indicePatronEditando = null;

    this.toastr.success(
      estabaEditando
        ? 'El patrón se actualizó correctamente.'
        : `Se generaron ${this.perforacionesPatron.length} perforaciones.`,
      estabaEditando ? 'Patrón actualizado' : 'Vista previa generada'
    );
  }

  // CÁLCULOS Y PROPIEDADES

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

  get perforacionSeleccionada(): Perforacion | undefined {
    return this.perforaciones.find(
      p => p.id === this.perforacionSeleccionadaId
    );
  }

  get perforacionesParaGuardar(): Perforacion[] {
    return [
      ...this.perforaciones,
      ...this.perforacionesPatron
    ];
  }

  get perforacionFueraDeBolsa(): number[] {
    return this.perforacionesParaGuardar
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
    const perforaciones = this.perforacionesParaGuardar;

    for (let i = 0; i < perforaciones.length; i++) {
      for (let j = i + 1; j < perforaciones.length; j++) {
        const a = perforaciones[i];
        const b = perforaciones[j];

        const solapaX =
          a.x <= b.x + b.ancho &&
          a.x + a.ancho >= b.x;

        const solapaY =
          a.y <= b.y + b.alto &&
          a.y + a.alto >= b.y;

        if (solapaX && solapaY) {
          conflictos.add(a.id);
          conflictos.add(b.id);
        }
      }
    }

    return Array.from(conflictos);
  }

  get hayAdvertencias(): boolean {
    return (
      this.perforacionFueraDeBolsa.length > 0 ||
      this.perforacionesEnConflicto.length > 0
    );
  }

  getEtiquetaPerforacion(p: Perforacion): string {
    if (p.tipo === 'Circular') {
      return `${p.id} · Ø${p.ancho}`;
    }

    if (p.tipo === 'Media luna') {
      return `${p.id} · ½ Ø${p.ancho}`;
    }

    return `${p.id} · Micro ${p.ancho}×${p.alto}`;
  }

  get etiquetaTipoSeleccionado(): string {
    const p = this.perforacionSeleccionada;

    return p ? this.getEtiquetaPerforacion(p) : '';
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

        const dxBorde = Math.max(
          0,
          otra.x - (p.x + p.ancho),
          p.x - (otra.x + otra.ancho)
        );

        const dyBorde = Math.max(
          0,
          otra.y - (p.y + p.alto),
          p.y - (otra.y + otra.alto)
        );

        return {
          etiqueta: `Perforación ${otra.id}`,
          horizontal,
          vertical,
          entreBordes: this.redondear(
            Math.hypot(dxBorde, dyBorde)
          )
        };
      });
  }

  get notasAntesDeMontar(): string[] {
    const notas: string[] = [];

    if (this.gancho !== 'Sin gancho') {
      notas.push(
        `Gancho: ${this.gancho.toLowerCase()}, con la curva hacia ${this.orientacionGancho.toLowerCase()}.`
      );
    }

    if (this.asa !== 'Sin asa') {
      notas.push(
        `Manija / asa: ${this.asa}, a ${this.distanciaAsaBorde} mm del borde superior.`
      );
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

  // ADMINISTRACIÓN DEL CATÁLOGO DE PERFORADORES

  seleccionarPerforador(id: number): void {
    this.perforadorSeleccionadoId = id;

    const perforador = this.perforadorSeleccionado;

    if (!perforador) {
      this.toastr.warning('No se encontró el perforador seleccionado');
      return;
    }

    if (this.anchoBolsa <= 0 || this.largoBolsa <= 0) {
      this.toastr.warning('Primero configure las dimensiones de la bolsa');
      return;
    }

    // Ubicar inicialmente en el centro de la bolsa
    const x = this.redondear(
      Math.max(0, (this.anchoBolsa - perforador.ancho) / 2)
    );

    const y = this.redondear(
      Math.max(0, (this.largoBolsa - perforador.alto) / 2)
    );

    const nueva: Perforacion = {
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

    this.perforaciones.push(nueva);
    this.perforacionSeleccionadaId = nueva.id;

    this.validarPerforacion(nueva);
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

      this.perforadores = [...this.perforadores, nuevo]
        .sort((a, b) => a.nombre.localeCompare(b.nombre));

      this.actualizarTiposPerforacion();
      this.perforadorSeleccionadoId = nuevo.id;

      this.toastr.success(
        'Perforador disponible para utilizar en el plano'
      );

    });
  }

  // COLOCAR PERFORACIONES EN EL PLANO


  colocarPerforacion(posicion: { x: number; y: number }): void {
    if (this.arrastrandoId !== null) return;

    const perforador = this.perforadorSeleccionado;

    if (!perforador) {
      this.toastr.warning('Seleccione un perforador del catálogo');
      return;
    }

    if (this.anchoBolsa <= 0 || this.largoBolsa <= 0) {
      return;
    }

    // Posición recibida del componente hijo.
    const x = this.redondear(
      Math.max(0, Math.min(
        posicion.x - perforador.ancho / 2,
        this.anchoBolsa - perforador.ancho
      ))
    );

    const y = this.redondear(
      Math.max(0, Math.min(
        posicion.y - perforador.alto / 2,
        this.largoBolsa - perforador.alto
      ))
    );

    const nueva: Perforacion = {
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

    const p = this.perforaciones.find(x => x.id === id);

    if (!p || p.fija) return;

    this.perforacionSeleccionadaId = id;
    this.arrastrandoId = id;
  }


  moverPerforacion(posicion: { x: number; y: number }): void {
    if (this.arrastrandoId === null) return;

    const p = this.perforaciones.find(
      x => x.id === this.arrastrandoId
    );

    if (!p || p.fija) return;

    p.x = this.redondear(posicion.x - p.ancho / 2);
    p.y = this.redondear(posicion.y - p.alto / 2);

    this.sincronizarReferenciasDesdeXY(p);
  }


  finalizarArrastre(): void {
    if (this.arrastrandoId !== null) {
      const p = this.perforaciones.find(
        x => x.id === this.arrastrandoId
      );

      if (p) {
        this.sincronizarReferenciasDesdeXY(p);
        this.validarPerforacion(p);
      }
    }

    this.arrastrandoId = null;
  }

  actualizarPosicionDesdeReferencia(): void {
    const p = this.perforacionSeleccionada;

    if (!p || p.fija) return;

    const distX = Math.max(0, this.redondear(Number(p.distanciaX) || 0));
    const distY = Math.max(0, this.redondear(Number(p.distanciaY) || 0));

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

  actualizarDimensionesPerforacion(p: Perforacion): void {
    p.ancho = Math.max(1, this.redondear(Number(p.ancho) || 1));
    p.alto = Math.max(1, this.redondear(Number(p.alto) || 1));

    this.sincronizarReferenciasDesdeXY(p);
    this.validarPerforacion(p);
  }

  actualizarTipoPerforacion(p: Perforacion): void {
    if (p.tipo !== 'Microperforado') {
      p.separacionMicro = 0;
    }

    this.actualizarDimensionesPerforacion(p);
  }

  private sincronizarReferenciasDesdeXY(
    p: Perforacion
  ): void {
    p.distanciaX = p.medirDesdeX === 'Izquierda'
      ? this.redondear(p.x)
      : this.redondear(
        this.anchoBolsa - p.x - p.ancho
      );

    p.distanciaY = p.medirDesdeY === 'Arriba'
      ? this.redondear(p.y)
      : this.redondear(
        this.largoBolsa - p.y - p.alto
      );
  }

  validarPerforacion(p: Perforacion): void {
    const fueraDeBolsa =
      p.x < 0 ||
      p.y < 0 ||
      p.x + p.ancho > this.anchoBolsa ||
      p.y + p.alto > this.largoBolsa;

    const tieneConflicto = this.perforacionesEnConflicto.includes(p.id);

    if (fueraDeBolsa) {
      this.toastr.warning(
        'La perforación está fuera de los límites de la bolsa'
      );
    } else if (tieneConflicto) {
      this.toastr.warning(
        'La perforación toca o cruza otra perforación'
      );
    }
  }

  fijarPerforacion(p: Perforacion): void {
    p.fija = !p.fija;
  }

  fijarTodas(): void {
    const fijar = this.perforaciones.some(p => !p.fija);

    this.perforaciones.forEach(p => {
      p.fija = fijar;
    });

    this.toastr.info(
      fijar
        ? 'Todas las perforaciones están fijadas'
        : 'Todas las perforaciones están liberadas'
    );
  }

  eliminarPerforacion(id: number): void {
    this.perforaciones = this.perforaciones.filter(
      p => p.id !== id
    );

    if (this.perforacionSeleccionadaId === id) {
      this.perforacionSeleccionadaId =
        this.perforaciones[0]?.id ?? null;
    }
  }

  // CLIENTES

  agregarCliente(): void {
    const cliente = this.nuevoCliente.trim();

    if (!cliente) return;

    if (
      this.clientes.some(
        c => c.toLowerCase() === cliente.toLowerCase()
      )
    ) {
      this.toastr.warning('El cliente ya está asignado');
      return;
    }

    this.clientes.push(cliente);
    this.nuevoCliente = '';
  }

  eliminarCliente(cliente: string): void {
    this.clientes = this.clientes.filter(
      c => c !== cliente
    );
  }

  // IMAGEN DEL ARTE

  seleccionarArte(event: Event): void {
    const input = event.target as HTMLInputElement;
    const archivo = input.files?.[0];

    if (!archivo) return;

    if (!archivo.type.startsWith('image/')) {
      this.toastr.error('Seleccione una imagen válida');
      input.value = '';
      return;
    }

    if (this.arteUrl) {
      URL.revokeObjectURL(this.arteUrl);
    }

    this.arteNombre = archivo.name;
    this.arteUrl = URL.createObjectURL(archivo);

    this.mostrarArte = true;
  }

  // REPRESENTACIÓN DEL CANVAS

  obtenerDistancia(
    p: Perforacion,
    borde: 'izquierda' | 'derecha' | 'arriba' | 'abajo'
  ): number {
    switch (borde) {
      case 'izquierda':
        return this.redondear(p.x);

      case 'derecha':
        return this.redondear(
          this.anchoBolsa - p.x - p.ancho
        );

      case 'arriba':
        return this.redondear(p.y);

      case 'abajo':
        return this.redondear(
          this.largoBolsa - p.y - p.alto
        );
    }
  }

  obtenerPosicion(
    p: Perforacion
  ): Record<string, string> {
    if (
      this.anchoBolsa <= 0 ||
      this.largoBolsa <= 0
    ) {
      return {};
    }

    return {
      left: `${(p.x / this.anchoBolsa) * 100}%`,
      top: `${(p.y / this.largoBolsa) * 100}%`,
      width: `${(p.ancho / this.anchoBolsa) * 100}%`,
      height: `${(p.alto / this.largoBolsa) * 100}%`
    };
  }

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

    // Convertir la separación en mm a píxeles.
    const separacionPx =
      (p.separacionMicro / this.anchoBolsa) * anchoVisual;

    // Evitar puntos demasiado pequeños o demasiado grandes.
    const separacionFinal = Math.max(
      2,
      Math.min(separacionPx, 30)
    );

    return {
      'background-size':
        `${separacionFinal}px ${separacionFinal}px`
    };
  }

  obtenerClasePerforacion(p: Perforacion): string {
    return [
      p.tipo === 'Circular' ? 'circular' : '',
      p.tipo === 'Media luna' ? 'media-luna' : '',
      p.tipo === 'Microperforado' ? 'microperforado' : '',

      this.perforacionSeleccionadaId === p.id
        ? 'seleccionada'
        : '',

      this.perforacionFueraDeBolsa.includes(p.id) ||
        this.perforacionesEnConflicto.includes(p.id)
        ? 'error'
        : ''
    ]
      .filter(Boolean)
      .join(' ');
  }

  private redondear(valor: number): number {
    return Math.round(valor * 2) / 2;
  }

  // VALIDACIONES

  private validarAntesDeGuardar(): boolean {
    if (!this.referencia.trim()) {
      this.toastr.warning('Ingrese la referencia del plano');
      return false;
    }

    if (
      this.anchoBolsa <= 0 ||
      this.largoBolsa <= 0
    ) {
      this.toastr.warning(
        'El ancho y largo deben ser mayores que cero'
      );
      return false;
    }

    if (
      this.perforaciones.length === 0 &&
      this.perforacionesPatron.length === 0
    ) {
      this.toastr.warning(
        'Agregue al menos una perforación o genere una distribución automática.'
      );
      return false;
    }

    if (this.hayAdvertencias) {
      this.toastr.error(
        'Corrija las perforaciones marcadas en rojo antes de continuar'
      );

      return false;
    }

    return true;
  }

  // CONSTRUIR DETALLE
  private construirDetalle() {
    return {
      descripcion: this.descripcion.trim() || null,

      anchoBolsa: this.anchoBolsa,
      largoBolsa: this.largoBolsa,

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
      distanciaCinta: this.distanciaCinta,

      notasAntesDeMontar:
        this.notasAntesDeMontar.join('\n'),

      // SE GUARDAN LOS SNAPSHOTS DE CADA PERFORACIÓN
      perforaciones: this.perforacionesParaGuardar.map(p => ({
        id: Number.isInteger(p.id) &&
          p.id > 0 &&
          p.id <= 2147483647
          ? p.id
          : null,

        perforadorId: p.perforadorId,

        nombre: p.nombre,
        tipo: p.tipo,

        x: p.x,
        y: p.y,

        medirDesdeX: p.medirDesdeX,
        medirDesdeY: p.medirDesdeY,

        distanciaX: p.distanciaX,
        distanciaY: p.distanciaY,

        ancho: p.ancho,
        alto: p.alto,

        separacionMicro: p.separacionMicro,

        fija: p.fija,

        orientacion: p.orientacion
      })),

      // SE GUARDAN LOS PATRONES DEL PLANO
      patrones: this.patrones.map(p => ({
        id: p.id ?? null,
        nombre: p.nombre,
        tipo: p.tipo,
        modo: p.modo,
        configuracionJson: p.configuracionJson,
        orden: p.orden,
        activo: p.activo
      }))
    };
  }

  // GUARDAR: CREAR O ACTUALIZAR

  guardarPlano(): void {
    if (this.guardando || this.cargando) return;

    if (!this.validarAntesDeGuardar()) return;

    const medida =
      `${this.anchoBolsa} x ${this.largoBolsa} mm`;

    if (
      this.esEdicion &&
      this.planoId !== null
    ) {
      const datos: ActualizarPlanoMecanico = {
        referencia: this.referencia.trim(),
        medida,
        diametro: null,

        observaciones:
          this.observacion.trim() || null,

        palabraClave:
          this.palabraClave.trim().replace(/^#+/, '').toUpperCase() || null,

        clientes: [...this.clientes],

        detalle: this.construirDetalle()
      };

      this.guardando = true;

      this.planoService.actualizar(
        this.planoId,
        datos
      ).subscribe({
        next: () => {
          this.guardando = false;

          this.toastr.success(
            'Plano actualizado correctamente'
          );

          this.cancelar();
        },

        error: (error) => {
          console.error(
            'Error al actualizar el plano:',
            error
          );

          this.guardando = false;

          this.toastr.error(
            'No fue posible actualizar el plano'
          );
        }
      });

    } else {
      const datos: CrearPlanoMecanico = {
        referencia: this.referencia.trim(),
        medida,
        diametro: null,

        observaciones:
          this.observacion.trim() || null,

        palabraClave:
          this.palabraClave.trim().replace(/^#+/, '').toUpperCase() || null,

        clientes: [...this.clientes],

        detalle: this.construirDetalle()
      };

      this.guardando = true;

      this.planoService.crear(datos).subscribe({
        next: () => {
          this.guardando = false;

          this.toastr.success(
            'Plano creado correctamente'
          );

          this.cancelar();
        },

        error: (error) => {
          console.error(
            'Error al crear el plano:',
            error
          );

          this.guardando = false;

          this.toastr.error(
            'No fue posible crear el plano'
          );
        }
      });
    }
  }

  private actualizarTiposPerforacion(): void {
    this.tiposPerforacion = [
      ...new Set(
        this.perforadores
          .map(p => p.tipo?.trim())
          .filter((tipo): tipo is string => !!tipo)
      )
    ];
  }

  // LIBERAR PLANO

  liberarPlano(): void {
    if (!this.esEdicion || this.planoId === null) {
      this.toastr.warning(
        'Guarde el plano antes de liberarlo'
      );

      return;
    }

    if (this.estado === 'Liberado') {
      this.toastr.info('El plano ya está liberado');
      return;
    }

    this.planoService.liberar(this.planoId).subscribe({
      next: () => {
        this.estado = 'Liberado';

        this.toastr.success(
          'Plano liberado correctamente'
        );
      },

      error: (error) => {
        console.error(
          'Error al liberar el plano:',
          error
        );

        this.toastr.error(
          'No fue posible liberar el plano'
        );
      }
    });
  }

  agregarPatron(): void {
    console.log('1. CLICK EN AGREGAR PATRÓN');

    this.generarVistaPreviaPatron();

    console.log('3. TERMINÓ agregarPatron');
  }
  // CANCELAR

  cancelar(): void {
    this.router.navigate([
      '/produccion/planos-mecanicos'
    ]);
  }
}
