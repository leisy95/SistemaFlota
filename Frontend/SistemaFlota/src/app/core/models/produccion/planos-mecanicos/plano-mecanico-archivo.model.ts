export interface PlanoMecanicoArchivo {
    id: number;
    planoMecanicoId: number;
    tipoArchivo: string;
    nombreOriginal: string;
    nombreArchivo: string;
    rutaArchivo: string;
    extension: string;
    tamanoBytes: number;
    fechaCreacion: string;
}