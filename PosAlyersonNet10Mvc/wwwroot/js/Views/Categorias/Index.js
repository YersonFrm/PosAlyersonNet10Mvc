$(document).ready(function () {
    cargarDatatable();
});

var btnAgreagar = Ladda.create($('#btnAgregar')[0]);
var btnActualizar = Ladda.create($('#btnActualizar')[0]);

var dataTableCategorias;
function cargarDatatable() {
    dataTableCategorias = $("#tbCategorias").DataTable({
        responsive: true,
        autoWidth: false,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/Categorias/Todos",
            type: "POST",
            datatype: "json"
        },
        columns: [
            {
                data: "nombre",
                width: "10%"
            },
            {
                data: "nombrePadre",
                width: "10%"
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
        language: {
            ...CONFIG_FOOTER_DATATBLE
        },
        width: "100%"
    });

    inicializarChildRows(
        dataTableCategorias,
        '#tbCategorias',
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

    btnAgreagar.start();
    Mantenimiento()
        .then(() => {
            btnAgreagar.stop();
        })
        .catch((error) => {
            btnAgreagar.stop();
        });

});

$("#btnActualizar").on("click", function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnActualizar.start();
    dataTableCategorias.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

$(document).on('click', '#tbCategorias .btnEditar', function () {
    const rowData = dataTableCategorias.row($(this).closest('tr')).data();
    Mantenimiento(rowData.id);
});

$(document).on('click', '#tbCategorias .btnEliminar', function () {
    const rowData = dataTableCategorias.row($(this).closest('tr')).data();
    Eliminar(rowData.id);
});

var vistaCategorias;
async function Mantenimiento(id) {
    //CREAMOS UNA PROMESA, PARA DEVOLVER UN RESULTO O REJECT
    const resultado = await new Promise((resolve, reject) => {
        vistaCategorias = $.confirm({
            title: '',//'<div class="d-flex align-items-center"><i class="ti ti-building-bank text-primary me-2" style="font-size: 24px;"></i><span class="fw-bold">Mantenimiento de Bancos</span></div>',
            ...CONFIG_VENTAJQUERYCONFIRM,           
            content: function () {
                var self = this;
                return $.ajax({
                    url: '/Categorias/Mantenimiento/',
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
                        if (json.mensaje)
                        {
                            mensaje = json.mensaje;
                        }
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
                dataTableCategorias.ajax.reload();
            }
        });


    });
}

async function Eliminar(id) {
    const confirmado = await MensajeDesactivar();
    if (confirmado) {
        EliminarEntidad(`/Categorias/Desactivar/${id}`, function (data) {
            if (data?.success) {
                mensajeOk(data.mensaje);
                dataTableCategorias.ajax.reload();

            } else {
                MensajeVentanaError(data.mensaje);
            }
        });
    }
}