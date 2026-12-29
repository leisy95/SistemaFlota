import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConsultaOrdenPlano } from '../../../../core/models/produccion/planos-mecanicos/consulta-orden-plano.model';
import { PlanoMecanicoService } from '../../../../core/services/produccion/planos-mecanicos/plano-mecanico-service';
import { VistaPreviaPlano } from '../editor-plano/components/vista-previa-plano/vista-previa-plano';
import { Perforacion } from '../../../../core/models/produccion/planos-mecanicos/Perforadores/perforacion.model';

type OrigenPlano = 'orden' | 'palabra-clave' | null;

@Component({
  selector: 'app-consulta-operario',
  standalone: true,
  imports: [CommonModule, VistaPreviaPlano],
  templateUrl: './consulta-operario.html',
  styleUrl: './consulta-operario.scss',
})
export class ConsultaOperario {
  ordenProduccion = '';
  ordenConsultada = '';
  palabraClave = '';
  palabraClaveAplicada = '';

  consulta: ConsultaOrdenPlano | null = null;
  observacionOrden = '';
  origenPlano: OrigenPlano = null;
  requierePalabraClave = false;

  consultando = false;
  buscandoClave = false;
  mensajeError = '';

  verArte = true;
  zoomLevel = 1;

  constructor(private planoService: PlanoMecanicoService) { }

  consultarOrden(): void {
    const numeroOrden = Number(this.ordenProduccion.trim());

    this.resetEstadoConsulta();

    if (!Number.isInteger(numeroOrden) || numeroOrden <= 0) {
      this.mensajeError = 'Ingrese un número de orden válido.';
      return;
    }

    this.consultando = true;

    this.planoService.obtenerPlanoPorOrden(numeroOrden).subscribe({
      next: (respuesta) => {
        this.ordenConsultada = String(numeroOrden);
        this.consulta = respuesta;
        this.observacionOrden = this.extraerObservacion(respuesta);

        if (respuesta.plano) {
          this.origenPlano = 'orden';
          this.requierePalabraClave = false;
        } else {
          this.origenPlano = null;
          this.requierePalabraClave = true;
          this.palabraClave = this.extraerClaveSugerida(this.observacionOrden);
        }

        this.consultando = false;
      },
      error: (error) => {
        this.consultando = false;
        this.mensajeError =
          error.status === 404
            ? 'No se encontró la orden de producción en v_produccion.'
            : 'No fue posible consultar la orden. Intente nuevamente.';
      },
    });
  }

  consultarPalabraClave(): void {
    const consultaActual = this.consulta;
    const clave = this.normalizarClave(this.palabraClave);

    this.mensajeError = '';

    if (!consultaActual) {
      this.mensajeError = 'Primero consulte una orden de producción.';
      return;
    }

    if (!clave) {
      this.mensajeError = 'Ingrese una palabra clave.';
      return;
    }

    this.buscandoClave = true;

    this.planoService.obtenerPorPalabraClave(clave).subscribe({
      next: (plano) => {
        this.consulta = {
          ...consultaActual,
          plano,
        };
        this.palabraClave = clave;
        this.palabraClaveAplicada = clave;
        this.origenPlano = 'palabra-clave';
        this.requierePalabraClave = false;
        this.buscandoClave = false;
      },
      error: (error) => {
        this.buscandoClave = false;
        this.mensajeError =
          error.status === 404
            ? 'No se encontró un plano liberado con esa palabra clave.'
            : 'No fue posible consultar la palabra clave. Intente nuevamente.';
      },
    });
  }

  etiquetaPerforacion = (p: Perforacion): string => p.nombre;

  acercar(): void {
    this.zoomLevel = Math.min(Number((this.zoomLevel + 0.15).toFixed(2)), 2.2);
  }

  alejar(): void {
    this.zoomLevel = Math.max(Number((this.zoomLevel - 0.15).toFixed(2)), 0.7);
  }

  pantallaCompleta(elemento: HTMLElement): void {
    if (!document.fullscreenElement) {
      elemento.requestFullscreen?.();
    } else {
      document.exitFullscreen?.();
    }
  }

  confirmarRevision(): void {
    if (!this.consulta?.plano) {
      return;
    }

    const orden = this.ordenConsultada || this.ordenProduccion;
    alert(`Plano de la orden ${orden} confirmado.`);
  }

  private resetEstadoConsulta(): void {
    this.consulta = null;
    this.ordenConsultada = '';
    this.observacionOrden = '';
    this.origenPlano = null;
    this.requierePalabraClave = false;
    this.palabraClave = '';
    this.palabraClaveAplicada = '';
    this.mensajeError = '';
  }

  private normalizarClave(valor: string): string {
    return valor.trim().replace(/^#+/, '').toUpperCase();
  }

  private extraerClaveSugerida(observacion: string): string {
    const match = observacion.match(/#([A-Za-z0-9_-]+)/);
    return match ? match[1].toUpperCase() : '';
  }

  private extraerObservacion(respuesta: ConsultaOrdenPlano): string {
    const raw = respuesta as ConsultaOrdenPlano & {
      observacion?: string | null;
      observacionJefePlanta?: string | null;
      observacionOrden?: string | null;
    };
    return (
      raw.observacionJefePlanta ??
      raw.observacionOrden ??
      raw.observacion ??
      ''
    ).trim();
  }
}
