$(document).ready(function () {
    cargarDatatable();
});

var btnAgreagar = Ladda.create($('#btnAgregar')[0]);
var btnActualizar = Ladda.create($('#btnActualizar')[0]);

var dataTableClientes;
function cargarDatatable() {
    dataTableClientes = $("#tbClientes").DataTable({
        responsive: true,
        autoWidth: false,
        processing: true,
        serverSide: true,
        "ajax": {
            "url": "/Clientes/Todos",
            "type": "POST",
            "datatype": "json"
        },
        "columns": [
            { "data": "nombre", "width": "20%" },
            { "data": "telefono", "width": "25%" },
            {
                data: "limiteCredito",
                width: "10%",
                render: function (data, type, row) {
                    return formatoMonedaRD(data);
                }
            },
            {
                data: "saldoDeuda",
                width: "10%",
                render: function (data, type, row) {
                    return formatoMonedaRD(data);
                }
            },
            { "data": "puntos", "width": "10%" },
            {
                "data": "estado",
                "width": "10%",
                "className": "text-center",
                render: function (data) {
                    return data
                        ? '<span class="badge bg-success">Activo</span>'
                        : '<span class="badge bg-danger">Inactivo</span>';
                }
            },
        ],
        "language":
        {
            ...CONFIG_FOOTER_DATATBLE
        },

        "width": "100%",
    });

    inicializarChildRows(
        dataTableClientes,
        '#tbClientes',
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
                            <button type="button" class="btn btn-soft-info btn-icon btnHistorial"
                                title="Historial">
                                <i class="ti ti-history fs-xl"></i>
                            </button>                            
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
    dataTableClientes.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

$(document).on('click', '#tbClientes .btnHistorial', function () {
    const rowData = dataTableClientes.row($(this).closest('tr')).data();
    verHistorial(rowData.id, rowData.nombre);
});

$(document).on('click', '#tbClientes .btnEditar', function () {
    const rowData = dataTableClientes.row($(this).closest('tr')).data();
    Mantenimiento(rowData.id);
});

$(document).on('click', '#tbClientes .btnDesactivar', function () {
    const rowData = dataTableClientes.row($(this).closest('tr')).data();
    Desactivar(rowData.id);
});

var vistaClientes;
async function Mantenimiento(id) {
    vistaClientes = await abrirMantenimiento(
        '/Clientes/Mantenimiento/',
        { Id: id },
        dataTableClientes,
        'md',
        () => {
            console.log('Modal cerrado, lógica extra aquí');
        }
    );
}

async function Desactivar(id) {
    const confirmado = await MensajeDesactivar();
    if (confirmado) {
        EliminarEntidad(`/Clientes/Desactivar/${id}`, function (data) {
            if (data?.success) {
                mensajeOk(data.mensaje);
                dataTableClientes.ajax.reload();

            } else {
                MensajeVentanaError(data.mensaje);
            }
        });
    }
}

function verHistorial(clienteId, nombreCliente) {
    const fmt = (val) => new Intl.NumberFormat('es-DO', {
        style: 'currency', currency: 'DOP'
    }).format(val ?? 0);

    $.ajax({
        url: `/Clientes/ObtenerHistorialVentas`,
        method: 'GET',
        data: { clienteId },
        success: function (res) {
            if (!res.exito) {
                MensajeVentanaError('Error al cargar el historial.');
                return;
            }

            const v = res.ventas;
            const r = res.resumen;

            let filas = '';
            if (!v.length) {
                filas = `<tr><td colspan="5" class="text-center text-muted py-3">
                    Sin compras registradas</td></tr>`;
            } else {
                v.forEach((venta, i) => {
                    const colorEstado = venta.estado === 'Completada' ? 'success' :
                        venta.estado === 'Anulada' ? 'danger' : 'warning';
                    filas += `
                        <tr class="${i % 2 === 0 ? '' : 'table-light'}">
                            <td><span class="badge bg-dark">#${venta.folio}</span></td>
                            <td>${new Date(venta.fecha).toLocaleString('es-DO')}</td>
                            <td><span class="badge bg-secondary">${MetodosdePagos(venta.metodoPago)}</span></td>
                            <td class="text-end fw-semibold text-success">
                                ${fmt(venta.total)}
                            </td>
                            <td class="text-center">
                                <span class="badge bg-${colorEstado}">
                                    ${EstadosVentas(venta.estado)}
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

                        <!-- Encabezado cliente -->
                        <div class="d-flex align-items-center gap-2 mb-3">
                            <span class="avatar-title bg-primary-subtle text-primary rounded"
                                  style="width:42px;height:42px;font-size:20px;">
                                <i class="ti ti-user"></i>
                            </span>
                            <div>
                                <h5 class="fw-bold mb-0">${nombreCliente}</h5>
                                <small class="text-muted">Historial de compras</small>
                            </div>
                        </div>

                        <!-- KPIs -->
                        <div class="row g-2 mb-3">
                            <div class="col-md-3">
                                <div class="card border-0 bg-success bg-opacity-10 mb-0">
                                    <div class="card-body py-2 px-3">
                                        <p class="text-muted small mb-0">Total Gastado</p>
                                        <h6 class="fw-bold text-success mb-0">
                                            ${fmt(r.totalGastado)}
                                        </h6>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card border-0 bg-primary bg-opacity-10 mb-0">
                                    <div class="card-body py-2 px-3">
                                        <p class="text-muted small mb-0">N° Compras</p>
                                        <h6 class="fw-bold text-primary mb-0">
                                            ${r.totalCompras}
                                        </h6>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card border-0 bg-warning bg-opacity-10 mb-0">
                                    <div class="card-body py-2 px-3">
                                        <p class="text-muted small mb-0">Descuentos</p>
                                        <h6 class="fw-bold text-warning mb-0">
                                            ${fmt(r.totalDescuentos)}
                                        </h6>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card border-0 bg-danger bg-opacity-10 mb-0">
                                    <div class="card-body py-2 px-3">
                                        <p class="text-muted small mb-0">Anuladas</p>
                                        <h6 class="fw-bold text-danger mb-0">
                                            ${r.ventasAnuladas}
                                        </h6>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- Saldo crédito si aplica -->
                        ${res.resumen.saldoDeuda > 0 ? `
                        <div class="alert alert-warning py-2 mb-3">
                            <i class="ti ti-alert-triangle me-1"></i>
                            <strong>Saldo pendiente de crédito:</strong>
                            ${fmt(res.resumen.saldoDeuda)}
                        </div>` : ''}

                        <!-- Última compra -->
                        ${r.ultimaCompra ? `
                        <div class="text-muted small mb-3">
                            <i class="ti ti-clock me-1"></i>
                            Última compra: <strong>
                                ${new Date(r.ultimaCompra).toLocaleString('es-DO')}
                            </strong>
                        </div>` : ''}

                        <hr class="my-2">

                        <!-- Tabla ventas -->
                        <table class="table table-sm table-bordered mb-0">
                            <thead class="table-dark">
                                <tr>
                                    <th>Folio</th>
                                    <th>Fecha</th>
                                    <th>Método</th>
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
                        btnClass: 'btn-outline-secondary'
                    }
                }
            });
        },
        error: function () {
            MensajeVentanaError('Error de conexión.');
        }
    });
}

function MetodosdePagos(estado){
    switch (estado) {
        case 1: return "Efectivo";

        case 2: return "Tarjeta";

        case 3: return "Tarjeta Credito";

        case 4: return "Tarjeta Debito";

        case 5: return "Transferencia";

        case 5: return "Mixto";

        case 5: return "Credito";

        default:
    }
}

function EstadosVentas(estado) {
    switch (estado) {
        case 1: return "Pendiente";

        case 2: return "Completada";

        case 3: return "Cancelada";

        case 4: return "Devuelta";

        case 5: return "Parcial";

        case 5: return "Anulada";

        default:
    }
}