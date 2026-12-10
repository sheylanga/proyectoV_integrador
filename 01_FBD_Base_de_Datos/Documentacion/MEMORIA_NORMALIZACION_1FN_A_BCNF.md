# MEMORIA FORMAL DEMOSTRATIVA DE NORMALIZACIÓN (0FN → 1FN → 2FN → 3FN → BCNF / 4FN)

**Asignatura:** Fundamentos de Base de Datos (AEF-1031) — **Criterio 2.2 (30%)**  
**Proyecto:** DermaEcom — E-Commerce Especializado en Salud, Belleza Dermatológica y Trazabilidad Multialmacén FEFO  
**Bases de Datos Sincronizadas:** `EcommerceSaludBellezaDB` (Microsoft SQL Server) y `Ecomerce` (PostgreSQL 19)

---


---

## 1. Definiciones Formales de Normalización y Erradicación de Anomalías

Sea una relación $R(A_1, A_2, \dots, A_n)$ con un conjunto de dependencias funcionales $F$:

1. **Primera Forma Normal (1FN):** $R \in \text{1FN}$ si y solo si todo dominio $\text{Dom}(A_i)$ es atómico (indivisible), no existen atributos compuestos sin desagregar ni grupos repetitivos o arreglos multivaluados en una celda.
2. **Segunda Forma Normal (2FN):** $R \in \text{2FN}$ si $R \in \text{1FN}$ y ningún atributo no primo $A \notin K$ depende funcionalmente de un subconjunto propio $X \subset K$ de alguna clave candidata $K$ ($X \rightarrow A$ con $X \subsetneq K$ está prohibida).
3. **Tercera Forma Normal (3FN):** $R \in \text{3FN}$ si $R \in \text{2FN}$ y no existen dependencias funcionales transitivas de atributos no primos respecto a una clave candidata ($K \rightarrow X \rightarrow A$ con $X$ no superclave y $A$ no primo está prohibida).
4. **Forma Normal de Boyce-Codd (BCNF):** $R \in \text{BCNF}$ si para toda dependencia funcional no trivial $X \rightarrow Y$ válida en $R$, se cumple que **$X$ es obligatoriamente una superclave** de $R$. Esto elimina incluso anomalías residuales cuando existen múltiples claves candidatas solapadas.
5. **Cuarta Forma Normal (4FN):** $R \in \text{4FN}$ si $R \in \text{BCNF}$ y para toda dependencia multivaluada no trivial $X \twoheadrightarrow Y$ en $R$, $X$ es una superclave de $R$.

---

## 2. Demostración Formal Paso a Paso por Submódulo

### 2.1 Caso 1 (Submódulo 1 — Integrante 1): Identidad, RBAC y Perfil Clínico Cutáneo

#### Relación Universal No Normalizada ($0\text{FN}$)
Consideremos el registro consolidado inicial de usuario-paciente antes de normalizar:

$$R_{\text{PACIENTE\_0FN}}\Big(\text{email},\, \text{password\_hash},\, \text{password\_salt},\, \text{telefono\_movil},\, \{\text{roles}\},\, \text{nombre\_completo},\, \text{fecha\_nacimiento},\, \text{curp},\, \text{rfc},\, \{\text{direcciones\_completas}\},\, \text{tipo\_piel},\, \text{descripcion\_piel},\, \text{sensibilidad\_solar},\, \text{nivel\_oleosidad},\, \{\text{condiciones\_dermatologicas\_y\_diagnostico}\}\Big)$$

**Anomalías detectadas en $0\text{FN}$:**
- **Anomalía de inserción:** No se puede dar de alta una nueva patología cutánea ni un rol del catálogo sin crear primero un cliente que los utilice.
- **Anomalía de actualización:** Si cambia la `descripcion_clinica` de un tipo de piel (ej. `EUDERMICA`), habría que actualizarla en cientos de filas de clientes.
- **Anomalía de borrado:** Al eliminar lógicamente la evaluación de un cliente, se perdería la definición del catálogo médico.

