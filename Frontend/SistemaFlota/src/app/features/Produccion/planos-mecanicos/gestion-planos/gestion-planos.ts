import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { PlanoMecanicoService } from '../../../../core/services/produccion/planos-mecanicos/plano-mecanico-service';
import { PlanoMecanicoListado } from '../../../../core/models/produccion/planos-mecanicos/plano-mecanico-listado.model';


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

  planos: PlanoMecanicoListado[] = [];

  total = 0;
  pagina = 1;
  pageSize = 10;

  constructor(
    private router: Router,
    private toastr: ToastrService,
    private planoService: PlanoMecanicoService
  ) { }

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.planoService.obtener(
      this.buscar.trim(),
      this.estadoFiltro,
      undefined,
      this.pagina,
      this.pageSize
    ).subscribe({
      next: (respuesta) => {
        this.planos = respuesta.items;
        this.total = respuesta.total;
      },
      error: (error) => {
        console.error('Error al cargar los planos:', error);
        this.toastr.error(
          'No fue posible cargar los planos mecánicos.',
          'Error'
        );
      }
    });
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

  crearPlano(): void {
    this.router.navigate(['/produccion/planos-mecanicos/editor/nuevo']);
  }

  consultarOperario(): void {
    this.router.navigate(['/produccion/planos-mecanicos/consulta']);
  }

  verPlano(item: PlanoMecanicoListado): void {
    this.router.navigate([
      '/produccion/planos-mecanicos/editor',
      item.id
    ]);
  }

  editarPlano(item: PlanoMecanicoListado): void {
    this.verPlano(item);
  }

  nuevaVersion(item: PlanoMecanicoListado): void {
    this.toastr.info(
      `Se creará una nueva versión del plano ${item.palabraClave} (v${item.version + 1}).`,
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