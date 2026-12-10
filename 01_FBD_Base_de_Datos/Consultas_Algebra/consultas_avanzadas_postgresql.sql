-- =============================================================================
-- PROYECTO INTEGRADOR: E-COMMERCE ESPECIALIZADO EN SALUD Y BELLEZA DERMATOLOGICA
-- MODULO: CONSULTAS ANALITICAS AVANZADAS Y TRAZABILIDAD (POSTGRESQL)
-- BASE DE DATOS ACTIVA: Ecomerce
-- =============================================================================

-- =============================================================================
-- CONSULTA 1: Seguridad Farmacologica Personalizada (Clientes vs Alergenos)
-- =============================================================================
WITH alergenos_producto AS (
    SELECT DISTINCT
        pm.id AS id_producto,
        pm.nombre_comercial,
        ii.nombre_inci,
        ai.nombre_alergeno,
        ai.clasificacion_riesgo,
        ai.advertencia_etiqueta
    FROM catalogo.productos_maestros pm
    INNER JOIN catalogo.formula_ingredientes fi ON pm.id = fi.id_producto
    INNER JOIN catalogo.ingredientes_inci ii ON fi.id_ingrediente = ii.id
    INNER JOIN catalogo.alergenos_ingrediente ai ON ii.id = ai.id_ingrediente
    WHERE ai.clasificacion_riesgo IN ('ALTO', 'CRITICO', 'MODERADO')
)
SELECT
    c.id AS id_cliente,
    c.nombres || ' ' || c.primer_apellido AS nombre_cliente,
    u.email,
    cd.nombre_condicion,
    cc.diagnosticada_por_medico,
    o.folio_orden,
    o.fecha_orden,
    v.sku_codigo,
    ap.nombre_comercial,
    od.cantidad_comprada,
    STRING_AGG(ap.nombre_alergeno || ' [' || ap.clasificacion_riesgo || ']', ', ' ORDER BY ap.nombre_alergeno) AS alergenos_detectados
FROM clientes.clientes c
INNER JOIN seguridad.usuarios u ON c.id_usuario = u.id
INNER JOIN clientes.cliente_condiciones cc ON c.id = cc.id_cliente
INNER JOIN clientes.condiciones_dermatologicas cd ON cc.id_condicion_dermatologica = cd.id
INNER JOIN ventas.ordenes o ON c.id = o.id_cliente
INNER JOIN ventas.ordenes_detalles od ON o.id = od.id_orden
INNER JOIN catalogo.variantes_sku v ON od.id_variante_sku = v.id
INNER JOIN alergenos_producto ap ON v.id_producto = ap.id_producto
WHERE cc.activo = TRUE
  AND o.activo = TRUE
GROUP BY
    c.id, c.nombres, c.primer_apellido, u.email, cd.nombre_condicion,
    cc.diagnosticada_por_medico, o.folio_orden, o.fecha_orden,
    v.sku_codigo, ap.nombre_comercial, od.cantidad_comprada
ORDER BY o.fecha_orden DESC, c.id ASC;

-- =============================================================================
-- CONSULTA 2: Semaforo FEFO de Caducidades Proximas y Capital Inmovilizado (WMS)
-- =============================================================================
SELECT
    ced.nombre_almacen,
    za.codigo_zona,
    pu.codigo_ubicacion,
    m.nombre_marca,
    pm.nombre_comercial,
    v.sku_codigo,
    lab.razon_social AS laboratorio_fabricante,
    lfs.numero_lote_fabricante,
    lfs.fecha_caducidad,
    acp.dias_restantes_vida_util,
    acp.nivel_urgencia,
    acp.accion_comercial_sugerida,
    ilu.stock_disponible,
    ilu.stock_apartado_pedidos,
    ROUND((ilu.stock_disponible * v.costo_estandar_compra)::numeric, 2) AS capital_en_riesgo