#### Paso a $1\text{FN}$ (Atomicidad y eliminación de grupos repetitivos)
1. Se descompone el atributo compuesto `nombre_completo` en atributos atómicos: `nombres`, `primer_apellido`, `segundo_apellido`.
2. Se descompone `direcciones_completas` en atributos atómicos: `alias_direccion`, `calle`, `numero_exterior`, `numero_interior`, `colonia`, `codigo_postal`, `municipio_alcaldia`, `estado`, `pais`, `referencias`.
3. Se extraen los conjuntos repetitivos en relaciones separadas con clave compuesta:
   - `usuarios_roles(ID_usuario, ID_rol, fecha_asignacion)`
   - `direcciones(ID, ID_cliente, alias_direccion, calle, ...)`
   - `cliente_condiciones(ID_cliente, ID_condicion_dermatologica, diagnosticada_por_medico, notas_paciente)`

#### Paso a $2\text{FN}$ (Eliminación de dependencias parciales)
En la relación intermedia clínica `cliente_condiciones`, supóngase que se incluyeran `nombre_condicion`, `descripcion_patologica`, `nivel_severidad_tipica` junto a la clave candidata `(ID_cliente, ID_condicion_dermatologica)`:
- Dependencia parcial detectada:

$$\text{ID\_condicion\_dermatologica} \subsetneq (\text{ID\_cliente}, \text{ID\_condicion\_dermatologica}) \implies \text{ID\_condicion\_dermatologica} \rightarrow \{\text{codigo\_condicion}, \text{nombre\_condicion}, \text{descripcion\_patologica}, \text{nivel\_severidad\_tipica}\}$$

- En la relación de control de acceso `usuarios_roles`, con clave candidata `(ID_usuario, ID_rol)`:

$$\text{ID\_rol} \subsetneq (\text{ID\_usuario}, \text{ID\_rol}) \implies \text{ID\_rol} \rightarrow \{\text{codigo\_rol}, \text{nombre\_rol}, \text{descripcion}, \text{nivel\_jerarquico}\}$$

**Descomposición resultante en $2\text{FN}$:**
- `seguridad.roles(ID, codigo_rol, nombre_rol, descripcion, nivel_jerarquico)` con `UNIQUE(codigo_rol)`
- `seguridad.usuarios_roles(ID, ID_usuario, ID_rol, fecha_asignacion)` con `UQ_seguridad_usuarios_roles(ID_usuario, ID_rol)`
- `clientes.condiciones_dermatologicas(ID, codigo_condicion, nombre_condicion, descripcion_patologica, nivel_severidad_tipica)` con `UNIQUE(codigo_condicion)`
- `clientes.cliente_condiciones(ID, ID_cliente, ID_condicion_dermatologica, diagnosticada_por_medico, notas_paciente)` con `UQ_clientes_cc_cliente_condicion(ID_cliente, ID_condicion_dermatologica)`

#### Paso a $3\text{FN}$ y $\text{BCNF}$ (Eliminación de dependencias transitivas y determinantes no superclave)
En la entidad de cliente unido con credenciales y tipo de piel existían dos cadenas transitivas:
1. `ID_cliente → ID_usuario → {uuid_usuario, email, password_hash, password_salt, telefono_movil, mfa_habilitado, mfa_secreto}`
2. `ID_perfil → ID_tipo_piel → {codigo_piel, nombre, descripcion_clinica}`

Ninguno de los determinantes intermedios (`ID_usuario`, `ID_tipo_piel`) debía duplicarse en varias tablas como atributos descriptivos. Se separan las relaciones finales donde **todo determinante funcional $X \rightarrow Y$ es una superclave (`PK` o `UNIQUE`)**:
- **`seguridad.usuarios`**(`ID` PK, `uuid_usuario` UQ, `email` UQ, `password_hash`, `password_salt`, `telefono_movil`, ...)
- **`clientes.clientes`**(`ID` PK, `ID_usuario` FK/UQ, `nombres`, `primer_apellido`, `segundo_apellido`, `fecha_nacimiento`, `genero`, `curp`, `rfc`, `telefono_fijo`, `acepta_terminos`, `fecha_aceptacion_terminos`)
- **`clientes.tipos_piel`**(`ID` PK, `codigo_piel` UQ, `nombre`, `descripcion_clinica`)
- **`clientes.perfil_cutaneo`**(`ID` PK, `ID_cliente` FK/UQ, `ID_tipo_piel` FK, `sensibilidad_solar`, `nivel_oleosidad`, `poros_dilatados`, `propension_acne`, `manchas_hiperpigmentacion`, `lineas_expresion`, `consentimiento_datos_sensibles`, `fecha_declaracion`)
- **`clientes.direcciones`**(`ID` PK, `ID_cliente` FK, `alias_direccion`, `calle`, `numero_exterior`, `numero_interior`, `colonia`, `codigo_postal`, `municipio_alcaldia`, `estado`, `pais`, `referencias`, `es_predeterminada_envio`, `es_predeterminada_facturacion`)

