
import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../../../../environments/environment';

import {
    ConsultarMovimientosRetal,
    MovimientoRetalPaginado,
    MovimientoRetalRespuesta,
    RegistrarMovimientoManualRetal,
    RegistrarMovimientoRetal
} from '../../../../models/produccion/control-retal/MovimientoRetal/movimiento-retal.model';

@Injectable({
    providedIn: 'root'
})
export class MovimientoRetalService {

    private readonly apiUrl = `${environment.apiUrl}/MovimientoRetal`;

    constructor(private http: HttpClient) { }

    // Registrar movimiento de retal
    registrarMovimiento(
        dto: RegistrarMovimientoRetal
    ): Observable<MovimientoRetalRespuesta> {

        return this.http.post<MovimientoRetalRespuesta>(
            this.apiUrl,
            dto
        );
    }

    // Consultar movimientos con filtros y paginación
    obtenerMovimientos(
        filtros: ConsultarMovimientosRetal
    ): Observable<MovimientoRetalPaginado> {

        let params = new HttpParams();

        if (filtros.numeroOrden != null) {
            params = params.set('numeroOrden', filtros.numeroOrden);
        }

        if (filtros.proceso?.trim()) {
            params = params.set('proceso', filtros.proceso.trim());
        }

        if (filtros.referencia?.trim()) {
            params = params.set('referencia', filtros.referencia.trim());
        }

        if (filtros.nombreOperario?.trim()) {
            params = params.set('nombreOperario', filtros.nombreOperario.trim());
        }

        if (filtros.turno?.trim()) {
            params = params.set('turno', filtros.turno.trim());
        }

        if (filtros.usuarioRegistro?.trim()) {
            params = params.set('usuarioRegistro', filtros.usuarioRegistro.trim());
        }

        if (filtros.fechaInicio) {
            params = params.set('fechaInicio', filtros.fechaInicio);
        }

        if (filtros.fechaFin) {
            params = params.set('fechaFin', filtros.fechaFin);
        }

        params = params.set('pagina', filtros.pagina ?? 1);
        params = params.set('pageSize', filtros.pageSize ?? 10);

        return this.http.get<MovimientoRetalPaginado>(
            this.apiUrl,
            { params }
        );
    }

    // Exportar movimientos de retal a PDF
    exportarPdf(
        filtros: ConsultarMovimientosRetal
    ): Observable<Blob> {

        let params = new HttpParams();

        if (filtros.numeroOrden != null) {
            params = params.set('numeroOrden', filtros.numeroOrden);
        }

        if (filtros.proceso?.trim()) {
            params = params.set('proceso', filtros.proceso.trim());
        }

        if (filtros.referencia?.trim()) {
            params = params.set('referencia', filtros.referencia.trim());
        }

        if (filtros.nombreOperario?.trim()) {
            params = params.set('nombreOperario', filtros.nombreOperario.trim());
        }

        if (filtros.turno?.trim()) {
            params = params.set('turno', filtros.turno.trim());
        }

        if (filtros.usuarioRegistro?.trim()) {
            params = params.set('usuarioRegistro', filtros.usuarioRegistro.trim());
        }

        if (filtros.fechaInicio) {
            params = params.set('fechaInicio', filtros.fechaInicio);
        }

        if (filtros.fechaFin) {
            params = params.set('fechaFin', filtros.fechaFin);
        }

        return this.http.get(
            `${this.apiUrl}/exportar-pdf`,
            {
                params,
                responseType: 'blob'
            }
        );
    }

    // Registrar movimiento manual de retal (Otros procesos)
    registrarMovimientoManual(
        dto: RegistrarMovimientoManualRetal
    ): Observable<MovimientoRetalRespuesta> {

        return this.http.post<MovimientoRetalRespuesta>(
            `${this.apiUrl}/manual`,
            dto
        );
    }
}
