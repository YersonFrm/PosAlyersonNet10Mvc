var btnActualizar = Ladda.create($('#btnActualizar')[0]);
var dataTableAuditoria;
var filtroFechaDesde = '';
var filtroFechaHasta = '';
var filtroAccion = '';
var filtroEntidad = '';

$(document).ready(function () {
    cargarDatatable();
});

function cargarDatatable() {
    dataTableAuditoria = $("#tbAuditoria").DataTable({
        responsive: true,
        autoWidth: false,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/Auditoria/Todos",
            type: "POST",
            datatype: "json",
            data: function (d) {
                d.fechaDesde = filtroFechaDesde;
                d.fechaHasta = filtroFechaHasta;
                d.accion = filtroAccion;
                d.entidad = filtroEntidad;
                return d;
            }
        },
        columns: [
            {
                data: "fecha",
                width: "15%",
                render: function (data) {
                    return new Date(data).toLocaleString('es-DO');
                }
            },
            { data: "nombreUsuario", width: "15%" },
            {
                data: "accion",
                width: "10%",
                className: "text-center",
                render: function (data) {
                    const config = {
                        'Crear': { color: 'success', icon: 'ti-plus' },
                        'Editar': { color: 'warning', icon: 'ti-edit' },
                        'Eliminar': { color: 'danger', icon: 'ti-trash' }
                    };
                    const c = config[data] ?? { color: 'secondary', icon: 'ti-question-mark' };
                    return `<span class="badge bg-${c.color}">
                                <i class="ti ${c.icon} me-1"></i>${data}
                            </span>`;
                }
            },
            { data: "entidad", width: "15%" },
            {
                data: "ipAddress",
                width: "12%",
                render: function (data) {
                    return data ?? '<span class="text-muted">—</span>';
                }
            },
            {
                data: null,
                width: "10%",
                className: "text-center",
                orderable: false,
                render: function () {
                    return `<button type="button" class="btn btn-soft-info btn-icon btnVerDetalle">
                                <i class="ti ti-eye fs-xl"></i>
                            </button>`;
                }
            }
        ],
        layout: {
            topStart: ['pageLength', featureBotonesExportarLink()],
            topEnd: 'search'
        },
        language: { ...CONFIG_FOOTER_DATATBLE },
        width: "100%"
    });
}

// ── Filtros específicos (Acción y Entidad) — no cubiertos por featureBotonesExportarLink ──

$(document).on('click', '#btnLimpiarFechas', limpiarFechas);



$(document).on('filtroFechaCambiado', function (e, data) {
    filtroFechaDesde = data.desde;
    filtroFechaHasta = data.hasta;
    dataTableAuditoria.ajax.reload();
});

$(document).on('click', '#tbAuditoria .btnVerDetalle', function () {
    const rowData = dataTableAuditoria.row($(this).closest('tr')).data();
    verDetalleAuditoria(rowData.id);
});

var vistaAuditoria;
async function verDetalleAuditoria(id) {
    await new Promise((resolve) => {
        vistaAuditoria = $.confirm({
            title: '',
            ...CONFIG_VENTAJQUERYCONFIRM_MD,
            content: function () {
                var self = this;
                return $.ajax({
                    url: '/Auditoria/VerDetalle/',
                    method: 'GET',
                    data: { Id: id }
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
                // ← no recargamos el DataTable, es solo lectura, no hay cambios que reflejar
            }
        });
    });
}

$("#btnActualizar").on("click", function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnActualizar.start();
    dataTableAuditoria.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

function limpiarFechas() {
    // ← Resetear también el estado interno del daterangepicker
    const picker = $('#filtroRangoFechaDt').data('daterangepicker');

    if (picker) {
        picker.setStartDate(moment());
        picker.setEndDate(moment());
    }

    $('#filtroRangoFechaDt').val('');
    fechaDesde = null;
    fechaHasta = null;
    dataTableAuditoria.ajax.reload();
}