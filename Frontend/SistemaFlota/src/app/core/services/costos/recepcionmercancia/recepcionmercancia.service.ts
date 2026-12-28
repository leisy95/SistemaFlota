import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../environments/environment';
import { ConfirmarParcialmente } from '../../../models/costos/recepcion-mercancia/confirmar-parcialmente.model';


@Injectable({
    providedIn: 'root'
})
export class RecepcionMercanciaService {

    private apiUrl = `${environment.apiUrl}/RecepcionMercancia`;

    constructor(
        private http: HttpClient
    ) { }

    obtenerFormulario(
        ordenCompraId: number
    ): Observable<any> {

        return this.http.get<any>(
            `${this.apiUrl}/formulario/${ordenCompraId}`
        );
    }

    crear(data: any): Observable<any> {

        return this.http.post<any>(
            this.apiUrl,
            data
        );
    }

    obtenerPorId(id: number): Observable<any> {
        return this.http.get<any>(
            `${this.apiUrl}/${id}`
        );
    }

    obtenerPdf(id: number): Observable<Blob> {
        return this.http.get(`${this.apiUrl}/${id}/pdf`, { responseType: 'blob' });
    }

    obtenerEtiquetas(id: number): Observable<Blob> {
        return this.http.get(
            `${this.apiUrl}/${id}/etiquetas`,
            {
                responseType: 'blob'
            }
        );
    }


    // Reimprimir todas las etiquetas de una recepción confirmada
    reimprimirTodasLasEtiquetas(id: number): Observable<Blob> {
        return this.http.get(`${this.apiUrl}/${id}/etiquetas/todas`, {
            responseType: 'blob'
        });
    }

    // Confirmacion orden despues de recpcion
    confirmarRecepcion(id: number): Observable<any> {
        return this.http.put(
            `${this.apiUrl}/${id}/confirmar`,
            {}
        );
    }

    // Confirmar parcialmente y cerrar orden de compra
    confirmarParcialmente(
        id: number,
        data: ConfirmarParcialmente
    ): Observable<any> {
        return this.http.put(
            `${this.apiUrl}/${id}/confirmar-parcialmente`,
            data
        );
    }
}