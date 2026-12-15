export interface PlanoMecanicoPerforacion {
    id?: number | null;
    perforadorId?: number | null;
    nombre: string;
    tipo: string;
    x: number;
    y: number;
    medirDesdeX: string;
    medirDesdeY: string;
    distanciaX: number;
    distanciaY: number;
    ancho: number;
    alto: number;
    separacionMicro: number;
    fija: boolean;
    orientacion: string;
}