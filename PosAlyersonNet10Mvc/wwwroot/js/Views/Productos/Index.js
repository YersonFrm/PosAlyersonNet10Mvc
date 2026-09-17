// ══════════════════════════════════════════════════════════════════════════
// VARIABLES GLOBALES
// ══════════════════════════════════════════════════════════════════════════
var btnAgregar = Ladda.create($('#btnAgregar')[0]);
var btnActualizar = Ladda.create($('#btnActualizar')[0]);
var dataTableProductos;
var vistaProductos;
var filtroSucursalId = null;

performance.mark('inicio-init');

// ══════════════════════════════════════════════════════════════════════════
// INICIALIZACIÓN
// ══════════════════════════════════════════════════════════════════════════
$(document).ready(function () {
    performance.mark('dom-ready');

    medirRendimiento('DataTable Init', function () {
        cargarDatatable();
    });

    medirRendimiento('Filtros Init', function () {
        inicializarFiltros();
    });
});

// ══════════════════════════════════════════════════════════════════════════
// DATATABLE
// ══════════════════════════════════════════════════════════════════════════
function cargarDatatable() {
    dataTableProductos = $("#tbProductos").DataTable({
        responsive: true,
        autoWidth: false,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/Productos/Todos",
            type: "POST",
            datatype: "json",
            data: function (d) {
                d.sucursalId = filtroSucursalId;
                return d;
            }
        },
        columns: [
            { data: "nombreProducto", width: "10%" },
            { data: "nombreCategoria", width: "10%" },
            { data: "nombreProveedor", width: "10%" },
            {
                data: "precioCompra",
                width: "10%",
                className: "text-end",
                visible: permisosEspeciales.verCostosProductos,
                render: function (data) {
                    return formatoMonedaRD(data);
                }
            },
            {
                data: "precioVenta",
                width: "10%",
                render: function (data) {
                    return formatoMonedaRD(data);
                }
            },
            { data: "stockActual", width: "10%" },
            {
                data: "estado",
                width: "10%",
                className: "text-center",
                render: function (data) {
                    return data
                        ? '<span class="badge bg-success">Activo</span>'
                        : '<span class="badge bg-danger">Inactivo</span>';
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
        dataTableProductos,
        '#tbProductos',
        function () {
            return `<div class="d-flex align-items-center justify-content-end gap-1">
                        ${permisos.editar ? `
                        <button type="button" class="btn btn-soft-success btn-icon btnEditar">
                            <i class="ti ti-edit fs-xl"></i>
                        </button>` : ''}
                        ${permisos.desactivar ? `
                        <button type="button" class="btn btn-soft-danger btn-icon btnDesactivar"
                                title="Desactivar producto">
                            <i class="ti ti-news-off fs-xl"></i>
                        </button>` : ''}
                        <button type="button" class="btn btn-soft-warning btn-icon btnEtiquetas"
                                title="Imprimir etiquetas">
                            <i class="ti ti-barcode fs-xl"></i>
                        </button>
                        ${permisos.desactivar ? `
                        <button type="button" class="btn btn-soft-danger btn-icon btnEliminar"
                                title="Eliminar producto">
                            <i class="ti ti-trash fs-xl"></i>
                        </button>` : ''}
                    </div>`;
        }
    );
}

// ══════════════════════════════════════════════════════════════════════════
// FILTROS
// ══════════════════════════════════════════════════════════════════════════
function inicializarFiltros() {
    $(document).on('change', '#filtroSucursalDt', function () {
        filtroSucursalId = $(this).val() || null;
        dataTableProductos.ajax.reload();
    });

    $(document).on('click', '#btnExportarPdf', function () {
        window.open(`/Productos/ExportarInventarioPdf?sucursalId=${filtroSucursalId ?? ''}`, '_blank');
    });

    $(document).on('click', '#btnExportarExcel', function () {
        window.location.href = `/Productos/ExportarInventarioExcel?sucursalId=${filtroSucursalId ?? ''}`;
    });
}

// ══════════════════════════════════════════════════════════════════════════
// BOTONES PRINCIPALES (Agregar / Actualizar)
// ══════════════════════════════════════════════════════════════════════════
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
    dataTableProductos.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

// ══════════════════════════════════════════════════════════════════════════
// EVENTOS DE FILA (child rows)
// ══════════════════════════════════════════════════════════════════════════
$(document).on('click', '#tbProductos .btnEditar', function () {
    const rowData = dataTableProductos.row($(this).closest('tr')).data();
    Mantenimiento(rowData.productoId);
});

$(document).on('click', '#tbProductos .btnDesactivar', function () {
    const rowData = dataTableProductos.row($(this).closest('tr')).data();
    Desactivar(rowData.id);
});

$(document).on('click', '#tbProductos .btnEliminar', function () {
    const rowData = dataTableProductos.row($(this).closest('tr')).data();
    Eliminar(rowData.id);
});

$(document).on('click', '#tbProductos .btnEtiquetas', function () {
    const rowData = dataTableProductos.row($(this).closest('tr')).data();
    window.open(`/Productos/VistaEtiquetas/${rowData.productoId}`, '_blank');
});

// ══════════════════════════════════════════════════════════════════════════
// MANTENIMIENTO (modal)
// ══════════════════════════════════════════════════════════════════════════
async function Mantenimiento(id) {
    await new Promise((resolve) => {
        vistaProductos = $.confirm({
            title: '',
            ...CONFIG_VENTAJQUERYCONFIRM,
            columnClass: 'col-md-10 col-lg-9',
            content: function () {
                var self = this;
                return $.ajax({
                    url: '/Productos/Mantenimiento/',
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
                dataTableProductos.ajax.reload();
            }
        });
    });
}

// ══════════════════════════════════════════════════════════════════════════
// ACCIONES (Desactivar / Eliminar)
// ══════════════════════════════════════════════════════════════════════════
async function Desactivar(id) {
    const confirmado = await MensajeDesactivar();
    if (!confirmado) return;

    EliminarEntidad(`/Productos/Desactivar/${id}`, function (data) {
        if (data?.success) {
            mensajeOk(data.mensaje);
            dataTableProductos.ajax.reload();
        } else {
            MensajeVentanaError(data.mensaje);
        }
    });
}

async function Eliminar(id) {
    const confirmado = await MensajeEliminar();
    if (!confirmado) return;

    EliminarEntidad(`/Productos/Eliminar/${id}`, function (data) {
        if (data?.success) {
            mensajeOk(data.mensaje);
            dataTableProductos.ajax.reload();
        } else {
            MensajeVentanaError(data.mensaje);
        }
    });
}