import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';

import { ControlCrispetaService } from '../../../../core/services/produccion/control-crispeta/control-crispeta.service';
import { Crispeta } from '../../../../core/models/produccion/control-crispeta/crispeta.model';

// Ajusta esta ruta según la ubicación real de tu formulario.
import { FormularioRegistroCrispeta } from '../formulario-registro-crispeta/formulario-registro-crispeta';

@Component({
  selector: 'app-listar-crispeta',
  standalone: true,
  imports: [CommonModule, FormsModule, MatDialogModule],
  templateUrl: './listar-crispeta.html',
  styleUrl: './listar-crispeta.scss',
})
export class ListarCrispeta implements OnInit {

  registros: Crispeta[] = [];
  registrosFiltrados: Crispeta[] = [];

  cargando = false;

  // Filtros
  buscar = '';
  filtroMaterial = '';
  filtroTurno = '';
  fechaInicio = '';
  fechaFin = '';

  // Paginación
  paginaActual = 1;
  elementosPorPagina = 10;

  constructor(
    private crispetaService: ControlCrispetaService,
    private dialog: MatDialog,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.cargarRegistros();
  }

  cargarRegistros(): void {
    this.cargando = true;

    this.crispetaService.obtenerRegistros().subscribe({
      next: (respuesta) => {
        this.registros = respuesta;
        this.aplicarFiltros();
        this.cargando = false;
      },
      error: (error) => {
        console.error(error);
        this.toastr.error('No fue posible cargar los registros.', 'Error');
        this.cargando = false;
      }
    });
  }

  abrirFormulario(): void {
    const dialogRef = this.dialog.open(FormularioRegistroCrispeta, {
      width: '750px',
      maxWidth: '95vw',
      maxHeight: '90vh',
      disableClose: true,
      autoFocus: false
    });

    dialogRef.afterClosed().subscribe(resultado => {
      if (resultado) {
        this.toastr.success(
          'El registro de Crispeta se realizó correctamente.',
          'Registro exitoso'
        );
        this.cargarRegistros();
      }
    });
  }

  aplicarFiltros(): void {
    const texto = this.buscar.trim().toLowerCase();

    this.registrosFiltrados = this.registros.filter(registro => {
      const coincideTexto =
        !texto ||
        registro.material?.toLowerCase().includes(texto) ||
        registro.operario?.toLowerCase().includes(texto) ||
        registro.color?.toLowerCase().includes(texto) ||
        registro.densidad?.toLowerCase().includes(texto);

      const coincideMaterial =
        !this.filtroMaterial ||
        registro.material === this.filtroMaterial;

      const coincideTurno =
        !this.filtroTurno ||
        registro.turno === this.filtroTurno;

      const fecha = new Date(registro.fechaIngreso);
      const fechaRegistro = new Date(
        fecha.getFullYear(),
        fecha.getMonth(),
        fecha.getDate()
      );

      const inicio = this.fechaInicio
        ? new Date(`${this.fechaInicio}T00:00:00`)
        : null;

      const fin = this.fechaFin
        ? new Date(`${this.fechaFin}T23:59:59`)
        : null;

      const coincideFecha =
        (!inicio || fechaRegistro >= inicio) &&
        (!fin || fechaRegistro <= fin);

      return coincideTexto &&
        coincideMaterial &&
        coincideTurno &&
        coincideFecha;
    });

    this.paginaActual = 1;
  }

  limpiarFiltros(): void {
    this.buscar = '';
    this.filtroMaterial = '';
    this.filtroTurno = '';
    this.fechaInicio = '';
    this.fechaFin = '';
    this.aplicarFiltros();
  }

  get materiales(): string[] {
    return [...new Set(
      this.registros.map(x => x.material).filter(Boolean)
    )].sort();
  }

  get totalBultos(): number {
    return this.registrosFiltrados.reduce(
      (total, registro) => total + registro.bultos, 0
    );
  }

  get pesoTotal(): number {
    return this.registrosFiltrados.reduce(
      (total, registro) => total + registro.peso, 0
    );
  }

  get totalPaginas(): number {
    return Math.ceil(
      this.registrosFiltrados.length / this.elementosPorPagina
    );
  }

  get registrosPaginados(): Crispeta[] {
    const inicio = (this.paginaActual - 1) * this.elementosPorPagina;

    return this.registrosFiltrados.slice(
      inicio,
      inicio + this.elementosPorPagina
    );
  }

  get turnos(): string[] {
    return [
      ...new Set(
        this.registros
          .map(registro => registro.turno?.trim())
          .filter((turno): turno is string => !!turno)
      )
    ].sort();
  }

  cambiarPagina(pagina: number): void {
    if (pagina >= 1 && pagina <= this.totalPaginas) {
      this.paginaActual = pagina;
    }
  }

  cambiarElementosPorPagina(): void {
    this.paginaActual = 1;
  }
}