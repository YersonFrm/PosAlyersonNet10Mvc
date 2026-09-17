function medirRendimiento(nombreEtapa, funcion) {
    if (!esSuperAdmin) {
        // ← Usuario normal: solo ejecuta la función, sin overhead de medición
        return funcion();
    }

    const marcaInicio = `${nombreEtapa}-inicio`;
    const marcaFin = `${nombreEtapa}-fin`;

    performance.mark(marcaInicio);
    const resultado = funcion();
    performance.mark(marcaFin);
    performance.measure(nombreEtapa, marcaInicio, marcaFin);

    return resultado;
}

// ── Monitor de rendimiento EN VIVO — solo SuperAdmin ──────────────────────────
(function () {
    if (typeof esSuperAdmin === 'undefined' || !esSuperAdmin) return;

    window._perfMonitor = {
        ajaxCalls: [],
        inicioTotal: performance.now()
    };

    // ← Esperar a que jQuery exista antes de enganchar los eventos
    function iniciarCuandoJQueryListo() {
        if (typeof $ === 'undefined') {
            setTimeout(iniciarCuandoJQueryListo, 50);
            return;
        }

        $(document).ajaxSend(function (event, jqXHR, settings) {
            jqXHR._perfInicio = performance.now();
            jqXHR._perfUrl = settings.url;
        });

        $(document).ajaxComplete(function (event, jqXHR, settings) {
            const duracion = performance.now() - jqXHR._perfInicio;
            window._perfMonitor.ajaxCalls.push({
                url: jqXHR._perfUrl,
                metodo: settings.type,
                duracion: duracion,
                timestamp: new Date().toLocaleTimeString('es-DO')
            });
            actualizarPanelPerf();
        });

        $(document).ready(function () {
            crearPanelPerf();
            actualizarPanelPerf();
            window._perfInterval = setInterval(actualizarPanelPerf, 500);
        });
    }

    iniciarCuandoJQueryListo();
})();

// ── Crear el panel flotante ────────────────────────────────────────────────────
function crearPanelPerf() {
    if ($('#perfMonitorPanel').length) return;

    $('body').append(`
        <div id="perfMonitorPanel" style="
            position: fixed; bottom: 16px; right: 16px; width: 420px;
            max-height: 70vh; background: #fff; border: 1px solid #dee2e6;
            border-radius: 12px; box-shadow: 0 8px 24px rgba(0,0,0,0.15);
            z-index: 999999; display: flex; flex-direction: column;
            font-size: 13px; overflow: hidden; transition: max-height 0.2s ease;">

            <div style="background:#1F4E79; color:#fff; padding:10px 14px;
                        display:flex; justify-content:space-between; align-items:center;">
                <span class="fw-bold"><i class="ti ti-activity me-1"></i>Monitor en Vivo</span>
                <div class="d-flex align-items-center gap-2">
                    <span style="cursor:pointer;" id="btnMinimizarPerfMonitor" title="Minimizar">
                        <i class="ti ti-minus"></i>
                    </span>
                    <span style="cursor:pointer;" id="btnCerrarPerfMonitor" title="Cerrar">
                        <i class="ti ti-x"></i>
                    </span>
                </div>
            </div>

            <div id="perfMonitorBody" style="padding:10px 14px; overflow-y:auto; flex:1;">
                <div id="perfNavTiming" class="mb-2"></div>
                <div id="perfMedidas" class="mb-2"></div>
                <div id="perfRecursos" class="mb-2"></div>
                <div id="perfAjaxList"></div>
            </div>
        </div>
    `);

    $(document).on('click', '#btnCerrarPerfMonitor', function () {
        $('#perfMonitorPanel').remove();
        clearInterval(window._perfInterval);
    });

    // ← Minimizar/expandir
    $(document).on('click', '#btnMinimizarPerfMonitor', function () {
        const $panel = $('#perfMonitorPanel');
        const $body = $('#perfMonitorBody');
        const $icono = $(this).find('i');

        const estaMinimizado = $panel.data('minimizado') === true;

        if (estaMinimizado) {
            // ← Expandir
            $body.show();
            $panel.css('max-height', '70vh').data('minimizado', false);
            $icono.removeClass('ti-plus').addClass('ti-minus');
            $(this).attr('title', 'Minimizar');
        } else {
            // ← Minimizar
            $body.hide();
            $panel.css('max-height', 'auto').data('minimizado', true);
            $icono.removeClass('ti-minus').addClass('ti-plus');
            $(this).attr('title', 'Expandir');
        }
    });
}

