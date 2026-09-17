$(document).ready(function () {

    $("input").attr("autocomplete", "off");

    document.querySelectorAll('[data-mask-format]').forEach(function (el) {
        var formato = el.getAttribute('data-mask-format');
        Inputmask(formato).mask(el);
    });

})

$(document).on("click", "#btnGuardar_clientes", function (e) {
    e.preventDefault()
    e.stopImmediatePropagation();

    window['btnGuardar_clientes'].start();
    Guardar()
        .then(() => {
            window['btnGuardar_clientes'].stop();
        })
        .catch((error) => {
            window['btnGuardar_clientes'].stop();
        });
})


$(document).on("click", "#btnCancelar_clientes", function (e) {
    e.preventDefault()
    e.stopImmediatePropagation();
    vistaClientes.close();
})

async function Guardar() {
    btnGuardar_clientes.start();
    try {
        await procesarGuardado(
            '#FormMantenimiento-Clientes', //ID DEL FORMULARIO
            '/Clientes/Mantenimiento/',    // URL DEL CONTROLADOR
            vistaClientes                  // OBJETO DE LA VISTA ACTUAL, SE USA PARA CERRARLA DESDE LA FUNCION GuardarEntidad(
        );
        // Si llega aquí, todo salió bien
    } catch (error) {
        // El error ya fue notificado en la función procesarGuardado, 
        // aquí solo detenemos procesos de UI si es necesario.
    } finally {
        btnGuardar_clientes.stop();
    }   
}




