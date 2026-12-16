export interface InventarioRetal {
    id: number;
    material: string;
    densidad: string;
    color: string;
    totalEntradasKg: number;
    totalSalidasKg: number;
    stockActualKg: number;
    stockEnBultos: number;
    estado: string;
}

export interface ConsultarInventarioRetal {
    material?: string;
    densidad?: string;
    color?: string;
    estado?: string;
    pagina: number;
    pageSize: number;
}

export interface InventarioRetalPaginado {
    datos: InventarioRetal[];
    totalRegistros: number;
    pagina: number;
    pageSize: number;
    totalPaginas: number;
}

export interface FiltrosInventarioRetal {
    materiales: string[];
    densidades: string[];
    colores: string[];
    estados: string[];
}