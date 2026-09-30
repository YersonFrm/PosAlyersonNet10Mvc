var btnActualizar = Ladda.create($('#btnActualizar')[0]);
var graficaDia = null;
var graficaMetodo = null;
var mostrarSucursal = $('#mostrarSucursal').val() === 'true';

const fmt = (val) => new Intl.NumberFormat('es-DO', {
    style: 'currency', currency: 'DOP'
}).format(val ?? 0);

// ── Inicializar ───────────────────────────────────────────────────────────────
$(document).ready(function () {
    const hoy = new Date();

    for (let i = hoy.getFullYear(); i >= hoy.getFullYear() - 4; i--)
        $('#selectAnio').append(`<option value="${i}">${i}</option>`);

    $('#selectMes').val(hoy.getMonth() + 1);
    $('#selectAnio').val(hoy.getFullYear());

    cargarDatos();
});

// ── Eventos ───────────────────────────────────────────────────────────────────
$('#btnActualizar').on('click', function () {
    btnActualizar.start();
    cargarDatos(() => btnActualizar.stop());
});

$('#selectMes, #selectAnio, #selectSucursal').on('change', function () {
    cargarDatos();
});

// ── Cargar datos ──────────────────────────────────────────────────────────────
function cargarDatos(callback) {
    const mes = $('#selectMes').val();
    const anio = $('#selectAnio').val();
    const sucursalId = $('#selectSucursal').val() || '';

    $.ajax({
        url: '/Home/ObtenerDatos',
        method: 'GET',
        data: { mes, anio, sucursalId },
        success: function (res) {
            if (!res.success) return;
            const d = res.data;

            renderizarKpis(d);
            renderizarGraficaDia(d.ventasPorDia, mes, anio);
            renderizarGraficaMetodos(d.ventasPorMetodo);
            renderizarUltimasVentas(d.ultimasVentas);
            renderizarStockBajo(d.produc9tosBajoStock);
            renderizarCajasAbiertas(d.cajasAbiertas);
        },
        complete: function () {
            if (callback) callback();
        }
    });
}

// ── KPIs ──────────────────────────────────────────────────────────────────────
function renderizarKpis(d) {
    $('#kpiTotalVentas').text(fmt(d.totalVentas));
    $('#kpiCantidadVentas').text(d.cantidadVentas);
    $('#kpiTotalDescuentos').text(fmt(d.totalDescuentos));
    $('#kpiVentasAnuladas').text(d.ventasAnuladas);
}

// ── Gráfica ventas por día ────────────────────────────────────────────────────
function renderizarGraficaDia(datos, mes, anio) {
    const diasEnMes = new Date(anio, mes, 0).getDate();
    const labels = Array.from({ length: diasEnMes }, (_, i) => i + 1);
    const valores = labels.map(dia => {
        const found = datos.find(d => d.dia === dia);
        return found ? found.total : 0;
    });

    if (graficaDia) graficaDia.destroy();

    graficaDia = new Chart($('#graficaVentasDia'), {
        type: 'line',
        data: {
            labels,
            datasets: [{
                label: 'Ventas (RD$)',
                data: valores,
                borderColor: '#198754',
                backgroundColor: 'rgba(25,135,84,0.1)',
                fill: true,
                tension: 0.4,
                pointRadius: 3
            }]
        },
        options: {
            responsive: true,
            plugins: { legend: { display: false } },
            scales: {
                y: {
                    ticks: {
                        callback: (val) => 'RD$' + val.toLocaleString('es-DO')
                    }
                }
            }
        }
    });
}

