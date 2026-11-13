/**
 * Cierra la sesión del usuario actual vía POST al endpoint de cierre de sesión,
 * y redirige al navegador a la URL indicada por el servidor en la respuesta.
 */
function cerrarSesion() {
    $.ajax({
        url: '/Usuarios/CerrarSession',
        method: 'POST',
        success: function (response) {
            if (response.redirectUrl) {
                window.location.href = response.redirectUrl;
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al cerrar sesión", error);
        }
    });
}

/**
 * Estado "cargando" de un botón de menú (estructura .menu-icon + .menu-text).
 * Guarda el icono y el texto originales la primera vez y los restaura tal cual,
 * por eso sirve para cualquier botón sin pasarle iconos ni textos fijos.
 *
 * @param {string|Element|jQuery} boton - Selector, elemento o jQuery del botón.
 * @param {boolean} cargando            - true: spinner y bloqueo; false: restaura.
 * @param {object}  [opciones]
 * @param {string}  [opciones.textoCargando='Cargando..'] - Texto mientras carga.
 * @param {string}  [opciones.textoFinal]                 - Texto al restaurar (ej: 'Volver a cerrar'). Por defecto, el original.
 */
function estadoBoton(boton, cargando, { textoCargando = 'Cargando..', textoFinal = null } = {}) {
    const $btn = $(boton);
    if (!$btn.length) return;

    const $texto = $btn.find('.menu-text');
    const $icono = $btn.find('.menu-icon');

    // El estado base se guarda UNA sola vez, antes del primer cambio
    if (!$btn.data('estadoBase')) {
        $btn.data('estadoBase', { texto: $texto.text(), icono: $icono.html() });
    }
    const base = $btn.data('estadoBase');

    // pointer-events: un <a> ignora la propiedad disabled y admitiría doble clic
    $btn.prop('disabled', cargando).css('pointer-events', cargando ? 'none' : '');

    if (cargando) {
        $texto.text(textoCargando);
        $icono.html('<span class="spinner-border spinner-border-sm"></span>');
    } else {
        $texto.text(textoFinal ?? base.texto);
        $icono.html(base.icono);
    }
}

// ── Overlay de carga global ───────────────────────────────────────────────────
(function () {
    const overlay = document.getElementById('overlayGlobal');

    // Mostrar al navegar a otra página
    document.addEventListener('click', function (e) {
        const link = e.target.closest('a');
        if (!link) return;

        const href = link.getAttribute('href');
        if (!href) return;

        if (href.startsWith('#') ||
            href.startsWith('javascript') ||
            link.target === '_blank' ||
            link.hasAttribute('data-bs-toggle') ||
            link.hasAttribute('data-bs-dismiss')) return;

        overlay.style.display = 'flex';
    });

    document.addEventListener('submit', function (e) {
        const form = e.target;
        if (form.id && form.id.startsWith('FormMantenimiento')) return;
        overlay.style.display = 'flex';
    });

    // ← Ahora SÍ hace algo real: oculta el overlay que nació visible
    window.addEventListener('load', function () {
        overlay.style.display = 'none';
    });

    window.addEventListener('pageshow', function () {
        overlay.style.display = 'none';
    });
})();