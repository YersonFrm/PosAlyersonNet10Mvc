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