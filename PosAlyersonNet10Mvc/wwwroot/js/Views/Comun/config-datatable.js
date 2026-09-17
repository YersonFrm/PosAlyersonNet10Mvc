//DATATABLE
// ← Configuracion General de dataTable 
const CONFIG_FOOTER_DATATBLE = {
    url: '/assets/plugins/datatables/es-MX.json',
    search: "",
    searchPlaceholder: "🔍 Buscar...",
    lengthMenu: "_MENU_",
    info: "Mostrando _START_ a _END_ de _TOTAL_ registros",
    infoEmpty: "Mostrando 0 a 0 de 0 registros",
    infoFiltered: "(filtrado de _MAX_ registros totales)",
    processing: '',
    loadingRecords: '<div style="text-align:center;padding:20px 0;"><div class="spinner-border text-primary" role="status" style="width:48px;height:48px;"><span class="visually-hidden">Cargando...</span></div><h5 class="text-muted mt-3">Cargando datos...</h5></div>',
    zeroRecords: '<div style="text-align:center; padding: 40px 0;"><i class="ti ti-search-off" style="font-size: 48px; color: #ccc;"></i><br><h5 class="text-muted mt-3">No se encontraron resultados</h5></div>',
    emptyTable: '<div style="text-align:center; padding: 20px 0;"><i class="ti ti-database-off" style="font-size: 48px; color: #ccc;"></i><br><h5 class="text-muted mt-3">No hay datos disponibles</h5><p class="text-muted">Comienze agregar nuevos datos.</p></div>',
    paginate: {
        first: '<i class="ti ti-chevrons-left"></i>',
        last: '<i class="ti ti-chevrons-right"></i>',
        previous: '<i class="ti ti-chevron-left"></i>',
        next: '<i class="ti ti-chevron-right"></i>'
    }
};

const CONTROLADORES_CON_REPORTES = [
    'Productos',
    'HistorialVentas',
    'MovimientosCaja',
    'GestionVentas', 
];
// ← Whitelist de controladores que SÍ tienen filtro de rango de fechas
const CONTROLADORES_CON_FILTRO_FECHA = [
    'HistorialVentas',
    'MovimientosCaja',
    'Descuentos',
    'GestionVentas',
    'EntradasMercancia',
    'Auditoria'

];

// ── Botones de exportación genéricos para DataTables 2.x ──────────────────────
/**
 * Feature de DataTables 2.x que agrega, según el controlador actual y los permisos
 * del usuario en sesión: un selector de sucursal (si tiene permiso de gestionar
 * sucursales asignadas), un rango de fechas con daterangepicker (si el controlador
 * está en CONTROLADORES_CON_FILTRO_FECHA), y botones de exportación PDF/Excel
 * (si el controlador está en CONTROLADORES_CON_REPORTES y el usuario tiene el
 * permiso de exportar reportes).
 * Al aplicar/cancelar el rango de fechas, dispara el evento 'filtroFechaCambiado'
 * en el document con { desde, hasta } en formato YYYY-MM-DD.
 * @returns {function} - Función factory que DataTables invoca para renderizar el feature.
 */
function featureBotonesExportarLink() {
    const mostrarExportacion = CONTROLADORES_CON_REPORTES.includes(controlador?.nombre) && permisosEspeciales.exportarReportes;
    const mostrarFiltroSucursal = permisosEspeciales.gestionarSucursalesAsignadas;
    const mostrarFiltroFecha = CONTROLADORES_CON_FILTRO_FECHA.includes(controlador?.nombre);
    
    return function () {
        const $div = $(`
            <div class="d-flex gap-1 align-items-center botones-exportar-dt">
                ${mostrarFiltroSucursal ?
                    `<div class="input-group">
                        <span class="input-group-text">
                            <i class="ti ti-building"></i>
                        </span>
                        <select id="filtroSucursalDt" class="form-select form-select-sm" style="width:auto;">
                            <option value="">Todas las sucursales</option>
                        </select>
                    </div>` : ''}
                ${mostrarFiltroFecha ?
                    `<div class="input-group">
                        <span class="input-group-text">
                            <i class="ti ti-calendar"></i>
                        </span>
                        <input type="text" id="filtroRangoFechaDt" class="form-control form-control-sm"
                        placeholder="📅 Rango de fechas" autocomplete="off" style="min-width:160px;" />
                        <button type="button" id="btnLimpiarFechas"
                                class="btn btn-outline-secondary">
                            <i class="ti ti-x"></i>
                        </button>
                    </div>` : ''}
                ${mostrarExportacion ?
                    `<button type="button" id="btnExportarPdf" class="btn btn-sm btn-danger">
                        <i class="ti ti-file-type-pdf me-1"></i>PDF
                    </button>
                    <button type="button" id="btnExportarExcel" class="btn btn-sm btn-success">
                        <i class="ti ti-file-spreadsheet me-1"></i>Excel
                    </button>` : ''}                
            </div>
        `);

        // ← Cargar sucursales por AJAX solo si se debe mostrar
        
        if (mostrarFiltroSucursal) {
            $.get('/Admin/Sucursales/TodasParaFiltro', function (data) {
                const $select = $div.find('#filtroSucursalDt');
                data.forEach(s => {
                    $select.append(`<option value="${s.value}">${s.text}</option>`);
                });
            });
        }

        // ← Inicializar DateRangePicker solo si se debe mostrar
        if (mostrarFiltroFecha) {

            const $input = $div.find('#filtroRangoFechaDt');

            $input.daterangepicker({
                autoUpdateInput: false,
                locale: {
                    format: 'DD/MM/YYYY',
                    cancelLabel: 'Limpiar',
                    applyLabel: 'Aplicar',
                    daysOfWeek: ['Do', 'Lu', 'Ma', 'Mi', 'Ju', 'Vi', 'Sa'],
                    monthNames: ['Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio',
                        'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre']
                },
                ranges: {
                    'Hoy': [moment(), moment()],
                    'Ayer': [moment().subtract(1, 'days'), moment().subtract(1, 'days')],
                    'Últimos 7 días': [moment().subtract(6, 'days'), moment()],
                    'Últimos 30 días': [moment().subtract(29, 'days'), moment()],
                    'Este mes': [moment().startOf('month'), moment().endOf('month')],
                    'Mes pasado': [moment().subtract(1, 'month').startOf('month'),
                    moment().subtract(1, 'month').endOf('month')]
                }
            });

            $input.on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('DD/MM/YYYY') + ' - ' + picker.endDate.format('DD/MM/YYYY'));
                $(document).trigger('filtroFechaCambiado', {
                    desde: picker.startDate.format('YYYY-MM-DD'),
                    hasta: picker.endDate.format('YYYY-MM-DD')
                });
            });

            $input.on('cancel.daterangepicker', function () {
                $(this).val('');
                $(document).trigger('filtroFechaCambiado', { desde: '', hasta: '' });
            });
        }

        return $div[0];
    };
}

