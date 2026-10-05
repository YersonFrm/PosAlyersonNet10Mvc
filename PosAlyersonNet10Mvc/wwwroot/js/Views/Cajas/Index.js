$(document).ready(function () {
    cargarDatatable();
});

var btnAgreagar = Ladda.create($('#btnAgregar')[0]);
var btnActualizar = Ladda.create($('#btnActualizar')[0]);
var filtroSucursalId = null;
var dataTableCajas;

function cargarDatatable() {
    dataTableCajas = $("#tbCajas").DataTable({
        responsive: true,
        autoWidth: false,
        processing: true,
        serverSide: true,
        "ajax": {
            "url": "/Cajas/Todos",
            "type": "POST",
            "datatype": "json",
            data: function (d) {
                d.sucursalId = filtroSucursalId;
                return d;
            }
        },
        "columns": [
            {
                data: "nombre",
                width: "10%"                
            },
            {
                data: "nombreUsuario",
                width: "10%",
                "className": "text-center",
                render: function (data) {

                    if (data === null) {
                        return '<label> No asignado </label>';
                    }
                    else {
                        return `<label> ${data} </label>`;
                    }
                }
            },
            {
                "data": "estado",
                "width": "10%",
                "className": "text-center",
                render: function (data) {
                    switch (data) {
                        case 1:
                            return '<span class="badge bg-success">Abierto</span>';
                        case 2:
                            return '<span class="badge bg-warning">Cerrada</span>';
                        case 3:
                            return '<span class="badge bg-danger">Suspendido</span>';
                        default:
                    }                    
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
        "language":
        {
            ...CONFIG_FOOTER_DATATBLE
        },
        "width": "100%",
    });

    inicializarChildRows(
        dataTableCajas,
        '#tbCajas',
        function (data)
        {          

            let botones = `<div class="d-flex align-items-center justify-content-end gap-1">
                            ${permisos.editar ? `
                            <button type="button" class="btn btn-soft-success btn-icon btnEditar ">
                                <i class="ti ti-edit fs-xl"></i>
                            </button>` : ''}
                            ${permisos.desactivar ? `
                            <button type="button" class="btn btn-soft-danger btn-icon btnDesactivar">
                                <i class="ti ti-news-off fs-xl"></i>
                            </button>` : ''}                             
                            ${permisosEspeciales.anularVentas && data.estado == 1 ? `
                            <a type="button" class="btn btn-soft-danger btn-icon btnCerrarCajaAjena" >
                                <i class="ti ti-cash-banknote-off fs-xl"></i>                           
                            </a>` : ''}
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
    dataTableCajas.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

$(document).on('click', '#tbCajas .btnEditar', function () {
    const rowData = dataTableCajas.row($(this).closest('tr')).data();
    Mantenimiento(rowData.id);
});

$(document).on('click', '#tbCajas .btnEliminar', function () {
    const rowData = dataTableCajas.row($(this).closest('tr')).data();
    Eliminar(rowData.id);
});

$(document).on('change', '#filtroSucursalDt', function () {
    filtroSucursalId = $(this).val() || null;
    dataTableCajas.ajax.reload();
});

$(document).on('click', '#tbCajas .btnCerrarCajaAjena', function () {
    // El botón vive en el child row: la fila de datos es la anterior
    const $tr = $(this).closest('tr');
    const rowData = dataTableCajas.row($tr.hasClass('child-row') ? $tr.prev() : $tr).data();

    abrirCierreCaja({
        cajaId: rowData.id,
        urlResumen: '/Ventas/ObtenerResumen', // ← ajusta a tu ruta real
        urlCerrar:  '/Ventas/CerrarCaja',     // ← ajusta a tu ruta real
        onFinalizado: () => dataTableCajas.ajax.reload()
    });
});


var vistaCajas;
async function Mantenimiento(id) {
    vistaCajas = await abrirMantenimiento(
        '/Cajas/Mantenimiento/',
        {Id: id},
        dataTableCajas,
        'sm',
        () => {
            console.log('Modal cerrado, lógica extra aquí');
        }
    );
}

async function Eliminar(id) {
    const confirmado = await MensajeDesactivar();
    if (confirmado) {
        EliminarEntidad(`/Cajas/Desactivar/${id}`, function (data) {
            if (data?.success) {
                mensajeOk(data.mensaje);
                dataTableCajas.ajax.reload();

            } else {
                MensajeVentanaError(data.mensaje);
            }
        });
    }
}