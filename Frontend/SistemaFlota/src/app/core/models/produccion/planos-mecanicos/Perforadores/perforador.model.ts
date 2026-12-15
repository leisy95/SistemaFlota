
export interface Perforador {
    id: number;
    nombre: string;
    tipo: string;
    ancho: number;
    alto: number;
    separacionMicro: number;
    orientacion: string;
    activo: boolean;
}

export interface CrearPerforador {
    nombre: string;
    tipo: string;
    ancho: number;
    alto: number;
    separacionMicro: number;
    orientacion: string;
}

export interface ActualizarPerforador {
    nombre: string;
    tipo: string;
    ancho: number;
    alto: number;
    separacionMicro: number;
    orientacion: string;
}
