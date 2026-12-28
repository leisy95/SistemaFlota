import { OrdenesProduccion } from './ordenes-produccion.model';
import { PlanoMecanico } from './plano-mecanico.model';

export interface ConsultaOrdenPlano {
    orden: OrdenesProduccion;
    referenciaDecodificada: string;
    plano: PlanoMecanico;
}