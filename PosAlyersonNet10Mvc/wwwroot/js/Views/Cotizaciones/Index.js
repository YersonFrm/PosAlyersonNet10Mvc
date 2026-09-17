var btnAgregar = Ladda.create($('#btnAgregar')[0]);
var btnActualizar = Ladda.create($('#btnActualizar')[0]);
var dataTableCotizaciones;
var vistaCotizaciones;
var filtroSucursalId = null;

$(document).ready(function () {
    cargarDatatable();
});

function cargarDatatable() {
    dataTableCotizaciones = $("#tbCotizaciones").DataTable({
        responsive: true,
        autoWidth: false,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/Ventas/Cotizaciones/Todos",
            type: "POST",
            datatype: "json",
            data: function (d) {
                d.sucursalId = filtroSucursalId;
                return d;
            }
        },
        columns: [
            {
                data: "folio",
                width: "10%",
                render: function (data) {
                    return `<span class="badge bg-dark">${data}</span>`;
                }
            },
            { data: "nombreCliente", width: "15%" },
            { data: "nombreVendedor", width: "12%" },
            {
                data: "fechaEmision",
                width: "10%",
                render: function (data) {
                    return new Date(data).toLocaleDateString('es-DO');
                }
            },
            {
                data: "fechaVencimiento",
                width: "10%",
                render: function (data) {
                    return new Date(data).toLocaleDateString('es-DO');
                }
            },
            {
                data: "total",
                width: "10%",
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
                        'Pendiente': { color: 'warning', icon: 'ti-clock' },
                        'Aceptada': { color: 'success', icon: 'ti-check' },
                        'Rechazada': { color: 'danger', icon: 'ti-x' },
                        'Vencida': { color: 'secondary', icon: 'ti-calendar-off' },
                        'Convertida': { color: 'primary', icon: 'ti-shopping-cart' }
                    };
                    const c = config[data] ?? { color: 'secondary', icon: 'ti-question-mark' };
                    return `<span class="badge bg-${c.color}">
                                <i class="ti ${c.icon} me-1"></i>${data}
                            </span>`;
                }
            },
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
        ],

        layout: {
            topStart: ['pageLength', featureBotonesExportarLink()],
            topEnd: 'search'
        },
        language: { ...CONFIG_FOOTER_DATATBLE },
        width: "100%"
    });

    inicializarChildRows(
        dataTableCotizaciones,
        '#tbCotizaciones',
        function (data) {
            const esPendiente = data.estado === 'Pendiente';
            const esAceptada = data.estado === 'Aceptada';
            const esConvertida = data.estado === 'Convertida';
            const esVencida = data.estado === 'Vencida';

            let botones = `<div class="d-flex align-items-center justify-content-end gap-1">`;

            botones += `<button type="button" class="btn btn-soft-info btn-icon btnVerPdf"
                                title="Ver PDF">
                            <i class="ti ti-file-type-pdf fs-xl"></i>
                        </button>`;

            if (!esConvertida) {
                botones += `<button type="button" class="btn btn-soft-success btn-icon btnEditar"
                                    title="Editar">
                                <i class="ti ti-edit fs-xl"></i>
                            </button>`;
            }

            if (esPendiente || esAceptada) {
                if (esPendiente) {
                    botones += `<button type="button" class="btn btn-soft-success btn-icon btnAceptar"
                                        title="Marcar como aceptada">
                                    <i class="ti ti-thumb-up fs-xl"></i>
                                </button>`;
                    botones += `<button type="button" class="btn btn-soft-danger btn-icon btnRechazar"
                                        title="Marcar como rechazada">
                                    <i class="ti ti-thumb-down fs-xl"></i>
                                </button>`;
                }
            }

            if (esConvertida) {
                botones += `<button type="button" class="btn btn-soft-secondary btn-icon btnVerVenta"
                                    title="Ver venta generada" data-venta-id="${data.ventaId ?? ''}">
                                <i class="ti ti-receipt fs-xl"></i>
                            </button>`;
            }

            botones += `</div>`;
            return botones;
        }
    );
}

$("#btnAgregar").on("click", function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnAgregar.start();
    Mantenimiento()
        .then(() => btnAgregar.stop())
        .catch(() => btnAgregar.stop());
});

$("#btnActualizar").on("click", function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnActualizar.start();
    dataTableCotizaciones.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

$(document).on('click', '#tbCotizaciones .btnEditar', function () {
    const rowData = dataTableCotizaciones.row($(this).closest('tr').prev()).data();
    Mantenimiento(rowData.id);
});

$(document).on('click', '#tbCotizaciones .btnVerPdf', function () {
    const rowData = dataTableCotizaciones.row($(this).closest('tr').prev()).data();
    window.open(`/Ventas/Cotizaciones/VerPdf/${rowData.id}`, '_blank');
});

$(document).on('click', '#tbCotizaciones .btnAceptar', function () {
    const rowData = dataTableCotizaciones.row($(this).closest('tr').prev()).data();
    CambiarEstado(rowData.id, 'Aceptada');
});

$(document).on('click', '#tbCotizaciones .btnRechazar', function () {
    const rowData = dataTableCotizaciones.row($(this).closest('tr').prev()).data();
    CambiarEstado(rowData.id, 'Rechazada');
});

$(document).on('change', '#filtroSucursalDt', function () {
    filtroSucursalId = $(this).val() || null;
    dataTableCotizaciones.ajax.reload();
});  

$(document).on('click', '#tbCotizaciones .btnVerVenta', function () {
    debugger
    const ventaId = $(this).data('venta-id');
    if (ventaId) {
        window.open(`/Ventas/Ventas/VerFacturaVenta/${ventaId}`, '_blank');
    }
});

function CambiarEstado(id, estado) {
    $.ajax({
        url: '/Ventas/Cotizaciones/CambiarEstado',
        method: 'POST',
        data: {
            id: id,
            estado: estado,
            __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
        },
        success: function (res) {
            if (res.success) {
                mensajeOk(res.mensaje);
                dataTableCotizaciones.ajax.reload();
            } else {
                MensajeVentanaError(res.mensaje);
            }
        }
    });
}

async function Mantenimiento(Id) {
    vistaCotizaciones = await abrirMantenimiento(
        '/Ventas/Cotizaciones/Mantenimiento/',
        { id: Id },
        dataTableCotizaciones,
        'lg',
        () => {
            console.log('Modal cerrado, lógica extra aquí');
        }
    );
}