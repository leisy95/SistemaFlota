import { OrientacionCurva } from './perforacion.model';

export type BordeX = 'Izquierda' | 'Derecha';

export interface PerforacionPlano {
    id: number;
    perforadorId: number | null;
    nombre: string;
    tipo: 'Circular' | 'Media luna' | 'Microperforado';
    x: number;
    y: number;
    medirDesdeX: BordeX;
    distanciaX: number;
    medirDesdeY: 'Arriba' | 'Abajo';
    distanciaY: number;
    ancho: number;
    alto: number;
    separacionMicro: number;
    fija: boolean;
    orientacion: OrientacionCurva;
}