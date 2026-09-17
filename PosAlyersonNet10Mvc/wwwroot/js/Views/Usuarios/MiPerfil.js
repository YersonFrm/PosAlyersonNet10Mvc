$(document).ready(function () {
    document.querySelectorAll('[data-mask-format]').forEach(function (el) {
        var formato = el.getAttribute('data-mask-format');
        Inputmask(formato).mask(el);
    });
});

$(document).on('click', '#btnGuardar_miperfil', async function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();

    btnGuardar_miperfil.start();
    try {
        await procesarGuardado(
            '#FormMantenimiento-MiPerfil',
            '/Admin/Usuarios/MiPerfil/',
            vistaMiPerfil
        );
    } catch (e) {
    } finally {
        btnGuardar_miperfil.stop();
    }
});

var vistaMiPerfil;
async function abrirMiPerfil() {
    vistaMiPerfil = await abrirMantenimiento(
        '/Admin/Usuarios/MiPerfil/',
        '', // sin id, siempre trae el del usuario en sesión
        null, // sin dataTable que recargar
        'md'
    );
}

$(document).on('click', '#btnCancelar_miperfil', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    vistaMiPerfil.close();
});