FROM wms.alertas_caducidad_proxima acp
INNER JOIN wms.lotes_fabricacion_sanitaria lfs ON acp.id_lote = lfs.id
INNER JOIN catalogo.variantes_sku v ON lfs.id_variante_sku = v.id
INNER JOIN catalogo.productos_maestros pm ON v.id_producto = pm.id
INNER JOIN catalogo.marcas m ON pm.id_marca = m.id
INNER JOIN catalogo.laboratorios_fabricantes lab ON pm.id_laboratorio = lab.id
INNER JOIN wms.inventario_lotes_ubicacion ilu ON lfs.id = ilu.id_lote
INNER JOIN wms.pasillos_ubicaciones pu ON ilu.id_ubicacion = pu.id
INNER JOIN wms.zonas_almacen za ON pu.id_zona_almacen = za.id
INNER JOIN wms.almacenes_cedis ced ON za.id_almacen = ced.id
WHERE acp.atendida = FALSE
  AND ilu.stock_disponible > 0
  AND lfs.cuarentena_sanitaria = FALSE
ORDER BY acp.dias_restantes_vida_util ASC, capital_en_riesgo DESC;

-- =============================================================================
-- CONSULTA 3: Conciliacion Financiera, Fiscal (CFDI) y Logistica 3PL
-- =============================================================================
SELECT
    o.folio_orden,
    o.fecha_orden,
    eo.nombre_estado AS estado_orden,
    c.nombres || ' ' || c.primer_apellido AS cliente,
    f.serie_factura || '-' || f.folio_factura AS folio_cfdi,
    f.uuid_sat_fiscal,
    f.estado_cfdi,
    f.monto_total_facturado,
    pp.nombre_comercial AS pasarela_pago,
    mp.nombre_metodo AS metodo_pago,
    tx.monto_transaccion,
    tx.estado_pago,
    osa.sub_folio_split,
    tp.nombre_comercial AS transportista,
    gr.numero_guia_tracking,
    desp.estado_envio,
    ROUND((EXTRACT(EPOCH FROM (f.fecha_timbrado - o.fecha_orden)) / 3600.0)::numeric, 2) AS horas_orden_a_timbrado
FROM ventas.ordenes o
INNER JOIN ventas.estados_orden eo ON o.id_estado_orden = eo.id
INNER JOIN clientes.clientes c ON o.id_cliente = c.id
INNER JOIN fiscal.facturas_cfdi f ON o.id = f.id_orden
INNER JOIN pagos.transacciones tx ON o.id = tx.id_orden
INNER JOIN pagos.proveedores_pasarela pp ON tx.id_proveedor_pasarela = pp.id
INNER JOIN pagos.metodos_pago mp ON tx.id_metodo_pago = mp.id
INNER JOIN ventas.ordenes_splits_almacen osa ON o.id = osa.id_orden
INNER JOIN envios.despachos_orden desp ON osa.id = desp.id_orden_split
INNER JOIN envios.transportistas_paqueterias tp ON desp.id_transportista = tp.id
INNER JOIN envios.paquetes_bultos pb ON desp.id = pb.id_despacho
INNER JOIN envios.guias_rastreo gr ON pb.id = gr.id_paquete_bulto
WHERE o.activo = TRUE
ORDER BY o.fecha_orden DESC;

-- =============================================================================
-- CONSULTA 4: Deteccion de Fraude y Auditoria de Sesiones IP
-- =============================================================================
SELECT
    o.folio_orden,
    c.nombres || ' ' || c.primer_apellido AS titular_cuenta,
    u.email,
    ea.score_riesgo_total,
    ea.nivel_riesgo,
    ea.ip_origen,
    ea.distancia_geografica_km,
    ea.dispositivo_sospechoso,
    ra.codigo_regla,
    ra.descripcion AS regla_antifraude,
    ra.bloqueo_automatico,
    tx.estado_pago,
    tx.monto_transaccion,
    COUNT(DISTINCT sa.id) AS sesiones_coincidentes_ip,
    MAX(CASE WHEN sa.revocada THEN 1 ELSE 0 END) AS tiene_sesion_revocada
FROM pagos.evaluaciones_antifraude ea
INNER JOIN pagos.reglas_antifraude ra ON ea.id_regla_antifraude = ra.id
INNER JOIN ventas.ordenes o ON ea.id_orden = o.id
INNER JOIN clientes.clientes c ON o.id_cliente = c.id
INNER JOIN seguridad.usuarios u ON c.id_usuario = u.id
LEFT JOIN pagos.transacciones tx ON o.id = tx.id_orden
LEFT JOIN seguridad.sesiones_activas sa
       ON u.id = sa.id_usuario AND ea.ip_origen = sa.direccion_ip