Verificación BCNF: en `clientes.clientes`, los únicos determinantes no triviales son `ID` (PK) y `ID_usuario` (UQ); ambos son superclaves. En `seguridad.usuarios`, `ID`, `uuid_usuario` y `email` son todos superclaves (`PK` / `UNIQUE`). $\therefore \in \text{BCNF}$.

---

### 2.2 Caso 2 (Submódulo 1 — Integrante 1): Catálogo Dermocosmético, Formulación INCI y COFEPRIS ($1\text{FN} \rightarrow 4\text{FN}$)

#### Relación Universal No Normalizada ($0\text{FN}$)
$$R_{\text{PRODUCTO\_0FN}}\Big(\text{codigo\_producto},\, \text{nombre\_comercial},\, \text{marca},\, \text{pais\_marca},\, \text{laboratorio},\, \text{licencia\_sanitaria},\, \text{categoria},\, \text{subcategoria},\, \text{sku\_codigo},\, \text{codigo\_barras\_ean13},\, \text{precio\_base\_menudeo},\, \text{tono},\, \text{subtono},\, \text{acabado},\, \{\text{ingredientes\_inci\_y\_porcentajes}\},\, \{\text{alergenos\_por\_ingrediente}\}\Big)$$

#### Paso a $1\text{FN}$, $2\text{FN}$ y $3\text{FN}$
1. **1FN:** Se extrae la lista repetitiva de componentes INCI y alérgenos a tablas separadas (`formula_ingredientes` y `alergenos_ingrediente`).
2. **2FN:** La composición porcentual y orden de etiqueta (norma COFEPRIS) dependen exclusivamente del par `(ID_producto, ID_ingrediente)`, mientras que `nombre_inci`, `codigo_cas`, `funcion_principal` e `indice_comedogenico` dependen únicamente de `ID_ingrediente`. Se separa `catalogo.ingredientes_inci` de `catalogo.formula_ingredientes`.
3. **3FN:** Se eliminan todas las dependencias transitivas de marca, laboratorio y jerarquía de categorías:
   - `ID_producto → ID_marca → {codigo_marca, nombre_marca, pais_origen, sitio_web, es_dermocosmetica}`
   - `ID_producto → ID_laboratorio → {clave_laboratorio, razon_social, licencia_sanitaria, pais, certificacion_gmp_vigente}`
   - `ID_producto → ID_subcategoria → ID_categoria → {codigo_categoria, nombre_categoria, ID_categoria_padre, nivel_arbol}`
   - `ID_variante_sku` (en `catalogo.variantes_sku`) separa cada presentación (`sku_codigo` UQ, `codigo_barras_ean13` UQ, `precio_base_menudeo`, `costo_estandar_compra`) del maestro `productos_maestros`.
   - `catalogo.tonos_variante` (`ID_variante_sku` UQ, `ID_subtono` FK, `ID_acabado` FK, `color_hexadecimal`) separa subtonos y acabados en catálogos independientes.

#### Paso a $\text{BCNF}$ y $4\text{FN}$ (Dependencias multivaluadas)
Un mismo producto maestro puede estar compuesto simultáneamente por múltiples ingredientes INCI y pertenecer a múltiples kits promocionales de forma independiente:

$$\text{ID\_producto} \twoheadrightarrow \text{ID\_ingrediente} \quad \text{y} \quad \text{ID\_producto} \twoheadrightarrow \text{ID\_kit}$$

