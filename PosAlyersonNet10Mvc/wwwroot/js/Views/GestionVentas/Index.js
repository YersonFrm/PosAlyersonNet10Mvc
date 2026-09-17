var fechaDesde = null;
var fechaHasta = null;
var filtroEstado = null;
var filtroMetodo = null;
var filtroSucursalId = null;  
var filtroCajalId = null;  
var btnActualizar = Ladda.create($('#btnActualizar')[0]);

$(document).ready(function () {
    cargarDatatable();
    inicializarFiltroFechas();
    inicializarFiltroCaja();
});


var dataTableVentas;
function cargarDatatable() {
    dataTableVentas = $("#tbHistorialVentas").DataTable({
        responsive: true,
        autoWidth: false,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/Ventas/GestionVentas/Todos",
            type: "POST",
            datatype: "json",
            data: function (d) {
                d.fechaDesde = fechaDesde;
                d.fechaHasta = fechaHasta;
                d.estado = filtroEstado;
                d.metodoPago = filtroMetodo;
                d.sucursalId = filtroSucursalId;
                d.cajaId = filtroCajalId;
                return d;
            }
        },
        drawCallback: function () {
            cargarResumen(); 
        },
        columns: [
            {
                data: "folio",
                width: "10%",
                render: function (data) {
                    return `<span class="badge bg-dark">#${data}</span>`;
                }
            },
            {
                data: "fecha",
                width: "12%",
                render: function (data) {
                    return new Date(data).toLocaleString('es-DO');
                }
            },
            {
                data: "nombreCliente",
                width: "15%",
                render: function (data) {
                    return data ?? '<span class="text-muted">Consumidor Final</span>';
                }
            },
            {
                data: "ncf",
                width: "12%",
                render: function (data) {
                    return data ?? '<span class="text-muted">N/A</span>';
                }
            },
            {
                data: "metodoPago",
                width: "10%",
                className: "text-center",
                render: function (data) {
                    const config = {
                        'Efectivo': { color: 'success', icon: '💵' },
                        'Tarjeta': { color: 'primary', icon: '💳' },
                        'Transferencia': { color: 'info', icon: '🏦' },
                        'Mixto': { color: 'secondary', icon: '🔀' },
                        'Credito': { color: 'warning', icon: '📋' },
                    };
                    const c = config[data] ?? { color: 'secondary', icon: '' };
                    return `<span class="badge bg-${c.color}">${c.icon} ${data}</span>`;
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
                width: "8%",
                className: "text-center",
                render: function (data) {
                    const config = {
                        'Completada': { color: 'success', icon: 'ti-check' },
                        'Anulada': { color: 'danger', icon: 'ti-ban' },
                        'Pendiente': { color: 'warning', icon: 'ti-clock' },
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
        dataTableVentas,
        '#tbHistorialVentas',
            function (data) {
                let botones = `<div class="d-flex align-items-center justify-content-end gap-1">
                    <button type="button" class="btn btn-soft-info btn-icon btnDetalle"
                           title="Ver detalle">
                       <i class="ti ti-eye fs-xl"></i>
                   </button>
                   <button type="button" class="btn btn-soft-success btn-icon btnVerFactura"
                           title="Ver factura">
                       <i class="ti ti-file-invoice fs-xl"></i>
                   </button>
                   <button type="button" class="btn btn-soft-secondary btn-icon btnTicket"
                           title="Ticket">
                       <i class="ti ti-printer fs-xl"></i>
                   </button>`;

                // ← Excel solo con permiso especial
                if (permisosEspeciales.exportarReportes) {
                    botones += `<button type="button" class="btn btn-soft-warning btn-icon btnExcel"
                            title="Exportar Excel">
                        <i class="ti ti-file-spreadsheet fs-xl"></i>
                    </button>`;
                }

                // ← Anular solo con permiso especial y venta completada
                if (permisosEspeciales.anularVentas && data.estado === 'Completada') {
                    botones += `<button type="button" class="btn btn-soft-danger btn-icon btnAnular"
                            title="Anular venta">
                        <i class="ti ti-ban fs-xl"></i>
                    </button>`;
                }

            botones += `</div>`;

            return botones;
        }
    );
}

// ── Actualizar ────────────────────────────────────────────────────────────────
$("#btnActualizar").on("click", function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnActualizar.start();
    dataTableVentas.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});

// ── Ver detalle ───────────────────────────────────────────────────────────────
$(document).on('click', '#tbHistorialVentas .btnDetalle', function () {
    const rowData = dataTableVentas.row($(this).closest('tr')).data();
    verDetalle(rowData.id);
});

// ── Ver factura ───────────────────────────────────────────────────────────────
$(document).on('click', '#tbHistorialVentas .btnVerFactura', function () {
    const rowData = dataTableVentas.row($(this).closest('tr')).data();
    window.open(`/Ventas/Ventas/VerFacturaVenta/${rowData.id}`, '_blank');
});

// ── Ticket ────────────────────────────────────────────────────────────────────
$(document).on('click', '#tbHistorialVentas .btnTicket', function () {
    const rowData = dataTableVentas.row($(this).closest('tr')).data();
    const win = window.open(`/Ventas/Ventas/Ticket/${rowData.id}`, '_blank');
    win.onload = () => win.print();
});

// ── Exportar Excel ────────────────────────────────────────────────────────────
$(document).on('click', '#tbHistorialVentas .btnExcel', function () {
    const rowData = dataTableVentas.row($(this).closest('tr')).data();
    window.location.href = `/Ventas/GestionVentas/ExportarExcel/${rowData.id}`;
});

// ── Anular Ventas ────────────────────────────────────────────────────────────
$(document).on('click', '#tbHistorialVentas .btnAnular', function () {
    const rowData = dataTableVentas.row($(this).closest('tr')).data();
    Anular(rowData.id, rowData.folio);
});

// ── Filtro por sucursal ────────────────────────────────────────────────────────────
$(document).on('change', '#filtroSucursalDt', function () {
    filtroSucursalId = $(this).val() || null;
    dataTableVentas.ajax.reload();
});

// ── Filtro por caja ────────────────────────────────────────────────────────────
$(document).on('change', '#filtroCaja', function () {
    filtroCajalId = $(this).val() || null;
    dataTableVentas.ajax.reload();
});

// ── Exportar a pdf ────────────────────────────────────────────────────────────
$(document).on('click', '#btnExportarPdf', function () 
{
    const params = new URLSearchParams();
    if (fechaDesde) params.append('fechaDesde', fechaDesde);
    if (fechaHasta) params.append('fechaHasta', fechaHasta);
    if (filtroEstado) params.append('estado', filtroEstado);
    if (filtroMetodo) params.append('metodoPago', filtroMetodo);
    if (filtroSucursalId) params.append('sucursalId', filtroSucursalId);

    window.open(`/Ventas/GestionVentas/ExportarPdf?${params.toString()}`, '_blank');
});

$(document).on('click', '#btnExportarExcel', function () {
    const params = new URLSearchParams();

    if (fechaDesde) params.append('fechaDesde', fechaDesde);
    if (fechaHasta) params.append('fechaHasta', fechaHasta);
    if (filtroEstado) params.append('estado', filtroEstado);
    if (filtroMetodo) params.append('metodoPago', filtroMetodo);
    if (filtroSucursalId) params.append('sucursalId', filtroSucursalId);

    window.location.href = `/Ventas/GestionVentas/ExportarExcelListado?${params.toString()}`;
});


// ── Modal detalle ─────────────────────────────────────────────────────────────
function verDetalle(id) {
    const fmt = (val) => new Intl.NumberFormat('es-DO', {
        style: 'currency', currency: 'DOP'
    }).format(val ?? 0);

    $.ajax({
        url: `/Ventas/GestionVentas/Detalle/${id}`,
        method: 'GET',
        success: function (res) {
            if (!res.exito) {
                $.alert({ title: 'Error', content: res.mensaje, type: 'red' });
                return;
            }

            const v = res.data;

            let filas = v.detalleVentas.map((d, i) => `
                <tr class="${i % 2 === 0 ? '' : 'table-light'}">
                    <td>${d.nombre}</td>
                    <td class="text-center">${d.cantidad}</td>
                    <td class="text-end">${fmt(d.precioUnitario)}</td>
                    <td class="text-end">${d.descuentoLinea > 0 ? fmt(d.descuentoLinea) : '-'}</td>
                    <td class="text-end fw-semibold">${fmt(d.subtotal)}</td>
                </tr>`).join('');

            $.confirm({
                title: '',
                ...CONFIG_VENTAJQUERYCONFIRM,
                columnClass: 'col-md-8 col-md-offset-2',
                content: `
                    <div class="py-1">

                        <!-- Encabezado -->
                        <div class="row mb-3">
                            <div class="col-md-6">
                                <p class="text-muted small mb-1">FOLIO</p>
                                <span class="badge bg-dark fs-6">#${v.folio}</span>
                            </div>
                            <div class="col-md-6 text-end">
                                <p class="text-muted small mb-1">FECHA</p>
                                <span>${new Date(v.fecha).toLocaleString('es-DO')}</span>
                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-4">
                                <p class="text-muted small mb-1">CLIENTE</p>
                                <span class="fw-semibold">${v.nombreCliente ?? 'Consumidor Final'}</span>
                            </div>
                            <div class="col-md-4">
                                <p class="text-muted small mb-1">NCF</p>
                                <span>${v.ncf ?? 'N/A'}</span>
                            </div>
                            <div class="col-md-4">
                                <p class="text-muted small mb-1">CAJERO</p>
                                <span>${v.nombreUsuario}</span>
                            </div>
                        </div>

                        <hr class="my-2">

                        <!-- Tabla detalle -->
                        <table class="table table-sm table-bordered mb-0">
                            <thead class="table-dark">
                                <tr>
                                    <th>Producto</th>
                                    <th class="text-center">Cant.</th>
                                    <th class="text-end">Precio Unit.</th>
                                    <th class="text-end">Desc.</th>
                                    <th class="text-end">Subtotal</th>
                                </tr>
                            </thead>
                            <tbody>${filas}</tbody>
                        </table>

                        <hr class="my-2">

                        <!-- Totales -->
                        <div class="d-flex justify-content-end">
                            <table class="table table-sm" style="width:280px;">
                                <tr>
                                    <td class="text-muted">Subtotal:</td>
                                    <td class="text-end">${fmt(v.subTotal)}</td>
                                </tr>
                                ${v.descuento > 0 ? `
                                <tr>
                                    <td class="text-muted">Descuento:</td>
                                    <td class="text-end text-danger">- ${fmt(v.descuento)}</td>
                                </tr>` : ''}
                                <tr class="fw-bold fs-6">
                                    <td>TOTAL:</td>
                                    <td class="text-end text-success">${fmt(v.total)}</td>
                                </tr>
                            </table>
                        </div>

                        <!-- Método de pago -->
                        <div class="alert alert-light border py-2 mb-0">
                            <span class="text-muted small">Forma de pago: </span>
                            <span class="fw-semibold">${v.metodoPago}</span>
                            ${v.montoEfectivo > 0 ? `
                            <span class="ms-3 text-muted small">Efectivo: </span>
                            <span>${fmt(v.montoEfectivo)}</span>` : ''}
                            ${v.cambio > 0 ? `
                            <span class="ms-3 text-muted small">Cambio: </span>
                            <span class="text-success fw-semibold">${fmt(v.cambio)}</span>` : ''}
                            ${v.montoTarjeta > 0 ? `
                            <span class="ms-3 text-muted small">Tarjeta: </span>
                            <span>${fmt(v.montoTarjeta)}</span>` : ''}
                        </div>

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
            $.alert({ title: 'Error', content: 'Error de conexión.', type: 'red' });
        }
    });
}

function inicializarFiltroFechas() {

    $(document).on('click', '#btnLimpiarFechas', limpiarFechas);

    $(document).on('filtroFechaCambiado', function (e, data) {
        fechaDesde = data.desde;
        fechaHasta = data.hasta;
        dataTableVentas.ajax.reload();
    });
}

function inicializarFiltroCaja() {
    new TomSelect('#filtroCaja', {
        plugins: ['clear_button'],
        placeholder: 'Selecciona una caja...',
        create: false,
        onItemAdd: function () {
            this.setTextboxValue('');
            this.control_input.readOnly = true;
            this.control_input.style.caretColor = 'transparent';
        },
        onItemRemove: function () {
            this.control_input.readOnly = false;
            this.control_input.style.caretColor = '';
        },
        render: {
            optgroup_header: function (data, escape) {
                return `<div class="optgroup-header d-flex align-items-center gap-2 px-2 py-1
                                    bg-primary-subtle text-primary fw-semibold">
                            <i class="ti ti-building" style="font-size:12px;"></i>
                            ${escape(data.label)}
                        </div>`;
            },
            option: function (data, escape) {
                return `<div class="option d-flex align-items-center gap-2">
                            <i class="ti ti-cash-register text-muted" style="font-size:12px;"></i>
                            <span>${escape(data.text)}</span>
                        </div>`;
            },
            no_results: function () {
                return `<div class="px-3 py-2 text-muted">
                            <i class="ti ti-search-off fs-5 me-1"></i>
                            No se encontraron resultados
                        </div>`;
            }
        }
    });

    // ← Ícono del input-group requiere que TomSelect lo reconozca visualmente unido
    $('#filtroCaja').closest('.input-group').find('.ts-wrapper')
        .css({ 'flex': '1 1 auto' });
}

function limpiarFechas() {
    // ← Resetear también el estado interno del daterangepicker
    const picker = $('#filtroRangoFechaDt').data('daterangepicker');

    if (picker) {
        picker.setStartDate(moment());
        picker.setEndDate(moment());
    }

    $('#filtroRangoFechaDt').val('');
    fechaDesde = null;
    fechaHasta = null;
    dataTableVentas.ajax.reload();
}

// Eventos de filtros
$('#filtroEstado').on('change', function () {
    filtroEstado = $(this).val() || null;
    dataTableVentas.ajax.reload();
});

$('#filtroMetodoPago').on('change', function () {
    filtroMetodo = $(this).val() || null;
    dataTableVentas.ajax.reload();
});

$('#btnLimpiarFiltros').on('click', function () {
    filtroEstado = null;
    filtroMetodo = null;
    filtroSucursalId = null;
    $('#filtroEstado').val('');
    $('#filtroMetodoPago').val('');
    $('#filtroSucursalDt').val('');
    limpiarFiltro(); // ← también limpia fechas y recarga
});


function cargarResumen() {
    $.ajax({
        url: '/Ventas/GestionVentas/Resumen',
        method: 'GET',
        data: {
            fechaDesde: fechaDesde,
            fechaHasta: fechaHasta,
            estado: filtroEstado,
            metodoPago: filtroMetodo
        },
        success: function (res) {
            if (!res.exito) return;

            const fmt = (val) => new Intl.NumberFormat('es-DO', {
                style: 'currency', currency: 'DOP'
            }).format(val ?? 0);

            $('#resumenTotalVentas').text(fmt(res.data.totalVentas));
            $('#resumenCantidadVentas').text(res.data.cantidadVentas);
            $('#resumenTotalDescuentos').text(fmt(res.data.totalDescuentos));
            $('#resumenAnuladas').text(res.data.ventasAnuladas);
            $('#resumenTotales').show();
        }
    });
}

function Anular(id, folio) {
    $.confirm({
        title: '⚠️ Anular Venta',
        ...CONFIG_VENTAJQUERYCONFIRM,
        content: `
            <div class="py-2">
                <div class="alert alert-danger py-2 mb-3">
                    <i class="ti ti-alert-triangle me-1"></i>
                    Esta acción revertirá el stock y no se puede deshacer.
                </div>
                <p class="mb-2">Vas a anular la venta <strong>#${folio}</strong>.</p>
                <div class="mb-1">
                    <label class="form-label fw-semibold">
                        Motivo de anulación <span class="text-danger">*</span>
                    </label>
                    <textarea id="motivoAnulacion"
                              class="form-control"
                              rows="3"
                              maxlength="500"
                              placeholder="Describe el motivo de la anulación..."></textarea>
                    <div id="errorMotivo" class="text-danger small mt-1" style="display:none;">
                        El motivo es obligatorio.
                    </div>
                </div>
            </div>`,
        buttons: {
            anular: {
                text: '⛔ Anular venta',
                btnClass: 'btn-danger',
                action: function () {
                    const motivo = $('#motivoAnulacion').val().trim();
                    if (!motivo) {
                        $('#errorMotivo').show();
                        return false;
                    }

                    $.ajax({
                        url: '/Ventas/GestionVentas/Anular',
                        method: 'POST',
                        contentType: 'application/json',
                        headers: {
                            'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
                        },
                        data: JSON.stringify({ id, motivo }),
                        success: function (res) {
                            if (res?.success) {
                                mensajeOk(res.mensaje);
                                dataTableVentas.ajax.reload();
                            } else {
                                MensajeVentanaError(res.mensaje);
                            }
                        },
                        error: function () {
                            MensajeVentanaError('Error de conexión.');
                        }
                    });
                }
            },
            cancelar: {
                text: 'Cancelar',
                btnClass: 'btn-outline-secondary'
            }
        }
    });
}