import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../../environments/environment';
import { ConsultarInventarioRetal, FiltrosInventarioRetal, InventarioRetalPaginado } from '../../../../models/produccion/control-retal/inventario-retal/inventario-retal.model';

@Injectable({
    providedIn: 'root'
})
export class InventarioRetalService {

    private apiUrl = `${environment.apiUrl}/InventarioRetal`;

    constructor(private http: HttpClient) { }

    obtenerInventario(
        filtros: ConsultarInventarioRetal
    ): Observable<InventarioRetalPaginado> {

        let params = new HttpParams()
            .set('Pagina', filtros.pagina)
            .set('PageSize', filtros.pageSize);

        if (filtros.material) {
            params = params.set('Material', filtros.material);
        }

        if (filtros.densidad) {
            params = params.set('Densidad', filtros.densidad);
        }

        if (filtros.color) {
            params = params.set('Color', filtros.color);
        }

        if (filtros.estado) {
            params = params.set('Estado', filtros.estado);
        }

        return this.http.get<InventarioRetalPaginado>(
            this.apiUrl,
            { params }
        );
    }

    // CONSULTAR RESUMEN GENERAL
    obtenerResumen(
        filtros: ConsultarInventarioRetal
    ): Observable<ResumenInventarioRetal> {

        let params = new HttpParams();

        if (filtros.material) {
            params = params.set('Material', filtros.material);
        }

        if (filtros.densidad) {
            params = params.set('Densidad', filtros.densidad);
        }

        if (filtros.color) {
            params = params.set('Color', filtros.color);
        }

        if (filtros.estado) {
            params = params.set('Estado', filtros.estado);
        }

        return this.http.get<ResumenInventarioRetal>(
            `${this.apiUrl}/resumen`,
            { params }
        );
    }

    // OBTENER OPCIONES DE LOS FILTROS
    obtenerFiltros(): Observable<FiltrosInventarioRetal> {
        return this.http.get<FiltrosInventarioRetal>(
            `${this.apiUrl}/filtros`
        );
    }

    // EXPORTAR INVENTARIO A PDF
    exportarPdf(
        filtros: ConsultarInventarioRetal
    ): Observable<Blob> {

        let params = new HttpParams();

        if (filtros.material) {
            params = params.set('Material', filtros.material);
        }

        if (filtros.densidad) {
            params = params.set('Densidad', filtros.densidad);
        }

        if (filtros.color) {
            params = params.set('Color', filtros.color);
        }

        if (filtros.estado) {
            params = params.set('Estado', filtros.estado);
        }

        return this.http.get(`${this.apiUrl}/pdf`, {
            params,
            responseType: 'blob'
        });
    }
}