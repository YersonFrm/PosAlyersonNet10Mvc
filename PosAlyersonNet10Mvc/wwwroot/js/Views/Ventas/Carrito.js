// ═══════════════════════════════════════════════════════════════════════════
// CARRITO DE VENTAS — componente Alpine.js (x-data="carrito()")
// Debe cargarse ANTES de que Alpine inicialice el DOM.
// ═══════════════════════════════════════════════════════════════════════════

var vistaClientes; // ← global: la usa Clientes/Mantenimiento.js para cerrar el modal

function carrito() {
    return {
        // ── Estado ────────────────────────────────────────────────────────────
        busqueda: '',
        resultados: [],
        busquedaCliente: '',
        referenciaTransferencia: '',
        resultadosCliente: [],
        clienteBuscado: false,
        cliente: null,
        categoriaActiva: null,
        items: [],
        subtotal: 0,
        descuentoGlobal: 0,
        impuestos: 0,
        total: 0,
        metodoPago: 'Efectivo',
        montoEfectivo: 0,
        montoTarjeta: 0,
        cambio: 0,
        procesando: false,
        errorMensaje: '',
        ventaExitosa: false,
        folioGenerado: '',
        cambioFinal: 0,
        ncf: '',
        totalDescuentoProductos: 0,
        totalItbis: 0,
        cotizacionOrigenId: null, // ← antes: "CotizacionId: this.cotizacionOrigenId ?? null" (ahí `this` no era el componente)
        metodos: [
            { valor: 'Efectivo', label: '💵 Efectivo' },
            { valor: 'Tarjeta', label: '💳 Tarjeta' },
            { valor: 'Transferencia', label: '🏦 Transferencia' },
            { valor: 'Mixto', label: '🔀 Mixto' },
            { valor: 'Credito', label: '📋 Crédito' },
        ],

        // ── Init ──────────────────────────────────────────────────────────────
        init() {
            document.addEventListener('click', (e) => {
                // Cerrar resultados de productos
                if (!e.target.closest('.busqueda-productos')) {
                    this.resultados = [];
                }
                // Cerrar resultados de clientes
                if (!e.target.closest('.busqueda-clientes')) {
                    this.resultadosCliente = [];
                }
            });
        },

        // ── Búsqueda de productos ─────────────────────────────────────────────
        async buscarProducto() {
            this.categoriaActiva = null;
            if (this.busqueda.length < 2) { this.resultados = []; return; }

            const res = await fetch(`Ventas/BuscarProductosVentas?param=${encodeURIComponent(this.busqueda)}`);
            const productos = await res.json();

            if (productos.length === 1 && productos[0].codigoBarras === this.busqueda) {
                this.agregarProducto(productos[0]);
                this.busqueda = '';
                this.resultados = [];
                return;
            }
            this.resultados = productos;
        },

        async buscarProductoPorCodigo() {
            if (!this.busqueda) return;
            const res = await fetch(`Ventas/BuscarProductosVentas?param=${encodeURIComponent(this.busqueda)}`);
            const productos = await res.json();
            if (productos.length === 1 && productos[0].codigoBarras?.toLowerCase() === this.busqueda.toLowerCase()) {
                this.agregarProducto(productos[0]);
                this.busqueda = '';
                this.resultados = [];
            } else {
                this.resultados = productos;
            }
        },

        async filtrarCategoria(categoriaId) {
            this.categoriaActiva = categoriaId;
            this.busqueda = '';
            const res = await fetch(`Ventas/BuscarProductosVentas?categoriaId=${categoriaId}`);
            this.resultados = await res.json();
        },

        // ── Búsqueda de cliente ───────────────────────────────────────────────
        async buscarCliente() {
            this.clienteBuscado = false;
            if (this.busquedaCliente.length < 2) { this.resultadosCliente = []; return; }
            const res = await fetch(`Ventas/BuscarCliente?param=${encodeURIComponent(this.busquedaCliente)}`);
            this.resultadosCliente = await res.json();
            this.clienteBuscado = true;
        },

        seleccionarCliente(c) {
            this.cliente = c;
            this.busquedaCliente = '';
            this.resultadosCliente = [];
        },

        quitarCliente() {
            this.cliente = null;
            if (this.metodoPago === 'Credito')
                this.metodoPago = 'Efectivo';
        },

        // ── Carrito ───────────────────────────────────────────────────────────
        agregarProducto(p) {
            this.resultados = [];
            this.resultadosCliente = [];
            this.busqueda = '';

            const existe = this.items.find(i => i.productoId === p.id);
            if (existe) {
                if (existe.cantidad < p.stockActual) {
                    existe.cantidad++;
                    this.recalcularItem(this.items.indexOf(existe));
                    this.flashItem(p.id);
                }
                return;
            }

            this.items.push({
                productoSucursalId: p.productoSucursalId,
                productoId: p.productoId,
                nombre: p.nombre,
                precioUnitario: p.precioVenta,
                precioOriginal: p.precioOriginal ?? p.precioVenta,
                tieneDescuento: p.tieneDescuento,
                porcentajeDescuento: p.porcentajeDescuento,
                stockActual: p.stockActual,
                cantidad: 1,
                descuentoLinea: p.tieneDescuento ? (p.precioOriginal - p.precioVenta) : 0,
                subtotal: p.precioVenta, // ← precio original
                itbis: p.itbis,          // ← porcentaje
                montoItbis: p.montoItbis // ← monto calculado
            });

            this.calcularTotales();
            this.flashItem(p.id);
        },

        // ── Cargar cotización aceptada en el carrito ──────────────────────────
        async cargarCotizacion(cotizacionId) {

            if (this.items.length > 0) {
                const confirmado = await MensajePregunta(
                    '¿Reemplazar carrito actual?',
                    'Ya tienes productos en el carrito. Cargar la cotización reemplazará todo lo que tengas agregado.'
                );
                if (!confirmado) return;
            }

            const data = await $.get(`Cotizaciones/ObtenerItemsParaVenta/${cotizacionId}`);

            if (!data.items.length) {
                MensajeVentanaAdvertencia('Esta cotización no tiene productos.');
                return;
            }

            this.items = data.items.map(i => ({
                productoSucursalId: i.productoSucursalId,
                productoId: i.productoId,
                nombre: i.nombre,
                precioUnitario: i.precioUnitario,
                precioOriginal: i.precioOriginal,
                tieneDescuento: false,
                porcentajeDescuento: null,
                stockActual: i.stockActual ?? null, // ← null = sin tope en cliente; ProcesarVenta valida el stock real
                cantidad: i.cantidad,
                descuentoLinea: 0,
                subtotal: i.precioUnitario,
                itbis: i.itbis,
                montoItbis: i.montoItbis
            }));

            // ← Asignar el cliente completo, igual que hace seleccionarCliente()
            if (data.clientejs) {
                this.cliente = data.clientejs;
            }

            this.cotizacionOrigenId = cotizacionId;

            this.calcularTotales();
            $('#modalCargarCotizacion').modal('hide');
            mensajeOk('Cotización cargada al carrito.');
        },

        // Resalta el item recién agregado por 1 segundo
        flashItem(productoId) {
            this.$nextTick(() => {
                const fila = document.querySelector(`[data-producto="${productoId}"]`);
                if (fila) {
                    fila.classList.add('table-success');
                    setTimeout(() => fila.classList.remove('table-success'), 1000);
                }
            });
        },

        // Tope de stock de una línea. null (items de cotización) = sin tope en el cliente.
        topeStock(item) {
            return item.stockActual ?? Number.MAX_SAFE_INTEGER;
        },

        incrementar(index) {
            const item = this.items[index];
            if (item.cantidad < this.topeStock(item)) {
                item.cantidad++;
                this.recalcularItem(index);
            }
        },

        decrementar(index) {
            const item = this.items[index];
            if (item.cantidad > 1) {
                item.cantidad--;
                this.recalcularItem(index);
            }
        },

        recalcularItem(index) {
            const item = this.items[index];
            item.cantidad = Math.max(1, Math.min(item.cantidad, this.topeStock(item)));

            const descuentoUnitario = item.tieneDescuento
                ? (item.precioOriginal - item.precioUnitario)
                : 0;

            item.descuentoLinea = descuentoUnitario * item.cantidad;
            item.subtotal = item.precioOriginal * item.cantidad;

            // ITBIS sobre precio con descuento × cantidad
            const precioConDescuento = item.precioUnitario * item.cantidad;
            item.montoItbis = precioConDescuento * (item.itbis / 100);

            this.calcularTotales();
        },

        eliminarItem(index) {
            this.items.splice(index, 1);
            // ← Sin productos ya no hay nada que facturar de la cotización
            if (!this.items.length) this.cotizacionOrigenId = null;
            this.calcularTotales();
        },

        limpiarCarrito() {
            this.items = [];
            this.descuentoGlobal = 0;
            this.cliente = null;
            this.cotizacionOrigenId = null; // ← sin esto la siguiente venta arrastra la cotización ya convertida
            this.calcularTotales();
        },

        // ── Totales ───────────────────────────────────────────────────────────
        calcularTotales() {
            // Subtotal SIN descuento — para mostrar el precio original
            this.subtotal = this.items.reduce(
                (acc, i) => acc + (i.precioOriginal * i.cantidad), 0
            );

            // Descuento acumulado por productos
            this.totalDescuentoProductos = this.items.reduce(
                (acc, i) => acc + i.descuentoLinea, 0
            );

            // Total ITBIS acumulado
            this.totalItbis = this.items.reduce(
                (acc, i) => acc + i.montoItbis, 0
            );

            // Total = subtotal original - descuento productos - descuento global
            this.total = Math.max(0, this.subtotal - this.totalDescuentoProductos - this.descuentoGlobal);
            this.calcularCambio();
        },

        calcularCambio() {
            // ← Limpiar montos al cambiar método
            if (this.metodoPago === 'Efectivo') {
                this.montoTarjeta = 0;
                this.referenciaTransferencia = '';
            } else if (this.metodoPago === 'Tarjeta') {
                this.montoEfectivo = 0;
                this.montoTarjeta = this.total;
                this.referenciaTransferencia = '';
            } else if (this.metodoPago === 'Transferencia') {
                this.montoEfectivo = 0;
                this.montoTarjeta = 0;
            } else if (this.metodoPago === 'Credito') {
                this.montoEfectivo = 0;
                this.montoTarjeta = 0;
                this.referenciaTransferencia = '';
            } else if (this.metodoPago === 'Mixto') {
                this.referenciaTransferencia = '';
            }

            // Calcular cambio
            if (this.metodoPago === 'Efectivo')
                this.cambio = Math.max(0, this.montoEfectivo - this.total);
            else if (this.metodoPago === 'Mixto')
                this.cambio = Math.max(0, (this.montoEfectivo + this.montoTarjeta) - this.total);
            else
                this.cambio = 0;
        },

        // ── Validación ────────────────────────────────────────────────────────
        puededobrar() {
            if (this.items.length === 0) return false;
            if (this.total <= 0) return false;
            if (this.metodoPago === 'Credito' && !this.cliente) return false;
            if (this.metodoPago === 'Credito' && this.cliente &&
                this.total > this.cliente.creditoDisponible) return false;
            if (this.metodoPago === 'Efectivo' && this.montoEfectivo < this.total) return false;
            if (this.metodoPago === 'Mixto' &&
                (this.montoEfectivo + this.montoTarjeta) < this.total) return false;
            if (this.metodoPago === 'Transferencia' && !this.referenciaTransferencia.trim()) return false;
            return true;
        },

        puedecocbrar() { return this.puededobrar(); },
        puedecoobrar() { return this.puededobrar(); },
        puedecocobrar() { return this.puededobrar(); },
        puedecobrar() { return this.puededobrar(); },

        // ── Procesar venta ────────────────────────────────────────────────────
        async procesarVenta() {
            this.errorMensaje = '';
            this.procesando = true;
            const payload = {
                clienteId: this.cliente?.id ?? null,
                items: this.items.map(i => ({
                    ProductoSucursalId: i.productoSucursalId,
                    ProductoId: i.productoId,
                    Nombre: i.nombre,
                    PrecioUnitario: i.precioUnitario,
                    Cantidad: i.cantidad,
                    DescuentoLinea: i.descuentoLinea,
                    Itbis: i.itbis,
                    MontoItbis: i.montoItbis,
                    Subtotal: i.subtotal
                })),
                Subtotal: this.subtotal,
                DescuentoGlobal: this.descuentoGlobal,
                Total: this.total,
                MetodoPago: this.metodoPago,
                MontoEfectivo: this.montoEfectivo,
                MontoTarjeta: this.montoTarjeta,
                ReferenciaTransferencia: this.referenciaTransferencia,
                NCF: this.ncf,
                DescuentoProductos: this.totalDescuentoProductos,
                Impuestos: this.totalItbis, // ← antes "Impuestos" estaba duplicado (this.impuestos); el último ya ganaba
                CotizacionId: this.cotizacionOrigenId ?? null
            };

            try {
                const res = await fetch('Ventas/ProcesarVenta', {
                    method: 'POST',
                    headers:
                    {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
                    },
                    body: JSON.stringify(payload)
                });

                const data = await res.json();
                if (data.success) {
                    // ← antes: data.cambio (siempre undefined → el cambio nunca se mostraba)
                    const cambio = data.data.cambio > 0
                        ? `<div class="alert alert-success py-2 mt-2">
                               💵 Cambio: <strong>${this.formatear(data.data.cambio)}</strong>
                           </div>`
                        : '';

                    $.confirm({
                        title: false,
                        closeIcon: false,
                        backgroundDismiss: false,
                        typeAnimated: true,
                        columnClass: 'col-md-5 col-md-offset-5',
                        content: `<div class="text-center py-2">
                                    <div style="font-size:4rem; line-height:1;">✅</div>
                                    <h4 class="mt-3 mb-1 fw-bold text-success">¡Venta Completada!</h4>
                                    <hr class="my-3">
                                    <div class="d-flex justify-content-between align-items-center px-3 mb-2">
                                        <span class="text-muted">Folio</span>
                                        <span class="badge bg-dark fs-6">${data.data.folio}</span>
                                    </div>
                                    <div class="d-flex justify-content-between align-items-center px-3 mb-2">
                                        <span class="text-muted">Total cobrado</span>
                                        <span class="fw-bold text-success fs-6">${this.formatear(data.data.total ?? payload.Total)}</span>
                                    </div>
                                    ${cambio}
                                </div>`,
                        buttons: {
                            nuevaVenta: {
                                text: '🛒 Nueva Venta',
                                btnClass: 'btn-success',
                                action: () => {
                                    this.limpiarCarrito();
                                    this.metodoPago = 'Efectivo';
                                    this.montoEfectivo = 0;
                                    this.montoTarjeta = 0;
                                    this.cambio = 0;
                                    this.ncf = '';
                                    this.errorMensaje = '';
                                }
                            },
                            verFactura: {
                                text: '📄 Ver Factura',
                                btnClass: 'btn-outline-primary',
                                action: function () {
                                    window.open(`/Ventas/VerFacturaVenta/${data.data.id}`, '_blank');
                                    return false;
                                }
                            },
                            ticket: {
                                text: '🖨️ Ticket',
                                btnClass: 'btn-outline-secondary',
                                action: function () {
                                    const win = window.open(`/Ventas/Ticket/${data.data.id}`, '_blank');
                                    win.onload = () => {
                                        win.print();
                                    };
                                    return false;
                                }
                            }
                        }
                    });
                }
                else {
                    this.errorMensaje = data.mensaje;
                }

            } catch {
                this.errorMensaje = 'Error de conexión. Intenta nuevamente.';
            } finally {
                this.procesando = false;
            }
        },

        // ── Post-venta ────────────────────────────────────────────────────────
        nuevaVenta() {
            this.ventaExitosa = false;
            this.cambioFinal = 0;
            this.folioGenerado = '';
            this.referenciaTransferencia = '';
            this.errorMensaje = '';
            this.limpiarCarrito();
            this.metodoPago = 'Efectivo';
            this.montoEfectivo = 0;
            this.montoTarjeta = 0;
            this.cambio = 0;
        },

        imprimirTicket() {
            window.print();
        },

        // ── Helpers ───────────────────────────────────────────────────────────
        formatear(valor) {
            return new Intl.NumberFormat('es-DO', {
                style: 'currency',
                currency: 'DOP'
            }).format(valor ?? 0);
        },

        // ── Formulario de clientes ────────────────────────────────────────────
        async abrirFormularioCliente(nombreCliente) {
            // Promesa que se resuelve al cerrar el modal de clientes
            await new Promise((resolve, reject) => {
                vistaClientes = $.confirm({
                    title: '',
                    ...CONFIG_VENTAJQUERYCONFIRM,
                    content: function () {
                        var self = this;
                        return $.ajax({
                            url: '/Clientes/Mantenimiento/',
                            method: 'GET',
                            data: { param: nombreCliente }
                        }).done(function (response) {
                            $('.jconfirm-buttons').hide();
                            self.setContent(response);
                        }).fail(function (xhr) {
                            self.setContent(`
                            <div class="alert alert-danger">
                                <i class="ti ti-alert-circle me-2"></i>Hubo un error inesperado
                            </div>`);
                            reject();
                        });
                    },
                    buttons: {},
                    onClose: function () {
                        resolve(null);
                    }
                });
            });

            this.busquedaCliente = nombreCliente;
            this.buscarCliente();
        },
    }
}