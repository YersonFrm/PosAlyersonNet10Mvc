$(document).ready(function () {
    cargarDatatable();
});

var btnAgregar = Ladda.create($('#btnAgregar')[0]);
var btnActualizar = Ladda.create($('#btnActualizar')[0]);
var filtroSucursalId = null;
var filtroFechaDesde = null;
var filtroFechaHasta = null;

var dataTableEntradas;
function cargarDatatable() {
    dataTableEntradas = $("#tbEntradasMercancia").DataTable({
        responsive: true,
        autoWidth: false,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/EntradasMercancia/Todos",
            type: "POST",
            datatype: "json",
            data: function (d) {
                d.sucursalId = filtroSucursalId
                d.fechaDesde = filtroFechaDesde
                d.fechaHasta = filtroFechaHasta
                return d;
            }
        },
        columns: [
            { data: "numeroFactura", width: "15%" },
            { data: "proveedor", width: "20%" },
            {
                data: "fecha",
                width: "12%",
                render: function (data) {
                    return new Date(data).toLocaleDateString('es-DO');
                }
            },
            {
                data: "total",
                width: "12%",
                className: "text-end",
                render: function (data) {
                    return new Intl.NumberFormat('es-DO', {
                        style: 'currency', currency: 'DOP'
                    }).format(data);
                }
            },
            {
                data: "estado",
                width: "10%",
                className: "text-center",
                render: function (data) {
                    const config = {
                        'Borrador': { color: 'warning', icon: 'ti-pencil' },
                        'Confirmada': { color: 'success', icon: 'ti-check' },
                        'Anulada': { color: 'danger', icon: 'ti-ban' }
                    };
                    const c = config[data] ?? { color: 'secondary', icon: 'ti-question-mark' };
                    return `<span class="badge bg-${c.color}">
                                <i class="ti ${c.icon} me-1"></i>${data}
                            </span>`;
                }
            },
            { data: "usuario", width: "15%" },
            {
                data: "nombreSucursal",
                width: "12%",
                 visible: esSuperAdmin || permisosEspeciales.gestionarSucursalesAsignadas,
                render: function (data) {
                    return `<span class="badge bg-info-subtle text-info">
                            <i class="ti ti-building me-1"></i>${data ?? '—'}
                        </span>`;
                } 
            }

        //  {
        //        data: null,
        //        width: "10%",
        //        className: "text-center",
        //        orderable: false,
        //        render: function (data) {
        //            let botones = `<button type="button" class="btn btn-soft-success btn-icon btnEditar">
        //                                <i class="ti ti-edit fs-xl"></i>
        //                           </button>`;


        //            if (data.estado === 'Confirmada') {
        //                botones = `<button type="button" class="btn btn-soft-warning btn-icon btnReabrir ms-1"
        //                                title="Reabrir entrada">
        //                            <i class="ti ti-lock-open fs-xl"></i>
        //                        </button>`;
        //            }
        //            if (data.estado === 'Borrador') {
        //                botones += `<button type="button" class="btn btn-soft-primary btn-icon btnConfirmar ms-1">
        //                                <i class="ti ti-check fs-xl"></i>
        //                            </button>`;
        //            }
        //            if (data.estado !== 'Anulada') {
        //                botones += `<button type="button" class="btn btn-soft-danger btn-icon btnAnular ms-1">
        //                                <i class="ti ti-ban fs-xl"></i>
        //                            </button>`;
        //            }
        //            else
        //            {
        //                botones = '';
        //            }


        //            botones += `<button type="button" class="btn btn-soft-info btn-icon btnVerFactura ms-1"
        //                            title="Ver factura">
        //                        <i class="ti ti-eye fs-xl"></i>
        //                    </button>
        //                    <button type="button" class="btn btn-soft-secondary btn-icon btnDescargarFactura ms-1"
        //                            title="Descargar factura">
        //                        <i class="ti ti-download fs-xl"></i>
        //                    </button>`;

        //            return botones;
        //        }
        //    }
        ],
        language: {
            ...CONFIG_FOOTER_DATATBLE
        },

        layout: {
            topStart: ['pageLength',featureBotonesExportarLink()],
            topEnd: 'search'
        },

        width: "100%"
    });

    inicializarChildRows(
        dataTableEntradas,
        '#tbEntradasMercancia',
            function (data) {
                let botones = `<div class="d-flex align-items-center justify-content-end gap-1">
                        <button type="button" class="btn btn-soft-success btn-icon btnEditar"
                               title="Editar">
                           <i class="ti ti-edit fs-xl"></i>
                       </button>`;

                if (permisosEspeciales.confirmarentradamercancias && data.estado === 'Borrador') {
                    botones += `<button type="button" class="btn btn-soft-primary btn-icon btnConfirmar"
                                title="Confirmar">
                            <i class="ti ti-check fs-xl"></i>
                        </button>`;
                }

                // ← Reabrir solo con permiso especial
                if (permisosEspeciales.reabrirEntrada && data.estado === 'Confirmada') {
                    botones += `<button type="button" class="btn btn-soft-warning btn-icon btnReabrir"
                                title="Reabrir entrada">
                            <i class="ti ti-lock-open fs-xl"></i>
                        </button>`;
                }

                if (permisosEspeciales.anularentradamercancias && data.estado !== 'Anulada') {
                    botones += `<button type="button" class="btn btn-soft-danger btn-icon btnAnular"
                                title="Anular">
                            <i class="ti ti-ban fs-xl"></i>
                        </button>`;
                }

                botones += `</div>`;

                return botones;
            }
    );
}

