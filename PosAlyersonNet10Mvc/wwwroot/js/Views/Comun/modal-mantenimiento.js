// ── Modal genérico de mantenimiento ───────────────────────────────────────────
/**
 * @param {string} url - Endpoint del mantenimiento (ej: '/Ventas/Cajas/Mantenimiento/')
 * @param {string|Guid} id - Id del registro (Guid.Empty o '' para crear nuevo)
 * @param {object} dataTable - Instancia del DataTable a recargar al cerrar
 * @param {function} [onCloseCallback] - Callback opcional adicional al cerrar
 * @returns {Promise<any>} - La instancia de $.confirm
 */
async function abrirMantenimiento(url, extraData = {}, dataTable, size = 'md', onCloseCallback) {
    let vista;

    const config = size === 'sm' ? CONFIG_VENTAJQUERYCONFIRM_SM
                : size === 'lg' ? CONFIG_VENTAJQUERYCONFIRM_LG
            : CONFIG_VENTAJQUERYCONFIRM_MD;

    await new Promise((resolve) => {
        vista = $.confirm({
            title: '',
            ...config,
            content: function () {
                var self = this;
                return $.ajax({
                    url: url,
                    method: 'GET',
                    data: extraData
                }).done(function (response) {
                    $('.jconfirm-buttons').hide();
                    self.setContent(response);
                    resolve();
                }).fail(function (xhr) {
                    let mensaje = "Ocurrió un error inesperado.";
                    try {
                        const json = JSON.parse(xhr.responseText);
                        if (json.mensaje) mensaje = json.mensaje;
                    } catch (e) { }
                    self.setContent(`
                        <div class="alert alert-danger">
                            <i class="ti ti-alert-circle me-2"></i>${mensaje}
                        </div>`);
                    resolve();
                });
            },
            buttons: {},
            onClose: function () {
                if (dataTable) dataTable.ajax.reload();
                if (typeof onCloseCallback === 'function') onCloseCallback();
            }
        });
    });

    return vista;
}
