$(document).ready(function () {
    cargarDatatable();
});

var btnAgregar = Ladda.create($('#btnAgregar')[0]);
var btnActualizar = Ladda.create($('#btnActualizar')[0]);
var dataTableSucursales;

function cargarDatatable() {
    dataTableSucursales = $("#tbSucursales").DataTable({
        responsive: true,
        autoWidth: false,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/Admin/Sucursales/Todos",
            type: "POST",
            datatype: "json"
        },
        columns: [

            //{
            //    data: null,
            //    width: "30px",
            //    orderable: false,
            //    className: "text-center dt-control",
            //    defaultContent: '<i class="ti ti-chevron-right text-muted"></i>'
            //},

            { data: "nombre", width: "25%" },
            { data: "rnc", width: "15%" },
            { data: "telefono", width: "15%" },
            {
                data: "cobrarItbis",
                width: "10%",
                className: "text-center",
                render: function (data, type, row) {
                    return data
                        ? `<span class="badge bg-info">${row.porcentajeItbis}%</span>`
                        : '<span class="badge bg-secondary">No</span>';
                }
            },
            {
                data: "esPrincipal",
                width: "10%",
                className: "text-center",
                render: function (data) {
                    return data
                        ? '<span class="badge bg-warning text-dark">⭐ Principal</span>'
                        : '<span class="badge bg-primary text-dark">Secundaria</span>';
                }
            },
            {
                data: "estado",
                width: "10%",
                className: "text-center",
                render: function (data) {
                    return data
                        ? '<span class="badge bg-success">Activo</span>'
                        : '<span class="badge bg-danger">Inactivo</span>';
                }
            }
        ],
        language: { ...CONFIG_FOOTER_DATATBLE },
        width: "100%"
    });

    inicializarChildRows(
        dataTableSucursales,
        '#tbSucursales',
        function (data) {
            return `<div class="d-flex align-items-center gap-2">
                        ${permisos.editar ? `
                        <button type="button" class="btn btn-soft-success btn-icon btnEditar ms-1">
                                <i class="ti ti-edit fs-xl"></i>
                        </button>` : ''}
                    </div>`;
        }
    );
}

$('#btnAgregar').on('click', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnAgregar.start();
    Mantenimiento()
        .then(() => btnAgregar.stop())
        .catch(() => btnAgregar.stop());
});

$('#btnActualizar').on('click', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnActualizar.start();
    dataTableSucursales.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

$(document).on('click', '#tbSucursales .btnEditar', function () {
    const tr = $(this).closest('tr');
    const rowData = dataTableSucursales.row(tr.prev()).data()
        ?? dataTableSucursales.row(tr).data();
    Mantenimiento(rowData.id);
});

var vistaSucursales;
async function Mantenimiento(id) {
    await new Promise((resolve, reject) => {
        vistaSucursales = $.confirm({
            title: '',
            ...CONFIG_VENTAJQUERYCONFIRM,
            content: function () {
                var self = this;
                return $.ajax({
                    url: '/Admin/Sucursales/Mantenimiento/',
                    method: 'GET',
                    data: { Id: id }
                }).done(function (response) {
                    $('.jconfirm-buttons').hide();
                    self.setContent(response);
                    resolve();
                }).fail(function () {
                    self.setContent(`
                        <div class="alert alert-danger">
                            <i class="ti ti-alert-circle me-2"></i>
                            Error al cargar.
                        </div>`);
                    resolve();
                });
            },
            buttons: {},
            onClose: function () {
                dataTableSucursales.ajax.reload();
            }
        });
    });
}