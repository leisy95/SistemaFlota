
import { PlanoMecanicoPerforacion } from './plano-mecanico-perforacion.model';
import { PatronPlano } from './plano-mecanico-patron.model';

export interface PlanoMecanicoDetalle {
    id?: number | null;
    planoMecanicoId?: number;

    descripcion?: string | null;

    anchoBolsa: number;
    largoBolsa: number;

    fuelleLateral: number;
    fuelleFondo: number;
    fuelleSuperior: number;

    gancho: string;
    orientacionGancho: string;

    asa: string;
    distanciaAsaBorde: number;

    cinta: string;
    ubicacionCinta: string;
    anchoCinta: number;
    distanciaCinta: number;

    notasAntesDeMontar?: string | null;

    perforaciones: PlanoMecanicoPerforacion[];
    patrones: PatronPlano[];
}
