export interface MenuItem {
    key: string;
    label: string;
    icon: string;
    ruta: string;
    modulo?: string;
    permiso?: string;
}

export const MENU_MODULOS: MenuItem[] = [

    // FLOTA

    {
        key: 'dashboard',
        label: 'Panel de control',
        icon: 'fa-solid fa-gauge-high',
        ruta: '/flota/dashboard',
        modulo: 'flota'
    },

    {
        key: 'conductores',
        label: 'Conductores',
        icon: 'fa-solid fa-id-card',
        ruta: '/flota/conductores',
        modulo: 'flota'
    },

    {
        key: 'vehiculos',
        label: 'Vehículos',
        icon: 'fa-solid fa-truck',
        ruta: '/flota/vehiculos',
        modulo: 'flota'
    },

    {
        key: 'inspecciones',
        label: 'Inspecciones',
        icon: 'fa-solid fa-clipboard-check',
        ruta: '/flota/inspecciones',
        modulo: 'flota'
    },

    {
        key: 'ver-inspecciones',
        label: 'Historial inspecciones',
        icon: 'fa-solid fa-clock-rotate-left',
        ruta: '/flota/ver-inspecciones',
        modulo: 'flota'
    },

    {
        key: 'autorizaciones',
        label: 'Autorizaciones',
        icon: 'fa-solid fa-file-circle-check',
        ruta: '/flota/autorizaciones',
        modulo: 'flota'
    },

    {
        key: 'reporte-ruta',
        label: 'Reporte en Ruta',
        icon: 'fa-solid fa-route',
        ruta: '/flota/reporte-ruta',
        modulo: 'flota'
    },

    {
        key: 'incidentes',
        label: 'Incidentes',
        icon: 'fa-solid fa-triangle-exclamation',
        ruta: '/flota/incidentes',
        modulo: 'flota'
    },

    {
        key: 'cambio-ruta',
        label: 'Cambio Ruta',
        icon: 'fa-solid fa-map-location-dot',
        ruta: '/flota/cambio-ruta',
        modulo: 'flota'
    },

    {
        key: 'solicitud-taller',
        label: 'Solicitud taller',
        icon: 'fa-solid fa-screwdriver-wrench',
        ruta: '/flota/solicitud-taller',
        modulo: 'flota'
    },

    {
        key: 'mantenimiento',
        label: 'Mantenimiento',
        icon: 'fa-solid fa-gears',
        ruta: '/flota/mantenimiento',
        modulo: 'flota'
    },

    {
        key: 'documentos',
        label: 'Documentos',
        icon: 'fa-solid fa-folder-open',
        ruta: '/flota/documentos',
        modulo: 'flota'
    },

    {
        key: 'encuesta-fatiga',
        label: 'Encuesta fatiga',
        icon: 'fa-solid fa-clipboard-question',
        ruta: '/flota/encuesta-fatiga',
        modulo: 'flota'
    },

    {
        key: 'checklist',
        label: 'Checklist',
        icon: 'fa-solid fa-list-check',
        ruta: '/flota/checklist',
        modulo: 'flota'
    },

    {
        key: 'centro-informacion',
        label: 'Centro informacion',
        icon: 'fa-solid fa-circle-info',
        ruta: '/configuracion/centro-informacion',
        modulo: 'flota'
    },

    // SST / RRHH

    {
        key: 'rrhh-seguimientos',
        label: 'Seguimientos SST',
        icon: 'fa-solid fa-people-group',
        ruta: '/rrhh/rrhh-seguimientos',
        modulo: 'rrhh'
    },

    // CALIDAD

    {
        key: 'calidad-cyreles',
        label: 'Cyreles',
        icon: 'fa-solid fa-box',
        ruta: '/calidad/calidad-cyreles',
        modulo: 'calidad'
    },

    {
        key: 'calidad-formatos',
        label: 'Formatos',
        icon: 'fa-solid fa-file-lines',
        ruta: '/calidad/calidad-formatos',
        modulo: 'calidad'
    },

    {
        key: 'extrusion',
        label: 'Extrusión',
        icon: 'fa-solid fa-industry',
        ruta: '/calidad/extrusion',
        modulo: 'calidad'
    },

    {
        key: 'impresion',
        label: 'Impresión',
        icon: 'fa-solid fa-print',
        ruta: '/calidad/impresion',
        modulo: 'calidad'
    },

    {
        key: 'sellado',
        label: 'Sellado',
        icon: 'fa-solid fa-stamp',
        ruta: '/calidad/sellado',
        modulo: 'calidad'
    },

    {
        key: 'precorte',
        label: 'Precorte',
        icon: 'fa-solid fa-scissors',
        ruta: '/calidad/precorte',
        modulo: 'calidad'
    },

    {
        key: 'opciones-formulario',
        label: 'Opciones de Formularios',
        icon: 'fa-solid fa-sliders',
        ruta: '/calidad/admin-opciones-formulario',
        modulo: 'calidad'
    },

    {
        key: 'mejor-rendimiento',
        label: 'Mejor Rendimiento',
        icon: 'fa-solid fa-chart-line',
        ruta: '/calidad/mejor-rendimiento',
        modulo: 'calidad'
    },

    {
        key: 'gestion-snc',
        label: 'Gestión S.N.C.',
        icon: 'fa-solid fa-triangle-exclamation',
        ruta: '/calidad/gestion-snc',
        modulo: 'calidad'
    },

    // CONTROL DE ENVÍOS

    {
        key: 'trazabilidad',
        label: 'Trazabilidad',
        icon: 'fa-solid fa-route',
        ruta: '/control-envios/trazabilidad',
        modulo: 'control-envios'
    },

    {
        key: 'costos-flete',
        label: 'Costos Flete',
        icon: 'fa-solid fa-money-bill-transfer',
        ruta: '/control-envios/costos-flete',
        modulo: 'control-envios'
    },

    {
        key: 'pedidos',
        label: 'Pedidos',
        icon: 'fa-solid fa-file-invoice',
        ruta: '/control-envios/pedidos',
        modulo: 'control-envios'
    },

    // REPORTES

    {
        key: 'auditoria',
        label: 'Auditoria',
        icon: 'fa-solid fa-magnifying-glass-chart',
        ruta: '/reportes/auditoria',
        modulo: 'reportes'
    },

    // CONFIGURACIÓN

    {
        key: 'configuracion',
        label: 'Configuracion',
        icon: 'fa-solid fa-gear',
        ruta: '/configuracion/configuracion',
        modulo: 'configuracion'
    },

    {
        key: 'contactos-notificacion',
        label: 'Contactos',
        icon: 'fa-solid fa-address-book',
        ruta: '/configuracion/contactos-notificacion',
        modulo: 'configuracion'
    },

    {
        key: 'vinculaciones-flotachat',
        label: 'Vincular FlotaChat',
        icon: 'fa-solid fa-link',
        ruta: '/configuracion/vinculaciones-flotachat',
        modulo: 'configuracion'
    },

    {
        key: 'usuarios',
        label: 'Usuarios',
        icon: 'fa-solid fa-users',
        ruta: '/configuracion/usuarios',
        modulo: 'configuracion'
    },

    // MATERIALES - PROVEEDORES

    {
        key: 'dashboard-compras',
        label: 'Dashboard Compras',
        icon: 'fa-solid fa-chart-line',
        ruta: '/costos/dashboard-compras',
        modulo: 'costos'
    },

    {
        key: 'proveedores-materiales',
        label: 'Prov - Materiales',
        icon: 'fa-solid fa-truck-field',
        ruta: '/costos/proveedores-materiales',
        modulo: 'costos'
    },

    {
        key: 'orden-compra',
        label: 'Ord - Compra',
        icon: 'fa-solid fa-cart-shopping',
        ruta: '/costos/orden-compra',
        modulo: 'costos'
    },

    {
        key: 'recepcion-mercancia',
        label: 'Re - Mercancia',
        icon: 'fa-solid fa-boxes-stacked',
        ruta: '/costos/recepcion-mercancia',
        modulo: 'costos'
    },

    {
        key: 'inventario-general',
        label: 'Inventario General',
        icon: 'fa-solid fa-warehouse',
        ruta: '/costos/inventario-general',
        modulo: 'costos',
        permiso: 'inventario'
    },

    {
        key: 'traslados',
        label: 'Traslados',
        icon: 'fa-solid fa-arrow-right-arrow-left',
        ruta: '/costos/traslados',
        modulo: 'costos'
    },

    {
        key: 'historial-movimientos',
        label: 'Historial Movimientos',
        icon: 'fa-solid fa-clock-rotate-left',
        ruta: '/costos/historial-movimientos',
        modulo: 'costos'
    },

    // COMPRAS - MÓDULO 2


    {
        key: 'proveedores',
        label: 'Proveedores',
        icon: 'fa-solid fa-user-tie',
        ruta: '/compras/2/proveedores',
        modulo: 'compras-2',
        permiso: 'proveedores-no-formalizados'
    },
    {
        key: 'materiales',
        label: 'Materiales',
        icon: 'fa-solid fa-boxes-stacked',
        ruta: '/compras/2/materiales',
        modulo: 'compras-2',
        permiso: 'materiales-no-formalizados'
    },
    {
        key: 'ordenes-compras',
        label: 'Ord - Compras',
        icon: 'fa-solid fa-file-invoice-dollar',
        ruta: '/compras/2/ordenes-compras',
        modulo: 'compras-2',
        permiso: 'ordenes-compras-no-formalizadas'
    },
    {
        key: 'recepcion-mercancias',
        label: 'Rep - Mercancias',
        icon: 'fa-solid fa-truck-ramp-box',
        ruta: '/compras/2/recepcion-mercancias',
        modulo: 'compras-2',
        permiso: 'recepcion-compras-no-formalizadas'
    },
    {
        key: 'inventario',
        label: 'Inventario',
        icon: 'fa-solid fa-warehouse',
        ruta: '/compras/2/inventario',
        modulo: 'compras-2',
        permiso: 'inventario-compras-no-formalizadas'
    },
    {
        key: 'traslados',
        label: 'Traslados',
        icon: 'fa-solid fa-right-left',
        ruta: '/compras/2/traslados',
        modulo: 'compras-2',
        permiso: 'traslado-compras-no-formalizadas'
    },

    // CONTROL - PRODUCCIÓN
    {
        key: 'control-retal',
        label: 'Control de Retal',
        icon: 'fa-solid fa-recycle',
        ruta: '/produccion/control-retal',
        modulo: 'produccion'
    },
    {
        key: 'listar-retal',
        label: 'Movimientos de Retal',
        icon: 'fa-solid fa-list',
        ruta: '/produccion/control-retal/listar-retal',
        modulo: 'produccion'
    },
    {
        key: 'inventario-retal',
        label: 'Inventario de Retal',
        icon: 'fa-solid fa-warehouse',
        ruta: '/produccion/control-retal/inventario-retal/listar-inventario',
        modulo: 'produccion'
    },
    {
        key: 'control-crispetas',
        label: 'Control de Crispetas',
        icon: 'fa-solid fa-box',
        ruta: '/produccion/crispetas',
        modulo: 'produccion'
    },
    {
        key: 'inventario-crispeta',
        label: 'Inventario de Crispeta',
        icon: 'fa-solid fa-warehouse',
        ruta: '/produccion/control-crispeta/inventario-crispeta',
        modulo: 'produccion'
    },
    {
        key: 'planos-mecanicos',
        label: 'Planos Mecánicos',
        icon: 'fa-solid fa-ruler-combined',
        ruta: '/produccion/planos-mecanicos',
        modulo: 'produccion'
    },
    {
        key: 'consulta-planos-operario',
        label: 'Consulta de Planos',
        icon: 'fa-solid fa-magnifying-glass-chart',
        ruta: '/produccion/planos-mecanicos/consulta',
        modulo: 'produccion'
    },

    // INVENTARIO - BODEGA
    {
        key: 'dashboard-bodega',
        label: 'Dashboard',
        icon: 'fa-solid fa-chart-pie',
        ruta: '/inventario-bodega/dashboard-bodega',
        modulo: 'inventario-bodega',
        permiso: 'dashboard-bodega',
    },
    {
        key: 'listar-inventario',
        label: 'Inventario',
        icon: 'fa-solid fa-boxes-stacked',
        ruta: '/inventario-bodega/listar-inventario',
        modulo: 'inventario-bodega',
        permiso: 'listar-inventario',
    },
    {
        key: 'registrar-entrada',
        label: 'Registrar entrada',
        icon: 'fa-solid fa-box-open',
        ruta: '/inventario-bodega/registrar-entrada',
        modulo: 'inventario-bodega',
        permiso: 'registrar-entrada',
    },
    {
        key: 'entradas',
        label: 'Mostrar entradas',
        icon: 'fa-solid fa-dolly',
        ruta: '/inventario-bodega/mostrar-entradas',
        modulo: 'inventario-bodega',
        permiso: 'entradas',
    },
    {
        key: 'salidas',
        label: 'Registro de salidas',
        icon: 'fa-solid fa-truck-ramp-box',
        ruta: '/inventario-bodega/registro-salidas',
        modulo: 'inventario-bodega',
        permiso: 'salidas',
    },
    {
        key: 'listar-clientes',
        label: 'Listar clientes',
        icon: 'fa-solid fa-users',
        ruta: '/inventario-bodega/listar-clientes',
        modulo: 'inventario-bodega',
        permiso: 'listar-clientes',
    },
    {
        key: 'historial-movimientos-bodega',
        label: 'Historial movimientos',
        icon: 'fa-solid fa-clock-rotate-left',
        ruta: '/inventario-bodega/historial-movimientos',
        modulo: 'inventario-bodega',
        permiso: 'historial-movimientos-bodega',
    },

    // HISTORIAL ODO
    {
        key: 'historial-odo-pedido-compra',
        label: 'Pedido Compra',
        icon: 'fa-solid fa-cart-shopping',
        ruta: '/historial-odo/pedido-compra',
        modulo: 'historial-odo'
    },

    {
        key: 'historial-odo-movimiento-producto',
        label: 'Movimiento Producto',
        icon: 'fa-solid fa-right-left',
        ruta: '/historial-odo/movimiento-producto',
        modulo: 'historial-odo'
    },

];