// ── Actualizar el contenido del panel ──────────────────────────────────────────
function actualizarPanelPerf() {
    if (!$('#perfMonitorPanel').length) return;

    // ── Navigation Timing ──────────────────────────────────────────────────────
    const nav = performance.getEntriesByType('navigation')[0];
    if (nav && nav.loadEventEnd > 0) {
        const tiempoTotal = (nav.loadEventEnd - nav.startTime).toFixed(0);
        const tiempoRespuesta = (nav.responseEnd - nav.requestStart).toFixed(0);

        $('#perfNavTiming').html(`
            <div class="p-2 rounded" style="background:#f8f9fa;">
                <div class="d-flex justify-content-between">
                    <span class="text-muted">Servidor:</span>
                    <span class="fw-semibold">${tiempoRespuesta} ms</span>
                </div>
                <div class="d-flex justify-content-between">
                    <span class="text-muted">Carga total página:</span>
                    <span class="fw-bold ${tiempoTotal > 2000 ? 'text-danger' : 'text-success'}">${tiempoTotal} ms</span>
                </div>
            </div>
        `);
    } else {
        $('#perfNavTiming').html(`
            <div class="p-2 rounded text-muted" style="background:#f8f9fa;">
                <i class="ti ti-loader-2 me-1"></i>Cargando página...
            </div>
        `);
    }

    // ── Top 10 recursos más lentos (JS, CSS, imágenes, fuentes) ────────────────
    const recursos = performance.getEntriesByType('resource')
        .map(r => ({
            nombre: r.name.split('/').pop().split('?')[0] || r.name,
            tipo: r.initiatorType,
            duracion: r.duration,
            tamano: r.transferSize ? (r.transferSize / 1024).toFixed(1) : 0
        }))
        .sort((a, b) => b.duracion - a.duracion)
        .slice(0, 10);

    $('#perfRecursos').html(`
        <div class="fw-semibold text-muted mb-1" style="font-size:11px;">
            TOP 10 RECURSOS MÁS LENTOS
        </div>
        <table class="table table-sm mb-0" style="font-size:11px;">
            <tbody>
                ${recursos.length > 0 ? recursos.map(r => `
                    <tr class="${r.duracion > 500 ? 'table-danger' : r.duracion > 200 ? 'table-warning' : ''}">
                        <td class="text-truncate" style="max-width:150px;" title="${r.nombre}">${r.nombre}</td>
                        <td><span class="badge bg-secondary" style="font-size:9px;">${r.tipo}</span></td>
                        <td class="text-end">${r.duracion.toFixed(0)}ms</td>
                        <td class="text-end">${r.tamano}KB</td>
                    </tr>
                `).join('') : '<tr><td class="text-center text-muted">Sin recursos aún</td></tr>'}
            </tbody>
        </table>
    `);

    // ── Llamadas AJAX (más recientes primero) ──────────────────────────────────
    const calls = [...window._perfMonitor.ajaxCalls].reverse();

    $('#perfAjaxList').html(`
        <div class="fw-semibold text-muted mb-1" style="font-size:11px;">
            LLAMADAS AJAX
        </div>
        <table class="table table-sm mb-0" style="font-size:12px;">
            <thead>
                <tr><th>Hora</th><th>URL</th><th class="text-end">ms</th></tr>
            </thead>
            <tbody>
                ${calls.length > 0 ? calls.map(a => `
                    <tr class="${a.duracion > 1000 ? 'table-danger' : a.duracion > 300 ? 'table-warning' : ''}">
                        <td>${a.timestamp}</td>
                        <td class="text-truncate" style="max-width:180px;" title="${a.url}">${a.url}</td>
                        <td class="text-end fw-semibold">${a.duracion.toFixed(0)}</td>
                    </tr>
                `).join('') : '<tr><td colspan="3" class="text-center text-muted">Esperando llamadas...</td></tr>'}
            </tbody>
        </table>
    `);

    const medidas = performance.getEntriesByType('measure')
        .map(m => ({ nombre: m.name, duracion: m.duration }));

    $('#perfMedidas').html(`
        <div class="fw-semibold text-muted mb-1" style="font-size:11px;">
            TRAMOS DE INICIALIZACIÓN JS
        </div>
        <table class="table table-sm mb-0" style="font-size:11px;">
            <tbody>
                ${medidas.map(m => `
                    <tr class="${m.duracion > 300 ? 'table-warning' : ''}">
                        <td>${m.nombre}</td>
                        <td class="text-end">${m.duracion.toFixed(0)}ms</td>
                    </tr>
                `).join('')}
            </tbody>
        </table>
    `);
}

