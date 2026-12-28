import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../../environments/environment';
import { AjusteInventarioUnidad, CrearAjusteInventarioUnidad, InventarioUnidadAjuste } from '../../../../models/costos/inventario/inventario-unidad/inventario-unidad.models';

@Injectable({
    providedIn: 'root'
})
export class AjusteInventarioUnidadesService {

    private apiUrl = `${environment.apiUrl}/AjusteInventarioUnidades`;

    constructor(private http: HttpClient) { }

    // CONSULTAR INVENTARIO

    obtenerInventario(
        inventarioUnidadId: number
    ): Observable<InventarioUnidadAjuste> {

        return this.http.get<InventarioUnidadAjuste>(
            `${this.apiUrl}/inventario/${inventarioUnidadId}`
        );
    }

    // CREAR AJUSTE

    crear(dto: CrearAjusteInventarioUnidad): Observable<AjusteInventarioUnidad> {

        return this.http.post<AjusteInventarioUnidad>(
            this.apiUrl,
            dto
        );
    }

    // CONSULTAR HISTORIAL DE AJUSTES

    obtenerHistorial(
        inventarioUnidadId: number
    ): Observable<AjusteInventarioUnidad[]> {

        return this.http.get<AjusteInventarioUnidad[]>(
            `${this.apiUrl}/historial/${inventarioUnidadId}`
        );
    }
}