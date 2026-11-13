/**
 * Envía cualquier formulario al servidor.
 * @param {string} url - URL del controlador.
 * @param {jQuery} $form - Formulario jQuery.
 * @returns {Promise}
 */
function GuardarPost(url, $form) {
    return new Promise((resolve, reject) => {
        $form.ajaxSubmit({
            url: url,
            type: 'POST',
            dataType: 'JSON',
            success: (data) => resolve(data),
            error: (xhr, status, err) => reject({ xhr, status, err })
        });
    });
}


/**
 * Valida un formulario que usa tabs, incluyendo los campos de los tabs ocultos
 * (jQuery Validate los ignora por defecto). Si hay errores, activa el tab del
 * primer campo inválido para que el usuario lo vea.
 * @param {string} idForm - ID del formulario (con #).
 * @returns {boolean} - true si el formulario es válido.
 */
function validarFormularioConTabs(idForm) {
    const $form = $(idForm);

    $.validator.unobtrusive.parse($form);
    $form.data('validator').settings.ignore = [];

    const valido = $form.valid();

    if (!valido) {
        const $pane = $form.find('.input-validation-error').first().closest('.tab-pane');
        if ($pane.length) {
            const trigger = document.querySelector(`[data-bs-target="#${$pane.attr('id')}"]`);
            if (trigger) bootstrap.Tab.getOrCreateInstance(trigger).show();
        }
    }

    return valido;
}

/**
 * Valida y envía un formulario, manejando la UI de éxito/error.
 * @param {string} idForm - ID del formulario (con #).
 * @param {string} url - URL de destino.
 * @param {object} modal - Referencia a la ventana/modal para cerrar.
 */
async function procesarGuardado(idForm, url, modal) {

    const $form = $(idForm);

    // 1. Re-parsear y Validar
    $.validator.unobtrusive.parse($form);

    if (!$form.valid())
    {
        MensajeVentanaAdvertencia('Existen campos obligatorios, <br/> <strong>¡Por favor verifique!</strong>');
        return false;
        // Lanza error para que el .catch lo capture
        // throw new Error("Validación fallida"); 
    }

    // 2. Ejecutar Petición
    try {
        const resultado = await GuardarPost(url, $form);

        if (resultado.success) {
            mensajeOk(resultado.mensaje);
            if (modal) modal.close();
            return resultado; // Éxito total
        } else {
            MensajeVentanaAdvertencia(resultado.mensaje);
            throw new Error(resultado.mensaje); // Error controlado desde el servidor
        }
    } catch (err) {

        // Errores de red o excepciones
        if (err.status)
        {
            MensajeVentanaError(err)
        }

        throw err;
    }
}

/**
 * Envía una entidad (formulario) por POST vía ajaxSubmit y ejecuta un callback con la respuesta.
 * Si el servidor responde 401 o 403, muestra automáticamente un modal de error/sesión expirada
 * usando el htmlBody o mensaje que venga en la respuesta JSON.
 * @param {string} Url - URL del controlador destino.
 * @param {jQuery} Entidad - Formulario jQuery a enviar (vía ajaxSubmit).
 * @param {function} callback - Función que recibe la data de éxito del servidor.
 * @returns {Promise<void>}
 */
async function GuardadEntidad(Url, Entidad, callback) {
    try {
        const resultado = await Entidad.ajaxSubmit({
            dataType: 'JSON',
            type: 'POST',
            url: Url,
            cache: false,
            success: function (data) {
                callback(data);
            },
            error: function (xhr, resp, text) {

                if ([401, 403].includes(xhr.status)) {

                    const data = xhr.responseJSON;

                    if (!data) return;

                    const botones = xhr.status === 401
                        ? {
                            iniciarSesion: {
                                text: 'Ir al Login',
                                btnClass: 'btn-primary',
                                action: function () {
                                    window.location.href = '/Usuarios/Login';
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
            }            
        });

    } catch (error) {
        console.error('Error:', error);
    }
}

/**
 * Envía una petición DELETE al servidor (con el token antifalsificación) y ejecuta
 * un callback con la respuesta. Si ocurre un error de red, invoca el callback con
 * un mensaje genérico y muestra el error en pantalla.
 * @param {string} url - URL del endpoint DELETE.
 * @param {function} callback - Función que recibe la data de la respuesta (o el mensaje de error).
 */
function EliminarEntidad(url, callback) {
    try {
        $.ajax({
            url: url,
            type: 'DELETE',
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            success: function (data) {
                callback(data);
            },
            error: function () {
                callback('Ocurrió un error inesperado.');
            }
        });
    } catch (e) {
        MensajeVentanaError(e);
    }
    
}

/**
 * Igual que procesarGuardado, pero permite adjuntar archivos adicionales
 * (ej: imágenes de FilePond) al FormData antes de enviar.
 * @param {string} idForm - ID del formulario (con #).
 * @param {string} url - URL de destino.
 * @param {object} modal - Referencia al modal para cerrar.
 * @param {File[]} archivos - Archivos a adjuntar bajo el nombre "ImagenesNuevas".
 */
async function procesarGuardadoConImagenes(idForm, url, modal, archivos = [], extras = {}) {

    const $form = $(idForm);

    $.validator.unobtrusive.parse($form);
    if (!$form.valid()) {
        MensajeVentanaAdvertencia('Existen campos obligatorios, <br/> <strong>¡Por favor verifique!</strong>');
        return false;
    }

    const formData = new FormData($form[0]); // ← toma todos los campos normales del form

    archivos.forEach((archivo) => {
        formData.append('ImagenesNuevas', archivo, archivo.name);
    });

    Object.entries(extras).forEach(([clave, valor]) => {
        formData.delete(clave);
        if (valor !== null && valor !== undefined && valor !== '')   // estrictas: el índice 0 es válido
            formData.append(clave, valor);
    });

    try {
        const resultado = await new Promise((resolve, reject) => {
            $.ajax({
                url: url,
                type: 'POST',
                data: formData,
                processData: false, // ← necesario para que jQuery no intente serializar el FormData
                contentType: false, // ← deja que el navegador defina el boundary multipart correcto
                headers: {
                    'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
                },
                success: (data) => resolve(data),
                error: (xhr, status, err) => reject({ xhr, status, err })
            });
        });

        if (resultado.success) {
            mensajeOk(resultado.mensaje);
            if (modal) modal.close();
            return resultado;
        } else {
            MensajeVentanaAdvertencia(resultado.mensaje);
            throw new Error(resultado.mensaje);
        }
    } catch (err) {
        if (err.status) {
            MensajeVentanaError(err);
        }
        throw err;
    }
}