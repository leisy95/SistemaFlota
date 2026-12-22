
export interface DistribucionPerforadorDetalle {
    id?: number;
    distribucionPerforadoresId?: number;

    perforadorId: number | null;
    nombre: string;
    tipo: string;

    // Posiciones relativas entre 0 y 1
    posicionX: number;
    posicionY: number;

    // Dimensiones físicas del perforador
    ancho: number;
    alto: number;
    separacionMicro: number;

    medirDesdeX: string;
    medirDesdeY: string;
    distanciaX: number;
    distanciaY: number;

    fija: boolean;
    orientacion: string;
}

export interface DistribucionPerforadores {
    id: number;
    nombre: string;
    descripcion: string | null;

    anchoReferencia: number;
    largoReferencia: number;

    activa: boolean;
    fechaCreacion: string;

    perforaciones: DistribucionPerforadorDetalle[];
}

export interface CrearDistribucionPerforadores {
    nombre: string;
    descripcion: string | null;

    anchoReferencia: number;
    largoReferencia: number;

    perforaciones: DistribucionPerforadorDetalle[];
}
