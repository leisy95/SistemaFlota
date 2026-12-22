
export interface PatronPlano {
    id?: number | null;
    nombre: string;
    tipo: string;
    modo: string;
    configuracionJson: string;
    orden: number;
    activo: boolean;
}

export interface ConfiguracionPatronCircular {
    cantidadFilas: number;

    // Cantidad de perforaciones en cada fila.
    distribucionFilas: number[];

    // Separación entre perforaciones de una misma fila.
    separacionHorizontal: number;

    // Separación entre una fila y otra.
    separacionVertical: number;

    // Dimensiones del área donde se genera el patrón.
    anchoArea: number;
    altoArea: number;

    // Posición del área dentro del plano.
    posicionX: number;
    posicionY: number;

    // Dimensiones de cada perforación.
    anchoPerforacion: number;
    altoPerforacion: number;

    // Orientación de las perforaciones.
    orientacion: string;
}
