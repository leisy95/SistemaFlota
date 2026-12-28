import { PlanoMecanicoCliente } from './plano-mecanico-cliente.model';
import { PlanoMecanicoArchivo } from './plano-mecanico-archivo.model';
import { PlanoMecanicoDetalle } from './plano-mecanico-detalle.model';

export interface PlanoMecanico {
    id: number;

    referencia: string;
    medida: string;
    cantidadPerforaciones: number;

    diametro?: string | null;
    observaciones?: string | null;

    palabraClave?: string | null;

    estado: string;
    version: number;

    planoMecanicoAnteriorId?: number | null;
    activo: boolean;

    usuarioCreacionId: number;
    usuarioActualizacionId?: number | null;
    usuarioLiberacionId?: number | null;

    fechaCreacion: string;
    fechaActualizacion?: string | null;
    fechaLiberacion?: string | null;

    clientes: PlanoMecanicoCliente[];
    archivos: PlanoMecanicoArchivo[];

    detalle?: PlanoMecanicoDetalle | null;
}