// ── Agregar ───────────────────────────────────────────────────────────────────
$("#btnAgregar").on("click", function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnAgregar.start();
    Mantenimiento()
        .then(() => btnAgregar.stop())
        .catch(() => btnAgregar.stop());
});

// ── Actualizar ────────────────────────────────────────────────────────────────
$("#btnActualizar").on("click", function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnActualizar.start();
    dataTableEntradas.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

// ── Editar ────────────────────────────────────────────────────────────────────
$(document).on('click', '#tbEntradasMercancia .btnEditar', function () {
    const rowData = dataTableEntradas.row($(this).closest('tr')).data();
    Mantenimiento(rowData.id);
});

// ── Confirmar ─────────────────────────────────────────────────────────────────
$(document).on('click', '#tbEntradasMercancia .btnConfirmar', function () {
    const rowData = dataTableEntradas.row($(this).closest('tr')).data();
    Confirmar(rowData.id);
});

// ── Anular ────────────────────────────────────────────────────────────────────
$(document).on('click', '#tbEntradasMercancia .btnAnular', function () {
    const rowData = dataTableEntradas.row($(this).closest('tr')).data();
    Anular(rowData.id);
});

// ── Reabrir ────────────────────────────────────────────────────────────────────
$(document).on('click', '#tbEntradasMercancia .btnReabrir', function () {
    const rowData = dataTableEntradas.row($(this).closest('tr')).data();
    Reabrir(rowData.id);
});

$(document).on('click', '#tbEntradasMercancia .btnVerFactura', function () {
    const rowData = dataTableEntradas.row($(this).closest('tr')).data();
    window.open(`/EntradasMercancia/ExportarFactura/${rowData.id}`, '_blank');
});

$(document).on('click', '#tbEntradasMercancia .btnDescargarFactura', function () {
    const rowData = dataTableEntradas.row($(this).closest('tr')).data();
    window.location.href = `/EntradasMercancia/ImprimirFactura/${rowData.id}`;
});

$(document).on('click', '#btnLimpiarFechas', limpiarFechas);

$(document).on('change', '#filtroSucursalDt', function () {
    filtroSucursalId = $(this).val() || null;
    dataTableEntradas.ajax.reload();
});

$(document).on('filtroFechaCambiado', function (e, data) {
    filtroFechaDesde = data.desde;
    filtroFechaHasta = data.hasta;
    dataTableEntradas.ajax.reload();
});

// ── Modal Mantenimiento ───────────────────────────────────────────────────────
var vistaEntradas;
async function Mantenimiento(id) {
    const resultado = await new Promise((resolve, reject) => {
        vistaEntradas = $.confirm({
            title: '',
            ...CONFIG_VENTAJQUERYCONFIRM,
            content: function () {
                var self = this;
                return $.ajax({
                    url: '/EntradasMercancia/Mantenimiento/',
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
                dataTableEntradas.ajax.reload();
            }
        });
    });
}

// ── Confirmar entrada ─────────────────────────────────────────────────────────
async function Confirmar(id) {
    const rowData = dataTableEntradas.row($(this).closest('tr')).data();
    const confirmado = await MensajePregunta(
        "Confirmar", `¿Deseas confirmar esta entrada? Se actualizará el stock de los productos.`);

    if (confirmado) {
        $.ajax({
            url: `/EntradasMercancia/Confirmar/${id}`,
            method: 'POST',
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            success: function (data) {
                if (data?.success) {
                    mensajeOk(data.mensaje);
                    dataTableEntradas.ajax.reload();
                } else {
                    MensajeVentanaError(data.mensaje);
                }
            }
        });
    }
}


// ── Confirmar reabrir ─────────────────────────────────────────────────────────
async function Reabrir(id) {
    const confirmado = await MensajePregunta("Reabrir",
        '¿Deseas reabrir esta entrada? El stock de los productos será revertido hasta que confirmes nuevamente.'
    );
    if (confirmado) {
        $.ajax({
            url: `/EntradasMercancia/Reabrir/${id}`,
            method: 'POST',
            //headers: {
            //    'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            //},
            success: function (data) {
                if (data?.success) {
                    mensajeOk(data.mensaje);
                    dataTableEntradas.ajax.reload();
                } else {
                    MensajeVentanaError(data.mensaje);
                }
            }
        });
    }
}

// ── Anular entrada ────────────────────────────────────────────────────────────
async function Anular(id) {
    const confirmado = await MensajeDesactivar();
    if (confirmado) {
        $.ajax({
            url: `/EntradasMercancia/Anular/${id}`,
            method: 'POST',
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            success: function (data) {
                if (data?.success) {
                    mensajeOk(data.mensaje);
                    dataTableEntradas.ajax.reload();
                } else {
                    MensajeVentanaError(data.mensaje);
                }
            }
        });
    }
}


function limpiarFechas() {
    // ← Resetear también el estado interno del daterangepicker
    const picker = $('#filtroRangoFechaDt').data('daterangepicker');

    if (picker) {
        picker.setStartDate(moment());
        picker.setEndDate(moment());
    }

    $('#filtroRangoFechaDt').val('');
    filtroFechaDesde = null;
    filtroFechaHasta = null;
    dataTableEntradas.ajax.reload();
}
