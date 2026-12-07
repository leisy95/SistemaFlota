export interface Crispeta {
    id: number;
    inventarioRetalId: number;
    material: string;
    densidad: string;
    color: string;
    operario: string;
    bultos: number;
    peso: number;
    turno: string;
    fechaIngreso: Date;
    fechaModificacion: Date | null;
}