WHERE ea.activo = TRUE
GROUP BY
    o.folio_orden, c.nombres, c.primer_apellido, u.email,
    ea.score_riesgo_total, ea.nivel_riesgo, ea.ip_origen,
    ea.distancia_geografica_km, ea.dispositivo_sospechoso,
    ra.codigo_regla, ra.descripcion, ra.bloqueo_automatico,
    tx.estado_pago, tx.monto_transaccion
ORDER BY ea.score_riesgo_total DESC;

-- =============================================================================
-- CONSULTA 5: Proyeccion de Ingresos Recurrentes (MRR) y Fidelizacion
-- =============================================================================
SELECT
    ps.codigo_plan,
    ps.nombre_plan,
    fs.nombre AS frecuencia_entrega,
    fs.intervalo_dias,
    ps.precio_recurrente_base,
    ps.descuento_porcentual_fidelidad,
    COUNT(DISTINCT sc.id) AS total_suscripciones,
    SUM(CASE WHEN sc.estado_suscripcion = 'ACTIVA' THEN 1 ELSE 0 END) AS activas,
    SUM(CASE WHEN sc.estado_suscripcion = 'PAUSADA' THEN 1 ELSE 0 END) AS pausadas,
    SUM(CASE WHEN sc.estado_suscripcion = 'CANCELADA' THEN 1 ELSE 0 END) AS canceladas,
    COUNT(sce.id) AS entregas_calendario_registradas,
    ROUND(
        SUM(CASE WHEN sc.estado_suscripcion = 'ACTIVA'
                 THEN ps.precio_recurrente_base * (1.0 - (ps.descuento_porcentual_fidelidad / 100.0))
                 ELSE 0 END)::numeric,
        2
    ) AS ingreso_proyectado_ciclo
FROM ventas.planes_suscripcion ps
INNER JOIN ventas.suscripciones_cliente sc ON ps.id = sc.id_plan_suscripcion
INNER JOIN ventas.frecuencias_suscripcion fs ON sc.id_frecuencia_suscripcion = fs.id
LEFT JOIN ventas.suscripciones_calendario_entregas sce ON sc.id = sce.id_suscripcion_cliente
WHERE ps.activo = TRUE
GROUP BY
    ps.codigo_plan, ps.nombre_plan, fs.nombre, fs.intervalo_dias,
    ps.precio_recurrente_base, ps.descuento_porcentual_fidelidad
ORDER BY ingreso_proyectado_ciclo DESC;

-- =============================================================================
-- CONSULTA 6: Trazabilidad Postventa (RMA), Inspeccion y Farmacovigilancia
-- =============================================================================
SELECT
    rma.folio_rma,
    rma.fecha_creacion AS fecha_solicitud_rma,
    rma.estado_rma,
    o.folio_orden,
    mr.codigo_motivo,
    mr.descripcion_motivo,
    mr.requiere_dictamen_medico,
    pm.nombre_comercial,
    v.sku_codigo,
    rd.cantidad_devuelta,
    isr.sello_seguridad_fue_abierto,
    isr.contenido_usado_porcentaje,
    isr.destino_sanitario_autorizado,
    isr.dictamen_auditor,
    rf.folio_cofepris_ram,
    rf.sintomas_reaccion_adversa,
    rf.requirio_atencion_hospitalaria,
    rf.notificado_a_autoridad_sanitaria
FROM postventa.solicitudes_rma rma
INNER JOIN postventa.motivos_devolucion_rma mr ON rma.id_motivo_rma = mr.id
INNER JOIN ventas.ordenes o ON rma.id_orden = o.id
INNER JOIN postventa.rma_detalles rd ON rma.id = rd.id_solicitud_rma
INNER JOIN ventas.ordenes_detalles od ON rd.id_orden_detalle = od.id
INNER JOIN catalogo.variantes_sku v ON od.id_variante_sku = v.id
INNER JOIN catalogo.productos_maestros pm ON v.id_producto = pm.id
LEFT JOIN postventa.inspeccion_sanitaria_retorno isr ON rd.id = isr.id_rma_detalle
LEFT JOIN postventa.reportes_farmacovigilancia rf
       ON o.id_cliente = rf.id_cliente AND pm.id = rf.id_producto
