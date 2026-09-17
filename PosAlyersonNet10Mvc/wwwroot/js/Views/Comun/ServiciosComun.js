 
/**
 * Envía cualquier formulario al servidor.
 * @param {string} url - URL del controlador.
 * @param {jQuery} $form - Formulario jQuery.
 * @returns {Promise}
 */
function GuardarPost(url, $form) {
    return new Promise((resolve, reject) => {
        $form.ajaxSubmit({
            url: url,
            type: 'POST',
            dataType: 'JSON',
            success: (data) => resolve(data),
            error: (xhr, status, err) => reject({ xhr, status, err })
        });
    });
}


// ── Modal genérico de mantenimiento ───────────────────────────────────────────
/**
 * @param {string} url - Endpoint del mantenimiento (ej: '/Ventas/Cajas/Mantenimiento/')
 * @param {string|Guid} id - Id del registro (Guid.Empty o '' para crear nuevo)
 * @param {object} dataTable - Instancia del DataTable a recargar al cerrar
 * @param {function} [onCloseCallback] - Callback opcional adicional al cerrar
 * @returns {Promise<any>} - La instancia de $.confirm
 */
async function abrirMantenimiento(url, extraData = {}, dataTable, size = 'md', onCloseCallback) {
    let vista;

    const config = size === 'sm' ? CONFIG_VENTAJQUERYCONFIRM_SM
                : size === 'lg' ? CONFIG_VENTAJQUERYCONFIRM_LG
            : CONFIG_VENTAJQUERYCONFIRM_MD;

    await new Promise((resolve) => {
        vista = $.confirm({
            title: '',
            ...config,
            content: function () {
                var self = this;
                return $.ajax({
                    url: url,
                    method: 'GET',
                    data: extraData
                }).done(function (response) {
                    $('.jconfirm-buttons').hide();
                    self.setContent(response);
                    resolve();
                }).fail(function (xhr) {
                    let mensaje = "Ocurrió un error inesperado.";
                    try {
                        const json = JSON.parse(xhr.responseText);
                        if (json.mensaje) mensaje = json.mensaje;
                    } catch (e) { }
                    self.setContent(`
                        <div class="alert alert-danger">
                            <i class="ti ti-alert-circle me-2"></i>${mensaje}
                        </div>`);
                    resolve();
                });
            },
            buttons: {},
            onClose: function () {
                if (dataTable) dataTable.ajax.reload();
                if (typeof onCloseCallback === 'function') onCloseCallback();
            }
        });
    });

    return vista;
}

async function GuardadEntidad(Url, Entidad, callback) {
    try {
        const resultado = await Entidad.ajaxSubmit({
            dataType: 'JSON',
            type: 'POST',
            url: Url,
            cache: false,
            success: function (data) {
                callback(data);
            },
            error: function (xhr, resp, text) {

                if ([401, 403].includes(xhr.status)) {

                    const data = xhr.responseJSON;

                    if (!data) return;

                    const botones = xhr.status === 401
                        ? {
                            iniciarSesion: {
                                text: 'Ir al Login',
                                btnClass: 'btn-primary',
                                action: function () {
                                    window.location.href = '/Admin/Usuarios/Login';
                                }
                            }
                        }
                        : {
                            cerrar: {
                                text: 'Entendido',
                                btnClass: 'btn-light'
                            }
                        };

                    $.confirm({
                        title: false,
                        closeIcon: false,
                        content: data.htmlBody ?? data.mensaje,
                        columnClass: 'col-md-4 col-md-offset-4',
                        buttons: botones
                    });
                }
            }            
        });

    } catch (error) {
        console.error('Error:', error);
    }
}

function EliminarEntidad(url, callback) {
    try {
        $.ajax({
            url: url,
            type: 'DELETE',
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            success: function (data) {
                callback(data);
            },
            error: function () {
                callback('Ocurrió un error inesperado.');
            }
        });
    } catch (e) {
        MensajeVentanaError(e);
    }
    
}

