export interface ConsultarInventarioCrispeta {
    material?: string;
    densidad?: string;
    color?: string;
    estado?: string;
    pagina: number;
    pageSize: number;
}

export interface InventarioBodegaCrispeta {
    id: number;
    material: string;
    densidad: string;
    color: string;
    totalEntradasKg: number;
    totalSalidasKg: number;
    stockActualKg: number;
    estado: string;
}

export interface InventarioCrispetaPaginado {
    datos: InventarioBodegaCrispeta[];
    totalRegistros: number;
    pagina: number;
    pageSize: number;
    totalPaginas: number;
}

export interface ResumenInventarioCrispeta {
    totalReferencias: number;
    totalEntradasKg: number;
    totalSalidasKg: number;
    stockActualKg: number;
    optimos: number;
    criticos: number;
    sinStock: number;
}

export interface FiltrosInventarioCrispeta {
    materiales: string[];
    densidades: string[];
    colores: string[];
    estados: string[];
}