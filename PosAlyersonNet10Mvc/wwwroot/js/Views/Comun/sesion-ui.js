/**
 * Cierra la sesión del usuario actual vía POST al endpoint de cierre de sesión,
 * y redirige al navegador a la URL indicada por el servidor en la respuesta.
 */
function cerrarSesion() {
    $.ajax({
        url: '/Admin/Usuarios/CerrarSession',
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

// ── Overlay de carga global ───────────────────────────────────────────────────
(function () {
    const overlay = document.getElementById('overlayGlobal');

    // Mostrar al navegar a otra página
    document.addEventListener('click', function (e) {
        const link = e.target.closest('a');
        if (!link) return;

        const href = link.getAttribute('href');
        if (!href) return;

        // Ignorar: anclas, javascript:void, # , target="_blank", dropdown toggles
        if (href.startsWith('#') ||
            href.startsWith('javascript') ||
            link.target === '_blank' ||
            link.hasAttribute('data-bs-toggle') ||
            link.hasAttribute('data-bs-dismiss')) return;

        overlay.style.display = 'flex';
    });

    // Mostrar al enviar formularios de navegación
    document.addEventListener('submit', function (e) {
        const form = e.target;
        // Ignorar formularios AJAX (los que usan procesarGuardado)
        if (form.id && form.id.startsWith('FormMantenimiento')) return;
        overlay.style.display = 'flex';
    });

    // Ocultar cuando la página termina de cargar
    window.addEventListener('load', function () {
        overlay.style.display = 'none';
    });

    // Ocultar si el usuario regresa con el botón atrás del navegador
    window.addEventListener('pageshow', function () {
        overlay.style.display = 'none';
    });
})();
