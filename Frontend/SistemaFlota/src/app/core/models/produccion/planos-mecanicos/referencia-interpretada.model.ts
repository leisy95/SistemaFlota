import { OrdenesProduccion } from './ordenes-produccion.model';

export interface ReferenciaInterpretada {
    orden: OrdenesProduccion;
    referenciaDecodificada: ReferenciaDecodificada;
    descripcionInterpretada: DescripcionInterpretada;
}

export interface ReferenciaDecodificada {
    codigo: string;
    valida: boolean;
    errores: string[];
    advertencias: string[];

    tipo: number | null;
    origen: number | null;
    densidad: number | null;

    colorCodigo: string | null;
    colorNombre: string | null;

    impreso: boolean;

    ancho: number | null;
    largo: number | null;
    calibre: number | null;

    sufijo: string | null;
    sufijoNombre: string | null;
    sufijoReconocido: boolean;

    esPosconsumo: boolean;
    esBiodegradable: boolean;
    esCompostable: boolean;
}

export interface DescripcionInterpretada {
    descripcion: string;
    valida: boolean;
    errores: string[];
    advertencias: string[];

    material: number | null;
    biodegradable: boolean;
    impreso: boolean;

    fuelleLateral: number | null;
    fuelleFondo: number | null;
    fuelleSuperior: number | null;
    solapa: number | null;

    troquel: number | null;

    cintaSeguridad: boolean;
    cintaPegaDespega: boolean;

    codigosSinDefinir: string[];
}