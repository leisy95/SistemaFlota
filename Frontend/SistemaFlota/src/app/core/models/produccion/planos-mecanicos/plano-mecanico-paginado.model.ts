import { PlanoMecanicoListado } from './plano-mecanico-listado.model';

export interface PlanoMecanicoPaginado {
    items: PlanoMecanicoListado[];
    total: number;
    pagina: number;
    pageSize: number;
}