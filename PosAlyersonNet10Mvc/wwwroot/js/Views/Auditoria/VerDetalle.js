$(document).ready(function () {
    renderizarDiff();
});

function renderizarDiff() {
    // ← Ya son objetos reales, no strings — sin parsing necesario
    const antes = valoresAntesData;
    const despues = valoresDespuesData;

    const $contenedor = $('#contenedorDiff');

    // ── Caso: Creación (solo "después") ─────────────────────────────────────
    if (!antes && despues) {
        $contenedor.append(`
            <p class="text-muted fw-semibold mb-2">
                <i class="ti ti-plus-circle me-1 text-success"></i>Datos del registro creado
            </p>
        `);
        renderizarTablaSimple(despues, 'success');
        return;
    }

    // ── Caso: Eliminación (solo "antes") ─────────────────────────────────────
    if (antes && !despues) {
        $contenedor.append(`
            <p class="text-muted fw-semibold mb-2">
                <i class="ti ti-trash me-1 text-danger"></i>Datos del registro eliminado
            </p>
        `);
        renderizarTablaSimple(antes, 'danger');
        return;
    }

    // ── Caso: Edición (diff completo) ────────────────────────────────────────
    if (antes && despues) {
        const todasLasClaves = [...new Set([...Object.keys(antes), ...Object.keys(despues)])];
        const cambios = todasLasClaves.filter(k => JSON.stringify(antes[k]) !== JSON.stringify(despues[k]));
        const sinCambios = todasLasClaves.filter(k => !cambios.includes(k));

        // ← Si TODOS los campos son idénticos, es sospechoso: probablemente el backend
        //    no capturó el valor "antes" real (ver nota técnica abajo)
        if (cambios.length === 0) {
            $contenedor.append(`
            <div class="alert alert-warning">
                <i class="ti ti-alert-triangle me-1"></i>
                <strong>No se pudo determinar qué cambió.</strong>
                <br>
                <small class="text-muted">
                    Esto puede ocurrir cuando el sistema no captura los valores originales
                    antes de la edición. Se muestran los valores actuales guardados.
                </small>
            </div>
        `);

            renderizarTablaSimple(despues, 'secondary');
            return;
        }

        $contenedor.append(`
        <p class="text-muted fw-semibold mb-2">
            <i class="ti ti-arrows-diff me-1 text-warning"></i>
            Campos modificados (${cambios.length})
        </p>
    `);

        const $tabla = $(`
        <table class="table table-sm table-bordered mb-3">
            <thead class="table-light">
                <tr>
                    <th>Campo</th>
                    <th class="text-danger">Antes</th>
                    <th class="text-success">Después</th>
                </tr>
            </thead>
            <tbody></tbody>
        </table>
    `);

        const $tbody = $tabla.find('tbody');

        cambios.forEach(campo => {
            $tbody.append(`
            <tr>
                <td class="fw-semibold">${campo}</td>
                <td class="text-danger" style="background:#fff5f5;">${formatearValor(antes[campo])}</td>
                <td class="text-success" style="background:#f5fff5;">${formatearValor(despues[campo])}</td>
            </tr>
        `);
        });

        $contenedor.append($tabla);

        // ── Campos sin cambios, colapsados ───────────────────────────────────
        if (sinCambios.length > 0) {
            $contenedor.append(`
            <p class="text-muted small mb-2" style="cursor:pointer;" id="toggleSinCambios">
                <i class="ti ti-chevron-right" id="iconoToggle"></i>
                Ver ${sinCambios.length} campo(s) sin cambios
            </p>
            <div id="tablaSinCambios" style="display:none;"></div>
        `);

            const $tablaSC = $(`
            <table class="table table-sm table-bordered mb-0">
                <tbody></tbody>
            </table>
        `);
            const $tbodySC = $tablaSC.find('tbody');

            sinCambios.forEach(campo => {
                $tbodySC.append(`
                <tr>
                    <td class="fw-semibold text-muted" style="width:30%;">${campo}</td>
                    <td class="text-muted">${formatearValor(despues[campo])}</td>
                </tr>
            `);
            });

            $('#tablaSinCambios').append($tablaSC);

            $(document).on('click', '#toggleSinCambios', function () {
                $('#tablaSinCambios').slideToggle(150);
                $('#iconoToggle').toggleClass('ti-chevron-right ti-chevron-down');
            });
        }
    }
}




function renderizarTablaSimple(datos, color) {
    const $tabla = $(`
        <table class="table table-sm table-bordered mb-0">
            <tbody></tbody>
        </table>
    `);
    const $tbody = $tabla.find('tbody');

    Object.keys(datos).forEach(campo => {
        $tbody.append(`
            <tr>
                <td class="fw-semibold" style="width:30%;">${campo}</td>
                <td class="text-${color}">${formatearValor(datos[campo])}</td>
            </tr>
        `);
    });

    $('#contenedorDiff').append($tabla);
}

function formatearValor(valor) {
    if (valor === null || valor === undefined) return '<span class="text-muted fst-italic">null</span>';
    if (valor === '') return '<span class="text-muted fst-italic">(vacío)</span>';
    if (typeof valor === 'boolean') return valor ? '✅ true' : '❌ false';
    return String(valor);
}

$(document).on('click', '#btnCerrar_auditoria', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    vistaAuditoria.close();
});