// ── Child rows genérico ───────────────────────────────────────────────────────

/**
 * Este es la menu de filas para opciones de cada datatable
 * @param {string} dataTable - La instancia del datatable.
 * @param {string} tablaSelector - El nombre de la instancia del datatable.
 * @param {string} fnCrearFilaHija - lo botones a mostar. * 
 *  */
function inicializarChildRows(dataTable, tablaSelector, fnCrearFilaHija) {

    $(document).on('click', `${tablaSelector} tbody tr`, function () {
        if ($(this).hasClass('child-row')) return;

        const tr = $(this).closest('tr');
        const row = dataTable.row(tr);
        const icon = tr.find('.dt-control i');

        if (row.child.isShown()) {
            // ← Animación de cierre antes de ocultar
            tr.next('tr.child-row').find('td > div').css({
                'animation': 'childRowFadeOut 0.15s ease-out forwards'
            });

            setTimeout(function () {
                row.child.hide();
                tr.removeClass('fila-activa');
                icon.removeClass('ti-chevron-down').addClass('ti-chevron-right');
                tr.find('td').css({
                    'border-bottom': '',
                    'background-color': ''
                });
            }, 150); // ← esperar que termine la animación
        } else {
            // ← Cerrar otras primero
            dataTable.rows().every(function () {
                if (this.child.isShown()) {
                    this.child.hide();
                    const nodo = $(this.node());
                    nodo.removeClass('fila-activa')
                        .find('.dt-control i')
                        .removeClass('ti-chevron-down')
                        .addClass('ti-chevron-right');
                    nodo.find('td').css({ 'border-bottom': '', 'background-color': '' });
                }
            });

            // ← Abrir
            row.child(fnCrearFilaHija(row.data()), 'child-row').show();
            tr.addClass('fila-activa');
            icon.removeClass('ti-chevron-right').addClass('ti-chevron-down');

            // ← Solo el estilo de la fila padre que cambia dinámicamente
            tr.find('td').css({
                'border-bottom': 'none',
                'background-color': '#f0f4ff'
            });

            // ← Estilo fila hija
            tr.next('tr.child-row').find('td').css({
                'padding': '8px 16px',
                'border-top': 'none',
                'background-color': ''
            });

            tr.next('tr.child-row').find('td > div').css({
                'display': 'inline-flex',
                'align-items': 'center',
                'gap': '8px',
                'padding': '10px 16px',
                'border': '1px solid #dee2e6',
                'border-radius': '12px',
                'background-color': '#ffffff',
                'box-shadow': '0 1px 4px rgba(0,0,0,0.06)'
            });
        }
    });
}

//EXTENCION PARA EL FOOTER
$.extend(true, $.fn.dataTable.defaults, {
    "language":
    {
        url: '/assets/plugins/datatables/es-MX.json',
        search: "",
        searchPlaceholder: "🔍 Buscar...",
        lengthMenu: "_MENU_",
        info: "",
        processing: "",
        loadingRecords: "",
        zeroRecords: '<div style="text-align:center; padding: 40px 0;"><i class="ti ti-search-off" style="font-size: 48px; color: #ccc;"></i><br><h5 class="text-muted mt-3">No se encontraron resultados</h5></div>',
        emptyTable: '<div style="text-align:center; padding: 20px 0;"><i class="ti ti-database-off" style="font-size: 48px; color: #ccc;"></i><br><h5 class="text-muted mt-3">No hay datos disponibles</h5><p class="text-muted">Comienze agregar nuevos datos.</p></div>',
        paginate: {
            first: '<i class="ti ti-chevrons-left"></i>',
            last: '<i class="ti ti-chevrons-right"></i>',
            previous: '<i class="ti ti-chevron-left"></i>',
            next: '<i class="ti ti-chevron-right"></i>'
        }
    },
});
