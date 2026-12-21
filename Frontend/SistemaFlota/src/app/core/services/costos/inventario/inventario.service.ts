import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../environments/environment';

@Injectable({
    providedIn: 'root'
})
export class InventarioService {

    private apiUrl = `${environment.apiUrl}/Inventario`;

    constructor(private http: HttpClient) { }

    // Obtener inventario con filtros y paginación
    obtener(
        search?: string,
        proveedorId?: number | null,
        material?: string | null,
        densidad?: string | null,
        color?: string | null,
        page: number = 1,
        pageSize: number = 20
    ): Observable<any> {

        let params = new HttpParams()
            .set('page', page)
            .set('pageSize', pageSize);

        if (search) {
            params = params.set('search', search);
        }

        if (proveedorId) {
            params = params.set('proveedorId', proveedorId);
        }

        if (material) {
            params = params.set('material', material);
        }

        if (densidad) {
            params = params.set('densidad', densidad);
        }

        if (color) {
            params = params.set('color', color);
        }

        return this.http.get<any>(this.apiUrl, { params });
    }

    // Obtener proveedores
    obtenerProveedores(): Observable<any[]> {
        return this.http.get<any[]>(`${this.apiUrl}/proveedores`);
    }

    // Obtener materiales
    obtenerMateriales(): Observable<string[]> {
        return this.http.get<string[]>(`${this.apiUrl}/materiales`);
    }

    // Obtener densidades
    obtenerDensidades(): Observable<string[]> {
        return this.http.get<string[]>(`${this.apiUrl}/densidades`);
    }

    // Exportar inventario a Excel
    exportarExcel(
        search?: string,
        proveedorId?: number | null,
        material?: string | null,
        densidad?: string | null,
        color?: string | null
    ): Observable<Blob> {

        let params = new HttpParams();

        if (search) {
            params = params.set('search', search);
        }

        if (proveedorId) {
            params = params.set('proveedorId', proveedorId);
        }

        if (material) {
            params = params.set('material', material);
        }

        if (densidad) {
            params = params.set('densidad', densidad);
        }

        if (color) {
            params = params.set('color', color);
        }

        return this.http.get(`${this.apiUrl}/excel`, {
            params,
            responseType: 'blob'
        });
    }
}
