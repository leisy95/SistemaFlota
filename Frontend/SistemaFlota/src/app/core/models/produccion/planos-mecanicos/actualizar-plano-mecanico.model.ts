import { PlanoMecanicoDetalle } from './plano-mecanico-detalle.model';

export interface ActualizarPlanoMecanico {
    referencia: string;
    medida: string;
    diametro?: string | null;
    observaciones?: string | null;
    palabraClave?: string | null;
    clientes: string[];
    detalle?: PlanoMecanicoDetalle | null;
}