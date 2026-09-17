$(document).ready(function () {
    $("input").attr("autocomplete", "off");
    inicializarPreviewLogo();

    $('#CobrarItbis').on('change', function () {
        $('#filaPorcentaje').toggle($(this).is(':checked'));
    });

    document.querySelectorAll('[data-mask-format]').forEach(function (el) {
        var formato = el.getAttribute('data-mask-format');
        Inputmask(formato).mask(el);
    });
});

var vistaSucursales;

function inicializarPreviewLogo() {
    $('#Logo').on('change', function () {
        const file = this.files[0];
        if (!file) return;
        const reader = new FileReader();
        reader.onload = function (e) {
            $('#previewLogo').attr('src', e.target.result);
        };
        reader.readAsDataURL(file);
    });
}

$(document).on('click', '#btnGuardar_sucursales', async function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    btnGuardar_sucursales.start();
    try {
        await procesarGuardado(
            '#FormMantenimiento-Sucursales',
            '/Admin/Sucursales/Mantenimiento/',
            vistaSucursales
        );
    } catch (e) {
    } finally {
        btnGuardar_sucursales.stop();
    }
});

$(document).on('click', '#btnCancelar_sucursales', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    vistaSucursales.close();
});