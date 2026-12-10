-- =============================================================================
-- PROYECTO INTEGRADOR: E-COMMERCE ESPECIALIZADO EN SALUD Y BELLEZA DERMATOLOGICA
-- MODULO: CONSULTAS ANALITICAS AVANZADAS Y TRAZABILIDAD (SQL SERVER)
-- BASE DE DATOS ACTIVA: EcommerceSaludBellezaDB
-- =============================================================================
USE EcommerceSaludBellezaDB;
GO

-- =============================================================================
-- CONSULTA 1: Seguridad Farmacologica Personalizada (Clientes vs Alergenos)
-- Objetivo: Identificar clientes con condiciones dermatologicas registradas que
-- compraron productos con ingredientes alergenos declarados en su formula.
-- =============================================================================
WITH AlergenosProducto AS (
    SELECT DISTINCT
        pm.ID AS ID_producto,
        pm.nombre_comercial,
        ii.nombre_inci,
        ai.nombre_alergeno,
        ai.clasificacion_riesgo,
        ai.advertencia_etiqueta
    FROM catalogo.productos_maestros pm
    INNER JOIN catalogo.formula_ingredientes fi ON pm.ID = fi.ID_producto
    INNER JOIN catalogo.ingredientes_inci ii ON fi.ID_ingrediente = ii.ID
    INNER JOIN catalogo.alergenos_ingrediente ai ON ii.ID = ai.ID_ingrediente
    WHERE ai.clasificacion_riesgo IN ('ALTO', 'CRITICO', 'MODERADO')
)
SELECT
    c.ID AS id_cliente,
    c.nombres + ' ' + c.primer_apellido AS nombre_cliente,
    u.email,
    cd.nombre_condicion,
    cc.diagnosticada_por_medico,
    o.folio_orden,
    o.fecha_orden,
    v.sku_codigo,
    ap.nombre_comercial,
    od.cantidad_comprada,
    STRING_AGG(ap.nombre_alergeno + ' [' + ap.clasificacion_riesgo + ']', ', ') AS alergenos_detectados
FROM clientes.clientes c
INNER JOIN seguridad.usuarios u ON c.ID_usuario = u.ID
INNER JOIN clientes.cliente_condiciones cc ON c.ID = cc.ID_cliente
INNER JOIN clientes.condiciones_dermatologicas cd ON cc.ID_condicion_dermatologica = cd.ID
INNER JOIN ventas.ordenes o ON c.ID = o.ID_cliente
INNER JOIN ventas.ordenes_detalles od ON o.ID = od.ID_orden
INNER JOIN catalogo.variantes_sku v ON od.ID_variante_sku = v.ID
INNER JOIN AlergenosProducto ap ON v.ID_producto = ap.ID_producto
WHERE cc.activo = 1
  AND o.activo = 1
GROUP BY
    c.ID, c.nombres, c.primer_apellido, u.email, cd.nombre_condicion,
    cc.diagnosticada_por_medico, o.folio_orden, o.fecha_orden,
    v.sku_codigo, ap.nombre_comercial, od.cantidad_comprada
ORDER BY o.fecha_orden DESC, c.ID ASC;
GO

-- =============================================================================
-- CONSULTA 2: Semaforo FEFO de Caducidades Proximas y Capital Inmovilizado (WMS)
-- Objetivo: Ubicar lotes proximos a caducar en pasillos y almacenes con stock
-- disponible para priorizar liquidacion o retiro sanitario antes de merma.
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
    CAST(ilu.stock_disponible * v.costo_estandar_compra AS DECIMAL(14,2)) AS capital_en_riesgo
