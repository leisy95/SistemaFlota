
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

    // Planos Mecánicos
    {
        path: 'planos-mecanicos',
        loadComponent: () =>
            import('./planos-mecanicos/gestion-planos/gestion-planos')
                .then(c => c.GestionPlanos)
    },

    {
        path: 'planos-mecanicos/subir',
        loadComponent: () =>
            import('./planos-mecanicos/subir-plano/subir-plano')
                .then(c => c.SubirPlano)
    },

    {
        path: 'planos-mecanicos/editor/:id',
        loadComponent: () =>
            import('./planos-mecanicos/editor-plano/editor-plano')
                .then(c => c.EditorPlano)
    },

    {
        path: 'planos-mecanicos/consulta',
        loadComponent: () =>
            import('./planos-mecanicos/consulta-operario/consulta-operario')
                .then(c => c.ConsultaOperario)
    },

    {
        path: 'planos-mecanicos/consulta/:orden',
        loadComponent: () =>
            import('./planos-mecanicos/consulta-operario/consulta-operario')
                .then(c => c.ConsultaOperario)
    },

    // Inventario Crispeta
    {
        path: 'control-crispeta/inventario-crispeta',
        loadComponent: () =>
            import('./control-crispetas/inventario-crispeta/inventario-crispeta')
                .then(c => c.InventarioCrispeta)
    }

];
