var fechaDesde = null;
var fechaHasta = null;
var filtroCaja = null;
var filtroTipo = null;
var filtroSucursalId = null;
var btnActualizar = Ladda.create($('#btnActualizar')[0]);

$(document).ready(function () {
    cargarDatatable();
    inicializarFiltros();
    inicializarFiltroCaja();
});

var dataTableMovimientos;
function cargarDatatable() {
    dataTableMovimientos = $("#tbMovimientosCaja").DataTable({
        responsive: true,
        autoWidth: false,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/Ventas/MovimientosCaja/Todos",
            type: "POST",
            datatype: "json",
            data: function (d) {
                d.fechaDesde = fechaDesde;
                d.fechaHasta = fechaHasta;
                d.cajaId = filtroCaja;
                d.tipo = filtroTipo;
                d.sucursalId = filtroSucursalId;
                return d;
            }
        },
        columns: [
            {
                data: "fecha",
                width: "15%",
                render: function (data) {
                    return new Date(data).toLocaleString('es-DO');
                }
            },
            { data: "nombreCaja", width: "15%" },
            { data: "nombreUsuario", width: "15%" },
            {
                data: "tipo",
                width: "8%",
                className: "text-center",
                render: function (data) {
                    return data === 'Entrada'
                        ? '<span class="badge bg-success">➕ Entrada</span>'
                        : '<span class="badge bg-danger">➖ Salida</span>';
                }
            },
            {
                data: "monto",
                width: "12%",
                className: "text-end",
                render: function (data, type, row) {
                    const fmt = new Intl.NumberFormat('es-DO', {
                        style: 'currency', currency: 'DOP'
                    }).format(data);
                    return `<span class="fw-semibold ${row.tipo === 'Entrada'
                        ? 'text-success' : 'text-danger'}">${fmt}</span>`;
                }
            },
            { data: "concepto", width: "36%" },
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

        drawCallback: function () {
            cargarResumen();
        },
        language: { ...CONFIG_FOOTER_DATATBLE },
        width: "100%"
    });
}

function inicializarFiltros() {
    // ── DateRangePicker ────────────────────────────────────────────────────────
    $(document).on('click', '#btnLimpiarFechas', limpiarFechas);

    $(document).on('change', '#filtroCaja', function () {
        filtroCaja = $(this).val() || null;
        dataTableMovimientos.ajax.reload();
    });

    $(document).on('change', '#filtroTipo', function () {
        filtroTipo = $(this).val() || null;
        dataTableMovimientos.ajax.reload();
    });

    $(document).on('change', '#filtroSucursalDt', function () {
        filtroSucursalId = $(this).val() || null;
        dataTableMovimientos.ajax.reload();
    });

    $(document).on('filtroFechaCambiado', function (e, data) {
        fechaDesde = data.desde;
        fechaHasta = data.hasta;
        dataTableMovimientos.ajax.reload();
    });

    // ── Exportar ──────────────────────────────────────────────────────────────
    $(document).on('click', '#btnExportarExcel', function () {
        const params = construirParams();
        window.location.href = `/Ventas/MovimientosCaja/ExportarExcel?${params}`;
    });

    $(document).on('click', '#btnExportarPdf', function () {
        const params = construirParams();
        window.open(`/Ventas/MovimientosCaja/ExportarPdf?${params}`, '_blank');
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

function construirParams() {
    const params = new URLSearchParams();
    if (fechaDesde) params.append('fechaDesde', fechaDesde);
    if (fechaHasta) params.append('fechaHasta', fechaHasta);
    if (filtroCaja) params.append('cajaId', filtroCaja);
    if (filtroTipo) params.append('tipo', filtroTipo);
    if (filtroSucursalId) params.append('sucursalId', filtroSucursalId);
    return params.toString();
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
    dataTableMovimientos.ajax.reload();
}

function cargarResumen() {
    $.ajax({
        url: '/Ventas/MovimientosCaja/Resumen',
        method: 'GET',
        data: {
            fechaDesde,
            fechaHasta,
            cajaId: filtroCaja,
            tipo: filtroTipo,
            sucursalId: filtroSucursalId
        },
        success: function (res) {
            if (!res.exito) return;

            const fmt = (val) => new Intl.NumberFormat('es-DO', {
                style: 'currency', currency: 'DOP'
            }).format(val ?? 0);

            $('#resumenEntradas').text(fmt(res.data.totalEntradas));
            $('#resumenSalidas').text(fmt(res.data.totalSalidas));
            $('#resumenTotal').text(res.data.totalMovimientos);
            $('#resumenMovimientos').show();
        }
    });
}

$("#btnActualizar").on("click", function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnActualizar.start();
    dataTableMovimientos.ajax.reload(function () {
        btnActualizar.stop();
    }, false);
});