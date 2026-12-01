
export interface ItemOrden {

    materialId: number;
    color: string;

    unidadMedida: 'KG' | 'UND';

    kilos: number;
    kgBulto: number;
    bultos: number;
    costo: number;

    cantidadUnidades: number;
    costoUnidad: number;

    subtotal: number;
}