Si coexistieran en una misma tabla generarían producto cartesiano redundante de filas. Al separarse en:
- **`catalogo.formula_ingredientes`**(`ID` PK, `ID_producto` FK, `ID_ingrediente` FK, `orden_en_etiqueta`, `porcentaje_concentracion`, `es_principio_activo`) con clave candidata `UQ_catalogo_fi_producto_ingrediente(ID_producto, ID_ingrediente)`.
- **`catalogo.kits_items`**(`ID` PK, `ID_kit` FK, `ID_variante_sku` FK, `cantidad_unidades`) con clave candidata `(ID_kit, ID_variante_sku)`.
- **`catalogo.alergenos_ingrediente`**(`ID` PK, `ID_ingrediente` FK, `nombre_alergeno`, `clasificacion_riesgo`, `advertencia_etiqueta`).

Cada relación cumple estrictamente **BCNF y 4FN**.

---

### 2.3 Caso 3 (Submódulo 2 — Integrante 2): Órdenes de Venta, Suscripciones, Pagos y Facturación CFDI 4.0

#### Relación Universal No Normalizada ($0\text{FN}$)
$$R_{\text{VENTA\_CFDI\_0FN}}\Big(\text{folio\_orden},\, \text{fecha\_orden},\, \text{estado\_orden},\, \text{ID\_cliente},\, \{\text{partidas\_sku\_cantidad\_precio\_iva}\},\, \{\text{transacciones\_pasarela\_metodo}\},\, \text{uuid\_sat\_fiscal},\, \text{rfc\_emisor},\, \text{razon\_social},\, \text{clave\_regimen\_sat},\, \text{clave\_uso\_cfdi},\, \{\text{partidas\_sat\_cfdi}\}\Big)$$

#### Paso a $1\text{FN} \rightarrow 2\text{FN}$
- Se eliminan los grupos repetitivos de líneas de pedido, desglose de impuestos y transacciones bancarias en tablas hijas (`ventas.ordenes_detalles`, `ventas.ordenes_impuestos`, `pagos.transacciones`, `fiscal.facturas_partidas`).
- En **`ventas.suscripciones_items`**, la clave candidata natural es `(ID_suscripcion_cliente, ID_variante_sku)` (`UQ_ventas_si_susc_sku`): los atributos `cantidad` y `precio_congelado_suscripcion` dependen de la totalidad de la clave compuesta, mientras que los datos del plan (`nombre_plan`, `precio_recurrente_base`, `descuento_porcentual_fidelidad`) dependen solo de `ID_plan_suscripcion` en `ventas.planes_suscripcion`.

#### Paso a $3\text{FN} \rightarrow \text{BCNF}$
Se eliminan las dependencias transitivas fiscales SAT y transaccionales:
1. **Cadena fiscal SAT:**

$$\text{ID\_factura} \rightarrow \text{ID\_dato\_fiscal} \rightarrow \begin{cases} \text{ID\_regimen\_sat} \rightarrow \{\text{clave\_regimen\_sat}, \text{descripcion}, \text{aplica\_persona\_fisica}, \text{aplica\_persona\_moral}\} \\ \text{ID\_uso\_cfdi\_predeterminado} \rightarrow \{\text{clave\_uso\_cfdi}, \text{descripcion}\} \end{cases}$$

   Descompuesta en **`fiscal.regimenes_sat`**, **`fiscal.usos_cfdi`**, **`fiscal.datos_fiscales_cliente`**, **`fiscal.facturas_cfdi`** (`uuid_sat_fiscal` UQ) y **`fiscal.facturas_partidas`**.
2. **Cadena comercial y pasarela:**
   - `ventas.estados_orden` (`codigo_estado` UQ) normaliza los estatus terminales de la orden.
   - `pagos.proveedores_pasarela` y `pagos.metodos_pago` se separan de `pagos.transacciones` (`folio_transaccion` UQ).
   - Se conserva `precio_unitario_venta` y `costo_unitario_historico` en `ventas.ordenes_detalles` porque representan **dependencia funcional del momento histórico de la orden** (`ID_orden, numero_partida`), no un dato redundante del catálogo actual. $\therefore \in \text{BCNF}$.

---

### 2.4 Caso 4 (Submódulo 3 — Integrante 3): Compras, WMS Multialmacén FEFO, Kardex y Envíos 3PL

