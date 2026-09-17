$(document).ready(function () {
    $("input").attr("autocomplete", "off");

    document.querySelectorAll('[data-mask-format]').forEach(function (el) {
        var formato = el.getAttribute('data-mask-format');
        Inputmask(formato).mask(el);
    });

})

$(document).on("click", "#btnGuardar_proveedores", function (e) {
    e.preventDefault()
    e.stopImmediatePropagation();

    window['btnGuardar_proveedores'].start();
    GuardarProveedor()
        .then(() => {
            window['btnGuardar_proveedores'].stop();
        })
        .catch((error) => {
            window['btnGuardar_proveedores'].stop();
        });
})


$(document).on("click", "#btnCancelar_proveedores", function (e) {
    e.preventDefault()
    e.stopImmediatePropagation();
    vistaProveedores.close();
})

async function GuardarProveedor() {
    //ESTO SIRVE PARA VALIDAR LOS CAMPOS OBLIGATORIOS
    $.validator.unobtrusive.parse($('#FormMantenimiento-Proveedores'));

    //ESTO SIRVE EN COJUNTO CON $.validator.unobtrusive.parse PARA VALIDAR EL FORMULARIO
    var frmVlalidation = $('#FormMantenimiento-Proveedores').valid();

    var url = '/Proveedores/Mantenimiento/';
    var vistaConsultaBanco;
    if (frmVlalidation) {
        var form_Entidad = $('#FormMantenimiento-Proveedores');
        const resultado = await new Promise((resolve, reject) => {
            GuardadEntidad(url, form_Entidad, function (resultado) {
                if (resultado.success) {
                    mensajeOk(resultado.mensaje);
                    vistaProveedores.close();
                    resolve();
                }
                else {
                    MensajeVentanaAdvertencia(resultado.mensaje);
                    reject();
                }
            });
        });
    }
    else {
        MensajeVentanaAdvertencia('Existen algunos que son obligatorios llenar, <br/> <strong> porfavor Verifique! </strong>');
        reject();
    }
}




