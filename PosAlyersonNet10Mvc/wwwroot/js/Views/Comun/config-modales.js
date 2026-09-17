// ── Config base compartida ────────────────────────────────────────────────────
const CONFIG_VENTAJQUERYCONFIRM_BASE = {
    containerFluid: true,
    type: 'green',
    typeAnimated: true,
    closeIcon: true,
    closeIconClass: 'ti ti-square-x',
    animateFromElement: false,
    animation: 'scale',
    closeAnimation: 'scale',
    animationSpeed: 300,
    theme: 'modern',
    useBootstrap: false,
    contentPaneMaxHeight: '70vh'
};

// ── Small — formularios cortos ────────────────────────
const CONFIG_VENTAJQUERYCONFIRM_SM = {
    ...CONFIG_VENTAJQUERYCONFIRM_BASE,
    columnClass: 'col-md-7 col-lg-6',
    boxWidth: '45%'
};

// ── Medium — formularios medianos ─────────────────────
const CONFIG_VENTAJQUERYCONFIRM_MD = {
    ...CONFIG_VENTAJQUERYCONFIRM_BASE,
    columnClass: 'col-md-10 col-lg-9',
    boxWidth: '60%'
};

// ── Large — formularios grandes ─────────────────────
const CONFIG_VENTAJQUERYCONFIRM_LG = {
    ...CONFIG_VENTAJQUERYCONFIRM_BASE,
    columnClass: 'col-md-12 col-lg-12',
    boxWidth: '80%'
};

// ← Mantener el nombre original para no romper el código existente
const CONFIG_VENTAJQUERYCONFIRM = CONFIG_VENTAJQUERYCONFIRM_MD;
