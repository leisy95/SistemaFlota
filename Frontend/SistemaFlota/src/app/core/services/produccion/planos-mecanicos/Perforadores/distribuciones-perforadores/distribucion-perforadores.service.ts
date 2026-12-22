
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../../../environments/environment';
import { CrearDistribucionPerforadores, DistribucionPerforadores } from '../../../../../models/produccion/planos-mecanicos/Perforadores/distribucion-perforadores.models';

@Injectable({
    providedIn: 'root'
})
export class DistribucionPerforadoresService {

    private http = inject(HttpClient);

    private apiUrl = `${environment.apiUrl}/DistribucionPerforadores`;

    // OBTENER TODAS LAS DISTRIBUCIONES
    obtener(): Observable<DistribucionPerforadores[]> {
        return this.http.get<DistribucionPerforadores[]>(this.apiUrl);
    }

    // OBTENER DISTRIBUCIÓN POR ID
    obtenerPorId(id: number): Observable<DistribucionPerforadores> {
        return this.http.get<DistribucionPerforadores>(
            `${this.apiUrl}/${id}`
        );
    }

    // CREAR DISTRIBUCIÓN
    crear(
        dto: CrearDistribucionPerforadores
    ): Observable<DistribucionPerforadores> {
        return this.http.post<DistribucionPerforadores>(
            this.apiUrl,
            dto
        );
    }

    // ACTUALIZAR DISTRIBUCIÓN
    actualizar(
        id: number,
        dto: CrearDistribucionPerforadores
    ): Observable<DistribucionPerforadores> {
        return this.http.put<DistribucionPerforadores>(
            `${this.apiUrl}/${id}`,
            dto
        );
    }

    // ELIMINAR DISTRIBUCIÓN
    eliminar(id: number): Observable<any> {
        return this.http.delete(
            `${this.apiUrl}/${id}`
        );
    }
}
