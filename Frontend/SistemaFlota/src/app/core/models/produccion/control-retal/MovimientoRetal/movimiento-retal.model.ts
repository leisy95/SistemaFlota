
export interface RegistrarMovimientoRetal {
    numeroOrden: number;
    proceso: string;
    referencia: string;

    tipo?: string | null;
    origen?: string | null;
    densidad?: string | null;

    colorCodigo?: string | null;
    colorNombre?: string | null;

    impreso: boolean;

    ancho?: number | null;
    largo?: number | null;
    calibre?: number | null;

    sufijo?: string | null;
    sufijoNombre?: string | null;

    sufijoReconocido: boolean;
    esPosconsumo: boolean;
    esBiodegradable: boolean;
    esCompostable: boolean;

    cantidadKg: number;
    nombreOperario: string;
    turno: string;
}

export interface MovimientoRetalRespuesta {
    id: number;
    numeroOrden: number;
    proceso: string;
    referencia: string;

    tipo?: string | null;
    origen?: string | null;
    densidad?: string | null;

    colorCodigo?: string | null;
    colorNombre?: string | null;

    impreso: boolean;

    ancho?: number | null;
    largo?: number | null;
    calibre?: number | null;

    sufijo?: string | null;
    sufijoNombre?: string | null;

    sufijoReconocido: boolean;
    esPosconsumo: boolean;
    esBiodegradable: boolean;
    esCompostable: boolean;

    cantidadKg: number;
    nombreOperario: string;
    turno: string;

    fechaRegistro: string;
    usuarioRegistro?: string | null;
}

export interface ConsultarMovimientosRetal {
    numeroOrden?: number;
    proceso?: string;
    referencia?: string;
    nombreOperario?: string;
    turno?: string;
    usuarioRegistro?: string;
    fechaInicio?: string;
    fechaFin?: string;
    pagina?: number;
    pageSize?: number;
}

export interface MovimientoRetalPaginado {
    datos: MovimientoRetalRespuesta[];
    totalRegistros: number;
    pagina: number;
    pageSize: number;
    totalPaginas: number;
    tienePaginaAnterior: boolean;
    tienePaginaSiguiente: boolean;

    totalKilogramos: number;
    totalOrdenes: number;
    totalOperarios: number;
}

export interface RegistrarMovimientoManualRetal {
    tipo: string;
    material: string;
    densidad: string;
    color: string;
    cantidadKg: number;
    nombreOperario: string;
    turno: string;
}

