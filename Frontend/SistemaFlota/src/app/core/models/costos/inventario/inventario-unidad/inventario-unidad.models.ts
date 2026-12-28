
export interface InventarioUnidades {
    id: number;
    materialId: number;
    material: string;
    color: string;
    stockActual: number;
    costoPromedio: number | null;
    valorInventario: number | null;
    fechaCreacion: Date;
    fechaActualizacion: Date;
}

export interface ResultadoInventarioUnidades {
    datos: InventarioUnidades[];
    totalRegistros: number;
    pagina: number;
    pageSize: number;
    totalPaginas: number;
    totalUnidades: number | null;
    totalValorInventario: number | null;
}

// REGISTRAR SALIDA

export interface RegistrarSalidaUnidad {
    inventarioUnidadId: number;
    cantidad: number;
    motivo: string;
    observaciones?: string | null;
}

// MOVIMIENTOS DE INVENTARIO

export interface MovimientoInventarioUnidad {
    id: number;
    inventarioUnidadId: number;
    material: string;
    color: string;
    tipoMovimiento: string;
    cantidad: number;
    stockAnterior: number;
    stockNuevo: number;
    motivo: string;
    observaciones: string | null;
    usuarioId: number;
    usuario: string;
    fechaMovimiento: Date;
}

export interface FiltroMovimientosInventarioUnidad {
    inventarioUnidadId?: number;
    tipoMovimiento?: string;
    motivo?: string;
    usuario?: string;
    fechaInicio?: string;
    fechaFin?: string;
    pagina: number;
    pageSize: number;
}

export interface ResultadoMovimientosInventarioUnidad {
    datos: MovimientoInventarioUnidad[];
    totalRegistros: number;
    pagina: number;
    pageSize: number;
    totalPaginas: number;
}

// Para ajuste
export interface AjusteInventarioUnidad {
    id: number;
    numeroAjuste: string;
    fecha: string;
    material: string;
    color: string;
    tipo: string;
    cantidad: number;
    stockAnterior: number;
    stockNuevo: number;
    motivo: string;
    observaciones?: string;
    usuario?: string;
}

export interface CrearAjusteInventarioUnidad {
    inventarioUnidadId: number;
    tipo: string;
    cantidad: number;
    motivo: string;
    observaciones?: string;
}

export interface InventarioUnidadAjuste {
    inventarioUnidadId: number;
    material: string;
    color: string;
    stockActual: number;
    costoPromedio: number;
}