WHERE rma.activo = TRUE
ORDER BY rma.fecha_creacion DESC;

-- =============================================================================
-- CONSULTA 7: Monitoreo IoT de Cadena de Frio en Almacenes (WMS)
-- =============================================================================
SELECT
    ced.codigo_almacen,
    ced.nombre_almacen,
    za.codigo_zona,
    za.descripcion AS zona_descripcion,
    za.temperatura_min_celsius,
    za.temperatura_max_celsius,
    mth.codigo_sensor_iot,
    COUNT(mth.id) AS total_lecturas,
    ROUND(MIN(mth.temperatura_registrada_celsius)::numeric, 2) AS temp_min_observada,
    ROUND(AVG(mth.temperatura_registrada_celsius)::numeric, 2) AS temp_promedio,
    ROUND(MAX(mth.temperatura_registrada_celsius)::numeric, 2) AS temp_max_observada,
    ROUND(AVG(mth.humedad_relativa_porcentaje)::numeric, 2) AS humedad_promedio_pct,
    SUM(CASE WHEN mth.alerta_fuera_de_rango THEN 1 ELSE 0 END) AS total_alertas_disparadas,
    MAX(mth.fecha_hora_lectura) AS ultima_lectura
FROM wms.monitoreo_temperatura_humedad mth
INNER JOIN wms.zonas_almacen za ON mth.id_zona_almacen = za.id
INNER JOIN wms.almacenes_cedis ced ON za.id_almacen = ced.id
WHERE mth.activo = TRUE
GROUP BY
    ced.codigo_almacen, ced.nombre_almacen, za.codigo_zona, za.descripcion,
    za.temperatura_min_celsius, za.temperatura_max_celsius, mth.codigo_sensor_iot
ORDER BY total_alertas_disparadas DESC, temp_max_observada DESC;

-- =============================================================================
-- CONSULTA 8: Auditoria Forense de Cambios en Datos y Roles RBAC
-- =============================================================================
WITH operadores_roles AS (
    SELECT DISTINCT
        u.id,
        u.email,
        r.nombre_rol
    FROM seguridad.usuarios u
    INNER JOIN seguridad.usuarios_roles ur ON u.id = ur.id_usuario AND ur.activo = TRUE
    INNER JOIN seguridad.roles r ON ur.id_rol = r.id AND r.activo = TRUE
)
SELECT
    bcd.id AS id_evento_auditoria,
    bcd.nombre_tabla,
    bcd.id_registro_afectado,
    bcd.tipo_operacion,
    COALESCE(MAX(orr.email), 'USR_ID_' || bcd.creado_por::text) AS usuario_operador,
    COALESCE(STRING_AGG(orr.nombre_rol, ', ' ORDER BY orr.nombre_rol), 'SISTEMA / SIN ROL') AS roles_operador,
    bcd.motivo_cambio,
    bcd.fecha_creacion AS fecha_evento,
    LEFT(COALESCE(bcd.valores_anteriores_json, '{}'), 120) AS extracto_valores_anteriores,
    LEFT(COALESCE(bcd.valores_nuevos_json, '{}'), 120) AS extracto_valores_nuevos
FROM auditoria.bitacora_cambios_datos bcd
LEFT JOIN operadores_roles orr ON bcd.creado_por = orr.id
WHERE bcd.activo = TRUE
GROUP BY
    bcd.id, bcd.nombre_tabla, bcd.id_registro_afectado, bcd.tipo_operacion,
    bcd.creado_por, bcd.motivo_cambio, bcd.fecha_creacion,
    bcd.valores_anteriores_json, bcd.valores_nuevos_json
ORDER BY bcd.fecha_creacion DESC;

