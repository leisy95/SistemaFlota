export interface PlanoMecanicoListado {
    id: number;
    referencia: string;
    nombre: string;
    medida: string;
    cantidadPerforaciones: number;
    diametro?: string | null;
    palabraClave?: string | null;
    estado: string;
    version: number;
    fechaCreacion: string;
    fechaLiberacion?: string | null;
    clientes: string[];
}