$(document).ready(function () {
    cargarDatatable();
});

var btnAgregar = Ladda.create($('#btnAgregar')[0]);
var btnMasivo = Ladda.create($('#btnMasivo')[0]);
var btnActualizar = Ladda.create($('#btnActualizar')[0]);
var filtroFechaDesde = null;
var filtroFechaHasta = null;
var filtroSucusalId = null;
var dataTableDescuentos;

function cargarDatatable() {
    dataTableDescuentos = $("#tbDescuentos").DataTable({
        responsive: true,
        autoWidth: false,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/Ventas/Descuentos/Todos",
            type: "POST",
            datatype: "json",
            data: function (d) {
                d.fechaDesde = filtroFechaDesde;
                d.fechaHasta = filtroFechaHasta;
                d.sucursalId = filtroSucusalId;
                return d;
            }
        },
        columns: [
            { data: "producto", width: "25%" },
            {
                data: "tipo",
                width: "10%",
                className: "text-center",
                render: function (data) {
                    return data === 'Porcentaje'
                        ? '<span class="badge bg-info">% Porcentaje</span>'
                        : '<span class="badge bg-secondary">RD$ Monto Fijo</span>';
                }
            },
            {
                data: null,
                width: "10%",
                className: "text-center",
                render: function (data) {
                    return data.tipo === 'Porcentaje'
                        ? `<span class="fw-semibold">${data.valor}%</span>`
                        : new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' }).format(data.valor);
                }
            },
            {
                data: "precioConDescuento",
                width: "15%",
                className: "text-end",
                render: function (data) {
                    return `<span class="fw-bold text-success">${new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' }).format(data)}</span>`;
                }
            },
            {
                data: null,
                width: "15%",
                className: "text-center",
                render: function (data) {
                    const fecha = new Date(data.fechaExpiracion).toLocaleDateString('es-DO');
                    const expirado = data.expirado;
                    return expirado
                        ? `<span class="badge bg-danger">Expirado · ${fecha}</span>`
                        : `<span class="badge bg-light text-dark">${fecha}</span>`;
                }
            },
            {
                data: null,
                width: "10%",
                className: "text-center",
                render: function (data) {
                    if (data.expirado)
                        return '<span class="badge bg-danger">Expirado</span>';

                    return data.estado
                        ? '<span class="badge bg-success">Activo</span>'
                        : '<span class="badge bg-secondary">Inactivo</span>';
                }
            },
            {
                data: "sucursal",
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
            topStart: ['pageLength',
                featureBotonesExportarLink()
            ],
            topEnd: 'search'
        },
        language: { ...CONFIG_FOOTER_DATATBLE },
        width: "100%"
    });

    inicializarChildRows(
        dataTableDescuentos,
        '#tbDescuentos',
        function (data) {

            let botones = `<div class="d-flex align-items-center justify-content-end gap-1">
                            ${permisos.editar ? `
                            <button type="button" class="btn btn-soft-success btn-icon btnEditar">
                                <i class="ti ti-edit fs-xl"></i>
                            </button>` : ''}
                            ${permisos.desactivar ? `
                            <button type="button" class="btn btn-soft-danger btn-icon btnEliminar">
                                <i class="ti ti-news-off fs-xl"></i>
                            </button>` : ''}
                        </div>`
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

$("#btnMasivo").on("click", function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnMasivo.start();
    MantenimientoMasivos()
        .then(() => btnMasivo.stop())
        .catch(() => btnMasivo.stop());
});

$("#btnActualizar").on("click", function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnActualizar.start();
    dataTableDescuentos.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

$(document).on('click', '#tbDescuentos .btnEditar', function () {
    const rowData = dataTableDescuentos.row($(this).closest('tr')).data();
    Mantenimiento(rowData.id);
});

$(document).on('click', '#tbDescuentos .btnEliminar', function () {
    const rowData = dataTableDescuentos.row($(this).closest('tr')).data();
    Eliminar(rowData.id);
});

$(document).on('click', '#btnLimpiarFechas', limpiarFechas);

$(document).on('change', '#filtroSucursalDt', function () {
    filtroSucusalId = $(this).val() || null;
    dataTableDescuentos.ajax.reload();
});

$(document).on('filtroFechaCambiado', function (e, data) {
    filtroFechaDesde = data.desde;
    filtroFechaHasta = data.hasta;
    dataTableDescuentos.ajax.reload();
});

var vistaDescuentos;
async function Mantenimiento(id) {
    vistaDescuentos = await abrirMantenimiento(
        '/Ventas/Descuentos/Mantenimiento/',
        { Id: id },
        dataTableDescuentos,
        'md',
        () => {
            console.log('Modal cerrado, lógica extra aquí');
        }
    );
}

async function MantenimientoMasivos() {
    vistaDescuentos = await abrirMantenimiento(
        '/Ventas/Descuentos/Masivo/',
        null,
        dataTableDescuentos,
        'md',
        () => {
            console.log('Modal cerrado, lógica extra aquí');
        }
    );
}

async function Eliminar(id) {
    const confirmado = await MensajeEliminar();
    if (confirmado) {
        EliminarEntidad(`/Ventas/Descuentos/Eliminar/${id}`, function (data) {
            if (data?.success) {
                mensajeOk(data.mensaje);
                dataTableDescuentos.ajax.reload();

            } else {
                MensajeVentanaError(data.mensaje);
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
    dataTableDescuentos.ajax.reload();
}

