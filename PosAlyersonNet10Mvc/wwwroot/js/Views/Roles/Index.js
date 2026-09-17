$(document).ready(function () {
    cargarDatatable();
});

var btnAgreagar = Ladda.create($('#btnAgregar')[0]);
var btnActualizar = Ladda.create($('#btnActualizar')[0]);

var dataTableRoles;
function cargarDatatable() {
    dataTableRoles = $("#tbRoles").DataTable({
        responsive: true,
        autoWidth: false,
        //processing: true,
        //serverSide: true,
        "ajax": {
            "url": "/Admin/Roles/Todos",
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            {
                data: "name",
                width: "45%"                
            },
            {
                "data": "estado",
                "width": "45%",
                "className": "text-center",
                render: function (data) {
                    return data
                        ? '<span class="badge bg-success">Activo</span>'
                        : '<span class="badge bg-danger">Inactivo</span>';
                }
            }
        ],
        "language":
        {
            ...CONFIG_FOOTER_DATATBLE
        },
        "width": "100%",
    });

    inicializarChildRows(
        dataTableRoles,
        '#tbRoles',
        function (data) {
            let botones = `<div class="d-flex align-items-center justify-content-end gap-1">
                            ${permisos.editar ? `
                            <button type="button" class="btn btn-soft-success btn-icon btnEditar ">
                                <i class="ti ti-edit fs-xl"></i>
                            </button>` : ''}
                            ${permisos.desactivar ? `
                            <button type="button" class="btn btn-soft-danger btn-icon btnDesactivar">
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
    dataTableRoles.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

$(document).on('click', '#tbRoles .btnEditar', function () {
    const rowData = dataTableRoles.row($(this).closest('tr')).data();
    Mantenimiento(rowData.id);
});

$(document).on('click', '#tbRoles .btnEliminar', function () {
    const rowData = dataTableRoles.row($(this).closest('tr')).data();
    Eliminar(rowData.id);
});

var vistaRoles;
async function Mantenimiento(id) {
    vistaRoles = await abrirMantenimiento(
        '/Clientes/Mantenimiento/',
        { Id: id },
        dataTableRoles,
        'md',
        () => {
            console.log('Modal cerrado, lógica extra aquí');
        }
    );
}

async function Eliminar(id) {
    const confirmado = await MensajeDesactivar();
    if (confirmado) {
        EliminarEntidad(`/Admin/Roles/Desactivar/${id}`, function (data) {
            if (data?.success) {
                mensajeOk(data.mensaje);
                dataTableRoles.ajax.reload();

            } else {
                MensajeVentanaError(data.mensaje);
            }
        });
    }
}