(function () {
    $(document).ready(function () {
        $("input").attr("autocomplete", "off");
        sincronizarTodosLasFilas();
    });

    // ══════════════════════════════════════════════════════════════════════════
    // BUSCADOR SIMPLE — solo oculta/muestra filas con CSS, no toca el DOM
    // ══════════════════════════════════════════════════════════════════════════
    $(document).on('input', '#buscadorModulos', function () {
        const termino = $(this).val().toLowerCase().trim();
        let visibles = 0;

        $('.fila-modulo').each(function () {
            const nombre = $(this).data('nombre') || '';
            const area = $(this).data('area') || '';

            const coincide = !termino || nombre.includes(termino) || area.includes(termino);

            $(this).toggle(coincide);
            if (coincide) visibles++;
        });

        $('#sinResultadosModulos').toggle(visibles === 0);
    });

    // ══════════════════════════════════════════════════════════════════════════
    // MARCAR TODOS POR FILA
    // ══════════════════════════════════════════════════════════════════════════
    $(document).on('change', '#tbl-Modulos .chkTodos', function () {
        const fila = $(this).data('fila');
        const checked = $(this).is(':checked');

        $(`#tbl-Modulos input[name^="Modulos[${fila}].Permisos."]`).prop('checked', checked);
    });

    // ══════════════════════════════════════════════════════════════════════════
    // SINCRONIZAR "TODOS" AL CAMBIAR UN PERMISO INDIVIDUAL
    // ══════════════════════════════════════════════════════════════════════════
    $(document).on('change', '#tbl-Modulos input[name*=".Permisos."]', function () {
        const nameAttr = $(this).attr('name');
        const match = nameAttr.match(/Modulos\[(\d+)\]/);
        if (!match) return;

        sincronizarChkTodosDeFila(match[1]);
    });

    function sincronizarChkTodosDeFila(fila) {
        const total = $(`#tbl-Modulos input[name^="Modulos[${fila}].Permisos."]`).length;
        const marcados = $(`#tbl-Modulos input[name^="Modulos[${fila}].Permisos."]:checked`).length;
        $(`.chkTodos[data-fila="${fila}"]`).prop('checked', total === marcados && total > 0);
    }

    function sincronizarTodosLasFilas() {
        $('.chkTodos').each(function () {
            sincronizarChkTodosDeFila($(this).data('fila'));
        });
    }

    // ══════════════════════════════════════════════════════════════════════════
    // GUARDAR / CANCELAR
    // ══════════════════════════════════════════════════════════════════════════
    $(document).on("click", "#btnGuardar_roles", function (e) {
        e.preventDefault();
        e.stopImmediatePropagation();

        window['btnGuardar_roles'].start();
        Guardarroles()
            .then(() => window['btnGuardar_roles'].stop())
            .catch(() => window['btnGuardar_roles'].stop());
    });

    $(document).on("click", "#btnCancelar_roles", function (e) {
        e.preventDefault();
        e.stopImmediatePropagation();
        vistaRoles.close();
    });

    async function Guardarroles() {
        $.validator.unobtrusive.parse($('#FormMantenimiento-Roles'));
        var frmValidation = $('#FormMantenimiento-Roles').valid();

        var url = '/Admin/Roles/Mantenimiento/';
        if (frmValidation) {
            var form_Entidad = $('#FormMantenimiento-Roles');
            await new Promise((resolve, reject) => {
                GuardadEntidad(url, form_Entidad, function (resultado) {
                    if (resultado.success) {
                        mensajeOk(resultado.mensaje);
                        vistaRoles.close();
                        resolve();
                    } else {
                        MensajeVentanaAdvertencia(resultado.mensaje);
                        reject();
                    }
                });
            });
        } else {
            MensajeVentanaAdvertencia('Existen algunos campos obligatorios, <br/><strong>por favor verifique!</strong>');
            throw new Error('Validación fallida');
        }
    }
})();