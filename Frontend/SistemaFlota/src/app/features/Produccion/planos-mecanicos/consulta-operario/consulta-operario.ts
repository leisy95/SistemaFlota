import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConsultaOrdenPlano } from '../../../../core/models/produccion/planos-mecanicos/consulta-orden-plano.model';
import { PlanoMecanicoService } from '../../../../core/services/produccion/planos-mecanicos/plano-mecanico-service';
import { VistaPreviaPlano } from '../editor-plano/components/vista-previa-plano/vista-previa-plano';
import { Perforacion } from '../../../../core/models/produccion/planos-mecanicos/Perforadores/perforacion.model';

@Component({
  selector: 'app-consulta-operario',
  standalone: true,
  imports: [
    CommonModule,
    VistaPreviaPlano
  ],
  templateUrl: './consulta-operario.html',
  styleUrl: './consulta-operario.scss',
})
export class ConsultaOperario {

  ordenProduccion = '24000';

  consulta: ConsultaOrdenPlano | null = null;

  consultando = false;
  mensajeError = '';

  verArte = true;
  zoomLevel = 1;

  // Para consultar palabra clave
  palabraClave = '';

  constructor(
    private planoService: PlanoMecanicoService
  ) { }

  consultarOrden(): void {
    const numeroOrden = Number(this.ordenProduccion.trim());

    this.consulta = null;
    this.mensajeError = '';

    if (!numeroOrden || numeroOrden <= 0) {
      this.mensajeError = 'Ingrese un número de orden válido.';
      return;
    }

    this.consultando = true;

    this.planoService.obtenerPlanoPorOrden(numeroOrden).subscribe({
      next: (respuesta) => {
        this.consulta = respuesta;
        this.consultando = false;
      },
      error: (error) => {
        this.consulta = null;
        this.consultando = false;

        this.mensajeError =
          error.status === 404
            ? 'No se encontró un plano liberado para esta orden de producción.'
            : 'No fue posible consultar la orden. Intente nuevamente.';
      }
    });
  }

  consultarPalabraClave(): void {
    const clave = this.palabraClave.trim();

    this.consulta = null;
    this.mensajeError = '';

    if (!clave) {
      this.mensajeError = 'Ingrese una palabra clave.';
      return;
    }

    this.consultando = true;

    this.planoService.obtenerPorPalabraClave(clave).subscribe({
      next: (plano) => {
        this.consulta = {
          orden: {
            numop: 0,
            fechaop: '',
            horaop: '',
            cliente: 0,
            nombrecliente: 'Consulta por palabra clave',
            refer: '',
            descrip: '',
            canprog: 0,
            um: ''
          },
          referenciaDecodificada: plano.referencia,
          plano
        };

        this.consultando = false;
      },
      error: (error) => {
        this.consulta = null;
        this.consultando = false;

        this.mensajeError =
          error.status === 404
            ? 'No se encontró un plano liberado con esa palabra clave.'
            : 'No fue posible consultar la palabra clave. Intente nuevamente.';
      }
    });
  }

  etiquetaPerforacion(p: Perforacion): string {
    return p.nombre;
  }

  acercar(): void {
    this.zoomLevel = Math.min(this.zoomLevel + 0.15, 2.2);
  }

  alejar(): void {
    this.zoomLevel = Math.max(this.zoomLevel - 0.15, 0.7);
  }

  pantallaCompleta(elemento: HTMLElement): void {
    if (!document.fullscreenElement) {
      elemento.requestFullscreen?.();
    } else {
      document.exitFullscreen?.();
    }
  }

  confirmarRevision(): void {
    if (!this.consulta) {
      return;
    }

    alert(`Plano de la orden ${this.ordenProduccion} confirmado.`);
  }
}