var Toast;
$(document).ready(function () {
    $.ajaxSetup({
        headers: {
            'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
        }
    });

    Toast = Swal.mixin({
        toast: true,
        position: "top-end",
        showConfirmButton: false,
        timer: 3000,
        timerProgressBar: true,
        didOpen: (toast) => {
            toast.onmouseenter = Swal.stopTimer;
            toast.onmouseleave = Swal.resumeTimer;
        }
    });
})

toastr.options = {
    "closeButton": true,
    "debug": false,
    "newestOnTop": false,
    "progressBar": true,
    "positionClass": "toast-top-right",
    "preventDuplicates": false,
    "onclick": null,
    "showDuration": "300",
    "hideDuration": "1000",
    "timeOut": "2000",
    "extendedTimeOut": "1000",
    "showEasing": "swing",
    "hideEasing": "linear",
    "showMethod": "fadeIn",
    "hideMethod": "fadeOut"
}


//TOASTR
function mensajeOk(mensaje) { Command: toastr["success"](mensaje) }

function mensajeError(mensaje) { Command: toastr["error"](mensaje) }

function mensajeAdvertencia(mensaje) { Command: toastr["warning"](mensaje) }


//JQUERY-CONFIRM
function MensajeVentanaOk(mensaje) {
    return new Promise((resolve) => {
        $.confirm({
            title: 'Éxito',
            content: mensaje,
            type: 'green',
            typeAnimated: true,
            icon: 'ti ti-circle-check',
            buttons: {
                Aceptar: {
                    btnClass: 'btn-green',
                    action: function () {
                        resolve();
                    }
                }
            }
        });
    });
}

function MensajeVentanaError(mensaje) {

    mensaje = AcondiocionarMensaje(mensaje);

    return new Promise((resolve) => {
        $.confirm({
            title: 'Error',
            content: mensaje,
            type: 'red',
            typeAnimated: true,
            icon: 'ti ti-circle-x',
            buttons: {
                Aceptar: {
                    btnClass: 'btn-red',
                    action: function () {
                        resolve();
                    }
                }
            }
        });
    });
}

function MensajeVentanaAdvertencia(mensaje) {

    mensaje = AcondiocionarMensaje(mensaje);

    return new Promise((resolve) => {
        $.confirm({
            title: 'Advertencia',
            content: mensaje,
            type: 'orange',
            typeAnimated: true,
            icon: 'ti ti-alert-triangle',
            buttons: {
                Aceptar: {
                    btnClass: 'btn-orange',
                    action: function () {
                        resolve();
                    }
                }
            }
        });
    });
}

function MensajeEliminar() {
    return new Promise((resolve) => {
        $.confirm({
            title: 'Eliminar',
            content: 'Esta seguro que desea realizar esta operación ?',
            type: 'red',
            typeAnimated: true,
            icon: 'ti ti-trash',
            buttons: {
                Si: {
                    text: 'Confirmar',
                    btnClass: 'btn-red',
                    action: function () {
                        resolve(true);
                    }
                },
                Cancelar: {
                    btnClass: 'btn-default',
                    action: function () {
                        resolve(false);
                    }
                }
            }
        });
    });
}

function MensajeDesactivar() {
    return new Promise((resolve) => {
        $.confirm({
            title: 'Desactivar/Anular',
            content: '<strong> Esta seguro que desea realizar esta operación ? </strong>',
            type: 'red',
            typeAnimated: true,
            icon: 'ti ti-trash',
            buttons: {
                Si: {
                    text: 'Confirmar',
                    btnClass: 'btn-red',
                    action: function () {
                        resolve(true);
                    }
                },
                Cancelar: {
                    btnClass: 'btn-default',
                    action: function () {
                        resolve(false);
                    }
                }
            }
        });
    });
}

function MensajePregunta(titulo, mensaje) {
    return new Promise((resolve) => {
        $.confirm({
            title: titulo,
            content: `<strong> ${mensaje} </strong>`,
            type: 'orange',
            typeAnimated: true,
            icon: 'ti ti-help-octagon',
            buttons: {
                Si: {
                    text: 'Confirmar',
                    btnClass: 'btn-blue',
                    action: function () {
                        resolve(true);
                    }
                },
                Cancelar: {
                    text: 'Cancelar',
                    btnClass: 'btn-red',
                    action: function () {
                        resolve(false);
                    }
                }
            }
        });
    });
}

