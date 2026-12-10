# Álgebra Relacional y SQL Avanzado (Consultas Analíticas Trazables)

Este documento formaliza **10 consultas analíticas multidisciplinarias** del proyecto **E-Commerce Especializado en Salud y Belleza Dermatológica (`DermaEcom`)**, expresando cada requerimiento mediante **Álgebra Relacional** y su implementación verificada sobre las bases de datos activas:

- **SQL Server (`EcommerceSaludBellezaDB`)**: [01_consultas_avanzadas_sqlserver.sql](file:///C:/Users/halo1/.gemini/antigravity/scratch/proyecto_integrador_ecommerce/01_FBD_Base_de_Datos/04_Consultas_Algebra/01_consultas_avanzadas_sqlserver.sql) y copia desplegable [05_Consultas_Avanzadas_SQLServer.sql](file:///C:/Users/halo1/.gemini/antigravity/scratch/proyecto_integrador_ecommerce/07_DermaEcom_MVC/DatabaseScripts/05_Consultas_Avanzadas_SQLServer.sql)
- **PostgreSQL (`Ecomerce`)**: [02_consultas_avanzadas_postgresql.sql](file:///C:/Users/halo1/.gemini/antigravity/scratch/proyecto_integrador_ecommerce/01_FBD_Base_de_Datos/04_Consultas_Algebra/02_consultas_avanzadas_postgresql.sql) y copia desplegable [06_Consultas_Avanzadas_PostgreSQL.sql](file:///C:/Users/halo1/.gemini/antigravity/scratch/proyecto_integrador_ecommerce/07_DermaEcom_MVC/DatabaseScripts/06_Consultas_Avanzadas_PostgreSQL.sql)

> **Convención de esquema activo:** SQL Server utiliza llaves primarias `ID` y foráneas `ID_*` (`BIT` `1`/`0`); PostgreSQL utiliza `id` y `id_*` en minúsculas (`BOOLEAN` `TRUE`/`FALSE`).

---

## Consulta 1: Seguridad Farmacológica Personalizada (Clientes vs Alérgenos)
- **Objetivo de Negocio:** Identificar clientes con condiciones dermatológicas registradas que adquirieron productos cuya formulación INCI contiene alérgenos clasificados en riesgo `ALTO`, `CRITICO` o `MODERADO`.
- **Relaciones:** `clientes.clientes (C)`, `seguridad.usuarios (U)`, `clientes.cliente_condiciones (CC)`, `clientes.condiciones_dermatologicas (CD)`, `ventas.ordenes (O)`, `ventas.ordenes_detalles (OD)`, `catalogo.variantes_sku (V)`, `catalogo.productos_maestros (PM)`, `catalogo.formula_ingredientes (FI)`, `catalogo.ingredientes_inci (II)`, `catalogo.alergenos_ingrediente (AI)`.
- **Álgebra Relacional:**
$$\pi_{C.ID,\, C.nombres,\, C.primer\_apellido,\, U.email,\, CD.nombre\_condicion,\, O.folio\_orden,\, V.sku\_codigo,\, PM.nombre\_comercial,\, AI.nombre\_alergeno} \Big(\sigma_{CC.activo=1 \land O.activo=1 \land AI.clasificacion\_riesgo \in \{\text{'ALTO'},\text{'CRITICO'},\text{'MODERADO'}\}} \big(C \bowtie_{C.ID\_usuario=U.ID} U \bowtie_{C.ID=CC.ID\_cliente} CC \bowtie_{CC.ID\_condicion\_dermatologica=CD.ID} CD \bowtie_{C.ID=O.ID\_cliente} O \bowtie_{O.ID=OD.ID\_orden} OD \bowtie_{OD.ID\_variante\_sku=V.ID} V \bowtie_{V.ID\_producto=PM.ID} PM \bowtie_{PM.ID=FI.ID\_producto} FI \bowtie_{FI.ID\_ingrediente=II.ID} II \bowtie_{II.ID=AI.ID\_ingrediente} AI\big)\Big)$$

---

## Consulta 2: Semáforo FEFO de Caducidades Próximas y Capital Inmovilizado (WMS)
- **Objetivo de Negocio:** Ubicar por CEDIS, zona y pasillo los lotes sanitarios no cuarentenados con alertas activas sin atender, cuantificando `stock_disponible * costo_estandar_compra`.
- **Relaciones:** `wms.alertas_caducidad_proxima (ACP)`, `wms.lotes_fabricacion_sanitaria (LFS)`, `catalogo.variantes_sku (V)`, `catalogo.productos_maestros (PM)`, `catalogo.marcas (M)`, `catalogo.laboratorios_fabricantes (LAB)`, `wms.inventario_lotes_ubicacion (ILU)`, `wms.pasillos_ubicaciones (PU)`, `wms.zonas_almacen (ZA)`, `wms.almacenes_cedis (CED)`.
- **Álgebra Relacional:**
$$\pi_{CED.nombre\_almacen,\, ZA.codigo\_zona,\, PU.codigo\_ubicacion,\, M.nombre\_marca,\, PM.nombre\_comercial,\, V.sku\_codigo,\, LAB.razon\_social,\, LFS.numero\_lote\_fabricante,\, ACP.dias\_restantes\_vida\_util,\, ILU.stock\_disponible} \Big(\sigma_{ACP.atendida=0 \land ILU.stock\_disponible>0 \land LFS.cuarentena\_sanitaria=0} \big(ACP \bowtie LFS \bowtie V \bowtie PM \bowtie M \bowtie LAB \bowtie ILU \bowtie PU \bowtie ZA \bowtie CED\big)\Big)$$

---

## Consulta 3: Conciliación Financiera, Fiscal (CFDI) y Logística 3PL
- **Objetivo de Negocio:** Auditar órdenes vigentes cruzando estado comercial, timbrado CFDI (`fiscal.facturas_cfdi`), liquidación bancaria (`pagos.transacciones`), partición logística (`ventas.ordenes_splits_almacen`) y rastreo 3PL (`envios.despachos_orden`, `envios.guias_rastreo`).
- **Relaciones:** `ventas.ordenes (O)`, `ventas.estados_orden (EO)`, `clientes.clientes (C)`, `fiscal.facturas_cfdi (F)`, `pagos.transacciones (TX)`, `pagos.proveedores_pasarela (PP)`, `pagos.metodos_pago (MP)`, `ventas.ordenes_splits_almacen (OSA)`, `envios.despachos_orden (DESP)`, `envios.transportistas_paqueterias (TP)`, `envios.paquetes_bultos (PB)`, `envios.guias_rastreo (GR)`.
- **Álgebra Relacional:**
$$\pi_{O.folio\_orden,\, EO.nombre\_estado,\, F.serie\_factura,\, F.folio\_factura,\, F.uuid\_sat\_fiscal,\, TX.monto\_transaccion,\, TX.estado\_pago,\, OSA.sub\_folio\_split,\, TP.nombre\_comercial,\, GR.numero\_guia\_tracking} \Big(\sigma_{O.activo=1} \big(O \bowtie EO \bowtie C \bowtie F \bowtie TX \bowtie PP \bowtie MP \bowtie OSA \bowtie DESP \bowtie TP \bowtie PB \bowtie GR\big)\Big)$$

---

## Consulta 4: Detección de Fraude y Auditoría de Sesiones IP
- **Objetivo de Negocio:** Correlacionar evaluaciones antifraude (`score_riesgo_total`, `ip_origen`, `distancia_geografica_km`, `dispositivo_sospechoso`) con la regla disparada, el pago asociado y las sesiones activas o revocadas desde la misma IP.
- **Relaciones:** `pagos.evaluaciones_antifraude (EA)`, `pagos.reglas_antifraude (RA)`, `ventas.ordenes (O)`, `clientes.clientes (C)`, `seguridad.usuarios (U)`, `pagos.transacciones (TX)`, `seguridad.sesiones_activas (SA)`.
- **Álgebra Relacional:**
$${}_{O.folio\_orden,\, U.email,\, EA.score\_riesgo\_total,\, RA.codigo\_regla} \mathcal{G}_{\text{COUNT\_DISTINCT}(SA.ID),\, \text{MAX}(SA.revocada)} \Big(\sigma_{EA.activo=1} \big(((EA \bowtie RA \bowtie O \bowtie C \bowtie U) \mathbin{\text{⟕}} TX) \mathbin{\text{⟕}}_{U.ID=SA.ID\_usuario \land EA.ip\_origen=SA.direccion\_ip} SA\big)\Big)$$

---

## Consulta 5: Proyección de Ingresos Recurrentes (MRR) y Fidelización
- **Objetivo de Negocio:** Calcular el ingreso proyectado por ciclo descontando la fidelidad sobre suscripciones en estado `ACTIVA`, agrupando por plan y frecuencia de despacho.
- **Relaciones:** `ventas.planes_suscripcion (PS)`, `ventas.suscripciones_cliente (SC)`, `ventas.frecuencias_suscripcion (FS)`, `ventas.suscripciones_calendario_entregas (SCE)`.
- **Álgebra Relacional:**
$${}_{PS.codigo\_plan,\, PS.nombre\_plan,\, FS.nombre,\, FS.intervalo\_dias} \mathcal{G}_{\text{COUNT\_DISTINCT}(SC.ID),\, \text{COUNT}(SCE.ID)} \Big(\sigma_{PS.activo=1} \big((PS \bowtie SC \bowtie FS) \mathbin{\text{⟕}} SCE\big)\Big)$$

---

## Consulta 6: Trazabilidad Postventa (RMA), Inspección y Farmacovigilancia
- **Objetivo de Negocio:** Integrar solicitudes de devolución (`solicitudes_rma`), motivos clínicos, inspección sanitaria física (`inspeccion_sanitaria_retorno`) y posibles reacciones adversas reportadas a COFEPRIS (`reportes_farmacovigilancia`).
- **Relaciones:** `postventa.solicitudes_rma (RMA)`, `postventa.motivos_devolucion_rma (MR)`, `ventas.ordenes (O)`, `postventa.rma_detalles (RD)`, `ventas.ordenes_detalles (OD)`, `catalogo.variantes_sku (V)`, `catalogo.productos_maestros (PM)`, `postventa.inspeccion_sanitaria_retorno (ISR)`, `postventa.reportes_farmacovigilancia (RF)`.
- **Álgebra Relacional:**
$$\pi_{RMA.folio\_rma,\, RMA.estado\_rma,\, O.folio\_orden,\, MR.codigo\_motivo,\, PM.nombre\_comercial,\, ISR.dictamen\_auditor,\, RF.folio\_cofepris\_ram} \Big(\sigma_{RMA.activo=1} \big(((RMA \bowtie MR \bowtie O \bowtie RD \bowtie OD \bowtie V \bowtie PM) \mathbin{\text{⟕}} ISR) \mathbin{\text{⟕}}_{O.ID\_cliente=RF.ID\_cliente \land PM.ID=RF.ID\_producto} RF\big)\Big)$$

---

## Consulta 7: Monitoreo IoT de Cadena de Frío en Almacenes (WMS)
- **Objetivo de Negocio:** Agregar lecturas por sensor IoT y zona de almacenamiento para obtener temperaturas mínima, promedio y máxima junto con el total de alertas fuera de rango.
- **Relaciones:** `wms.monitoreo_temperatura_humedad (MTH)`, `wms.zonas_almacen (ZA)`, `wms.almacenes_cedis (CED)`.
- **Álgebra Relacional:**
$${}_{CED.codigo\_almacen,\, ZA.codigo\_zona,\, MTH.codigo\_sensor\_iot} \mathcal{G}_{\text{COUNT}(MTH.ID),\, \text{MIN}(temperatura),\, \text{AVG}(temperatura),\, \text{MAX}(temperatura)} \Big(\sigma_{MTH.activo=1} \big(MTH \bowtie ZA \bowtie CED\big)\Big)$$

---

## Consulta 8: Auditoría Forense de Cambios en Datos y Roles RBAC
- **Objetivo de Negocio:** Cruzar cada registro de `auditoria.bitacora_cambios_datos` contra el operador responsable (`creado_por = usuarios.ID`) y sus roles vigentes en `seguridad.roles`.
- **Relaciones:** `auditoria.bitacora_cambios_datos (BCD)`, `seguridad.usuarios (U)`, `seguridad.usuarios_roles (UR)`, `seguridad.roles (R)`.
- **Álgebra Relacional:**
$$\pi_{BCD.ID,\, BCD.nombre\_tabla,\, BCD.id\_registro\_afectado,\, BCD.tipo\_operacion,\, U.email,\, R.nombre\_rol,\, BCD.fecha\_creacion} \Big(\sigma_{BCD.activo=1} \big(BCD \mathbin{\text{⟕}}_{BCD.creado\_por=U.ID} (U \bowtie \sigma_{UR.activo=1}(UR) \bowtie \sigma_{R.activo=1}(R))\big)\Big)$$

---

## Consulta 9: Análisis ROI de Campañas Promocionales y Cupones
- **Objetivo de Negocio:** Medir redenciones, ahorro absorbido (`monto_ahorrado`), ventas netas generadas (`total_neto`) y factor ROI por campaña y cupón.
- **Relaciones:** `promos.campanias (CAM)`, `promos.cupones (CUP)`, `ventas.tipos_descuento (TD)`, `promos.redenciones_cupones (RC)`, `ventas.ordenes (O)`.
- **Álgebra Relacional:**
$${}_{CAM.codigo\_campania,\, CUP.codigo\_cupon,\, TD.nombre} \mathcal{G}_{\text{COUNT}(RC.ID),\, \text{SUM}(RC.monto\_ahorrado),\, \text{SUM}(O.total\_neto)} \Big(\sigma_{CAM.activo=1} \big(((CAM \bowtie CUP \bowtie TD) \mathbin{\text{⟕}} RC) \mathbin{\text{⟕}} O\big)\Big)$$

---

## Consulta 10: Evaluación de Proveedores Farmacéuticos (SLA, Retrasos y QA)
- **Objetivo de Negocio:** Comparar días pactados en SLA contra la desviación real en recepciones de muelle y el porcentaje de unidades rechazadas o puestas en cuarentena por QA.
- **Relaciones:** `compras.proveedores (P)`, `compras.proveedor_slas (SLA)`, `compras.ordenes_compra (OC)`, `compras.recepciones_mercancia (RM)`, `compras.recepciones_detalles (RD)`, `compras.inspecciones_sanitarias_qa (QA)`.
- **Álgebra Relacional:**
$${}_{P.codigo\_proveedor,\, P.razon\_social,\, SLA.tiempo\_promedio\_entrega\_dias} \mathcal{G}_{\text{COUNT\_DISTINCT}(OC.ID),\, \text{SUM}(RD.cantidad\_unidades\_inspeccionadas)} \Big(\sigma_{P.activo=1} \big((((P \bowtie SLA \bowtie OC) \mathbin{\text{⟕}} RM) \mathbin{\text{⟕}} RD) \mathbin{\text{⟕}} QA\big)\Big)$$
