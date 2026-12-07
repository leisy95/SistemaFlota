import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../environments/environment';
import { InventarioCrispeta } from '../../../models/produccion/control-crispeta/inventario-crispeta.model';
import { RegistrarCrispeta } from '../../../models/produccion/control-crispeta/registrar-crispeta.model';
import { Crispeta } from '../../../models/produccion/control-crispeta/crispeta.model';

@Injectable({
    providedIn: 'root'
})
export class ControlCrispetaService {

    private readonly apiUrl = `${environment.apiUrl}/ControlCrispeta`;

    constructor(private http: HttpClient) { }

    // CONSULTAR INVENTARIO DISPONIBLE
    obtenerInventarioDisponible(): Observable<InventarioCrispeta[]> {
        return this.http.get<InventarioCrispeta[]>(
            `${this.apiUrl}/inventario-disponible`
        );
    }

    // REGISTRAR CRISPETA
    registrarCrispeta(datos: RegistrarCrispeta): Observable<any> {
        return this.http.post<any>(
            `${this.apiUrl}/registrar`,
            datos
        );
    }

    // CONSULTAR REGISTROS
    obtenerRegistros(): Observable<Crispeta[]> {
        return this.http.get<Crispeta[]>(
            `${this.apiUrl}/registros`
        );
    }
}