FROM wms.alertas_caducidad_proxima acp
INNER JOIN wms.lotes_fabricacion_sanitaria lfs ON acp.ID_lote = lfs.ID
INNER JOIN catalogo.variantes_sku v ON lfs.ID_variante_sku = v.ID
INNER JOIN catalogo.productos_maestros pm ON v.ID_producto = pm.ID
INNER JOIN catalogo.marcas m ON pm.ID_marca = m.ID
INNER JOIN catalogo.laboratorios_fabricantes lab ON pm.ID_laboratorio = lab.ID
INNER JOIN wms.inventario_lotes_ubicacion ilu ON lfs.ID = ilu.ID_lote
INNER JOIN wms.pasillos_ubicaciones pu ON ilu.ID_ubicacion = pu.ID
INNER JOIN wms.zonas_almacen za ON pu.ID_zona_almacen = za.ID
INNER JOIN wms.almacenes_cedis ced ON za.ID_almacen = ced.ID
WHERE acp.atendida = 0
  AND ilu.stock_disponible > 0
  AND lfs.cuarentena_sanitaria = 0
ORDER BY acp.dias_restantes_vida_util ASC, capital_en_riesgo DESC;
GO

-- =============================================================================
-- CONSULTA 3: Conciliacion Financiera, Fiscal (CFDI) y Logistica 3PL
-- Objetivo: Verificar integridad de ordenes cobradas, timbradas y despachadas
-- cruzando Ventas, Pagos, Fiscal, Splits de Almacen y Envios.
-- =============================================================================
SELECT
    o.folio_orden,
    o.fecha_orden,
    eo.nombre_estado AS estado_orden,
    c.nombres + ' ' + c.primer_apellido AS cliente,
    f.serie_factura + '-' + f.folio_factura AS folio_cfdi,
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
    DATEDIFF(HOUR, o.fecha_orden, f.fecha_timbrado) AS horas_orden_a_timbrado
FROM ventas.ordenes o
INNER JOIN ventas.estados_orden eo ON o.ID_estado_orden = eo.ID
INNER JOIN clientes.clientes c ON o.ID_cliente = c.ID
INNER JOIN fiscal.facturas_cfdi f ON o.ID = f.ID_orden
INNER JOIN pagos.transacciones tx ON o.ID = tx.ID_orden
INNER JOIN pagos.proveedores_pasarela pp ON tx.ID_proveedor_pasarela = pp.ID
INNER JOIN pagos.metodos_pago mp ON tx.ID_metodo_pago = mp.ID
INNER JOIN ventas.ordenes_splits_almacen osa ON o.ID = osa.ID_orden
INNER JOIN envios.despachos_orden desp ON osa.ID = desp.ID_orden_split
INNER JOIN envios.transportistas_paqueterias tp ON desp.ID_transportista = tp.ID
INNER JOIN envios.paquetes_bultos pb ON desp.ID = pb.ID_despacho
INNER JOIN envios.guias_rastreo gr ON pb.ID = gr.ID_paquete_bulto
WHERE o.activo = 1
ORDER BY o.fecha_orden DESC;
GO

-- =============================================================================
-- CONSULTA 4: Deteccion de Fraude y Auditoria de Sesiones IP
-- Objetivo: Analizar ordenes evaluadas por motor antifraude correlacionando
-- puntaje, regla activada, distancia geografica, transaccion y sesiones activas.
-- =============================================================================
SELECT
    o.folio_orden,
    c.nombres + ' ' + c.primer_apellido AS titular_cuenta,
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
    COUNT(DISTINCT sa.ID) AS sesiones_coincidentes_ip,
    MAX(CASE WHEN sa.revocada = 1 THEN 1 ELSE 0 END) AS tiene_sesion_revocada
FROM pagos.evaluaciones_antifraude ea
INNER JOIN pagos.reglas_antifraude ra ON ea.ID_regla_antifraude = ra.ID
INNER JOIN ventas.ordenes o ON ea.ID_orden = o.ID
INNER JOIN clientes.clientes c ON o.ID_cliente = c.ID
INNER JOIN seguridad.usuarios u ON c.ID_usuario = u.ID
LEFT JOIN pagos.transacciones tx ON o.ID = tx.ID_orden
LEFT JOIN seguridad.sesiones_activas sa
       ON u.ID = sa.ID_usuario AND ea.ip_origen = sa.direccion_ip
WHERE ea.activo = 1
GROUP BY
    o.folio_orden, c.nombres, c.primer_apellido, u.email,
    ea.score_riesgo_total, ea.nivel_riesgo, ea.ip_origen,
    ea.distancia_geografica_km, ea.dispositivo_sospechoso,
    ra.codigo_regla, ra.descripcion, ra.bloqueo_automatico,
    tx.estado_pago, tx.monto_transaccion