#### Relación Universal No Normalizada ($0\text{FN}$)
$$R_{\text{WMS\_LOGISTICA\_0FN}}\Big(\text{folio\_oc},\, \text{proveedor},\, \text{almacen},\, \text{zona},\, \text{temperatura\_min},\, \text{temperatura\_max},\, \text{codigo\_ubicacion},\, \text{numero\_lote},\, \text{fecha\_caducidad},\, \text{stock\_disponible},\, \text{despacho},\, \text{transportista},\, \{\text{bultos\_lotes\_empaque}\}\Big)$$

#### Paso a $1\text{FN} \rightarrow 2\text{FN}$
1. En acuerdos comerciales de abastecimiento **`compras.proveedor_productos`**, con clave candidata `(ID_proveedor, ID_variante_sku)` (`UQ_compras_pp_prov_sku`), los atributos `codigo_articulo_proveedor`, `costo_negociado_unitario` y `lote_minimo_compra` dependen de **ambos** identificadores; la razón social/RFC del proveedor se aísla en `compras.proveedores` y los datos del SKU en `catalogo.variantes_sku`.
2. En existencias físicas **`wms.inventario_lotes_ubicacion`**, con clave candidata `(ID_lote, ID_ubicacion)` (`UQ_wms_ilu_lote_ubic`), `stock_disponible` y `stock_apartado_pedidos` dependen exclusivamente de la combinación lote-rack.

#### Paso a $3\text{FN} \rightarrow \text{BCNF}$
Se rompen todas las cadenas transitivas de jerarquía espacial e inventario sanitario:

$$\text{ID\_ubicacion} \rightarrow \text{ID\_zona\_almacen} \rightarrow \text{ID\_almacen} \rightarrow \{\text{codigo\_almacen}, \text{nombre\_almacen}, \text{cuenta\_con\_cadena\_frio}\}$$

$$\text{ID\_inventario\_stock} \rightarrow \text{ID\_lote} \rightarrow \{\text{ID\_variante\_sku}, \text{numero\_lote\_fabricante}, \text{fecha\_fabricacion}, \text{fecha\_caducidad}, \text{cuarentena\_sanitaria}\}$$

Relaciones finales resultantes en **BCNF**:
- **`wms.almacenes_cedis`**(`ID` PK, `codigo_almacen` UQ, `nombre_almacen`, `calle_numero`, `codigo_postal`, `ciudad`, `capacidad_volumetrica_m3`, `cuenta_con_cadena_frio`)
- **`wms.zonas_almacen`**(`ID` PK, `ID_almacen` FK, `codigo_zona`, `descripcion`, `temperatura_min_celsius`, `temperatura_max_celsius`)
- **`wms.pasillos_ubicaciones`**(`ID` PK, `ID_zona_almacen` FK, `codigo_ubicacion`, `peso_maximo_kg`, `es_bloqueada_auditoria`)
- **`wms.lotes_fabricacion_sanitaria`**(`ID` PK, `ID_variante_sku` FK, `numero_lote_fabricante`, `fecha_fabricacion`, `fecha_caducidad`, `certificado_calidad_lote_url`, `cuarentena_sanitaria`)
- **`wms.inventario_lotes_ubicacion`**(`ID` PK, `ID_lote` FK, `ID_ubicacion` FK, `stock_disponible`, `stock_apartado_pedidos`)
- **`wms.kardex_movimientos`**(`ID` PK, `ID_inventario_stock` FK, `ID_tipo_movimiento` FK, `cantidad_movimiento`, `saldo_anterior`, `saldo_resultante`, `folio_documento_origen`, `costo_unitario_movimiento`)
- **`envios.paquetes_contenido_lotes`**(`ID` PK, `ID_paquete_bulto` FK, `ID_orden_detalle` FK, `ID_lote` FK, `cantidad_piezas_en_paquete`) — resuelve relación ternaria entre bulto, partida vendida y lote sanitario sin redundancia.

---

### 2.5 Caso 5 (Transversal): Garantía de BCNF en Tablas con Llave Subrogada `ID` y Clave Natural `UNIQUE`

En todo el esquema de 150 tablas se adoptó el patrón de **llave primaria subrogada `ID`** acompañada de restricciones **`UNIQUE`** sobre las claves naturales simples o compuestas (ej. `email`, `codigo_rol`, `folio_orden`, `(ID_producto, ID_ingrediente)`, `(ID_lote, ID_ubicacion)`).

