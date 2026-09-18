// ── Conexión SignalR ──────────────────────────────────────────────────────────
const conexionAlertas = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/notificacion")
    .withAutomaticReconnect()
    .build();

// Recibir nueva alerta en tiempo real
conexionAlertas.on("NuevaAlerta", function (alerta) {
    const badgeActual = parseInt($('#badgeAlertas').text()) || 0;
    $('#badgeAlertas').text(badgeActual + 1).show();

    const $lista = $('#listaAlertas');
    const sinNotificaciones = $lista.find('.ti-bell-off').length > 0;
    if (sinNotificaciones) $lista.empty();

    $lista.prepend(`
        <div class="dropdown-item notification-item py-2 text-wrap"
             id="alerta-${alerta.id}">
            <span class="d-flex gap-2">
                <span class="avatar-md flex-shrink-0">
                    <span class="avatar-title bg-${alerta.color}-subtle
                                 text-${alerta.color} rounded fs-22">
                        <i class="${alerta.icono} fs-xl"></i>
                    </span>
                </span>
                <span class="flex-grow-1 text-muted"
                      style="${alerta.url ? 'cursor:pointer;' : ''}"
                      ${alerta.url ? `onclick="abrirAlerta('${alerta.id}', '${alerta.url}')"` : ''}>
                    <span class="fw-medium text-body">${alerta.mensaje}</span>
                    <br>
                    <span class="fs-xs">${alerta.fecha}</span>
                </span>
                <button type="button"
                        class="flex-shrink-0 text-muted btn btn-link p-0"
                        onclick="cerrarAlerta('${alerta.id}')">
                    <i class="ti ti-xbox-x-filled fs-xxl"></i>
                </button>
            </span>
        </div>`);

    $('#btnCampana').addClass('animate__animated animate__swing');
    setTimeout(() => $('#btnCampana').removeClass('animate__animated animate__swing'), 1000);
});

// ── Cargar alertas al abrir el dropdown ───────────────────────────────────────
function cargarAlertas() {
    $.ajax({
        url: '/Alertas/ObtenerNoLeidas',
        method: 'GET',
        success: function (res) {
            if (!res.exito) return;

            const badge = $('#badgeAlertas');
            if (res.total > 0) {
                badge.text(res.total > 99 ? '99+' : res.total).show();
            } else {
                badge.hide();
            }

            const $lista = $('#listaAlertas').empty();

            if (!res.data.length) {
                $lista.append(`
                    <div class="text-center text-muted py-4 small">
                        <i class="ti ti-bell-off fs-xl d-block mb-1"></i>
                        Sin notificaciones
                    </div>`);
                return;
            }

            res.data.forEach(a => {
                $lista.append(`
                    <div class="dropdown-item notification-item py-2 text-wrap"
                         id="alerta-${a.id}">
                        <span class="d-flex gap-2">
                            <span class="avatar-md flex-shrink-0">
                                <span class="avatar-title bg-${a.color}-subtle
                                             text-${a.color} rounded fs-22">
                                    <i class="${a.icono} fs-xl"></i>
                                </span>
                            </span>
                            <span class="flex-grow-1 text-muted"
                                  style="${a.url ? 'cursor:pointer;' : ''}"
                                  ${a.url ? `onclick="abrirAlerta('${a.id}', '${a.url}')"` : ''}>
                                <span class="fw-medium text-body">${a.mensaje}</span>
                                <br>
                                <span class="fs-xs">${a.fecha}</span>
                            </span>
                            <button type="button"
                                    class="flex-shrink-0 text-muted btn btn-link p-0"
                                    onclick="cerrarAlerta('${a.id}')">
                                <i class="ti ti-xbox-x-filled fs-xxl"></i>
                            </button>
                        </span>
                    </div>`);
            });
        }
    });
}

// ── Abrir alerta con URL ──────────────────────────────────────────────────────
function abrirAlerta(id, url) {
    $.post('/Alertas/MarcarLeida', { id }, function () {
        $(`#alerta-${id}`).fadeOut(200, function () { $(this).remove(); });
        actualizarBadge();
        if (url) window.location.href = url;
    });
}

// ── Cerrar alerta con X ───────────────────────────────────────────────────────
function cerrarAlerta(id) {
    $.post('/Alertas/MarcarLeida', { id }, function () {
        $(`#alerta-${id}`).fadeOut(200, function () { $(this).remove(); });
        actualizarBadge();
    });
}

// ── Marcar todas como leídas ──────────────────────────────────────────────────
$('#btnMarcarTodasLeidas').on('click', function (e) {
    e.preventDefault();
    $.post('/Alertas/MarcarTodasLeidas', function () {
        $('#listaAlertas').empty().append(`
            <div class="text-center text-muted py-4 small">
                <i class="ti ti-bell-off fs-xl d-block mb-1"></i>
                Sin notificaciones
            </div>`);
        $('#badgeAlertas').hide();
    });
});

// ── Actualizar badge ──────────────────────────────────────────────────────────
function actualizarBadge() {
    const total = $('.notification-item:visible').length;
    if (total > 0) {
        $('#badgeAlertas').text(total > 99 ? '99+' : total).show();
    } else {
        $('#badgeAlertas').hide();
    }
}

// ── Abrir dropdown → cargar alertas ──────────────────────────────────────────
$('#btnCampana').on('click', function () {
    cargarAlertas();
});

// ── Iniciar SignalR ───────────────────────────────────────────────────────────
async function iniciarSignalR() {
    try {
        await conexionAlertas.start();
        console.log("SignalR conectado.");
    } catch (err) {
        console.error("Error conectando SignalR:", err);
        setTimeout(iniciarSignalR, 5000);
    }
}

// ── Al cargar la página ───────────────────────────────────────────────────────
$(document).ready(function () {
    iniciarSignalR();

    // Cargar badge con alertas existentes
    $.get('/Alertas/ObtenerNoLeidas', function (res) {

        if (!res.exito || res.total === 0) return;

        $('#badgeAlertas').text(res.total > 99 ? '99+' : res.total).show();
    });
});

$(document).ajaxError(function (event, xhr) {
    if ([401, 403].includes(xhr.status)) {
        const data = xhr.responseJSON;
        if (!data) return;

        const botones = xhr.status === 401
            ? {
                iniciarSesion: {
                    text: 'Ir al Login',
                    btnClass: 'btn-primary',
                    action: function () {
                        window.location.href = '/Admin/Usuarios/Login';
                    }
                }
            }
            : {
                cerrar: {
                    text: 'Entendido',
                    btnClass: 'btn-light'
                }
            };

        $.confirm({
            title: false,
            closeIcon: false,
            content: data.htmlBody ?? data.mensaje,
            columnClass: 'col-md-4 col-md-offset-4',
            buttons: botones
        });
    }
});