ORDER BY ea.score_riesgo_total DESC;
GO

-- =============================================================================
-- CONSULTA 5: Proyeccion de Ingresos Recurrentes (MRR) y Fidelizacion
-- Objetivo: Calcular suscripciones activas, pausadas, canceladas y entregas
-- programadas por plan y frecuencia dermatologica.
-- =============================================================================
SELECT
    ps.codigo_plan,
    ps.nombre_plan,
    fs.nombre AS frecuencia_entrega,
    fs.intervalo_dias,
    ps.precio_recurrente_base,
    ps.descuento_porcentual_fidelidad,
    COUNT(DISTINCT sc.ID) AS total_suscripciones,
    SUM(CASE WHEN sc.estado_suscripcion = 'ACTIVA' THEN 1 ELSE 0 END) AS activas,
    SUM(CASE WHEN sc.estado_suscripcion = 'PAUSADA' THEN 1 ELSE 0 END) AS pausadas,
    SUM(CASE WHEN sc.estado_suscripcion = 'CANCELADA' THEN 1 ELSE 0 END) AS canceladas,
    COUNT(sce.ID) AS entregas_calendario_registradas,
    CAST(
        SUM(CASE WHEN sc.estado_suscripcion = 'ACTIVA'
                 THEN ps.precio_recurrente_base * (1.0 - (ps.descuento_porcentual_fidelidad / 100.0))
                 ELSE 0 END)
        AS DECIMAL(14,2)
    ) AS ingreso_proyectado_ciclo
FROM ventas.planes_suscripcion ps
INNER JOIN ventas.suscripciones_cliente sc ON ps.ID = sc.ID_plan_suscripcion
INNER JOIN ventas.frecuencias_suscripcion fs ON sc.ID_frecuencia_suscripcion = fs.ID
LEFT JOIN ventas.suscripciones_calendario_entregas sce ON sc.ID = sce.ID_suscripcion_cliente
WHERE ps.activo = 1
GROUP BY
    ps.codigo_plan, ps.nombre_plan, fs.nombre, fs.intervalo_dias,
    ps.precio_recurrente_base, ps.descuento_porcentual_fidelidad
ORDER BY ingreso_proyectado_ciclo DESC;
GO

-- =============================================================================
-- CONSULTA 6: Trazabilidad Postventa (RMA), Inspeccion y Farmacovigilancia
-- Objetivo: Auditar devoluciones dermatologicas, inspeccion sanitaria de retorno
-- y vinculacion con reportes de farmacovigilancia ante COFEPRIS.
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
INNER JOIN postventa.motivos_devolucion_rma mr ON rma.ID_motivo_rma = mr.ID
INNER JOIN ventas.ordenes o ON rma.ID_orden = o.ID
INNER JOIN postventa.rma_detalles rd ON rma.ID = rd.ID_solicitud_rma
INNER JOIN ventas.ordenes_detalles od ON rd.ID_orden_detalle = od.ID
INNER JOIN catalogo.variantes_sku v ON od.ID_variante_sku = v.ID
INNER JOIN catalogo.productos_maestros pm ON v.ID_producto = pm.ID
LEFT JOIN postventa.inspeccion_sanitaria_retorno isr ON rd.ID = isr.ID_rma_detalle
LEFT JOIN postventa.reportes_farmacovigilancia rf
       ON o.ID_cliente = rf.ID_cliente AND pm.ID = rf.ID_producto
WHERE rma.activo = 1
ORDER BY rma.fecha_creacion DESC;
GO