Formalmente, si en una relación $R$ existen dos superclaves candidatas —la llave subrogada $\{ \text{ID} \}$ y la clave natural $\{ K_{\text{nat}} \}$— ambas cumplen:
$$\{\text{ID}\} \rightarrow R \quad \text{y} \quad \{K_{\text{nat}}\} \rightarrow R$$
Como tanto $\{\text{ID}\}$ (`PRIMARY KEY`) como $\{K_{\text{nat}}\}$ (`CONSTRAINT UQ_* UNIQUE`) son **superclaves de $R$**, no existe ninguna dependencia funcional no trivial $X \rightarrow Y$ donde $X$ no sea superclave. Asimismo, en **Postventa RMA**, los motivos parametrizados (`postventa.motivos_devolucion_rma`) se separaron de `postventa.solicitudes_rma`, las partidas devueltas se aislaron en `postventa.rma_detalles` y el dictamen físico higiénico en `postventa.inspeccion_sanitaria_retorno`.

---

## 3. Distribución de las 150 Tablas por Esquema, Tipo y Cumplimiento BCNF

| Esquema | Total Tablas | Tablas sin FK Saliente (Catálogos + Maestras Raíz) | Tablas con FK Saliente (Dependientes / Transaccionales / N:M / Bitácoras) | Forma Normal Máxima Verificada |
| :--- | :---: | :---: | :---: | :---: |
| `seguridad` | 10 | 3 | 7 | BCNF |
| `clientes` | 15 | 3 | 12 | BCNF |
| `catalogo` | 21 | 8 | 13 | BCNF / 4FN |
| `comunidad` | 4 | 0 | 4 | BCNF / 4FN |
| `ventas` | 23 | 5 | 18 | BCNF |
| `pagos` | 13 | 3 | 10 | BCNF |
| `fiscal` | 8 | 2 | 6 | BCNF |
| `promos` | 6 | 1 | 5 | BCNF |
| `compras` | 12 | 3 | 9 | BCNF |
| `wms` | 14 | 2 | 12 | BCNF |
| `envios` | 12 | 2 | 10 | BCNF |
| `postventa` | 7 | 1 | 6 | BCNF |
| `auditoria` | 3 | 1 | 2 | BCNF |
| `sistema` | 2 | 0 | 2 | BCNF |
| **TOTAL** | **150** | **34 (`22.7%`)** | **116 (`77.3%`)** | **100% BCNF / 4FN** |

> [!NOTE]
> De las **34 tablas sin FK saliente (`22.7%` ≤ 25%)**, exactamente **22 (`14.7%`)** corresponden a catálogos paramétricos simples y **12 (`8.0%`)** a entidades maestras raíz independientes (`seguridad.usuarios`, `catalogo.marcas`, `catalogo.laboratorios_fabricantes`, `catalogo.ingredientes_inci`, `catalogo.kits_sets`, `clientes.cuestionarios_diagnostico`, `pagos.reglas_antifraude`, `ventas.planes_suscripcion`, `promos.campanias`, `compras.proveedores`, `compras.requisiciones`, `wms.almacenes_cedis`). Las **116 tablas con FK saliente (`77.3%` ≥ 75%)** y **128 tablas no-catálogo (`85.3%` ≥ 75%)** cumplen holgadamente con el criterio 2.2 de la rúbrica.

### Erradicación Comprobada de Anomalías en las 150 Tablas
1. **Cero anomalías de inserción:** Los **22 catálogos paramétricos simples** y las **12 entidades maestras raíz** (34 tablas sin FK saliente) existen de forma autónoma antes de asociarse a órdenes, envíos o evaluaciones clínicas.
2. **Cero anomalías de actualización:** Todo atributo descriptivo de marca, laboratorio, régimen SAT, transportista o condición médica reside en una única tabla maestra/catálogo y se referencia exclusivamente por su llave foránea `ID_*`.
3. **Cero anomalías de borrado:** Las `183` llaves foráneas aplican integridad referencial estricta sin `ON DELETE CASCADE` (`NO ACTION` por defecto) y las `150` tablas implementan borrado lógico mediante `activo`, `fecha_baja` y `eliminado_por`, impidiendo pérdida accidental de trazabilidad fiscal, clínica o forense.
