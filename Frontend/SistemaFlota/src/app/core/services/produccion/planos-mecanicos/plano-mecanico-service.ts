import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../../../environments/environment';
import { CrearPlanoMecanico } from '../../../models/produccion/planos-mecanicos/crear-plano-mecanico.model';
import { PlanoMecanico } from '../../../models/produccion/planos-mecanicos/plano-mecanico.model';
import { PlanoMecanicoPaginado } from '../../../models/produccion/planos-mecanicos/plano-mecanico-paginado.model';
import { ActualizarPlanoMecanico } from '../../../models/produccion/planos-mecanicos/actualizar-plano-mecanico.model';
import { OrdenesProduccion } from '../../../models/produccion/planos-mecanicos/ordenes-produccion.model';
import { ReferenciaInterpretada } from '../../../models/produccion/planos-mecanicos/referencia-interpretada.model';
import { ReferenciaKasoft } from '../../../models/produccion/planos-mecanicos/referencia-kasoft.model';
import { ConsultaOrdenPlano } from '../../../models/produccion/planos-mecanicos/consulta-orden-plano.model';

@Injectable({
    providedIn: 'root'
})
export class PlanoMecanicoService {

    private readonly apiUrl = `${environment.apiUrl}/PlanoMecanico`;

    constructor(private http: HttpClient) { }

    // CREAR PLANO MECÁNICO
    crear(datos: CrearPlanoMecanico): Observable<PlanoMecanico> {
        return this.http.post<PlanoMecanico>(
            this.apiUrl,
            datos
        );
    }

    // BUSCAR REFERENCIAS KASOFT PARA AUTOCOMPLETADO
    buscarReferencias(prefijo: string = ''): Observable<ReferenciaKasoft[]> {

        let params = new HttpParams();

        if (prefijo.trim()) {
            params = params.set('prefijo', prefijo.trim());
        }

        return this.http.get<ReferenciaKasoft[]>(
            `${this.apiUrl}/referencias/buscar`,
            { params }
        );
    }

    // CONSULTAR PLANOS CON FILTROS Y PAGINACIÓN
    obtener(
        search: string = '',
        estado: string = '',
        cliente: string = '',
        pagina: number = 1,
        tamanoPagina: number = 10
    ): Observable<PlanoMecanicoPaginado> {

        let params = new HttpParams()
            .set('pagina', pagina)
            .set('tamanoPagina', tamanoPagina);

        if (search.trim()) {
            params = params.set('search', search.trim());
        }

        if (estado) {
            params = params.set('estado', estado);
        }

        if (cliente) {
            params = params.set('cliente', cliente);
        }

        return this.http.get<PlanoMecanicoPaginado>(
            this.apiUrl,
            { params }
        );
    }

    // CONSULTAR PLANO POR ID
    obtenerPorId(id: number): Observable<PlanoMecanico> {
        return this.http.get<PlanoMecanico>(
            `${this.apiUrl}/${id}`
        );
    }

    // CONSULTAR Y DESCIFRAR REFERENCIA DE KASOFT
    obtenerPorReferencia(referencia: string): Observable<ReferenciaInterpretada> {
        return this.http.get<ReferenciaInterpretada>(
            `${this.apiUrl}/referencia/${encodeURIComponent(referencia.trim())}`
        );
    }

    // ACTUALIZAR PLANO MECÁNICO
    actualizar(
        id: number,
        datos: ActualizarPlanoMecanico
    ): Observable<{ mensaje: string; resultado: boolean }> {
        return this.http.put<{ mensaje: string; resultado: boolean }>(
            `${this.apiUrl}/${id}`,
            datos
        );
    }

    // CREAR NUEVA VERSIÓN
    crearVersion(id: number): Observable<PlanoMecanico> {
        return this.http.post<PlanoMecanico>(
            `${this.apiUrl}/${id}/version`,
            {}
        );
    }

    // LIBERAR PLANO
    liberar(id: number): Observable<{ mensaje: string; resultado: boolean }> {
        return this.http.put<{ mensaje: string; resultado: boolean }>(
            `${this.apiUrl}/${id}/liberar`,
            {}
        );
    }

    // CONSULTAR ORDEN DE PRODUCCIÓN Y SU ÚLTIMO PLANO LIBERADO
    obtenerPlanoPorOrden(numeroOrden: number): Observable<ConsultaOrdenPlano> {
        return this.http.get<ConsultaOrdenPlano>(
            `${this.apiUrl}/orden/${numeroOrden}`
        );
    }

    // CONSULTAR PLANO LIBERADO POR PALABRA CLAVE
    obtenerPorPalabraClave(palabraClave: string): Observable<PlanoMecanico> {
        return this.http.get<PlanoMecanico>(
            `${this.apiUrl}/palabra-clave/${encodeURIComponent(palabraClave.trim())}`
        );
    }

    // DESACTIVAR PLANO
    eliminar(id: number): Observable<{ mensaje: string; resultado: boolean }> {
        return this.http.delete<{ mensaje: string; resultado: boolean }>(
            `${this.apiUrl}/${id}`
        );
    }
}