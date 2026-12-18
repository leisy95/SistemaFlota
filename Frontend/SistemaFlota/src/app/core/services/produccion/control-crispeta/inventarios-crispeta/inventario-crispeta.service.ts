import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../../environments/environment';
import {
    ConsultarInventarioCrispeta,
    FiltrosInventarioCrispeta,
    InventarioCrispetaPaginado,
    ResumenInventarioCrispeta
} from '../../../../models/produccion/control-crispeta/inventarios-crispeta/inventario-crispeta.model';

@Injectable({
    providedIn: 'root'
})
export class InventarioCrispetaService {

    private readonly apiUrl = `${environment.apiUrl}/InventarioCrispeta`;

    constructor(private http: HttpClient) { }

    // CONSTRUIR PARÁMETROS DE FILTROS
    private construirParametros(filtros: ConsultarInventarioCrispeta): HttpParams {
        let params = new HttpParams();

        if (filtros.material) params = params.set('material', filtros.material);
        if (filtros.densidad) params = params.set('densidad', filtros.densidad);
        if (filtros.color) params = params.set('color', filtros.color);
        if (filtros.estado) params = params.set('estado', filtros.estado);

        return params;
    }

    // LISTAR INVENTARIO CON FILTROS Y PAGINACIÓN
    obtenerInventario(filtros: ConsultarInventarioCrispeta): Observable<InventarioCrispetaPaginado> {
        const params = this.construirParametros(filtros)
            .set('pagina', filtros.pagina)
            .set('pageSize', filtros.pageSize);

        return this.http.get<InventarioCrispetaPaginado>(this.apiUrl, { params });
    }

    // OBTENER RESUMEN
    obtenerResumen(filtros: ConsultarInventarioCrispeta): Observable<ResumenInventarioCrispeta> {
        const params = this.construirParametros(filtros);
        return this.http.get<ResumenInventarioCrispeta>(`${this.apiUrl}/resumen`, { params });
    }

    // OBTENER FILTROS
    obtenerFiltros(): Observable<FiltrosInventarioCrispeta> {
        return this.http.get<FiltrosInventarioCrispeta>(`${this.apiUrl}/filtros`);
    }
}