-- =============================================================================
-- CONSULTA 7: Monitoreo IoT de Cadena de Frio en Almacenes (WMS)
-- Objetivo: Supervisar lecturas de temperatura/humedad por sensor IoT y detectar
-- desviaciones termicas frente a los limites configurados en cada zona.
-- =============================================================================
SELECT
    ced.codigo_almacen,
    ced.nombre_almacen,
    za.codigo_zona,
    za.descripcion AS zona_descripcion,
    za.temperatura_min_celsius,
    za.temperatura_max_celsius,
    mth.codigo_sensor_iot,
    COUNT(mth.ID) AS total_lecturas,
    CAST(MIN(mth.temperatura_registrada_celsius) AS DECIMAL(6,2)) AS temp_min_observada,
    CAST(AVG(mth.temperatura_registrada_celsius) AS DECIMAL(6,2)) AS temp_promedio,
    CAST(MAX(mth.temperatura_registrada_celsius) AS DECIMAL(6,2)) AS temp_max_observada,
    CAST(AVG(mth.humedad_relativa_porcentaje) AS DECIMAL(6,2)) AS humedad_promedio_pct,
    SUM(CASE WHEN mth.alerta_fuera_de_rango = 1 THEN 1 ELSE 0 END) AS total_alertas_disparadas,
    MAX(mth.fecha_hora_lectura) AS ultima_lectura
FROM wms.monitoreo_temperatura_humedad mth
INNER JOIN wms.zonas_almacen za ON mth.ID_zona_almacen = za.ID
INNER JOIN wms.almacenes_cedis ced ON za.ID_almacen = ced.ID
WHERE mth.activo = 1
GROUP BY
    ced.codigo_almacen, ced.nombre_almacen, za.codigo_zona, za.descripcion,
    za.temperatura_min_celsius, za.temperatura_max_celsius, mth.codigo_sensor_iot
ORDER BY total_alertas_disparadas DESC, temp_max_observada DESC;
GO

-- =============================================================================
-- CONSULTA 8: Auditoria Forense de Cambios en Datos y Roles RBAC
-- Objetivo: Rastrear operaciones registradas en bitacora de cambios sobre
-- entidades sensibles cruzando el usuario operador y su rol asignado.
-- =============================================================================
WITH OperadoresRoles AS (
    SELECT DISTINCT
        u.ID,
        u.email,
        r.nombre_rol
    FROM seguridad.usuarios u
    INNER JOIN seguridad.usuarios_roles ur ON u.ID = ur.ID_usuario AND ur.activo = 1
    INNER JOIN seguridad.roles r ON ur.ID_rol = r.ID AND r.activo = 1
)
SELECT
    bcd.ID AS id_evento_auditoria,
    bcd.nombre_tabla,
    bcd.id_registro_afectado,
    bcd.tipo_operacion,
    COALESCE(MAX(orr.email), 'USR_ID_' + CAST(bcd.creado_por AS VARCHAR(20))) AS usuario_operador,
    COALESCE(STRING_AGG(orr.nombre_rol, ', '), 'SISTEMA / SIN ROL') AS roles_operador,
    bcd.motivo_cambio,
    bcd.fecha_creacion AS fecha_evento,
    LEFT(COALESCE(bcd.valores_anteriores_json, '{}'), 120) AS extracto_valores_anteriores,
    LEFT(COALESCE(bcd.valores_nuevos_json, '{}'), 120) AS extracto_valores_nuevos
FROM auditoria.bitacora_cambios_datos bcd
LEFT JOIN OperadoresRoles orr ON bcd.creado_por = orr.ID
WHERE bcd.activo = 1
GROUP BY
    bcd.ID, bcd.nombre_tabla, bcd.id_registro_afectado, bcd.tipo_operacion,
    bcd.creado_por, bcd.motivo_cambio, bcd.fecha_creacion,
    bcd.valores_anteriores_json, bcd.valores_nuevos_json
ORDER BY bcd.fecha_creacion DESC;
GO

-- =============================================================================
-- CONSULTA 9: Analisis ROI de Campanias Promocionales y Cupones
-- Objetivo: Medir redenciones, ahorro otorgado, ventas brutas atraidas y retorno
-- neto de las campanias comerciales activas.
-- =============================================================================
SELECT
    cam.codigo_campania,
    cam.nombre_campania,
    cup.codigo_cupon,
    td.nombre AS tipo_descuento,
    cup.valor_descuento,
    cam.presupuesto_maximo_descuentos,
    COUNT(rc.ID) AS total_redenciones,
    CAST(COALESCE(SUM(rc.monto_ahorrado), 0) AS DECIMAL(14,2)) AS total_descuento_absorbido,
    CAST(COALESCE(SUM(o.total_neto), 0) AS DECIMAL(14,2)) AS ventas_netas_generadas,
    CAST(
        CASE WHEN COALESCE(SUM(rc.monto_ahorrado), 0) > 0
             THEN COALESCE(SUM(o.total_neto), 0) / SUM(rc.monto_ahorrado)
             ELSE 0 END
        AS DECIMAL(10,2)
    ) AS factor_roi_ventas_vs_descuento