-- =============================================================================
-- CONSULTA 9: Analisis ROI de Campanias Promocionales y Cupones
-- =============================================================================
SELECT
    cam.codigo_campania,
    cam.nombre_campania,
    cup.codigo_cupon,
    td.nombre AS tipo_descuento,
    cup.valor_descuento,
    cam.presupuesto_maximo_descuentos,
    COUNT(rc.id) AS total_redenciones,
    ROUND(COALESCE(SUM(rc.monto_ahorrado), 0)::numeric, 2) AS total_descuento_absorbido,
    ROUND(COALESCE(SUM(o.total_neto), 0)::numeric, 2) AS ventas_netas_generadas,
    ROUND(
        CASE WHEN COALESCE(SUM(rc.monto_ahorrado), 0) > 0
             THEN (COALESCE(SUM(o.total_neto), 0) / SUM(rc.monto_ahorrado))::numeric
             ELSE 0 END,
        2
    ) AS factor_roi_ventas_vs_descuento
FROM promos.campanias cam
INNER JOIN promos.cupones cup ON cam.id = cup.id_campania
INNER JOIN ventas.tipos_descuento td ON cup.id_tipo_descuento = td.id
LEFT JOIN promos.redenciones_cupones rc ON cup.id = rc.id_cupon
LEFT JOIN ventas.ordenes o ON rc.id_orden = o.id
WHERE cam.activo = TRUE
GROUP BY
    cam.codigo_campania, cam.nombre_campania, cup.codigo_cupon,
    td.nombre, cup.valor_descuento, cam.presupuesto_maximo_descuentos
ORDER BY ventas_netas_generadas DESC;

-- =============================================================================
-- CONSULTA 10: Evaluacion de Proveedores Farmaceuticos (SLA, Retrasos y QA)
-- =============================================================================
SELECT
    p.codigo_proveedor,
    p.razon_social,
    p.calificacion_calidad_sanitaria,
    sla.tiempo_promedio_entrega_dias AS sla_dias_pactados,
    sla.porcentaje_tolerancia_mermas,
    COUNT(DISTINCT oc.id) AS total_ordenes_compra,
    COUNT(DISTINCT rm.id) AS total_recepciones_muelle,
    ROUND(
        COALESCE(AVG((CAST(rm.fecha_ingreso_muelle AS DATE) - CAST(oc.fecha_entrega_esperada AS DATE))), 0)::numeric,
        2
    ) AS promedio_dias_desviacion_entrega,
    COALESCE(SUM(rd.cantidad_unidades_inspeccionadas), 0) AS total_unidades_inspeccionadas,
    COALESCE(SUM(
        CASE WHEN qa.dictamen_qa IN ('RECHAZADO', 'CUARENTENA')
             THEN rd.cantidad_unidades_inspeccionadas ELSE 0 END
    ), 0) AS unidades_rechazadas_o_cuarentena,
    ROUND(
        CASE WHEN COALESCE(SUM(rd.cantidad_unidades_inspeccionadas), 0) > 0
             THEN ((SUM(CASE WHEN qa.dictamen_qa IN ('RECHAZADO', 'CUARENTENA')
                             THEN rd.cantidad_unidades_inspeccionadas ELSE 0 END) * 100.0)
                   / SUM(rd.cantidad_unidades_inspeccionadas))::numeric
             ELSE 0 END,
        2
    ) AS porcentaje_incidencia_qa
FROM compras.proveedores p
INNER JOIN compras.proveedor_slas sla ON p.id = sla.id_proveedor
INNER JOIN compras.ordenes_compra oc ON p.id = oc.id_proveedor
LEFT JOIN compras.recepciones_mercancia rm ON oc.id = rm.id_orden_compra
LEFT JOIN compras.recepciones_detalles rd ON rm.id = rd.id_recepcion
LEFT JOIN compras.inspecciones_sanitarias_qa qa ON rd.id = qa.id_recepcion_detalle
WHERE p.activo = TRUE
GROUP BY
    p.codigo_proveedor, p.razon_social, p.calificacion_calidad_sanitaria,
    sla.tiempo_promedio_entrega_dias, sla.porcentaje_tolerancia_mermas
ORDER BY porcentaje_incidencia_qa DESC, promedio_dias_desviacion_entrega DESC;