function AcondiocionarMensaje(mensaje) {

    let lista = typeof mensaje === 'string'
        ? mensaje.split('\n').filter(e => e.trim() !== '')
        : mensaje;

    let html = '<ol style="text-align:left; margin:0; padding-left:20px;">';
    lista.forEach(e => {
        html += `<li>${e.trim()}</li>`;
    });
    html += '</ol>';

    return html;
}

// ── Config base compartida ────────────────────────────────────────────────────
const CONFIG_VENTAJQUERYCONFIRM_BASE = {
    containerFluid: true,
    type: 'green',
    typeAnimated: true,
    closeIcon: true,
    closeIconClass: 'ti ti-square-x',
    animateFromElement: false,
    animation: 'scale',
    closeAnimation: 'scale',
    animationSpeed: 300,
    theme: 'modern',
    useBootstrap: false,
    contentPaneMaxHeight: '70vh'
};

// ── Small — formularios cortos ────────────────────────
const CONFIG_VENTAJQUERYCONFIRM_SM = {
    ...CONFIG_VENTAJQUERYCONFIRM_BASE,
    columnClass: 'col-md-7 col-lg-6',
    boxWidth: '45%'
};

// ── Medium — formularios medianos ─────────────────────
const CONFIG_VENTAJQUERYCONFIRM_MD = {
    ...CONFIG_VENTAJQUERYCONFIRM_BASE,
    columnClass: 'col-md-10 col-lg-9',
    boxWidth: '60%'
};

// ── Large — formularios grandes ─────────────────────
const CONFIG_VENTAJQUERYCONFIRM_LG = {
    ...CONFIG_VENTAJQUERYCONFIRM_BASE,
    columnClass: 'col-md-12 col-lg-12',
    boxWidth: '80%'
};

// ← Mantener el nombre original para no romper el código existente
const CONFIG_VENTAJQUERYCONFIRM = CONFIG_VENTAJQUERYCONFIRM_MD;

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

function formatoMonedaRD(valor) {
    if (valor == null || isNaN(valor)) return "RD$ 0.00";
    return new Intl.NumberFormat("es-DO", {
        style: "currency",
        currency: "DOP"
    }).format(valor);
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

function cerrarSesion() {
    $.ajax({
        url: '/Admin/Usuarios/CerrarSession',
        method: 'POST',
        success: function (response) {
            if (response.redirectUrl) {
                window.location.href = response.redirectUrl;
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al cerrar sesión", error);
        }
    });
}

// ── Overlay de carga global ───────────────────────────────────────────────────
(function () {
    const overlay = document.getElementById('overlayGlobal');

    // Mostrar al navegar a otra página
    document.addEventListener('click', function (e) {
        const link = e.target.closest('a');
        if (!link) return;

        const href = link.getAttribute('href');
        if (!href) return;

        // Ignorar: anclas, javascript:void, # , target="_blank", dropdown toggles
        if (href.startsWith('#') ||
            href.startsWith('javascript') ||
            link.target === '_blank' ||
            link.hasAttribute('data-bs-toggle') ||
            link.hasAttribute('data-bs-dismiss')) return;

        overlay.style.display = 'flex';
    });

    // Mostrar al enviar formularios de navegación
    document.addEventListener('submit', function (e) {
        const form = e.target;
        // Ignorar formularios AJAX (los que usan procesarGuardado)
        if (form.id && form.id.startsWith('FormMantenimiento')) return;
        overlay.style.display = 'flex';
    });

    // Ocultar cuando la página termina de cargar
    window.addEventListener('load', function () {
        overlay.style.display = 'none';
    });

    // Ocultar si el usuario regresa con el botón atrás del navegador
    window.addEventListener('pageshow', function () {
        overlay.style.display = 'none';
    });
})();