// ── Gráfica métodos de pago ───────────────────────────────────────────────────
function renderizarGraficaMetodos(datos) {
    const colores = {
        'Efectivo': '#198754',
        'Tarjeta': '#0d6efd',
        'Transferencia': '#0dcaf0',
        'Mixto': '#6c757d',
        'Credito': '#ffc107'
    };

    if (graficaMetodo) graficaMetodo.destroy();

    graficaMetodo = new Chart($('#graficaMetodos'), {
        type: 'doughnut',
        data: {
            labels: datos.map(d => d.metodo),
            datasets: [{
                data: datos.map(d => d.total),
                backgroundColor: datos.map(d => colores[d.metodo] ?? '#adb5bd')
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { position: 'bottom' },
                tooltip: {
                    callbacks: {
                        label: (ctx) => ` ${fmt(ctx.raw)}`
                    }
                }
            }
        }
    });
}

// ── Últimas ventas ────────────────────────────────────────────────────────────
function renderizarUltimasVentas(ventas) {
    const $body = $('#bodyUltimasVentas').empty();

    if (!ventas.length) {
        $body.append(`<tr><td colspan="6" class="text-center text-muted py-3">
            Sin ventas en este período</td></tr>`);
        return;
    }

    ventas.forEach((v, i) => {
        const columnaSucursal = mostrarSucursal
            ? `<td><span class="badge bg-info-subtle text-info">
                    <i class="ti ti-building me-1"></i>${v.nombreSucursal ?? '—'}
               </span></td>`
            : '';

        $body.append(`
            <tr class="${i % 2 === 0 ? '' : 'table-light'}">
                <td><span class="badge bg-dark">#${v.folio}</span></td>
                <td>${v.nombreCliente ?? '<span class="text-muted">Consumidor Final</span>'}</td>
                <td><span class="badge bg-secondary">${v.metodoPago}</span></td>
                <td class="text-end fw-semibold text-success">${fmt(v.total)}</td>
                <td class="small text-muted">
                    ${new Date(v.fecha).toLocaleDateString('es-DO')}
                </td>
                ${columnaSucursal}
            </tr>`);
    });
}

// ── Stock bajo ────────────────────────────────────────────────────────────────
function renderizarStockBajo(productos) {
    const $body = $('#bodyStockBajo').empty();
    $('#badgeStockBajo').text(productos.length);

    if (!productos.length) {
        $body.append(`<tr><td colspan="4" class="text-center text-muted py-3">
            ✅ Todos los productos tienen stock suficiente</td></tr>`);
        return;
    }

    productos.forEach(p => {
        const critico = p.stockActual === 0;
        const columnaSucursal = mostrarSucursal
            ? `<td><span class="badge bg-info-subtle text-info">
                    <i class="ti ti-building me-1"></i>${p.nombreSucursal ?? '—'}
               </span></td>`
            : '';

        $body.append(`
            <tr class="${critico ? 'table-danger' : 'table-warning'}">
                <td>${p.nombreProducto}</td>
                <td class="text-center fw-bold ${critico ? 'text-danger' : 'text-warning'}">
                    ${p.stockActual}
                </td>
                <td class="text-center text-muted">${p.stockMinimo}</td>
                ${columnaSucursal}
            </tr>`);
    });
}

// ── Cajas abiertas ────────────────────────────────────────────────────────────
function renderizarCajasAbiertas(cajas) {
    const $body = $('#bodyCajasAbiertas').empty();

    if (!cajas.length) {
        $body.append(`<tr><td colspan="5" class="text-center text-muted py-3">
            No hay cajas abiertas</td></tr>`);
        return;
    }
    cajas.forEach(c => {
        const columnaSucursal = mostrarSucursal
            ? `<td><span class="badge bg-info-subtle text-info">
                    <i class="ti ti-building me-1"></i>${c.nombreSucursal ?? '—'}
               </span></td>`
            : '';

        $body.append(`
            <tr>
                <td class="fw-semibold">
                    <i class="ti ti-building-bank me-1 text-primary"></i>${c.nombre}
                </td>
                <td>${c.nombreCajero}</td>
                <td class="text-success fw-semibold">${fmt(c.fondoApertura)}</td>
                <td class="small text-muted">
                    ${new Date(c.apertura).toLocaleString('es-DO')}
                </td>
                ${columnaSucursal}
            </tr>`);
    });
}