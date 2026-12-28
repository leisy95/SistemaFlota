export type OrientacionCurva =
    | 'Arriba'
    | 'Abajo'
    | 'Izquierda'
    | 'Derecha';

export type BordeX = 'Izquierda' | 'Derecha';

export type BordeY = 'Arriba' | 'Abajo';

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