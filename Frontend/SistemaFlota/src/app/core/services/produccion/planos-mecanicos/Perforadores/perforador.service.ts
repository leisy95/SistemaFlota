
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../../environments/environment';
import { ActualizarPerforador, CrearPerforador, Perforador } from '../../../../models/produccion/planos-mecanicos/Perforadores/perforador.model';

@Injectable({
    providedIn: 'root'
})
export class PerforadorService {

    private apiUrl = `${environment.apiUrl}/Perforador`;

    constructor(private http: HttpClient) { }

    // LISTAR PERFORADORES ACTIVOS
    obtener(): Observable<Perforador[]> {
        return this.http.get<Perforador[]>(this.apiUrl);
    }

    // CONSULTAR POR ID
    obtenerPorId(id: number): Observable<Perforador> {
        return this.http.get<Perforador>(`${this.apiUrl}/${id}`);
    }

    // CREAR
    crear(dto: CrearPerforador): Observable<Perforador> {
        return this.http.post<Perforador>(this.apiUrl, dto);
    }

    // ACTUALIZAR
    actualizar(
        id: number,
        dto: ActualizarPerforador
    ): Observable<any> {
        return this.http.put(`${this.apiUrl}/${id}`, dto);
    }

    // DESACTIVAR
    eliminar(id: number): Observable<any> {
        return this.http.delete(`${this.apiUrl}/${id}`);
    }
}
