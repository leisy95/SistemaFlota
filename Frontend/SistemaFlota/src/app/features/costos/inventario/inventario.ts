import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { ListarInventario } from './inventario-kg/listar-inventario/listar-inventario';
import { ListarInventarioUnidades } from './InventarioUnidades/listar-inventario-unidades/listar-inventario-unidades';

@Component({
  selector: 'app-inventario',
  standalone: true,
  imports: [
    CommonModule,
    ListarInventario,
    ListarInventarioUnidades
  ],
  templateUrl: './inventario.html',
  styleUrl: './inventario.scss',
})
export class Inventario {

  vista: 'kg' | 'und' = 'kg';

}