FROM promos.campanias cam
INNER JOIN promos.cupones cup ON cam.ID = cup.ID_campania
INNER JOIN ventas.tipos_descuento td ON cup.ID_tipo_descuento = td.ID
LEFT JOIN promos.redenciones_cupones rc ON cup.ID = rc.ID_cupon
LEFT JOIN ventas.ordenes o ON rc.ID_orden = o.ID
WHERE cam.activo = 1
GROUP BY
    cam.codigo_campania, cam.nombre_campania, cup.codigo_cupon,
    td.nombre, cup.valor_descuento, cam.presupuesto_maximo_descuentos
ORDER BY ventas_netas_generadas DESC;
GO

-- =============================================================================
-- CONSULTA 10: Evaluacion de Proveedores Farmaceuticos (SLA, Retrasos y QA)
-- Objetivo: Evaluar cumplimiento de tiempos de entrega pactados vs recepciones
-- reales en muelle y tasa de rechazo en inspecciones sanitarias QA.
-- =============================================================================
SELECT
    p.codigo_proveedor,
    p.razon_social,
    p.calificacion_calidad_sanitaria,
    sla.tiempo_promedio_entrega_dias AS sla_dias_pactados,
    sla.porcentaje_tolerancia_mermas,
    COUNT(DISTINCT oc.ID) AS total_ordenes_compra,
    COUNT(DISTINCT rm.ID) AS total_recepciones_muelle,
    CAST(
        COALESCE(AVG(CAST(DATEDIFF(DAY, oc.fecha_entrega_esperada, rm.fecha_ingreso_muelle) AS DECIMAL(10,2))), 0)
        AS DECIMAL(10,2)
    ) AS promedio_dias_desviacion_entrega,
    COALESCE(SUM(rd.cantidad_unidades_inspeccionadas), 0) AS total_unidades_inspeccionadas,
    COALESCE(SUM(
        CASE WHEN qa.dictamen_qa IN ('RECHAZADO', 'CUARENTENA')
             THEN rd.cantidad_unidades_inspeccionadas ELSE 0 END
    ), 0) AS unidades_rechazadas_o_cuarentena,
    CAST(
        CASE WHEN COALESCE(SUM(rd.cantidad_unidades_inspeccionadas), 0) > 0
             THEN (SUM(CASE WHEN qa.dictamen_qa IN ('RECHAZADO', 'CUARENTENA')
                            THEN rd.cantidad_unidades_inspeccionadas ELSE 0 END) * 100.0)
                  / SUM(rd.cantidad_unidades_inspeccionadas)
             ELSE 0 END
        AS DECIMAL(6,2)
    ) AS porcentaje_incidencia_qa
FROM compras.proveedores p
INNER JOIN compras.proveedor_slas sla ON p.ID = sla.ID_proveedor
INNER JOIN compras.ordenes_compra oc ON p.ID = oc.ID_proveedor
LEFT JOIN compras.recepciones_mercancia rm ON oc.ID = rm.ID_orden_compra
LEFT JOIN compras.recepciones_detalles rd ON rm.ID = rd.ID_recepcion
LEFT JOIN compras.inspecciones_sanitarias_qa qa ON rd.ID = qa.ID_recepcion_detalle
WHERE p.activo = 1
GROUP BY
    p.codigo_proveedor, p.razon_social, p.calificacion_calidad_sanitaria,
    sla.tiempo_promedio_entrega_dias, sla.porcentaje_tolerancia_mermas
ORDER BY porcentaje_incidencia_qa DESC, promedio_dias_desviacion_entrega DESC;
GO
