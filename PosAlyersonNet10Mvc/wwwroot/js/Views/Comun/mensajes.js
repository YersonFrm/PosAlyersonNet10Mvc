var Toast;
$(document).ready(function () {
    $.ajaxSetup({
        headers: {
            'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
        }
    });

    Toast = Swal.mixin({
        toast: true,
        position: "top-end",
        showConfirmButton: false,
        timer: 3000,
        timerProgressBar: true,
        didOpen: (toast) => {
            toast.onmouseenter = Swal.stopTimer;
            toast.onmouseleave = Swal.resumeTimer;
        }
    });
})

toastr.options = {
    "closeButton": true,
    "debug": false,
    "newestOnTop": false,
    "progressBar": true,
    "positionClass": "toast-top-right",
    "preventDuplicates": false,
    "onclick": null,
    "showDuration": "300",
    "hideDuration": "1000",
    "timeOut": "2000",
    "extendedTimeOut": "1000",
    "showEasing": "swing",
    "hideEasing": "linear",
    "showMethod": "fadeIn",
    "hideMethod": "fadeOut"
}


//TOASTR
/**
 * Muestra un toast de éxito (verde) con el mensaje indicado.
 * @param {string} mensaje - Texto a mostrar en el toast.
 */
function mensajeOk(mensaje) { Command: toastr["success"](mensaje) }

/**
 * Muestra un toast de error (rojo) con el mensaje indicado.
 * @param {string} mensaje - Texto a mostrar en el toast.
 */
function mensajeError(mensaje) { Command: toastr["error"](mensaje) }

/**
 * Muestra un toast de advertencia (amarillo) con el mensaje indicado.
 * @param {string} mensaje - Texto a mostrar en el toast.
 */
function mensajeAdvertencia(mensaje) { Command: toastr["warning"](mensaje) }


//JQUERY-CONFIRM
/**
 * Muestra un modal de éxito (jQuery-Confirm, tipo verde) con un botón "Aceptar".
 * @param {string} mensaje - Contenido HTML/texto del modal.
 * @returns {Promise<void>} - Se resuelve cuando el usuario hace clic en Aceptar.
 */
function MensajeVentanaOk(mensaje) {
    return new Promise((resolve) => {
        $.confirm({
            title: 'Éxito',
            content: mensaje,
            type: 'green',
            typeAnimated: true,
            icon: 'ti ti-circle-check',
            buttons: {
                Aceptar: {
                    btnClass: 'btn-green',
                    action: function () {
                        resolve();
                    }
                }
            }
        });
    });
}

/**
 * Muestra un modal de error (jQuery-Confirm, tipo rojo) con un botón "Aceptar".
 * El mensaje se acondiciona (convierte a lista) antes de mostrarse.
 * @param {string|string[]} mensaje - Mensaje o lista de mensajes de error.
 * @returns {Promise<void>} - Se resuelve cuando el usuario hace clic en Aceptar.
 */
function MensajeVentanaError(mensaje) {

    mensaje = AcondiocionarMensaje(mensaje);

    return new Promise((resolve) => {
        $.confirm({
            title: 'Error',
            content: mensaje,
            type: 'red',
            typeAnimated: true,
            icon: 'ti ti-circle-x',
            buttons: {
                Aceptar: {
                    btnClass: 'btn-red',
                    action: function () {
                        resolve();
                    }
                }
            }
        });
    });
}

/**
 * Muestra un modal de advertencia (jQuery-Confirm, tipo naranja) con un botón "Aceptar".
 * El mensaje se acondiciona (convierte a lista) antes de mostrarse.
 * @param {string|string[]} mensaje - Mensaje o lista de mensajes de advertencia.
 * @returns {Promise<void>} - Se resuelve cuando el usuario hace clic en Aceptar.
 */
function MensajeVentanaAdvertencia(mensaje) {

    mensaje = AcondiocionarMensaje(mensaje);

    return new Promise((resolve) => {
        $.confirm({
            title: 'Advertencia',
            content: mensaje,
            type: 'orange',
            typeAnimated: true,
            icon: 'ti ti-alert-triangle',
            buttons: {
                Aceptar: {
                    btnClass: 'btn-orange',
                    action: function () {
                        resolve();
                    }
                }
            }
        });
    });
}

/**
 * Muestra un modal de confirmación de eliminación con botones "Confirmar"/"Cancelar".
 * @returns {Promise<boolean>} - true si el usuario confirma, false si cancela.
 */
function MensajeEliminar() {
    return new Promise((resolve) => {
        $.confirm({
            title: 'Eliminar',
            content: 'Esta seguro que desea realizar esta operación ?',
            type: 'red',
            typeAnimated: true,
            icon: 'ti ti-trash',
            buttons: {
                Si: {
                    text: 'Confirmar',
                    btnClass: 'btn-red',
                    action: function () {
                        resolve(true);
                    }
                },
                Cancelar: {
                    btnClass: 'btn-default',
                    action: function () {
                        resolve(false);
                    }
                }
            }
        });
    });
}

/**
 * Muestra un modal de confirmación de desactivación/anulación con botones "Confirmar"/"Cancelar".
 * @returns {Promise<boolean>} - true si el usuario confirma, false si cancela.
 */
function MensajeDesactivar() {
    return new Promise((resolve) => {
        $.confirm({
            title: 'Desactivar/Anular',
            content: '<strong> Esta seguro que desea realizar esta operación ? </strong>',
            type: 'red',
            typeAnimated: true,
            icon: 'ti ti-trash',
            buttons: {
                Si: {
                    text: 'Confirmar',
                    btnClass: 'btn-red',
                    action: function () {
                        resolve(true);
                    }
                },
                Cancelar: {
                    btnClass: 'btn-default',
                    action: function () {
                        resolve(false);
                    }
                }
            }
        });
    });
}

/**
 * Muestra un modal de pregunta genérico con título y mensaje personalizados,
 * con botones "Confirmar"/"Cancelar".
 * @param {string} titulo - Título del modal.
 * @param {string} mensaje - Mensaje/pregunta a mostrar (se envuelve en <strong>).
 * @returns {Promise<boolean>} - true si el usuario confirma, false si cancela.
 */
function MensajePregunta(titulo, mensaje) {
    return new Promise((resolve) => {
        $.confirm({
            title: titulo,
            content: `<strong> ${mensaje} </strong>`,
            type: 'orange',
            typeAnimated: true,
            icon: 'ti ti-help-octagon',
            buttons: {
                Si: {
                    text: 'Confirmar',
                    btnClass: 'btn-blue',
                    action: function () {
                        resolve(true);
                    }
                },
                Cancelar: {
                    text: 'Cancelar',
                    btnClass: 'btn-red',
                    action: function () {
                        resolve(false);
                    }
                }
            }
        });
    });
}

/**
 * Convierte un mensaje (string con saltos de línea, o array de strings) en una
 * lista HTML ordenada (<ol>), lista para insertarse como contenido de un modal.
 * @param {string|string[]} mensaje - Mensaje a acondicionar. Si es string, se
 * separa por saltos de línea ('\n') y se descartan las líneas vacías.
 * @returns {string} - HTML de la lista ordenada resultante.
 */
function AcondiocionarMensaje(mensaje) {

    let lista = typeof mensaje === 'string'
        ? mensaje.split('\n').filter(e => e.trim() !== '')
        : mensaje;

    let html = '<ol style="text-align:left; margin:0; padding-left:20px;">';
    lista.forEach(e => {
        html += `<li>${e.trim()}</li>`;
    });
    html += '</ol>';

    return html;
}
