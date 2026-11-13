$(document).ready(function () {
    cargarDatatable();
});

var btnAgreagar = Ladda.create($('#btnAgregar')[0]);
var btnActualizar = Ladda.create($('#btnActualizar')[0]);

var dataTableProveedores;
function cargarDatatable() {
    dataTableProveedores = $("#tbProveedores").DataTable({
        responsive: true,
        autoWidth: false,
        processing: true,
        serverSide: true,
        "ajax": {
            "url": "/Proveedores/Todos",
            "type": "POST",
            "datatype": "json"
        },
        "columns": [
            {
                data: "razonSocial",
                width: "10%"                
            },
            {
                data: "rnc",
                width: "10%"
            },
            { "data": "telefono", "width": "10%" },
            {
                "data": "estado",
                "width": "10%",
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
        dataTableProveedores,
        '#tbProveedores',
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
                            <button type="button" class="btn btn-soft-info btn-icon btnHistorial"
                                title="Historial">
                            <i class="ti ti-history fs-xl"></i>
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
    dataTableProveedores.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

$(document).on('click', '#tbProveedores .btnEditar', function () {
    const rowData = dataTableProveedores.row($(this).closest('tr')).data();
    Mantenimiento(rowData.id);
});

$(document).on('click', '#tbProveedores .btnEliminar', function () {
    const rowData = dataTableProveedores.row($(this).closest('tr')).data();
    Eliminar(rowData.id);
});

var vistaProveedores;
async function Mantenimiento(id) {
    //CREAMOS UNA PROMESA, PARA DEVOLVER UN RESULTO O REJECT
    const resultado = await new Promise((resolve, reject) => {
        vistaProveedores = $.confirm({
            title: '',//'<div class="d-flex align-items-center"><i class="ti ti-building-bank text-primary me-2" style="font-size: 24px;"></i><span class="fw-bold">Mantenimiento de Bancos</span></div>',
            ...CONFIG_VENTAJQUERYCONFIRM,           
            content: function () {
                var self = this;
                return $.ajax({
                    url: '/Proveedores/Mantenimiento/',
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
                dataTableProveedores.ajax.reload();
            }
        });


    });
}

async function Eliminar(id) {
    const confirmado = await MensajeDesactivar();
    if (confirmado) {
        EliminarEntidad(`/Proveedores/Desactivar/${id}`, function (data) {
            if (data?.success) {
                mensajeOk(data.mensaje);
                dataTableProveedores.ajax.reload();

            } else {
                MensajeVentanaError(data.mensaje);
            }
        });
    }
}

$(document).on('click', '#tbProveedores .btnHistorial', function () {
    const rowData = dataTableProveedores.row($(this).closest('tr')).data();
    verHistorial(rowData.id, rowData.razonSocial);
});

function verHistorial(proveedorId, nombreProveedor) {
    const fmt = (val) => new Intl.NumberFormat('es-DO', {
        style: 'currency', currency: 'DOP'
    }).format(val ?? 0);

    $.ajax({
        url: `/Proveedores/ObtenerHistorialEntradas`,
        method: 'GET',
        data: { proveedorId },
        success: function (res) {
            if (!res.success) {
                MensajeVentanaError('Error al cargar el historial.');
                return;
            }

            const e = res.data.proveedor;
            const r = res.data;

            let filas = '';
            if (!e.length) {
                filas = `<tr><td colspan="5" class="text-center text-muted py-3">
                    Sin entradas registradas</td></tr>`;
            } else {
                e.forEach((entrada, i) => {
                    const colorEstado = entrada.estado === 'Confirmada' ? 'success' :
                        entrada.estado === 'Anulada' ? 'danger' : 'warning';
                    filas += `
                        <tr class="${i % 2 === 0 ? '' : 'table-light'}">
                            <td>
                                <span class="badge bg-dark">
                                    ${entrada.numeroFactura}
                                </span>
                            </td>
                            <td>${new Date(entrada.fecha).toLocaleString('es-DO')}</td>
                            <td>${entrada.nombreUsuario}</td>
                            <td class="text-end fw-semibold text-success">
                                ${fmt(entrada.total)}
                            </td>
                            <td class="text-center">
                                <span class="badge bg-${colorEstado}">
                                    ${entrada.estado}
                                </span>
                            </td>
                        </tr>`;
                });
            }

            $.confirm({
                title: '',
                ...CONFIG_VENTAJQUERYCONFIRM,
                columnClass: 'col-md-9 col-md-offset-1',
                content: `
                    <div class="py-1">

                        <!-- Encabezado proveedor -->
                        <div class="d-flex align-items-center gap-2 mb-3">
                            <span class="avatar-title bg-primary-subtle text-primary rounded"
                                  style="width:42px;height:42px;font-size:20px;">
                                <i class="ti ti-building"></i>
                            </span>
                            <div>
                                <h5 class="fw-bold mb-0">${nombreProveedor}</h5>
                                <small class="text-muted">Historial de entradas de mercancía</small>
                            </div>
                        </div>

                        <!-- KPIs -->
                        <div class="row g-2 mb-3">
                            <div class="col-md-3">
                                <div class="card border-0 bg-success bg-opacity-10 mb-0">
                                    <div class="card-body py-2 px-3">
                                        <p class="text-muted small mb-0">Total Comprado</p>
                                        <h6 class="fw-bold text-success mb-0">
                                            ${fmt(r.totalComprado)}
                                        </h6>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card border-0 bg-primary bg-opacity-10 mb-0">
                                    <div class="card-body py-2 px-3">
                                        <p class="text-muted small mb-0">N° Entradas</p>
                                        <h6 class="fw-bold text-primary mb-0">
                                            ${r.totalEntradas}
                                        </h6>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card border-0 bg-warning bg-opacity-10 mb-0">
                                    <div class="card-body py-2 px-3">
                                        <p class="text-muted small mb-0">En Borrador</p>
                                        <h6 class="fw-bold text-warning mb-0">
                                            ${r.entradasBorrador}
                                        </h6>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card border-0 bg-danger bg-opacity-10 mb-0">
                                    <div class="card-body py-2 px-3">
                                        <p class="text-muted small mb-0">Anuladas</p>
                                        <h6 class="fw-bold text-danger mb-0">
                                            ${r.entradasAnuladas}
                                        </h6>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- Última entrada -->
                        ${r.ultimaEntrada ? `
                        <div class="text-muted small mb-3">
                            <i class="ti ti-clock me-1"></i>
                            Última entrada: <strong>
                                ${new Date(r.ultimaEntrada).toLocaleString('es-DO')}
                            </strong>
                        </div>` : ''}

                        <hr class="my-2">

                        <!-- Tabla entradas -->
                        <table class="table table-sm table-bordered mb-0">
                            <thead class="table-dark">
                                <tr>
                                    <th>N° Factura</th>
                                    <th>Fecha</th>
                                    <th>Usuario</th>
                                    <th class="text-end">Total</th>
                                    <th class="text-center">Estado</th>
                                </tr>
                            </thead>
                            <tbody>${filas}</tbody>
                        </table>

                    </div>`,
                buttons: {
                    cerrar: {
                        text: '✕ Cerrar',
                        btnClass: 'btn-outline-danger'
                    }
                }
            });
        },
        error: function () {
            MensajeVentanaError('Error de conexión.');
        }
    });
}