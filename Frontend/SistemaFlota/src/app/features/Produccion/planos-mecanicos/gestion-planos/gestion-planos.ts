import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

export type EstadoPlano = 'Vigente' | 'Liberado' | 'Borrador' | 'Anterior';

interface Plano {
  id: number;
  clientes: string[];
  referencia: string;
  medida: string;
  palabraClave: string;
  tipo: 'Diseñado' | 'Archivo';
  subidoPor: 'Calidad' | 'Producción' | string;
  archivos: string;
  estado: EstadoPlano;
  version: number;
  fecha: string;
  observaciones: string;
}

@Component({
  selector: 'app-gestion-planos',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './gestion-planos.html',
  styleUrl: './gestion-planos.scss',
})
export class GestionPlanos implements OnInit {

  buscar = '';
  estadoFiltro = '';

  planos: Plano[] = [];

  total = 0;
  pagina = 1;
  pageSize = 10;

  constructor(
    private router: Router,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {

    const datos: Plano[] = [
      {
        id: 1,
        clientes: ['VIVERO EJEMPLO S.A.S.'],
        referencia: '2R0NE9005.0*007.0*1.30',
        medida: '155 × 510 mm',
        palabraClave: 'VGS',
        tipo: 'Diseñado',
        subidoPor: 'Calidad',
        archivos: 'PDF + Excel',
        estado: 'Vigente',
        version: 3,
        fecha: '2026-12-03',
        observaciones: 'Perforaciones superiores y asa tipo loop.'
      },
      {
        id: 2,
        clientes: ['VIVERO EJEMPLO S.A.S.'],
        referencia: '2R0NE9005.0*007.0*1.30',
        medida: '155 × 510 mm',
        palabraClave: 'VGS',
        tipo: 'Diseñado',
        subidoPor: 'Calidad',
        archivos: 'PDF',
        estado: 'Anterior',
        version: 2,
        fecha: '2026-11-20',
        observaciones: 'Versión anterior del plano.'
      },
      {
        id: 3,
        clientes: ['AGRO EJEMPLO LTDA'],
        referencia: '5R0NE0075.0*125.0*4.00',
        medida: '50 × 70 mm',
        palabraClave: 'AGV',
        tipo: 'Archivo',
        subidoPor: 'Producción',
        archivos: 'PDF + Excel',
        estado: 'Vigente',
        version: 1,
        fecha: '2026-11-28',
        observaciones: 'Plano cargado con archivo editable.'
      },
      {
        id: 4,
        clientes: ['DISTRIBUIDORA EJEMPLO'],
        referencia: '4RA810010.0*016.0*2.00',
        medida: '120 × 600 mm',
        palabraClave: 'DE120',
        tipo: 'Archivo',
        subidoPor: 'Calidad',
        archivos: 'PDF',
        estado: 'Vigente',
        version: 2,
        fecha: '2026-11-15',
        observaciones: 'Dos perforaciones circulares.'
      },
      {
        id: 5,
        clientes: ['DISTRIBUIDORA EJEMPLO'],
        referencia: '4RA810010.0*016.0*2.00',
        medida: '120 × 600 mm',
        palabraClave: 'DE120',
        tipo: 'Archivo',
        subidoPor: 'Producción',
        archivos: 'Imagen',
        estado: 'Anterior',
        version: 1,
        fecha: '2026-11-02',
        observaciones: 'Versión inicial en imagen.'
      }
    ];

    const texto = this.buscar.trim().toLowerCase();

    const filtrados = datos.filter(plano => {

      const coincideBusqueda =
        !texto ||
        plano.clientes.some(cliente =>
          cliente.toLowerCase().includes(texto)
        ) ||
        plano.referencia.toLowerCase().includes(texto) ||
        plano.medida.toLowerCase().includes(texto) ||
        plano.palabraClave.toLowerCase().includes(texto) ||
        plano.subidoPor.toLowerCase().includes(texto);

      const coincideEstado =
        !this.estadoFiltro ||
        plano.estado === this.estadoFiltro;

      return coincideBusqueda && coincideEstado;
    });

    this.total = filtrados.length;

    const inicio = (this.pagina - 1) * this.pageSize;

    this.planos = filtrados.slice(
      inicio,
      inicio + this.pageSize
    );
  }

  get totalLiberados(): number {
    return this.planos.filter(x => x.estado === 'Liberado' || x.estado === 'Vigente').length;
  }

  get totalBorradores(): number {
    return this.planos.filter(x => x.estado === 'Borrador').length;
  }

  get totalAnteriores(): number {
    return this.planos.filter(x => x.estado === 'Anterior').length;
  }

  get totalPlanos(): number {
    return this.total;
  }

  nuevoPlano(): void {
    this.router.navigate(['/produccion/planos-mecanicos/subir']);
  }

  consultarOperario(): void {
    this.router.navigate(['/produccion/planos-mecanicos/consulta']);
  }

  verPlano(item: Plano): void {
    this.router.navigate([
      '/produccion/planos-mecanicos/editor',
      item.id
    ]);
  }

  editarPlano(item: Plano): void {
    this.verPlano(item);
  }

  nuevaVersion(item: Plano): void {
    this.toastr.info(
      `Se creará una nueva versión del plano ${item.referencia} (v${item.version + 1}).`,
      'Nueva versión'
    );
  }

  paginaAnterior(): void {
    if (this.pagina > 1) {
      this.pagina--;
      this.cargar();
    }
  }

  paginaSiguiente(): void {
    if (this.pagina < this.totalPaginas) {
      this.pagina++;
      this.cargar();
    }
  }

  get totalPaginas(): number {
    return Math.ceil(this.total / this.pageSize);
  }

  get registrosInicio(): number {
    return this.total === 0
      ? 0
      : (this.pagina - 1) * this.pageSize + 1;
  }

  get registrosFin(): number {
    return Math.min(this.pagina * this.pageSize, this.total);
  }

  limpiarFiltros(): void {
    this.buscar = '';
    this.estadoFiltro = '';
    this.pagina = 1;

    this.cargar();

    this.toastr.success(
      'Filtros limpiados.',
      'OK'
    );
  }
}