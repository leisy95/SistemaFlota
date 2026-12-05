
import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../../environments/environment';
import { FiltroMovimientosInventarioUnidad, MovimientoInventarioUnidad, RegistrarSalidaUnidad, ResultadoInventarioUnidades, ResultadoMovimientosInventarioUnidad } from '../../../../models/costos/inventario/inventario-unidad/inventario-unidad.models';


@Injectable({
    providedIn: 'root'
})
export class InventarioUnidadesService {

    private apiUrl = `${environment.apiUrl}/InventarioUnidad`;

    constructor(private http: HttpClient) { }

    // OBTENER INVENTARIO

    obtener(
        search?: string,
        proveedorId?: number | null,
        categoria?: string | null,
        color?: string | null,
        stockMinimo?: number | null,
        stockMaximo?: number | null,
        page: number = 1,
        pageSize: number = 20
    ): Observable<ResultadoInventarioUnidades> {

        let params = new HttpParams()
            .set('page', page)
            .set('pageSize', pageSize);

        if (search) params = params.set('search', search);
        if (proveedorId) params = params.set('proveedorId', proveedorId);
        if (categoria) params = params.set('categoria', categoria);
        if (color) params = params.set('color', color);

        if (stockMinimo !== null && stockMinimo !== undefined) {
            params = params.set('stockMinimo', stockMinimo);
        }

        if (stockMaximo !== null && stockMaximo !== undefined) {
            params = params.set('stockMaximo', stockMaximo);
        }

        return this.http.get<ResultadoInventarioUnidades>(
            this.apiUrl,
            { params }
        );
    }

    // OBTENER PROVEEDORES

    obtenerProveedores(): Observable<any[]> {
        return this.http.get<any[]>(
            `${this.apiUrl}/proveedores`
        );
    }

    // OBTENER CATEGORÍAS

    obtenerCategorias(): Observable<string[]> {
        return this.http.get<string[]>(
            `${this.apiUrl}/categorias`
        );
    }

    // EXPORTAR EXCEL

    exportarExcel(
        search?: string,
        proveedorId?: number | null,
        categoria?: string | null,
        color?: string | null
    ): Observable<Blob> {

        let params = new HttpParams();

        if (search) params = params.set('search', search);
        if (proveedorId) params = params.set('proveedorId', proveedorId);
        if (categoria) params = params.set('categoria', categoria);
        if (color) params = params.set('color', color);

        return this.http.get(
            `${this.apiUrl}/excel`,
            {
                params,
                responseType: 'blob'
            }
        );
    }

    // REGISTRAR SALIDA

    registrarSalida(
        dto: RegistrarSalidaUnidad
    ): Observable<{ mensaje: string }> {

        return this.http.post<{ mensaje: string }>(
            `${this.apiUrl}/registrar-salida`,
            dto
        );
    }

    // CONSULTAR MOVIMIENTOS

    obtenerMovimientos(
        filtros: FiltroMovimientosInventarioUnidad
    ): Observable<ResultadoMovimientosInventarioUnidad> {

        let params = new HttpParams()
            .set('pagina', filtros.pagina)
            .set('pageSize', filtros.pageSize);

        if (filtros.inventarioUnidadId) {
            params = params.set('inventarioUnidadId', filtros.inventarioUnidadId);
        }

        if (filtros.tipoMovimiento) {
            params = params.set('tipoMovimiento', filtros.tipoMovimiento);
        }

        if (filtros.motivo) {
            params = params.set('motivo', filtros.motivo);
        }

        if (filtros.usuario) {
            params = params.set('usuario', filtros.usuario);
        }

        if (filtros.fechaInicio) {
            params = params.set('fechaInicio', filtros.fechaInicio);
        }

        if (filtros.fechaFin) {
            params = params.set('fechaFin', filtros.fechaFin);
        }

        return this.http.get<ResultadoMovimientosInventarioUnidad>(
            `${this.apiUrl}/movimientos`,
            { params }
        );
    }
}
