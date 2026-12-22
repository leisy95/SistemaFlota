
import { Routes } from '@angular/router';

export const PRODUCCION_ROUTES: Routes = [

    {
        path: '',
        redirectTo: 'control-retal',
        pathMatch: 'full'
    },

    {
        path: 'control-retal',
        loadComponent: () =>
            import('./control-retal/seleccionar-proceso/seleccionar-proceso')
                .then(c => c.SeleccionarProceso)
    },

    {
        path: 'control-retal/listar-retal',
        loadComponent: () =>
            import('./control-retal/listar-retal/listar-retal')
                .then(c => c.ListarRetal),
    },

    {
        path: 'control-retal/registrar-movimientos',
        loadComponent: () =>
            import('./control-retal/registrar-movimientos/registrar-movimientos')
                .then(c => c.RegistrarMovimientos)
    },

    {
        path: 'control-retal/registrar-movimientos-manual',
        loadComponent: () =>
            import('./control-retal/registrar-movimiento-manual/registrar-movimiento-manual')
                .then(c => c.RegistrarMovimientoManual)
    },

    {
        path: 'control-retal/inventario-retal/listar-inventario',
        loadComponent: () =>
            import('./control-retal/inventario-retal/listar-inventario/listar-inventario')
                .then(c => c.ListarInventario),
    },

    {
        path: 'crispetas',
        loadComponent: () =>
            import('./control-crispetas/listar-crispeta/listar-crispeta')
                .then(c => c.ListarCrispeta),
    },

    {
        path: 'control-crispeta/inventario-crispeta',
        loadComponent: () =>
            import('./control-crispetas/inventario-crispeta/inventario-crispeta')
                .then(c => c.InventarioCrispeta)
    }

];
