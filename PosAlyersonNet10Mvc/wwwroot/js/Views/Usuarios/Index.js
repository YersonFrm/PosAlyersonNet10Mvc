$(document).ready(function () {
    cargarDatatable();
});

var btnAgreagar = Ladda.create($('#btnAgregar')[0]);
var btnActualizar = Ladda.create($('#btnActualizar')[0]);

var dataTableUsuarios;
function cargarDatatable() {
    dataTableUsuarios = $("#tbUsuarios").DataTable({
        responsive: true,
        autoWidth: false,
        //processing: true,
        //serverSide: true,
        "ajax": {
            "url": "/Admin/Usuarios/Todos",
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            {
                data: "nombreCompleto",
                width: "10%"                
            },
            {
                data: "email",
                width: "10%"
            },
            {
                data: "nombreRol",
                width: "10%"
            },
            {
                "data": "lockoutEnabled",
                "width": "10%",
                "className": "text-center",
                render: function (data) {
                    return data
                        ? '<span class="badge bg-danger">Bloqueado</span>'  
                        : '<span class="badge bg-success">Activo</span>';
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
        dataTableUsuarios,
        '#tbUsuarios',
        function (data) {
            var botonBloquearDes = ``;
            botonBloquearDes = data.lockoutEnabled ?
                `<button type="button" class="btn btn-soft-success btn-icon btnDesbloquearBloquear">
                         <i class="ti ti-lock-open-2 fs-xl"></i>                        
                            </button>` :
                `<button type="button" class="btn btn-soft-danger btn-icon btnDesbloquearBloquear">
                               <i class="ti ti-lock fs-xl"></i>
                            </button>`;

            return `<div class="d-flex align-items-center justify-content-end gap-1">
                        <button type="button" class="btn btn-soft-success btn-icon btnEditar">
                                            <i class="ti ti-edit fs-xl"></i>
                                        </button>
                                        <button type="button" class="btn btn-soft-info btn-icon btnCambiarPass">
                                            <i class="ti ti-refresh fs-xl"></i>
                                        </button>
                                        <button 
                                        type="button" class="btn btn-soft-warning btn-icon btnResetearPass"
                                            data-bs-toggle="tooltip"
                                            data-bs-placement="top"
                                            title="Resetear Contraseña">
                                    <i class="ti ti-restore fs-xl"></i>
                                </button>
                                ${botonBloquearDes}
                                </div>`;
 
        }
    );
}

$("#btnAgregar").on("click", function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();

    btnAgreagar.start();
    NuevoUsuario()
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
    dataTableUsuarios.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

$(document).on('click', '#tbUsuarios .btnEditar', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    const rowData = dataTableUsuarios.row($(this).closest('tr')).data();
    EditarUsuario(rowData.id);
});

$(document).on('click', '#tbUsuarios .btnEliminar', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    const rowData = dataTableUsuarios.row($(this).closest('tr')).data();
    Eliminar(rowData.id);
});

$(document).on("click", "#tbUsuarios .btnResetearPass", async function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    const rowData = dataTableUsuarios.row($(this).closest('tr')).data();
    const resultado = await MensajePregunta("Resetear", `Esta seguro que de sea resetar: <b>${rowData.nombreCompleto} ?</b>`)
    if (resultado) {
        $.ajax({
            type: "POST",
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            data: { Id: rowData.id },
            url: '/Admin/Usuarios/ResetearClave/',
            success: function (data) {
                if (data.success) {
                    MensajeVentanaOk(data.mensaje);
                    dataTableUsuarios.ajax.reload();
                }
                else {
                    MensajeVentanaError(data.mensaje);
                }
            },
            fail: function () {

            }
        })

    }
})

$(document).on("click", "#tbUsuarios .btnResetearPass", async function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    const rowData = dataTableUsuarios.row($(this).closest('tr')).data();
    const resultado = await MensajePregunta("Resetear", `Esta seguro que de sea resetar: <b>${rowData.nombreCompleto} ?</b>`)
    if (resultado) {
        $.ajax({
            type: "POST",
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            data: { Id: rowData.id },
            url: '/Admin/Usuarios/ResetearClave/',
            success: function (data) {
                if (data.success) {
                    MensajeVentanaOk(data.mensaje);
                    dataTableUsuarios.ajax.reload();
                }
                else {
                    MensajeVentanaError(data.mensaje);
                }
            },
            fail: function () {

            }
        })

    }
})

$(document).on("click", "#tbUsuarios .btnDesbloquearBloquear", async function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    const rowData = dataTableUsuarios.row($(this).closest('tr')).data();
    const resultado = await MensajePregunta(
        rowData.lockoutEnabled ? "Desbloquear" : "Bloquear",
        rowData.lockoutEnabled
            ? `Esta seguro que de sea Desbloquear: <b>${rowData.nombreCompleto} ?</b>`
            : `Esta seguro que de sea Bloquear: <b>${rowData.nombreCompleto} ?</b>`)
    if (resultado) {
        $.ajax({
            type: "POST",
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            data: { Id: rowData.id },
            url: '/Admin/Usuarios/DesbloquearAndBloqeuar/',
            success: function (data) {
                if (data.success) {
                    MensajeVentanaOk(data.mensaje);
                    dataTableUsuarios.ajax.reload();
                }
                else {
                    MensajeVentanaError(data.mensaje);
                }
            },
            fail: function () {

            }
        })

    }
})

var vistaUsuarios;
async function NuevoUsuario() {
    //CREAMOS UNA PROMESA, PARA DEVOLVER UN RESULTO O REJECT
    const resultado = await new Promise((resolve, reject) => {
        vistaUsuarios = $.confirm({
            title: '',//'<div class="d-flex align-items-center"><i class="ti ti-building-bank text-primary me-2" style="font-size: 24px;"></i><span class="fw-bold">Mantenimiento de Bancos</span></div>',
            ...CONFIG_VENTAJQUERYCONFIRM,  
            columnClass: 'col-md-8 col-lg-7',
            content: function () {
                var self = this;
                return $.ajax({
                    url: '/Admin/Usuarios/CrearUsuario/',
                    method: 'GET',
                    //data: { Id: id }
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
                dataTableUsuarios.ajax.reload();
            }
        });


    });
}

async function EditarUsuario(id) {
    //CREAMOS UNA PROMESA, PARA DEVOLVER UN RESULTO O REJECT
    const resultado = await new Promise((resolve, reject) => {
        vistaUsuarios = $.confirm({
            title: '',//'<div class="d-flex align-items-center"><i class="ti ti-building-bank text-primary me-2" style="font-size: 24px;"></i><span class="fw-bold">Mantenimiento de Bancos</span></div>',
            ...CONFIG_VENTAJQUERYCONFIRM,
            columnClass: 'col-md-8 col-lg-7',
            content: function () {
                var self = this;
                return $.ajax({
                    url: '/Admin/Usuarios/EditarUsuario/',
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
                        if (json.mensaje) {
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
                dataTableUsuarios.ajax.reload();
            }
        });


    });
}

async function Eliminar(id) {
    const confirmado = await MensajeDesactivar();
    if (confirmado) {
        EliminarEntidad(`/Usuarios/Desactivar/${id}`, function (data) {
            if (data?.success) {
                mensajeOk(data.mensaje);
                dataTableUsuarios.ajax.reload();

            } else {
                MensajeVentanaError(data.mensaje);
            }
        });
    }
}