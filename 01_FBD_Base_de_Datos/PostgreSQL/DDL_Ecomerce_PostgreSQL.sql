--
-- PostgreSQL database dump
--

\restrict 20WA4UCvXmCMVIOMx6olSgeTEgwgR0tTUQpSL2az6lukLcMboI9CgxXS1XJo5Us

-- Dumped from database version 19.0
-- Dumped by pg_dump version 19.0

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: auditoria; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA auditoria;


--
-- Name: catalogo; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA catalogo;


--
-- Name: clientes; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA clientes;


--
-- Name: compras; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA compras;


--
-- Name: comunidad; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA comunidad;


--
-- Name: envios; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA envios;


--
-- Name: fiscal; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA fiscal;


--
-- Name: pagos; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA pagos;


--
-- Name: postventa; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA postventa;


--
-- Name: promos; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA promos;


--
-- Name: seguridad; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA seguridad;


--
-- Name: sistema; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA sistema;


--
-- Name: ventas; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA ventas;


--
-- Name: wms; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA wms;


SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: bitacora_cambios_datos; Type: TABLE; Schema: auditoria; Owner: -
--

CREATE TABLE auditoria.bitacora_cambios_datos (
    id bigint NOT NULL,
    nombre_tabla character varying(100) NOT NULL,
    id_registro_afectado bigint NOT NULL,
    tipo_operacion character varying(15) NOT NULL,
    valores_anteriores_json text,
    valores_nuevos_json text NOT NULL,
    motivo_cambio character varying(250),
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_auditoria_bcd_tipo CHECK (((tipo_operacion)::text = ANY ((ARRAY['INSERT'::character varying, 'UPDATE'::character varying, 'SOFT_DELETE'::character varying])::text[])))
);


--
-- Name: bitacora_cambios_datos_id_seq; Type: SEQUENCE; Schema: auditoria; Owner: -
--

ALTER TABLE auditoria.bitacora_cambios_datos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME auditoria.bitacora_cambios_datos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: bitacora_seguridad_global; Type: TABLE; Schema: auditoria; Owner: -
--

CREATE TABLE auditoria.bitacora_seguridad_global (
    id bigint NOT NULL,
    id_tipo_evento bigint NOT NULL,
    id_usuario bigint,
    direccion_ip character varying(45) NOT NULL,
    user_agent character varying(350) NOT NULL,
    modulo_origen character varying(60) NOT NULL,
    descripcion_evento character varying(500) NOT NULL,
    firma_integridad_hash character varying(128) NOT NULL,
    fecha_evento timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: bitacora_seguridad_global_id_seq; Type: SEQUENCE; Schema: auditoria; Owner: -
--

ALTER TABLE auditoria.bitacora_seguridad_global ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME auditoria.bitacora_seguridad_global_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tipos_evento_sistema; Type: TABLE; Schema: auditoria; Owner: -
--

CREATE TABLE auditoria.tipos_evento_sistema (
    id bigint NOT NULL,
    codigo_evento character varying(30) NOT NULL,
    nombre_evento character varying(80) NOT NULL,
    nivel_severidad character varying(20) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_auditoria_tes_sev CHECK (((nivel_severidad)::text = ANY ((ARRAY['INFO'::character varying, 'ADVERTENCIA'::character varying, 'CRITICO_SEGURIDAD'::character varying])::text[])))
);


--
-- Name: tipos_evento_sistema_id_seq; Type: SEQUENCE; Schema: auditoria; Owner: -
--

ALTER TABLE auditoria.tipos_evento_sistema ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME auditoria.tipos_evento_sistema_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: acabados_maquillaje; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.acabados_maquillaje (
    id bigint NOT NULL,
    codigo_acabado character varying(20) NOT NULL,
    nombre_acabado character varying(50) NOT NULL,
    descripcion character varying(200) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: acabados_maquillaje_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.acabados_maquillaje ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.acabados_maquillaje_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: advertencias_contraindicaciones; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.advertencias_contraindicaciones (
    id bigint NOT NULL,
    id_producto bigint NOT NULL,
    tipo_advertencia character varying(30) NOT NULL,
    texto_advertencia character varying(350) NOT NULL,
    medida_en_caso_ingestion character varying(350) CONSTRAINT advertencias_contraindicacion_medida_en_caso_ingestion_not_null NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_catalogo_adv_tipo CHECK (((tipo_advertencia)::text = ANY ((ARRAY['EMBARAZO_LACTANCIA'::character varying, 'FOTOSENSIBLE'::character varying, 'USO_EXTERNO_EXCLUSIVO'::character varying, 'HERIDAS_ABIERTAS'::character varying, 'EVITAR_OJOS'::character varying])::text[])))
);


--
-- Name: advertencias_contraindicaciones_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.advertencias_contraindicaciones ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.advertencias_contraindicaciones_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: alergenos_ingrediente; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.alergenos_ingrediente (
    id bigint NOT NULL,
    id_ingrediente bigint NOT NULL,
    nombre_alergeno character varying(80) NOT NULL,
    clasificacion_riesgo character varying(30) NOT NULL,
    advertencia_etiqueta character varying(255) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_catalogo_ai_riesgo CHECK (((clasificacion_riesgo)::text = ANY ((ARRAY['BAJO'::character varying, 'MEDIO'::character varying, 'ALTO'::character varying, 'MUY_SEVERO'::character varying])::text[])))
);


--
-- Name: alergenos_ingrediente_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.alergenos_ingrediente ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.alergenos_ingrediente_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: categorias; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.categorias (
    id bigint NOT NULL,
    codigo_categoria character varying(30) NOT NULL,
    nombre_categoria character varying(80) NOT NULL,
    descripcion character varying(255) NOT NULL,
    id_categoria_padre bigint,
    nivel_arbol integer DEFAULT 1 NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: categorias_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.categorias ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.categorias_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: certificaciones_sanitarias; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.certificaciones_sanitarias (
    id bigint NOT NULL,
    codigo_certificacion character varying(30) NOT NULL,
    nombre_certificacion character varying(80) NOT NULL,
    organismo_certificador character varying(100) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: certificaciones_sanitarias_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.certificaciones_sanitarias ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.certificaciones_sanitarias_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: formula_ingredientes; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.formula_ingredientes (
    id bigint NOT NULL,
    id_producto bigint NOT NULL,
    id_ingrediente bigint NOT NULL,
    orden_en_etiqueta integer NOT NULL,
    porcentaje_concentracion numeric(5,2),
    es_principio_activo boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_catalogo_fi_porc CHECK (((porcentaje_concentracion IS NULL) OR ((porcentaje_concentracion >= 0.01) AND (porcentaje_concentracion <= 100.00))))
);


--
-- Name: formula_ingredientes_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.formula_ingredientes ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.formula_ingredientes_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: historial_precios_base; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.historial_precios_base (
    id bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    precio_anterior numeric(12,2) NOT NULL,
    precio_nuevo numeric(12,2) NOT NULL,
    motivo_cambio character varying(200) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: historial_precios_base_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.historial_precios_base ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.historial_precios_base_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ingredientes_inci; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.ingredientes_inci (
    id bigint NOT NULL,
    codigo_cas character varying(30),
    nombre_inci character varying(120) NOT NULL,
    nombre_comun character varying(120) NOT NULL,
    funcion_principal character varying(150) NOT NULL,
    es_comedogenico boolean DEFAULT false NOT NULL,
    indice_comedogenico integer NOT NULL,
    es_alergeno_frecuente boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_catalogo_inci_ic CHECK (((indice_comedogenico >= 0) AND (indice_comedogenico <= 5)))
);


--
-- Name: ingredientes_inci_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.ingredientes_inci ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.ingredientes_inci_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: kits_items; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.kits_items (
    id bigint NOT NULL,
    id_kit bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    cantidad_unidades integer NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_catalogo_ki_cant CHECK ((cantidad_unidades >= 1))
);


--
-- Name: kits_items_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.kits_items ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.kits_items_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: kits_sets; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.kits_sets (
    id bigint NOT NULL,
    codigo_kit character varying(40) NOT NULL,
    nombre_kit character varying(120) NOT NULL,
    descripcion character varying(300) NOT NULL,
    descuento_porcentual_kit numeric(5,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_catalogo_kit_desc CHECK (((descuento_porcentual_kit >= 0.00) AND (descuento_porcentual_kit <= 80.00)))
);


--
-- Name: kits_sets_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.kits_sets ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.kits_sets_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: laboratorios_fabricantes; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.laboratorios_fabricantes (
    id bigint NOT NULL,
    clave_laboratorio character varying(30) NOT NULL,
    razon_social character varying(150) NOT NULL,
    licencia_sanitaria character varying(80) NOT NULL,
    pais character varying(60) NOT NULL,
    certificacion_gmp_vigente boolean DEFAULT true NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: laboratorios_fabricantes_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.laboratorios_fabricantes ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.laboratorios_fabricantes_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: marcas; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.marcas (
    id bigint NOT NULL,
    codigo_marca character varying(30) NOT NULL,
    nombre_marca character varying(100) NOT NULL,
    pais_origen character varying(60) NOT NULL,
    sitio_web character varying(200),
    es_dermocosmetica boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: marcas_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.marcas ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.marcas_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: multimedia_variantes; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.multimedia_variantes (
    id bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    tipo_archivo character varying(20) NOT NULL,
    url_recurso character varying(350) NOT NULL,
    texto_alternativo_accesibilidad character varying(150) NOT NULL,
    numero_orden integer NOT NULL,
    es_imagen_principal boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_catalogo_mv_tipo CHECK (((tipo_archivo)::text = ANY ((ARRAY['FOTO_FRONTAL'::character varying, 'FOTO_SWATCH_PIEL'::character varying, 'FOTO_EMPAQUE'::character varying, 'VIDEO_TUTORIAL'::character varying])::text[])))
);


--
-- Name: multimedia_variantes_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.multimedia_variantes ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.multimedia_variantes_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: productos_maestros; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.productos_maestros (
    id bigint NOT NULL,
    id_marca bigint NOT NULL,
    id_subcategoria bigint NOT NULL,
    id_laboratorio bigint NOT NULL,
    id_tipo_aplicacion bigint NOT NULL,
    id_certificacion_sanitaria bigint,
    codigo_producto character varying(40) NOT NULL,
    nombre_comercial character varying(150) NOT NULL,
    descripcion_corta character varying(300) NOT NULL,
    descripcion_detallada text NOT NULL,
    modo_empleo character varying(1000) NOT NULL,
    requiere_prescripcion_medica boolean DEFAULT false NOT NULL,
    factor_proteccion_solar_fps integer,
    es_sensible_temperatura boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_catalogo_pm_fps CHECK (((factor_proteccion_solar_fps IS NULL) OR ((factor_proteccion_solar_fps >= 0) AND (factor_proteccion_solar_fps <= 100))))
);


--
-- Name: productos_maestros_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.productos_maestros ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.productos_maestros_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: productos_relacionados; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.productos_relacionados (
    id bigint NOT NULL,
    id_producto_origen bigint NOT NULL,
    id_producto_destino bigint NOT NULL,
    tipo_relacion character varying(30) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_catalogo_pr_tipo CHECK (((tipo_relacion)::text = ANY ((ARRAY['COMPLEMENTARIO'::character varying, 'SUSTITUTO'::character varying, 'PASO_SIGUIENTE_RUTINA'::character varying])::text[])))
);


--
-- Name: productos_relacionados_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.productos_relacionados ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.productos_relacionados_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: registros_sanitarios_cofepris; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.registros_sanitarios_cofepris (
    id bigint NOT NULL,
    id_producto bigint NOT NULL,
    numero_registro_sanitario character varying(60) CONSTRAINT registros_sanitarios_cofepri_numero_registro_sanitario_not_null NOT NULL,
    folio_ingreso_tramite character varying(60) NOT NULL,
    fecha_emision date NOT NULL,
    fecha_vencimiento date NOT NULL,
    estatus_regulatorio character varying(30) NOT NULL,
    documento_oficial_url character varying(300) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_catalogo_cof_est CHECK (((estatus_regulatorio)::text = ANY ((ARRAY['VIGENTE'::character varying, 'EN_RENOVACION'::character varying, 'SUSPENDIDO'::character varying, 'VENCIDO'::character varying])::text[])))
);


--
-- Name: registros_sanitarios_cofepris_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.registros_sanitarios_cofepris ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.registros_sanitarios_cofepris_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: subcategorias; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.subcategorias (
    id bigint NOT NULL,
    id_categoria bigint NOT NULL,
    codigo_subcategoria character varying(30) NOT NULL,
    nombre_subcategoria character varying(80) NOT NULL,
    descripcion character varying(255) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: subcategorias_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.subcategorias ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.subcategorias_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: subtonos_maquillaje; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.subtonos_maquillaje (
    id bigint NOT NULL,
    codigo_subtono character varying(20) NOT NULL,
    nombre_subtono character varying(50) NOT NULL,
    descripcion character varying(200) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: subtonos_maquillaje_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.subtonos_maquillaje ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.subtonos_maquillaje_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tipos_aplicacion; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.tipos_aplicacion (
    id bigint NOT NULL,
    codigo_aplicacion character varying(20) NOT NULL,
    nombre character varying(50) NOT NULL,
    descripcion character varying(200) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: tipos_aplicacion_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.tipos_aplicacion ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.tipos_aplicacion_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tonos_variante; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.tonos_variante (
    id bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    id_subtono bigint NOT NULL,
    id_acabado bigint NOT NULL,
    codigo_tono_color character varying(30) NOT NULL,
    nombre_tono character varying(60) NOT NULL,
    color_hexadecimal character varying(7) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_catalogo_tv_hex CHECK (((color_hexadecimal)::text ~ '^#[0-9A-Fa-f]{6}$'::text))
);


--
-- Name: tonos_variante_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.tonos_variante ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.tonos_variante_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: variantes_sku; Type: TABLE; Schema: catalogo; Owner: -
--

CREATE TABLE catalogo.variantes_sku (
    id bigint NOT NULL,
    id_producto bigint NOT NULL,
    sku_codigo character varying(50) NOT NULL,
    codigo_barras_ean13 character varying(14) NOT NULL,
    nombre_presentacion character varying(100) NOT NULL,
    contenido_neto_gramos_ml numeric(8,2) NOT NULL,
    unidad_medida character varying(10) NOT NULL,
    precio_base_menudeo numeric(12,2) NOT NULL,
    costo_estandar_compra numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_catalogo_vsku_precio CHECK ((precio_base_menudeo > (0)::numeric)),
    CONSTRAINT ck_catalogo_vsku_um CHECK (((unidad_medida)::text = ANY ((ARRAY['ML'::character varying, 'G'::character varying, 'OZ'::character varying, 'PZ'::character varying])::text[])))
);


--
-- Name: variantes_sku_id_seq; Type: SEQUENCE; Schema: catalogo; Owner: -
--

ALTER TABLE catalogo.variantes_sku ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME catalogo.variantes_sku_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: cliente_condiciones; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.cliente_condiciones (
    id bigint NOT NULL,
    id_cliente bigint NOT NULL,
    id_condicion_dermatologica bigint NOT NULL,
    diagnosticada_por_medico boolean DEFAULT false NOT NULL,
    notas_paciente character varying(255),
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: cliente_condiciones_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.cliente_condiciones ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.cliente_condiciones_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: clientes; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.clientes (
    id bigint NOT NULL,
    id_usuario bigint NOT NULL,
    nombres character varying(80) NOT NULL,
    primer_apellido character varying(60) NOT NULL,
    segundo_apellido character varying(60),
    fecha_nacimiento date NOT NULL,
    genero character varying(20),
    curp character varying(18),
    rfc character varying(13),
    telefono_fijo character varying(20),
    acepta_terminos boolean DEFAULT true NOT NULL,
    fecha_aceptacion_terminos timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_clientes_cli_gen CHECK (((genero)::text = ANY ((ARRAY['FEMENINO'::character varying, 'MASCULINO'::character varying, 'NO_BINARIO'::character varying, 'PREFIERO_NO_DECIR'::character varying])::text[])))
);


--
-- Name: clientes_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.clientes ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.clientes_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: condiciones_dermatologicas; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.condiciones_dermatologicas (
    id bigint NOT NULL,
    codigo_condicion character varying(30) NOT NULL,
    nombre_condicion character varying(80) NOT NULL,
    descripcion_patologica character varying(255) NOT NULL,
    nivel_severidad_tipica character varying(20) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_clientes_cd_sev CHECK (((nivel_severidad_tipica)::text = ANY ((ARRAY['LEVE'::character varying, 'MODERADA'::character varying, 'SEVERA'::character varying])::text[])))
);


--
-- Name: condiciones_dermatologicas_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.condiciones_dermatologicas ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.condiciones_dermatologicas_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: consentimientos_privacidad; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.consentimientos_privacidad (
    id bigint NOT NULL,
    id_cliente bigint NOT NULL,
    version_aviso_privacidad character varying(20) NOT NULL,
    acepta_finalidades_primarias boolean DEFAULT true CONSTRAINT consentimientos_privacidad_acepta_finalidades_primaria_not_null NOT NULL,
    acepta_finalidades_secundarias_marketing boolean DEFAULT false CONSTRAINT consentimientos_privacidad_acepta_finalidades_secundar_not_null NOT NULL,
    acepta_tratamiento_datos_salud_sensibles boolean DEFAULT true CONSTRAINT consentimientos_privacidad_acepta_tratamiento_datos_sa_not_null NOT NULL,
    direccion_ip_firma character varying(45) NOT NULL,
    medio_consentimiento character varying(30) NOT NULL,
    fecha_consentimiento timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_clientes_cp_medio CHECK (((medio_consentimiento)::text = ANY ((ARRAY['CHECKBOX_DIGITAL'::character varying, 'FIRMA_ELECTRONICA'::character varying, 'EN_SUCURSAL'::character varying])::text[])))
);


--
-- Name: consentimientos_privacidad_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.consentimientos_privacidad ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.consentimientos_privacidad_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: cuestionarios_diagnostico; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.cuestionarios_diagnostico (
    id bigint NOT NULL,
    codigo_cuestionario character varying(30) NOT NULL,
    titulo character varying(120) NOT NULL,
    descripcion character varying(255) NOT NULL,
    version_clinica character varying(10) NOT NULL,
    vigente_desde date NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: cuestionarios_diagnostico_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.cuestionarios_diagnostico ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.cuestionarios_diagnostico_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: direcciones; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.direcciones (
    id bigint NOT NULL,
    id_cliente bigint NOT NULL,
    alias_direccion character varying(50) NOT NULL,
    calle character varying(120) NOT NULL,
    numero_exterior character varying(20) NOT NULL,
    numero_interior character varying(20),
    colonia character varying(100) NOT NULL,
    codigo_postal character varying(10) NOT NULL,
    municipio_alcaldia character varying(100) NOT NULL,
    estado character varying(80) NOT NULL,
    pais character varying(60) DEFAULT 'México'::character varying NOT NULL,
    referencias character varying(255),
    es_predeterminada_envio boolean DEFAULT false NOT NULL,
    es_predeterminada_facturacion boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: direcciones_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.direcciones ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.direcciones_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: evaluaciones_diagnostico; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.evaluaciones_diagnostico (
    id bigint NOT NULL,
    id_cliente bigint NOT NULL,
    id_cuestionario bigint NOT NULL,
    fecha_realizacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    puntaje_total integer NOT NULL,
    diagnostico_sugerido character varying(150) NOT NULL,
    observaciones_dermoconsultor character varying(500),
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: evaluaciones_diagnostico_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.evaluaciones_diagnostico ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.evaluaciones_diagnostico_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: metodos_pago_tokenizados; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.metodos_pago_tokenizados (
    id bigint NOT NULL,
    id_cliente bigint NOT NULL,
    pasarela_emisor character varying(30) NOT NULL,
    token_tarjeta_pasarela character varying(120) NOT NULL,
    marca_tarjeta character varying(30) NOT NULL,
    ultimos_cuatro_digitos character varying(4) NOT NULL,
    mes_expiracion integer NOT NULL,
    anio_expiracion integer NOT NULL,
    titular_tarjeta_hash character varying(128) NOT NULL,
    es_predeterminada boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_clientes_mpt_anio CHECK ((anio_expiracion >= 2026)),
    CONSTRAINT ck_clientes_mpt_mes CHECK (((mes_expiracion >= 1) AND (mes_expiracion <= 12)))
);


--
-- Name: metodos_pago_tokenizados_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.metodos_pago_tokenizados ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.metodos_pago_tokenizados_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: opciones_pregunta; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.opciones_pregunta (
    id bigint NOT NULL,
    id_pregunta bigint NOT NULL,
    clave_opcion character varying(20) NOT NULL,
    texto_opcion character varying(150) NOT NULL,
    peso_clinico_puntos integer DEFAULT 0 NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: opciones_pregunta_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.opciones_pregunta ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.opciones_pregunta_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: perfil_cutaneo; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.perfil_cutaneo (
    id bigint NOT NULL,
    id_cliente bigint NOT NULL,
    id_tipo_piel bigint NOT NULL,
    sensibilidad_solar character varying(30) NOT NULL,
    nivel_oleosidad character varying(20) NOT NULL,
    poros_dilatados boolean DEFAULT false NOT NULL,
    propension_acne boolean DEFAULT false NOT NULL,
    manchas_hiperpigmentacion boolean DEFAULT false NOT NULL,
    lineas_expresion boolean DEFAULT false NOT NULL,
    consentimiento_datos_sensibles boolean DEFAULT true NOT NULL,
    fecha_declaracion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_clientes_pc_oleo CHECK (((nivel_oleosidad)::text = ANY ((ARRAY['SECA'::character varying, 'EQUILIBRADA'::character varying, 'ZONA_T'::character varying, 'GRASA_TOTAL'::character varying])::text[]))),
    CONSTRAINT ck_clientes_pc_solar CHECK (((sensibilidad_solar)::text = ANY ((ARRAY['MUY_BAJA'::character varying, 'MODERADA'::character varying, 'ALTA'::character varying, 'EXTREMA'::character varying])::text[])))
);


--
-- Name: perfil_cutaneo_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.perfil_cutaneo ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.perfil_cutaneo_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: preferencias_comunicacion; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.preferencias_comunicacion (
    id bigint NOT NULL,
    id_cliente bigint NOT NULL,
    canal_email boolean DEFAULT true NOT NULL,
    canal_sms boolean DEFAULT false NOT NULL,
    canal_whatsapp boolean DEFAULT false NOT NULL,
    notificaciones_ofertas boolean DEFAULT true NOT NULL,
    alertas_reabastecimiento_rutina boolean DEFAULT true CONSTRAINT preferencias_comunicacion_alertas_reabastecimiento_rut_not_null NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: preferencias_comunicacion_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.preferencias_comunicacion ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.preferencias_comunicacion_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: preguntas_diagnostico; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.preguntas_diagnostico (
    id bigint NOT NULL,
    id_cuestionario bigint NOT NULL,
    numero_orden integer NOT NULL,
    enunciado_pregunta character varying(255) NOT NULL,
    tipo_respuesta character varying(30) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_clientes_pd_tr CHECK (((tipo_respuesta)::text = ANY ((ARRAY['OPCION_UNICA'::character varying, 'OPCION_MULTIPLE'::character varying, 'ESCALA_NUMERICA'::character varying])::text[])))
);


--
-- Name: preguntas_diagnostico_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.preguntas_diagnostico ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.preguntas_diagnostico_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: respuestas_evaluacion; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.respuestas_evaluacion (
    id bigint NOT NULL,
    id_evaluacion bigint NOT NULL,
    id_pregunta bigint NOT NULL,
    id_opcion_seleccionada bigint NOT NULL,
    valor_texto_adicional character varying(255),
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: respuestas_evaluacion_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.respuestas_evaluacion ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.respuestas_evaluacion_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: solicitudes_arco; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.solicitudes_arco (
    id bigint NOT NULL,
    folio_solicitud character varying(35) NOT NULL,
    id_cliente bigint NOT NULL,
    tipo_derecho character varying(20) NOT NULL,
    motivo_solicitud character varying(500) NOT NULL,
    estado_tramite character varying(20) NOT NULL,
    fecha_limite_respuesta date NOT NULL,
    resolucion_juridica character varying(1000),
    fecha_resolucion timestamp(3) without time zone,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_clientes_arco_est CHECK (((estado_tramite)::text = ANY ((ARRAY['RECIBIDA'::character varying, 'EN_REVISION'::character varying, 'DOCUMENTACION_REQUERIDA'::character varying, 'PROCEDENTE'::character varying, 'IMPROCEDENTE'::character varying, 'CONCLUIDA'::character varying])::text[]))),
    CONSTRAINT ck_clientes_arco_tipo CHECK (((tipo_derecho)::text = ANY ((ARRAY['ACCESO'::character varying, 'RECTIFICACION'::character varying, 'CANCELACION'::character varying, 'OPOSICION'::character varying])::text[])))
);


--
-- Name: solicitudes_arco_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.solicitudes_arco ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.solicitudes_arco_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tipos_piel; Type: TABLE; Schema: clientes; Owner: -
--

CREATE TABLE clientes.tipos_piel (
    id bigint NOT NULL,
    codigo_piel character varying(20) NOT NULL,
    nombre character varying(50) NOT NULL,
    descripcion_clinica character varying(255) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: tipos_piel_id_seq; Type: SEQUENCE; Schema: clientes; Owner: -
--

ALTER TABLE clientes.tipos_piel ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME clientes.tipos_piel_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: contactos_proveedor; Type: TABLE; Schema: compras; Owner: -
--

CREATE TABLE compras.contactos_proveedor (
    id bigint NOT NULL,
    id_proveedor bigint NOT NULL,
    nombre_contacto character varying(100) NOT NULL,
    puesto_cargo character varying(80) NOT NULL,
    email_contacto character varying(150) NOT NULL,
    telefono_directo character varying(20) NOT NULL,
    es_contacto_principal boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: contactos_proveedor_id_seq; Type: SEQUENCE; Schema: compras; Owner: -
--

ALTER TABLE compras.contactos_proveedor ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME compras.contactos_proveedor_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: estados_orden_compra; Type: TABLE; Schema: compras; Owner: -
--

CREATE TABLE compras.estados_orden_compra (
    id bigint NOT NULL,
    codigo_estado character varying(20) NOT NULL,
    nombre_estado character varying(50) NOT NULL,
    descripcion character varying(200) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: estados_orden_compra_id_seq; Type: SEQUENCE; Schema: compras; Owner: -
--

ALTER TABLE compras.estados_orden_compra ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME compras.estados_orden_compra_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: inspecciones_sanitarias_qa; Type: TABLE; Schema: compras; Owner: -
--

CREATE TABLE compras.inspecciones_sanitarias_qa (
    id bigint NOT NULL,
    id_recepcion_detalle bigint NOT NULL,
    sellos_sanitarios_intactos boolean NOT NULL,
    empaque_sin_derrames boolean NOT NULL,
    codigo_lote_laboratorio character varying(50) NOT NULL,
    fecha_caducidad_impresa date NOT NULL,
    dictamen_qa character varying(20) NOT NULL,
    justificacion_sanitaria character varying(300) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_compras_qa_dict CHECK (((dictamen_qa)::text = ANY ((ARRAY['APROBADO'::character varying, 'RECHAZADO_DEVOLVER'::character varying, 'RETENIDO_EN_CUARENTENA'::character varying])::text[])))
);


--
-- Name: inspecciones_sanitarias_qa_id_seq; Type: SEQUENCE; Schema: compras; Owner: -
--

ALTER TABLE compras.inspecciones_sanitarias_qa ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME compras.inspecciones_sanitarias_qa_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ordenes_compra; Type: TABLE; Schema: compras; Owner: -
--

CREATE TABLE compras.ordenes_compra (
    id bigint NOT NULL,
    folio_orden_compra character varying(35) NOT NULL,
    id_proveedor bigint NOT NULL,
    id_estado_oc bigint NOT NULL,
    fecha_emision timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    fecha_entrega_esperada date NOT NULL,
    subtotal numeric(12,2) NOT NULL,
    total_iva numeric(12,2) NOT NULL,
    total_orden_compra numeric(12,2) NOT NULL,
    condiciones_pago character varying(150) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: ordenes_compra_detalles; Type: TABLE; Schema: compras; Owner: -
--

CREATE TABLE compras.ordenes_compra_detalles (
    id bigint NOT NULL,
    id_orden_compra bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    cantidad_pedida integer NOT NULL,
    cantidad_recibida integer DEFAULT 0 NOT NULL,
    costo_unitario_compra numeric(12,2) NOT NULL,
    importe_total_linea numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_compras_ocd_cp CHECK ((cantidad_pedida >= 1))
);


--
-- Name: ordenes_compra_detalles_id_seq; Type: SEQUENCE; Schema: compras; Owner: -
--

ALTER TABLE compras.ordenes_compra_detalles ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME compras.ordenes_compra_detalles_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ordenes_compra_id_seq; Type: SEQUENCE; Schema: compras; Owner: -
--

ALTER TABLE compras.ordenes_compra ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME compras.ordenes_compra_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: proveedor_productos; Type: TABLE; Schema: compras; Owner: -
--

CREATE TABLE compras.proveedor_productos (
    id bigint NOT NULL,
    id_proveedor bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    codigo_articulo_proveedor character varying(50) NOT NULL,
    costo_negociado_unitario numeric(12,2) NOT NULL,
    lote_minimo_compra integer DEFAULT 1 NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_compras_pp_costo CHECK ((costo_negociado_unitario > (0)::numeric))
);


--
-- Name: proveedor_productos_id_seq; Type: SEQUENCE; Schema: compras; Owner: -
--

ALTER TABLE compras.proveedor_productos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME compras.proveedor_productos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: proveedor_slas; Type: TABLE; Schema: compras; Owner: -
--

CREATE TABLE compras.proveedor_slas (
    id bigint NOT NULL,
    id_proveedor bigint NOT NULL,
    tiempo_promedio_entrega_dias integer NOT NULL,
    porcentaje_tolerancia_mermas numeric(4,2) DEFAULT 0.50 NOT NULL,
    penalizacion_por_dia_retraso_porc numeric(4,2) DEFAULT 1.00 NOT NULL,
    vigencia_acuerdo_fin date NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_compras_sla_dias CHECK ((tiempo_promedio_entrega_dias >= 1))
);


--
-- Name: proveedor_slas_id_seq; Type: SEQUENCE; Schema: compras; Owner: -
--

ALTER TABLE compras.proveedor_slas ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME compras.proveedor_slas_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: proveedores; Type: TABLE; Schema: compras; Owner: -
--

CREATE TABLE compras.proveedores (
    id bigint NOT NULL,
    codigo_proveedor character varying(30) NOT NULL,
    razon_social character varying(150) NOT NULL,
    nombre_comercial character varying(120) NOT NULL,
    rfc_proveedor character varying(13) NOT NULL,
    pais_origen character varying(60) NOT NULL,
    dias_credito_pago integer DEFAULT 30 NOT NULL,
    calificacion_calidad_sanitaria numeric(3,2) DEFAULT 5.00 NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: proveedores_id_seq; Type: SEQUENCE; Schema: compras; Owner: -
--

ALTER TABLE compras.proveedores ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME compras.proveedores_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: recepciones_detalles; Type: TABLE; Schema: compras; Owner: -
--

CREATE TABLE compras.recepciones_detalles (
    id bigint NOT NULL,
    id_recepcion bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    cantidad_recibida_bultos integer NOT NULL,
    cantidad_unidades_inspeccionadas integer NOT NULL,
    temperatura_llegada_celsius numeric(4,1),
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: recepciones_detalles_id_seq; Type: SEQUENCE; Schema: compras; Owner: -
--

ALTER TABLE compras.recepciones_detalles ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME compras.recepciones_detalles_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: recepciones_mercancia; Type: TABLE; Schema: compras; Owner: -
--

CREATE TABLE compras.recepciones_mercancia (
    id bigint NOT NULL,
    folio_recepcion character varying(35) NOT NULL,
    id_orden_compra bigint NOT NULL,
    numero_remision_proveedor character varying(60) NOT NULL,
    fecha_ingreso_muelle timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    observaciones_chofer_transporte character varying(250),
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: recepciones_mercancia_id_seq; Type: SEQUENCE; Schema: compras; Owner: -
--

ALTER TABLE compras.recepciones_mercancia ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME compras.recepciones_mercancia_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: requisiciones; Type: TABLE; Schema: compras; Owner: -
--

CREATE TABLE compras.requisiciones (
    id bigint NOT NULL,
    folio_requisicion character varying(35) NOT NULL,
    departamento_solicitante character varying(80) NOT NULL,
    prioridad character varying(20) NOT NULL,
    motivo_solicitud character varying(300) NOT NULL,
    fecha_limite_requerida date NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_compras_req_prio CHECK (((prioridad)::text = ANY ((ARRAY['BAJA'::character varying, 'MEDIA'::character varying, 'URGENTE_DESABASTO'::character varying])::text[])))
);


--
-- Name: requisiciones_detalles; Type: TABLE; Schema: compras; Owner: -
--

CREATE TABLE compras.requisiciones_detalles (
    id bigint NOT NULL,
    id_requisicion bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    cantidad_requerida integer NOT NULL,
    cantidad_aprobada integer DEFAULT 0 NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_compras_rd_cant CHECK ((cantidad_requerida >= 1))
);


--
-- Name: requisiciones_detalles_id_seq; Type: SEQUENCE; Schema: compras; Owner: -
--

ALTER TABLE compras.requisiciones_detalles ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME compras.requisiciones_detalles_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: requisiciones_id_seq; Type: SEQUENCE; Schema: compras; Owner: -
--

ALTER TABLE compras.requisiciones ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME compras.requisiciones_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: listas_deseos; Type: TABLE; Schema: comunidad; Owner: -
--

CREATE TABLE comunidad.listas_deseos (
    id bigint NOT NULL,
    id_cliente bigint NOT NULL,
    nombre_lista character varying(80) NOT NULL,
    es_publica boolean DEFAULT false NOT NULL,
    token_compartir character varying(64),
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: listas_deseos_id_seq; Type: SEQUENCE; Schema: comunidad; Owner: -
--

ALTER TABLE comunidad.listas_deseos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME comunidad.listas_deseos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: rutinas_belleza; Type: TABLE; Schema: comunidad; Owner: -
--

CREATE TABLE comunidad.rutinas_belleza (
    id bigint NOT NULL,
    id_cliente bigint NOT NULL,
    nombre_rutina character varying(100) NOT NULL,
    momento_dia character varying(20) NOT NULL,
    es_publica boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_comunidad_rb_momento CHECK (((momento_dia)::text = ANY ((ARRAY['MAÑANA'::character varying, 'NOCHE'::character varying, 'SEMANAL'::character varying])::text[])))
);


--
-- Name: rutinas_belleza_id_seq; Type: SEQUENCE; Schema: comunidad; Owner: -
--

ALTER TABLE comunidad.rutinas_belleza ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME comunidad.rutinas_belleza_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: rutinas_pasos; Type: TABLE; Schema: comunidad; Owner: -
--

CREATE TABLE comunidad.rutinas_pasos (
    id bigint NOT NULL,
    id_rutina bigint NOT NULL,
    numero_paso integer NOT NULL,
    nombre_fase character varying(60) NOT NULL,
    instrucciones_aplicacion character varying(255),
    tiempo_espera_segundos integer DEFAULT 60 NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_comunidad_rp_paso CHECK (((numero_paso >= 1) AND (numero_paso <= 15)))
);


--
-- Name: rutinas_pasos_id_seq; Type: SEQUENCE; Schema: comunidad; Owner: -
--

ALTER TABLE comunidad.rutinas_pasos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME comunidad.rutinas_pasos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: rutinas_productos; Type: TABLE; Schema: comunidad; Owner: -
--

CREATE TABLE comunidad.rutinas_productos (
    id bigint NOT NULL,
    id_rutina_paso bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    es_producto_principal boolean DEFAULT true NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: rutinas_productos_id_seq; Type: SEQUENCE; Schema: comunidad; Owner: -
--

ALTER TABLE comunidad.rutinas_productos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME comunidad.rutinas_productos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: despachos_orden; Type: TABLE; Schema: envios; Owner: -
--

CREATE TABLE envios.despachos_orden (
    id bigint NOT NULL,
    folio_despacho character varying(35) NOT NULL,
    id_orden_split bigint NOT NULL,
    id_transportista bigint NOT NULL,
    id_servicio_envio bigint NOT NULL,
    fecha_recoleccion_paqueteria timestamp(3) without time zone,
    fecha_promesa_entrega date NOT NULL,
    fecha_entrega_real timestamp(3) without time zone,
    estado_envio character varying(25) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_envios_do_est CHECK (((estado_envio)::text = ANY ((ARRAY['PREPARANDO_PAQUETE'::character varying, 'RECOLECTADO'::character varying, 'EN_TRANSITO'::character varying, 'EN_RUTA_LOCAL'::character varying, 'ENTREGADO'::character varying, 'INCIDENCIA'::character varying])::text[])))
);


--
-- Name: despachos_orden_id_seq; Type: SEQUENCE; Schema: envios; Owner: -
--

ALTER TABLE envios.despachos_orden ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME envios.despachos_orden_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: eventos_tracking_bitacora; Type: TABLE; Schema: envios; Owner: -
--

CREATE TABLE envios.eventos_tracking_bitacora (
    id bigint NOT NULL,
    id_guia_rastreo bigint NOT NULL,
    codigo_estatus_paqueteria character varying(40) NOT NULL,
    descripcion_evento character varying(250) NOT NULL,
    ubicacion_ciudad_evento character varying(100) NOT NULL,
    fecha_hora_evento timestamp(3) without time zone NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: eventos_tracking_bitacora_id_seq; Type: SEQUENCE; Schema: envios; Owner: -
--

ALTER TABLE envios.eventos_tracking_bitacora ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME envios.eventos_tracking_bitacora_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: guias_rastreo; Type: TABLE; Schema: envios; Owner: -
--

CREATE TABLE envios.guias_rastreo (
    id bigint NOT NULL,
    id_paquete_bulto bigint NOT NULL,
    numero_guia_tracking character varying(80) NOT NULL,
    url_rastreo_directo character varying(300) NOT NULL,
    etiqueta_pdf_base64_url character varying(300) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: guias_rastreo_id_seq; Type: SEQUENCE; Schema: envios; Owner: -
--

ALTER TABLE envios.guias_rastreo ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME envios.guias_rastreo_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: incidencias_logisticas; Type: TABLE; Schema: envios; Owner: -
--

CREATE TABLE envios.incidencias_logisticas (
    id bigint NOT NULL,
    id_despacho bigint NOT NULL,
    tipo_incidencia character varying(30) NOT NULL,
    descripcion_hechos character varying(500) NOT NULL,
    indemnizacion_reclamada numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_envios_il_tipo CHECK (((tipo_incidencia)::text = ANY ((ARRAY['EXTRAVIO_TOTAL'::character varying, 'PAQUETE_DANADO_DERRAME'::character varying, 'ROBO_EN_TRANSITO'::character varying, 'DIRECCION_INEXISTENTE'::character varying])::text[])))
);


--
-- Name: incidencias_logisticas_id_seq; Type: SEQUENCE; Schema: envios; Owner: -
--

ALTER TABLE envios.incidencias_logisticas ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME envios.incidencias_logisticas_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: intentos_entrega_fallidos; Type: TABLE; Schema: envios; Owner: -
--

CREATE TABLE envios.intentos_entrega_fallidos (
    id bigint NOT NULL,
    id_despacho bigint NOT NULL,
    numero_visita integer NOT NULL,
    motivo_no_entrega character varying(150) NOT NULL,
    fecha_intento timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_envios_ief_visita CHECK (((numero_visita >= 1) AND (numero_visita <= 3)))
);


--
-- Name: intentos_entrega_fallidos_id_seq; Type: SEQUENCE; Schema: envios; Owner: -
--

ALTER TABLE envios.intentos_entrega_fallidos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME envios.intentos_entrega_fallidos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: paquetes_bultos; Type: TABLE; Schema: envios; Owner: -
--

CREATE TABLE envios.paquetes_bultos (
    id bigint NOT NULL,
    id_despacho bigint NOT NULL,
    codigo_bulto character varying(40) NOT NULL,
    peso_bruto_kg numeric(6,2) NOT NULL,
    alto_cm numeric(5,1) NOT NULL,
    ancho_cm numeric(5,1) NOT NULL,
    largo_cm numeric(5,1) NOT NULL,
    peso_volumetrico_kg numeric(10,3) GENERATED ALWAYS AS ((((alto_cm * ancho_cm) * largo_cm) / 5000.0)) STORED,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: paquetes_bultos_id_seq; Type: SEQUENCE; Schema: envios; Owner: -
--

ALTER TABLE envios.paquetes_bultos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME envios.paquetes_bultos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: paquetes_contenido_lotes; Type: TABLE; Schema: envios; Owner: -
--

CREATE TABLE envios.paquetes_contenido_lotes (
    id bigint NOT NULL,
    id_paquete_bulto bigint NOT NULL,
    id_orden_detalle bigint NOT NULL,
    id_lote bigint NOT NULL,
    cantidad_piezas_en_paquete integer NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_envios_pcl_cant CHECK ((cantidad_piezas_en_paquete >= 1))
);


--
-- Name: paquetes_contenido_lotes_id_seq; Type: SEQUENCE; Schema: envios; Owner: -
--

ALTER TABLE envios.paquetes_contenido_lotes ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME envios.paquetes_contenido_lotes_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: puntos_recoleccion_pickup; Type: TABLE; Schema: envios; Owner: -
--

CREATE TABLE envios.puntos_recoleccion_pickup (
    id bigint NOT NULL,
    id_transportista bigint NOT NULL,
    id_almacen_origen bigint NOT NULL,
    codigo_locker character varying(30) NOT NULL,
    nombre_establecimiento character varying(100) NOT NULL,
    direccion_completa character varying(200) NOT NULL,
    horario_atencion character varying(100) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: puntos_recoleccion_pickup_id_seq; Type: SEQUENCE; Schema: envios; Owner: -
--

ALTER TABLE envios.puntos_recoleccion_pickup ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME envios.puntos_recoleccion_pickup_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: seguros_mercancia; Type: TABLE; Schema: envios; Owner: -
--

CREATE TABLE envios.seguros_mercancia (
    id bigint NOT NULL,
    id_despacho bigint NOT NULL,
    aseguradora character varying(100) NOT NULL,
    numero_poliza character varying(60) NOT NULL,
    valor_asegurado numeric(12,2) NOT NULL,
    costo_prima numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: seguros_mercancia_id_seq; Type: SEQUENCE; Schema: envios; Owner: -
--

ALTER TABLE envios.seguros_mercancia ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME envios.seguros_mercancia_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tarifas_zonas_postales; Type: TABLE; Schema: envios; Owner: -
--

CREATE TABLE envios.tarifas_zonas_postales (
    id bigint NOT NULL,
    id_transportista bigint NOT NULL,
    id_servicio_envio bigint NOT NULL,
    codigo_postal_origen_prefijo character varying(3) NOT NULL,
    codigo_postal_destino_prefijo character varying(3) NOT NULL,
    peso_limite_kg numeric(6,2) NOT NULL,
    costo_base_envio numeric(12,2) NOT NULL,
    costo_kg_adicional numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: tarifas_zonas_postales_id_seq; Type: SEQUENCE; Schema: envios; Owner: -
--

ALTER TABLE envios.tarifas_zonas_postales ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME envios.tarifas_zonas_postales_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tipos_servicio_envio; Type: TABLE; Schema: envios; Owner: -
--

CREATE TABLE envios.tipos_servicio_envio (
    id bigint NOT NULL,
    codigo_servicio character varying(20) NOT NULL,
    nombre_servicio character varying(60) NOT NULL,
    tiempo_garantizado_horas integer NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: tipos_servicio_envio_id_seq; Type: SEQUENCE; Schema: envios; Owner: -
--

ALTER TABLE envios.tipos_servicio_envio ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME envios.tipos_servicio_envio_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: transportistas_paqueterias; Type: TABLE; Schema: envios; Owner: -
--

CREATE TABLE envios.transportistas_paqueterias (
    id bigint NOT NULL,
    codigo_transportista character varying(20) NOT NULL,
    nombre_comercial character varying(60) NOT NULL,
    api_endpoint_tracking character varying(250) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: transportistas_paqueterias_id_seq; Type: SEQUENCE; Schema: envios; Owner: -
--

ALTER TABLE envios.transportistas_paqueterias ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME envios.transportistas_paqueterias_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: cancelaciones_cfdi; Type: TABLE; Schema: fiscal; Owner: -
--

CREATE TABLE fiscal.cancelaciones_cfdi (
    id bigint NOT NULL,
    id_factura bigint NOT NULL,
    motivo_cancelacion_sat character varying(4) NOT NULL,
    uuid_sustitucion uuid,
    acuse_cancelacion_sat text NOT NULL,
    fecha_solicitud_cancelacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_fiscal_ccfdi_mot CHECK (((motivo_cancelacion_sat)::text = ANY ((ARRAY['01'::character varying, '02'::character varying, '03'::character varying, '04'::character varying])::text[])))
);


--
-- Name: cancelaciones_cfdi_id_seq; Type: SEQUENCE; Schema: fiscal; Owner: -
--

ALTER TABLE fiscal.cancelaciones_cfdi ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME fiscal.cancelaciones_cfdi_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: complementos_pago; Type: TABLE; Schema: fiscal; Owner: -
--

CREATE TABLE fiscal.complementos_pago (
    id bigint NOT NULL,
    id_factura bigint NOT NULL,
    id_transaccion bigint NOT NULL,
    uuid_sat_complemento uuid NOT NULL,
    numero_parcialidad integer DEFAULT 1 NOT NULL,
    saldo_anterior numeric(12,2) NOT NULL,
    monto_pagado numeric(12,2) NOT NULL,
    saldo_insoluto numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: complementos_pago_id_seq; Type: SEQUENCE; Schema: fiscal; Owner: -
--

ALTER TABLE fiscal.complementos_pago ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME fiscal.complementos_pago_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: datos_fiscales_cliente; Type: TABLE; Schema: fiscal; Owner: -
--

CREATE TABLE fiscal.datos_fiscales_cliente (
    id bigint NOT NULL,
    id_cliente bigint NOT NULL,
    rfc_emisor character varying(13) NOT NULL,
    razon_social character varying(150) NOT NULL,
    codigo_postal_fiscal character varying(10) NOT NULL,
    id_regimen_sat bigint NOT NULL,
    id_uso_cfdi_predeterminado bigint NOT NULL,
    correo_envio_cfdi character varying(150) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: datos_fiscales_cliente_id_seq; Type: SEQUENCE; Schema: fiscal; Owner: -
--

ALTER TABLE fiscal.datos_fiscales_cliente ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME fiscal.datos_fiscales_cliente_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: facturas_cfdi; Type: TABLE; Schema: fiscal; Owner: -
--

CREATE TABLE fiscal.facturas_cfdi (
    id bigint NOT NULL,
    id_orden bigint NOT NULL,
    id_dato_fiscal bigint NOT NULL,
    serie_factura character varying(10) NOT NULL,
    folio_factura character varying(20) NOT NULL,
    uuid_sat_fiscal uuid NOT NULL,
    sello_digital_cfdi text NOT NULL,
    sello_sat text NOT NULL,
    cadena_original_timbre text NOT NULL,
    numero_certificado_sat character varying(20) NOT NULL,
    fecha_timbrado timestamp(3) without time zone NOT NULL,
    monto_total_facturado numeric(12,2) NOT NULL,
    estado_cfdi character varying(20) NOT NULL,
    xml_comprobante_url character varying(300) NOT NULL,
    pdf_representacion_url character varying(300) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_fiscal_fcfdi_est CHECK (((estado_cfdi)::text = ANY ((ARRAY['TIMBRADA_VIGENTE'::character varying, 'CANCELADA_SAT'::character varying, 'ERROR_TIMBRADO'::character varying])::text[])))
);


--
-- Name: facturas_cfdi_id_seq; Type: SEQUENCE; Schema: fiscal; Owner: -
--

ALTER TABLE fiscal.facturas_cfdi ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME fiscal.facturas_cfdi_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: facturas_partidas; Type: TABLE; Schema: fiscal; Owner: -
--

CREATE TABLE fiscal.facturas_partidas (
    id bigint NOT NULL,
    id_factura bigint NOT NULL,
    clave_producto_servicio_sat character varying(10) NOT NULL,
    clave_unidad_sat character varying(5) NOT NULL,
    cantidad numeric(12,2) NOT NULL,
    valor_unitario numeric(12,2) NOT NULL,
    importe_neto numeric(12,2) NOT NULL,
    objeto_impuesto character varying(3) DEFAULT '02'::character varying NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: facturas_partidas_id_seq; Type: SEQUENCE; Schema: fiscal; Owner: -
--

ALTER TABLE fiscal.facturas_partidas ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME fiscal.facturas_partidas_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: notas_credito; Type: TABLE; Schema: fiscal; Owner: -
--

CREATE TABLE fiscal.notas_credito (
    id bigint NOT NULL,
    id_factura bigint NOT NULL,
    uuid_sat_nota_credito uuid NOT NULL,
    motivo_devolucion_sat character varying(3) NOT NULL,
    subtotal_acreditado numeric(12,2) NOT NULL,
    iva_acreditado numeric(12,2) NOT NULL,
    total_acreditado numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: notas_credito_id_seq; Type: SEQUENCE; Schema: fiscal; Owner: -
--

ALTER TABLE fiscal.notas_credito ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME fiscal.notas_credito_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: regimenes_sat; Type: TABLE; Schema: fiscal; Owner: -
--

CREATE TABLE fiscal.regimenes_sat (
    id bigint NOT NULL,
    clave_regimen_sat character varying(4) NOT NULL,
    descripcion character varying(200) NOT NULL,
    aplica_persona_fisica boolean NOT NULL,
    aplica_persona_moral boolean NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: regimenes_sat_id_seq; Type: SEQUENCE; Schema: fiscal; Owner: -
--

ALTER TABLE fiscal.regimenes_sat ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME fiscal.regimenes_sat_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: usos_cfdi; Type: TABLE; Schema: fiscal; Owner: -
--

CREATE TABLE fiscal.usos_cfdi (
    id bigint NOT NULL,
    clave_uso_cfdi character varying(5) NOT NULL,
    descripcion character varying(150) NOT NULL,
    aplica_fisica boolean NOT NULL,
    aplica_moral boolean NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: usos_cfdi_id_seq; Type: SEQUENCE; Schema: fiscal; Owner: -
--

ALTER TABLE fiscal.usos_cfdi ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME fiscal.usos_cfdi_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: billetera_electronica; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.billetera_electronica (
    id bigint NOT NULL,
    id_cliente bigint NOT NULL,
    saldo_disponible numeric(12,2) DEFAULT 0.00 NOT NULL,
    saldo_bloqueado_retenido numeric(12,2) DEFAULT 0.00 NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: billetera_electronica_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.billetera_electronica ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.billetera_electronica_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: contracargos_chargebacks; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.contracargos_chargebacks (
    id bigint NOT NULL,
    id_transaccion bigint NOT NULL,
    folio_disputa_pasarela character varying(60) NOT NULL,
    motivo_disputa character varying(150) NOT NULL,
    monto_disputado numeric(12,2) NOT NULL,
    fecha_notificacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    fecha_limite_evidencia date NOT NULL,
    estatus_disputa character varying(20) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_pagos_cc_est CHECK (((estatus_disputa)::text = ANY ((ARRAY['ABIERTA'::character varying, 'EN_REVISION'::character varying, 'GANADA_POR_COMERCIO'::character varying, 'PERDIDA_POR_COMERCIO'::character varying])::text[])))
);


--
-- Name: contracargos_chargebacks_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.contracargos_chargebacks ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.contracargos_chargebacks_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: evaluaciones_antifraude; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.evaluaciones_antifraude (
    id bigint NOT NULL,
    id_orden bigint NOT NULL,
    id_regla_antifraude bigint,
    score_riesgo_total integer NOT NULL,
    nivel_riesgo character varying(20) NOT NULL,
    ip_origen character varying(45) NOT NULL,
    distancia_geografica_km integer,
    dispositivo_sospechoso boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_pagos_ea_nivel CHECK (((nivel_riesgo)::text = ANY ((ARRAY['BAJO'::character varying, 'MEDIO'::character varying, 'ALTO_REQUERIR_3DS'::character varying, 'CRITICO_RECHAZADO'::character varying])::text[])))
);


--
-- Name: evaluaciones_antifraude_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.evaluaciones_antifraude ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.evaluaciones_antifraude_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: intentos_cobro; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.intentos_cobro (
    id bigint NOT NULL,
    id_transaccion bigint NOT NULL,
    numero_intento integer NOT NULL,
    codigo_respuesta_http integer NOT NULL,
    payload_solicitud_sanitizado text NOT NULL,
    payload_respuesta_pasarela text NOT NULL,
    mensaje_error_banco character varying(250),
    fecha_intento timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: intentos_cobro_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.intentos_cobro ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.intentos_cobro_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: metodos_pago; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.metodos_pago (
    id bigint NOT NULL,
    codigo_metodo character varying(20) NOT NULL,
    nombre_metodo character varying(60) NOT NULL,
    comision_porcentual_fija numeric(5,2) DEFAULT 2.90 NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: metodos_pago_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.metodos_pago ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.metodos_pago_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: movimientos_billetera; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.movimientos_billetera (
    id bigint NOT NULL,
    id_billetera bigint NOT NULL,
    tipo_movimiento character varying(20) NOT NULL,
    monto numeric(12,2) NOT NULL,
    saldo_anterior numeric(12,2) NOT NULL,
    saldo_posterior numeric(12,2) NOT NULL,
    descripcion_motivo character varying(200) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_pagos_mb_monto CHECK ((monto > (0)::numeric)),
    CONSTRAINT ck_pagos_mb_tipo CHECK (((tipo_movimiento)::text = ANY ((ARRAY['CARGA_SALDO'::character varying, 'PAGO_ORDEN'::character varying, 'REEMBOLSO_DEVOLUCION'::character varying, 'BONIFICACION_FIDELIDAD'::character varying])::text[])))
);


--
-- Name: movimientos_billetera_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.movimientos_billetera ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.movimientos_billetera_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: proveedores_pasarela; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.proveedores_pasarela (
    id bigint NOT NULL,
    codigo_pasarela character varying(20) NOT NULL,
    nombre_comercial character varying(60) NOT NULL,
    url_webhook character varying(250) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: proveedores_pasarela_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.proveedores_pasarela ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.proveedores_pasarela_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: redenciones_giftcards; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.redenciones_giftcards (
    id bigint NOT NULL,
    id_giftcard bigint NOT NULL,
    id_orden bigint NOT NULL,
    monto_redimido numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_pagos_rg_monto CHECK ((monto_redimido > (0)::numeric))
);


--
-- Name: redenciones_giftcards_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.redenciones_giftcards ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.redenciones_giftcards_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: reembolsos_transaccion; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.reembolsos_transaccion (
    id bigint NOT NULL,
    id_transaccion bigint NOT NULL,
    folio_reembolso_pasarela character varying(80) NOT NULL,
    monto_reembolsado numeric(12,2) NOT NULL,
    motivo_reembolso character varying(250) NOT NULL,
    fecha_reembolso timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_pagos_reemb_monto CHECK ((monto_reembolsado > (0)::numeric))
);


--
-- Name: reembolsos_transaccion_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.reembolsos_transaccion ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.reembolsos_transaccion_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: reglas_antifraude; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.reglas_antifraude (
    id bigint NOT NULL,
    codigo_regla character varying(30) NOT NULL,
    descripcion character varying(200) NOT NULL,
    puntaje_riesgo_asignado integer NOT NULL,
    bloqueo_automatico boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_pagos_ra_pts CHECK (((puntaje_riesgo_asignado >= 1) AND (puntaje_riesgo_asignado <= 100)))
);


--
-- Name: reglas_antifraude_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.reglas_antifraude ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.reglas_antifraude_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: split_multipagos; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.split_multipagos (
    id bigint NOT NULL,
    id_orden bigint NOT NULL,
    id_metodo_pago bigint NOT NULL,
    monto_asignado numeric(12,2) NOT NULL,
    referencia_comprobante character varying(80) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: split_multipagos_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.split_multipagos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.split_multipagos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tarjetas_regalo_giftcards; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.tarjetas_regalo_giftcards (
    id bigint NOT NULL,
    codigo_giftcard_hash character varying(128) NOT NULL,
    monto_inicial numeric(12,2) NOT NULL,
    saldo_actual numeric(12,2) NOT NULL,
    fecha_vencimiento date NOT NULL,
    id_cliente_comprador bigint NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_pagos_gc_ini CHECK ((monto_inicial > (0)::numeric)),
    CONSTRAINT ck_pagos_gc_saldo CHECK ((saldo_actual >= (0)::numeric))
);


--
-- Name: tarjetas_regalo_giftcards_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.tarjetas_regalo_giftcards ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.tarjetas_regalo_giftcards_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: transacciones; Type: TABLE; Schema: pagos; Owner: -
--

CREATE TABLE pagos.transacciones (
    id bigint NOT NULL,
    folio_transaccion character varying(45) NOT NULL,
    id_orden bigint NOT NULL,
    id_proveedor_pasarela bigint NOT NULL,
    id_metodo_pago bigint NOT NULL,
    id_transaccion_externa_pasarela character varying(100) NOT NULL,
    monto_transaccion numeric(12,2) NOT NULL,
    moneda character varying(3) DEFAULT 'MXN'::character varying NOT NULL,
    estado_pago character varying(20) NOT NULL,
    codigo_autorizacion_bancaria character varying(30),
    fecha_pago_efectuado timestamp(3) without time zone,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_pagos_tx_est CHECK (((estado_pago)::text = ANY ((ARRAY['PENDIENTE'::character varying, 'APROBADA'::character varying, 'RECHAZADA'::character varying, 'CANCELADA'::character varying, 'EN_MEDIACION'::character varying])::text[]))),
    CONSTRAINT ck_pagos_tx_monto CHECK ((monto_transaccion > (0)::numeric))
);


--
-- Name: transacciones_id_seq; Type: SEQUENCE; Schema: pagos; Owner: -
--

ALTER TABLE pagos.transacciones ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME pagos.transacciones_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: inspeccion_sanitaria_retorno; Type: TABLE; Schema: postventa; Owner: -
--

CREATE TABLE postventa.inspeccion_sanitaria_retorno (
    id bigint NOT NULL,
    id_rma_detalle bigint NOT NULL,
    sello_seguridad_fue_abierto boolean CONSTRAINT inspeccion_sanitaria_retorn_sello_seguridad_fue_abiert_not_null NOT NULL,
    contenido_usado_porcentaje numeric(4,1) CONSTRAINT inspeccion_sanitaria_retorn_contenido_usado_porcentaje_not_null NOT NULL,
    destino_sanitario_autorizado character varying(30) CONSTRAINT inspeccion_sanitaria_retorn_destino_sanitario_autoriza_not_null NOT NULL,
    dictamen_auditor character varying(250) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_postventa_isr_dest CHECK (((destino_sanitario_autorizado)::text = ANY ((ARRAY['DESTRUCCION_INMEDIATA_RESIDUOS'::character varying, 'DONACION_REACONDICIONADA'::character varying, 'REINGRESO_STOCK_SELLADO'::character varying])::text[])))
);


--
-- Name: inspeccion_sanitaria_retorno_id_seq; Type: SEQUENCE; Schema: postventa; Owner: -
--

ALTER TABLE postventa.inspeccion_sanitaria_retorno ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME postventa.inspeccion_sanitaria_retorno_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: motivos_devolucion_rma; Type: TABLE; Schema: postventa; Owner: -
--

CREATE TABLE postventa.motivos_devolucion_rma (
    id bigint NOT NULL,
    codigo_motivo character varying(20) NOT NULL,
    descripcion_motivo character varying(150) NOT NULL,
    requiere_dictamen_medico boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: motivos_devolucion_rma_id_seq; Type: SEQUENCE; Schema: postventa; Owner: -
--

ALTER TABLE postventa.motivos_devolucion_rma ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME postventa.motivos_devolucion_rma_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: reportes_farmacovigilancia; Type: TABLE; Schema: postventa; Owner: -
--

CREATE TABLE postventa.reportes_farmacovigilancia (
    id bigint NOT NULL,
    folio_cofepris_ram character varying(45) NOT NULL,
    id_cliente bigint NOT NULL,
    id_producto bigint NOT NULL,
    id_lote bigint NOT NULL,
    sintomas_reaccion_adversa text NOT NULL,
    requirio_atencion_hospitalaria boolean CONSTRAINT reportes_farmacovigilancia_requirio_atencion_hospitala_not_null NOT NULL,
    fecha_aparicion_sintomas date NOT NULL,
    notificado_a_autoridad_sanitaria boolean DEFAULT false CONSTRAINT reportes_farmacovigilancia_notificado_a_autoridad_sani_not_null NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: reportes_farmacovigilancia_id_seq; Type: SEQUENCE; Schema: postventa; Owner: -
--

ALTER TABLE postventa.reportes_farmacovigilancia ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME postventa.reportes_farmacovigilancia_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: rma_detalles; Type: TABLE; Schema: postventa; Owner: -
--

CREATE TABLE postventa.rma_detalles (
    id bigint NOT NULL,
    id_solicitud_rma bigint NOT NULL,
    id_orden_detalle bigint NOT NULL,
    cantidad_devuelta integer NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_postventa_rd_cant CHECK ((cantidad_devuelta >= 1))
);


--
-- Name: rma_detalles_id_seq; Type: SEQUENCE; Schema: postventa; Owner: -
--

ALTER TABLE postventa.rma_detalles ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME postventa.rma_detalles_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: solicitudes_rma; Type: TABLE; Schema: postventa; Owner: -
--

CREATE TABLE postventa.solicitudes_rma (
    id bigint NOT NULL,
    folio_rma character varying(35) NOT NULL,
    id_orden bigint NOT NULL,
    id_motivo_rma bigint NOT NULL,
    estado_rma character varying(20) NOT NULL,
    fotografia_evidencia_url character varying(300) NOT NULL,
    descripcion_caso_cliente character varying(500) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_postventa_srma_est CHECK (((estado_rma)::text = ANY ((ARRAY['SOLICITADA'::character varying, 'GUIA_RETORNO_EMITIDA'::character varying, 'RECIBIDA_EN_QA'::character varying, 'APROBADA_REEMBOLSAR'::character varying, 'RECHAZADA_POR_HIGIENE'::character varying])::text[])))
);


--
-- Name: solicitudes_rma_id_seq; Type: SEQUENCE; Schema: postventa; Owner: -
--

ALTER TABLE postventa.solicitudes_rma ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME postventa.solicitudes_rma_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tickets_mensajes; Type: TABLE; Schema: postventa; Owner: -
--

CREATE TABLE postventa.tickets_mensajes (
    id bigint NOT NULL,
    id_ticket bigint NOT NULL,
    id_usuario_emisor bigint NOT NULL,
    mensaje_cuerpo text NOT NULL,
    adjunto_url character varying(300),
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: tickets_mensajes_id_seq; Type: SEQUENCE; Schema: postventa; Owner: -
--

ALTER TABLE postventa.tickets_mensajes ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME postventa.tickets_mensajes_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tickets_soporte; Type: TABLE; Schema: postventa; Owner: -
--

CREATE TABLE postventa.tickets_soporte (
    id bigint NOT NULL,
    folio_ticket character varying(35) NOT NULL,
    id_cliente bigint NOT NULL,
    asunto character varying(120) NOT NULL,
    categoria_ticket character varying(30) NOT NULL,
    prioridad character varying(20) NOT NULL,
    estado_ticket character varying(20) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_postventa_ts_cat CHECK (((categoria_ticket)::text = ANY ((ARRAY['ENVIO_DEMORADO'::character varying, 'ASESORIA_DERMATOLOGICA'::character varying, 'FACTURACION_CFDI'::character varying, 'PRODUCTO_DEFECTUOSO'::character varying])::text[]))),
    CONSTRAINT ck_postventa_ts_est CHECK (((estado_ticket)::text = ANY ((ARRAY['ABIERTO'::character varying, 'EN_PROCESO'::character varying, 'ESPERANDO_CLIENTE'::character varying, 'RESUELTO'::character varying, 'CERRADO'::character varying])::text[]))),
    CONSTRAINT ck_postventa_ts_prio CHECK (((prioridad)::text = ANY ((ARRAY['BAJA'::character varying, 'MEDIA'::character varying, 'ALTA'::character varying, 'URGENTE'::character varying])::text[])))
);


--
-- Name: tickets_soporte_id_seq; Type: SEQUENCE; Schema: postventa; Owner: -
--

ALTER TABLE postventa.tickets_soporte ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME postventa.tickets_soporte_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: campanias; Type: TABLE; Schema: promos; Owner: -
--

CREATE TABLE promos.campanias (
    id bigint NOT NULL,
    codigo_campania character varying(30) NOT NULL,
    nombre_campania character varying(100) NOT NULL,
    fecha_inicio timestamp(3) without time zone NOT NULL,
    fecha_fin timestamp(3) without time zone NOT NULL,
    presupuesto_maximo_descuentos numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: campanias_id_seq; Type: SEQUENCE; Schema: promos; Owner: -
--

ALTER TABLE promos.campanias ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME promos.campanias_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: cupones; Type: TABLE; Schema: promos; Owner: -
--

CREATE TABLE promos.cupones (
    id bigint NOT NULL,
    id_campania bigint NOT NULL,
    codigo_cupon character varying(30) NOT NULL,
    id_tipo_descuento bigint NOT NULL,
    valor_descuento numeric(12,2) NOT NULL,
    monto_minimo_compra numeric(12,2) DEFAULT 0.00 NOT NULL,
    limite_usos_totales integer NOT NULL,
    usos_actuales integer DEFAULT 0 NOT NULL,
    limite_usos_por_cliente integer DEFAULT 1 NOT NULL,
    fecha_expiracion timestamp(3) without time zone NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_promos_cup_val CHECK ((valor_descuento > (0)::numeric))
);


--
-- Name: cupones_categorias_excluidas; Type: TABLE; Schema: promos; Owner: -
--

CREATE TABLE promos.cupones_categorias_excluidas (
    id bigint NOT NULL,
    id_cupon bigint NOT NULL,
    id_categoria bigint NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: cupones_categorias_excluidas_id_seq; Type: SEQUENCE; Schema: promos; Owner: -
--

ALTER TABLE promos.cupones_categorias_excluidas ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME promos.cupones_categorias_excluidas_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: cupones_id_seq; Type: SEQUENCE; Schema: promos; Owner: -
--

ALTER TABLE promos.cupones ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME promos.cupones_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: redenciones_cupones; Type: TABLE; Schema: promos; Owner: -
--

CREATE TABLE promos.redenciones_cupones (
    id bigint NOT NULL,
    id_cupon bigint NOT NULL,
    id_cliente bigint NOT NULL,
    id_orden bigint NOT NULL,
    monto_ahorrado numeric(12,2) NOT NULL,
    fecha_aplicacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: redenciones_cupones_id_seq; Type: SEQUENCE; Schema: promos; Owner: -
--

ALTER TABLE promos.redenciones_cupones ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME promos.redenciones_cupones_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: reglas_elegibilidad_cupon; Type: TABLE; Schema: promos; Owner: -
--

CREATE TABLE promos.reglas_elegibilidad_cupon (
    id bigint NOT NULL,
    id_cupon bigint NOT NULL,
    solo_primera_compra boolean DEFAULT false NOT NULL,
    excluye_kits_promocionales boolean DEFAULT true NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: reglas_elegibilidad_cupon_id_seq; Type: SEQUENCE; Schema: promos; Owner: -
--

ALTER TABLE promos.reglas_elegibilidad_cupon ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME promos.reglas_elegibilidad_cupon_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ventas_flash_horarias; Type: TABLE; Schema: promos; Owner: -
--

CREATE TABLE promos.ventas_flash_horarias (
    id bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    precio_oferta_flash numeric(12,2) NOT NULL,
    stock_destinado_flash integer NOT NULL,
    stock_vendido_flash integer DEFAULT 0 NOT NULL,
    fecha_hora_inicio timestamp(3) without time zone NOT NULL,
    fecha_hora_fin timestamp(3) without time zone NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_promos_vfh_precio CHECK ((precio_oferta_flash > (0)::numeric)),
    CONSTRAINT ck_promos_vfh_stock CHECK ((stock_destinado_flash >= 1))
);


--
-- Name: ventas_flash_horarias_id_seq; Type: SEQUENCE; Schema: promos; Owner: -
--

ALTER TABLE promos.ventas_flash_horarias ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME promos.ventas_flash_horarias_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: dispositivos_confianza; Type: TABLE; Schema: seguridad; Owner: -
--

CREATE TABLE seguridad.dispositivos_confianza (
    id bigint NOT NULL,
    id_usuario bigint NOT NULL,
    fingerprint_dispositivo character varying(128) NOT NULL,
    nombre_dispositivo character varying(100) NOT NULL,
    sistema_operativo character varying(60) NOT NULL,
    navegador character varying(60) NOT NULL,
    es_confiable boolean DEFAULT true NOT NULL,
    ultimo_acceso timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: dispositivos_confianza_id_seq; Type: SEQUENCE; Schema: seguridad; Owner: -
--

ALTER TABLE seguridad.dispositivos_confianza ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME seguridad.dispositivos_confianza_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: historial_passwords; Type: TABLE; Schema: seguridad; Owner: -
--

CREATE TABLE seguridad.historial_passwords (
    id bigint NOT NULL,
    id_usuario bigint NOT NULL,
    password_hash character varying(255) NOT NULL,
    password_salt character varying(128) NOT NULL,
    algoritmo_hashing character varying(30) DEFAULT 'Argon2id'::character varying NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: historial_passwords_id_seq; Type: SEQUENCE; Schema: seguridad; Owner: -
--

ALTER TABLE seguridad.historial_passwords ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME seguridad.historial_passwords_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: intentos_login; Type: TABLE; Schema: seguridad; Owner: -
--

CREATE TABLE seguridad.intentos_login (
    id bigint NOT NULL,
    email_ingresado character varying(150) NOT NULL,
    id_usuario bigint,
    direccion_ip character varying(45) NOT NULL,
    pais_origen_ip character varying(60),
    user_agent character varying(350) NOT NULL,
    resultado character varying(20) NOT NULL,
    mensaje_detalle character varying(200),
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_seguridad_il_res CHECK (((resultado)::text = ANY ((ARRAY['EXITOSO'::character varying, 'PASSWORD_INVALIDO'::character varying, 'USUARIO_INEXISTENTE'::character varying, 'CUENTA_BLOQUEADA'::character varying, 'MFA_FALLIDO'::character varying])::text[])))
);


--
-- Name: intentos_login_id_seq; Type: SEQUENCE; Schema: seguridad; Owner: -
--

ALTER TABLE seguridad.intentos_login ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME seguridad.intentos_login_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: permisos; Type: TABLE; Schema: seguridad; Owner: -
--

CREATE TABLE seguridad.permisos (
    id bigint NOT NULL,
    clave_permiso character varying(60) NOT NULL,
    modulo_sistema character varying(50) NOT NULL,
    accion character varying(30) NOT NULL,
    descripcion character varying(255) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: permisos_id_seq; Type: SEQUENCE; Schema: seguridad; Owner: -
--

ALTER TABLE seguridad.permisos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME seguridad.permisos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: roles; Type: TABLE; Schema: seguridad; Owner: -
--

CREATE TABLE seguridad.roles (
    id bigint NOT NULL,
    codigo_rol character varying(30) NOT NULL,
    nombre_rol character varying(80) NOT NULL,
    descripcion character varying(255) NOT NULL,
    nivel_jerarquico integer NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_seguridad_roles_nivel CHECK (((nivel_jerarquico >= 1) AND (nivel_jerarquico <= 10)))
);


--
-- Name: roles_id_seq; Type: SEQUENCE; Schema: seguridad; Owner: -
--

ALTER TABLE seguridad.roles ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME seguridad.roles_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: roles_permisos; Type: TABLE; Schema: seguridad; Owner: -
--

CREATE TABLE seguridad.roles_permisos (
    id bigint NOT NULL,
    id_rol bigint NOT NULL,
    id_permiso bigint NOT NULL,
    permitir boolean DEFAULT true NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: roles_permisos_id_seq; Type: SEQUENCE; Schema: seguridad; Owner: -
--

ALTER TABLE seguridad.roles_permisos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME seguridad.roles_permisos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: sesiones_activas; Type: TABLE; Schema: seguridad; Owner: -
--

CREATE TABLE seguridad.sesiones_activas (
    id bigint NOT NULL,
    id_usuario bigint NOT NULL,
    token_sesion_hash character varying(128) NOT NULL,
    direccion_ip character varying(45) NOT NULL,
    user_agent character varying(350) NOT NULL,
    fecha_inicio timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    fecha_expiracion timestamp(3) without time zone NOT NULL,
    revocada boolean DEFAULT false NOT NULL,
    fecha_revocacion timestamp(3) without time zone,
    motivo_revocacion character varying(100),
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: sesiones_activas_id_seq; Type: SEQUENCE; Schema: seguridad; Owner: -
--

ALTER TABLE seguridad.sesiones_activas ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME seguridad.sesiones_activas_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tokens_recuperacion; Type: TABLE; Schema: seguridad; Owner: -
--

CREATE TABLE seguridad.tokens_recuperacion (
    id bigint NOT NULL,
    id_usuario bigint NOT NULL,
    token_hash character varying(128) NOT NULL,
    tipo_token character varying(30) NOT NULL,
    fecha_expiracion timestamp(3) without time zone NOT NULL,
    utilizado boolean DEFAULT false NOT NULL,
    fecha_utilizacion timestamp(3) without time zone,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_seguridad_tr_tipo CHECK (((tipo_token)::text = ANY ((ARRAY['RESET_PASSWORD'::character varying, 'VERIFICAR_EMAIL'::character varying, 'MFA_BACKUP'::character varying])::text[])))
);


--
-- Name: tokens_recuperacion_id_seq; Type: SEQUENCE; Schema: seguridad; Owner: -
--

ALTER TABLE seguridad.tokens_recuperacion ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME seguridad.tokens_recuperacion_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: usuarios; Type: TABLE; Schema: seguridad; Owner: -
--

CREATE TABLE seguridad.usuarios (
    id bigint NOT NULL,
    uuid_usuario uuid DEFAULT gen_random_uuid() NOT NULL,
    email character varying(150) NOT NULL,
    password_hash character varying(255) NOT NULL,
    password_salt character varying(128) NOT NULL,
    telefono_movil character varying(20),
    email_verificado boolean DEFAULT false NOT NULL,
    cuenta_bloqueada boolean DEFAULT false NOT NULL,
    fecha_bloqueo timestamp(3) without time zone,
    intentos_fallidos_consecutivos integer DEFAULT 0 NOT NULL,
    mfa_habilitado boolean DEFAULT false NOT NULL,
    mfa_secreto character varying(128),
    ultimo_login_exitoso timestamp(3) without time zone,
    ultimo_cambio_password timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: usuarios_id_seq; Type: SEQUENCE; Schema: seguridad; Owner: -
--

ALTER TABLE seguridad.usuarios ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME seguridad.usuarios_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: usuarios_roles; Type: TABLE; Schema: seguridad; Owner: -
--

CREATE TABLE seguridad.usuarios_roles (
    id bigint NOT NULL,
    id_usuario bigint NOT NULL,
    id_rol bigint NOT NULL,
    fecha_asignacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: usuarios_roles_id_seq; Type: SEQUENCE; Schema: seguridad; Owner: -
--

ALTER TABLE seguridad.usuarios_roles ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME seguridad.usuarios_roles_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: notificaciones_push_email; Type: TABLE; Schema: sistema; Owner: -
--

CREATE TABLE sistema.notificaciones_push_email (
    id bigint NOT NULL,
    id_usuario_destinatario bigint NOT NULL,
    tipo_canal character varying(20) NOT NULL,
    titulo_asunto character varying(150) NOT NULL,
    cuerpo_mensaje text NOT NULL,
    enviada boolean DEFAULT false NOT NULL,
    fecha_envio timestamp(3) without time zone,
    error_envio character varying(300),
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_sistema_npe_canal CHECK (((tipo_canal)::text = ANY ((ARRAY['EMAIL'::character varying, 'PUSH_APP'::character varying, 'SMS'::character varying, 'WHATSAPP'::character varying])::text[])))
);


--
-- Name: notificaciones_push_email_id_seq; Type: SEQUENCE; Schema: sistema; Owner: -
--

ALTER TABLE sistema.notificaciones_push_email ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME sistema.notificaciones_push_email_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: parametros_configuracion; Type: TABLE; Schema: sistema; Owner: -
--

CREATE TABLE sistema.parametros_configuracion (
    id bigint NOT NULL,
    clave_parametro character varying(60) NOT NULL,
    valor_parametro character varying(500) NOT NULL,
    tipo_dato character varying(20) NOT NULL,
    descripcion character varying(250) NOT NULL,
    es_modificable_en_caliente boolean DEFAULT true NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_sistema_pc_tipo CHECK (((tipo_dato)::text = ANY ((ARRAY['STRING'::character varying, 'INTEGER'::character varying, 'DECIMAL'::character varying, 'BOOLEAN'::character varying, 'JSON'::character varying])::text[])))
);


--
-- Name: parametros_configuracion_id_seq; Type: SEQUENCE; Schema: sistema; Owner: -
--

ALTER TABLE sistema.parametros_configuracion ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME sistema.parametros_configuracion_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: afiliados_influencers; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.afiliados_influencers (
    id bigint NOT NULL,
    codigo_afiliado character varying(30) NOT NULL,
    id_usuario bigint NOT NULL,
    nombre_canal_red_social character varying(100) NOT NULL,
    porcentaje_comision numeric(5,2) NOT NULL,
    clabe_interbancaria character varying(18) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_ai_com CHECK (((porcentaje_comision >= 1.00) AND (porcentaje_comision <= 30.00)))
);


--
-- Name: afiliados_influencers_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.afiliados_influencers ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.afiliados_influencers_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: carritos; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.carritos (
    id bigint NOT NULL,
    id_cliente bigint NOT NULL,
    token_sesion_carrito character varying(128) NOT NULL,
    fecha_ultima_actividad timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    convertido_a_orden boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: carritos_abandonados_seguimiento; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.carritos_abandonados_seguimiento (
    id bigint NOT NULL,
    id_carrito bigint NOT NULL,
    correo_recordatorio_enviado boolean DEFAULT false CONSTRAINT carritos_abandonados_seguim_correo_recordatorio_enviad_not_null NOT NULL,
    fecha_envio_recordatorio timestamp(3) without time zone,
    recuperado boolean DEFAULT false NOT NULL,
    monto_estimado_recuperable numeric(12,2) CONSTRAINT carritos_abandonados_seguim_monto_estimado_recuperable_not_null NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: carritos_abandonados_seguimiento_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.carritos_abandonados_seguimiento ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.carritos_abandonados_seguimiento_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: carritos_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.carritos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.carritos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: comisiones_afiliados; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.comisiones_afiliados (
    id bigint NOT NULL,
    id_afiliado bigint NOT NULL,
    id_orden bigint NOT NULL,
    monto_base_calculo numeric(12,2) NOT NULL,
    monto_comision numeric(12,2) NOT NULL,
    estado_pago character varying(20) NOT NULL,
    fecha_dispersion_pago timestamp(3) without time zone,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_ca_est CHECK (((estado_pago)::text = ANY ((ARRAY['PENDIENTE'::character varying, 'APROBADA'::character varying, 'PAGADA'::character varying, 'CANCELADA_POR_DEVOLUCION'::character varying])::text[])))
);


--
-- Name: comisiones_afiliados_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.comisiones_afiliados ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.comisiones_afiliados_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: estados_orden; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.estados_orden (
    id bigint NOT NULL,
    codigo_estado character varying(30) NOT NULL,
    nombre_estado character varying(60) NOT NULL,
    descripcion character varying(255) NOT NULL,
    es_terminal boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: estados_orden_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.estados_orden ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.estados_orden_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: frecuencias_suscripcion; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.frecuencias_suscripcion (
    id bigint NOT NULL,
    codigo_frecuencia character varying(20) NOT NULL,
    nombre character varying(50) NOT NULL,
    intervalo_dias integer NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_fs_dias CHECK (((intervalo_dias >= 15) AND (intervalo_dias <= 180)))
);


--
-- Name: frecuencias_suscripcion_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.frecuencias_suscripcion ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.frecuencias_suscripcion_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: items_carrito; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.items_carrito (
    id bigint NOT NULL,
    id_carrito bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    cantidad integer NOT NULL,
    precio_unitario_capturado numeric(12,2) NOT NULL,
    fecha_agregado timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_ic_cant CHECK ((cantidad >= 1))
);


--
-- Name: items_carrito_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.items_carrito ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.items_carrito_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: motivos_cancelacion_orden; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.motivos_cancelacion_orden (
    id bigint NOT NULL,
    codigo_motivo character varying(30) NOT NULL,
    descripcion_motivo character varying(200) NOT NULL,
    es_atribuible_cliente boolean DEFAULT true NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: motivos_cancelacion_orden_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.motivos_cancelacion_orden ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.motivos_cancelacion_orden_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ordenes; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.ordenes (
    id bigint NOT NULL,
    folio_orden character varying(40) NOT NULL,
    id_cliente bigint NOT NULL,
    id_estado_orden bigint NOT NULL,
    id_motivo_cancelacion bigint,
    id_direccion_envio bigint NOT NULL,
    id_direccion_facturacion bigint,
    fecha_orden timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    subtotal_bruto numeric(12,2) NOT NULL,
    total_descuentos numeric(12,2) DEFAULT 0.00 NOT NULL,
    total_impuestos_iva numeric(12,2) NOT NULL,
    costo_envio numeric(12,2) DEFAULT 0.00 NOT NULL,
    total_neto numeric(12,2) NOT NULL,
    moneda character varying(3) DEFAULT 'MXN'::character varying NOT NULL,
    requiere_factura boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_ord_iva CHECK ((total_impuestos_iva >= (0)::numeric)),
    CONSTRAINT ck_ventas_ord_sub CHECK ((subtotal_bruto >= (0)::numeric)),
    CONSTRAINT ck_ventas_ord_total CHECK ((total_neto > (0)::numeric))
);


--
-- Name: ordenes_descuentos; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.ordenes_descuentos (
    id bigint NOT NULL,
    id_orden bigint NOT NULL,
    id_tipo_descuento bigint NOT NULL,
    codigo_promocion_aplicado character varying(40) NOT NULL,
    monto_descontado numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: ordenes_descuentos_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.ordenes_descuentos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.ordenes_descuentos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ordenes_detalles; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.ordenes_detalles (
    id bigint NOT NULL,
    id_orden bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    numero_partida integer NOT NULL,
    cantidad_comprada integer NOT NULL,
    precio_unitario_venta numeric(12,2) NOT NULL,
    costo_unitario_historico numeric(12,2) NOT NULL,
    monto_descuento_aplicado numeric(12,2) DEFAULT 0.00 NOT NULL,
    subtotal_linea numeric(12,2) NOT NULL,
    tasa_iva_porcentual numeric(5,2) DEFAULT 16.00 NOT NULL,
    monto_iva_linea numeric(12,2) NOT NULL,
    total_linea numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_od_cant CHECK ((cantidad_comprada >= 1))
);


--
-- Name: ordenes_detalles_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.ordenes_detalles ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.ordenes_detalles_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ordenes_historial_estados; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.ordenes_historial_estados (
    id bigint NOT NULL,
    id_orden bigint NOT NULL,
    id_estado_orden bigint NOT NULL,
    comentario_operativo character varying(300) NOT NULL,
    fecha_registro timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: ordenes_historial_estados_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.ordenes_historial_estados ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.ordenes_historial_estados_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ordenes_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.ordenes ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.ordenes_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ordenes_impuestos; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.ordenes_impuestos (
    id bigint NOT NULL,
    id_orden bigint NOT NULL,
    tipo_impuesto character varying(10) NOT NULL,
    tasa_o_cuota numeric(6,4) NOT NULL,
    base_gravable numeric(12,2) NOT NULL,
    importe_impuesto numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_oi_tipo CHECK (((tipo_impuesto)::text = ANY ((ARRAY['002_IVA'::character varying, '003_IEPS'::character varying])::text[])))
);


--
-- Name: ordenes_impuestos_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.ordenes_impuestos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.ordenes_impuestos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ordenes_notas_instrucciones; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.ordenes_notas_instrucciones (
    id bigint NOT NULL,
    id_orden bigint NOT NULL,
    es_para_regalo boolean DEFAULT false NOT NULL,
    mensaje_tarjeta_regalo character varying(300),
    instrucciones_entrega_repartidor character varying(300),
    empaque_especial_ecologico boolean DEFAULT true NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: ordenes_notas_instrucciones_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.ordenes_notas_instrucciones ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.ordenes_notas_instrucciones_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ordenes_splits_almacen; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.ordenes_splits_almacen (
    id bigint NOT NULL,
    id_orden bigint NOT NULL,
    sub_folio_split character varying(45) NOT NULL,
    estado_split character varying(30) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_osa_est CHECK (((estado_split)::text = ANY ((ARRAY['PENDIENTE'::character varying, 'ASIGNADO'::character varying, 'SURTIENDO'::character varying, 'EMPAQUETADO'::character varying, 'EN_RUTA'::character varying])::text[])))
);


--
-- Name: ordenes_splits_almacen_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.ordenes_splits_almacen ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.ordenes_splits_almacen_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: planes_suscripcion; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.planes_suscripcion (
    id bigint NOT NULL,
    codigo_plan character varying(30) NOT NULL,
    nombre_plan character varying(100) NOT NULL,
    descripcion character varying(300) NOT NULL,
    precio_recurrente_base numeric(12,2) NOT NULL,
    descuento_porcentual_fidelidad numeric(5,2) DEFAULT 10.00 NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_ps_precio CHECK ((precio_recurrente_base > (0)::numeric))
);


--
-- Name: planes_suscripcion_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.planes_suscripcion ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.planes_suscripcion_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: regalos_por_compra_gwp; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.regalos_por_compra_gwp (
    id bigint NOT NULL,
    codigo_promocion_gwp character varying(30) NOT NULL,
    nombre_promocion character varying(100) NOT NULL,
    monto_minimo_requerido numeric(12,2) NOT NULL,
    id_variante_sku_regalo bigint NOT NULL,
    fecha_inicio timestamp(3) without time zone NOT NULL,
    fecha_fin timestamp(3) without time zone NOT NULL,
    stock_maximo_regalos integer NOT NULL,
    regalos_entregados integer DEFAULT 0 NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: regalos_por_compra_gwp_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.regalos_por_compra_gwp ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.regalos_por_compra_gwp_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: reservas_temporales_stock; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.reservas_temporales_stock (
    id bigint NOT NULL,
    id_carrito bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    cantidad_reservada integer NOT NULL,
    fecha_reserva timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    fecha_expiracion_reserva timestamp(3) without time zone NOT NULL,
    liberada boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_rts_cant CHECK ((cantidad_reservada >= 1))
);


--
-- Name: reservas_temporales_stock_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.reservas_temporales_stock ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.reservas_temporales_stock_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: suscripciones_bitacora_estados; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.suscripciones_bitacora_estados (
    id bigint NOT NULL,
    id_suscripcion_cliente bigint NOT NULL,
    estado_anterior character varying(20) NOT NULL,
    estado_nuevo character varying(20) NOT NULL,
    motivo_cambio character varying(255) NOT NULL,
    fecha_cambio timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: suscripciones_bitacora_estados_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.suscripciones_bitacora_estados ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.suscripciones_bitacora_estados_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: suscripciones_calendario_entregas; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.suscripciones_calendario_entregas (
    id bigint NOT NULL,
    id_suscripcion_cliente bigint CONSTRAINT suscripciones_calendario_entreg_id_suscripcion_cliente_not_null NOT NULL,
    fecha_programada_despacho date CONSTRAINT suscripciones_calendario_ent_fecha_programada_despacho_not_null NOT NULL,
    numero_ciclo_periodo integer NOT NULL,
    estado_despacho character varying(30) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_sce_est CHECK (((estado_despacho)::text = ANY ((ARRAY['PROGRAMADO'::character varying, 'COBRADO_PROCESANDO'::character varying, 'DESPACHADO'::character varying, 'OMITIDO_POR_CLIENTE'::character varying])::text[])))
);


--
-- Name: suscripciones_calendario_entregas_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.suscripciones_calendario_entregas ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.suscripciones_calendario_entregas_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: suscripciones_cliente; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.suscripciones_cliente (
    id bigint NOT NULL,
    folio_suscripcion character varying(35) NOT NULL,
    id_cliente bigint NOT NULL,
    id_plan_suscripcion bigint NOT NULL,
    id_frecuencia_suscripcion bigint NOT NULL,
    id_direccion_entrega bigint NOT NULL,
    id_metodo_tokenizado bigint NOT NULL,
    fecha_inicio date NOT NULL,
    proxima_fecha_cobro date NOT NULL,
    estado_suscripcion character varying(20) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_sc_est CHECK (((estado_suscripcion)::text = ANY ((ARRAY['ACTIVA'::character varying, 'PAUSADA'::character varying, 'CANCELADA'::character varying, 'PAGO_FALLIDO'::character varying])::text[])))
);


--
-- Name: suscripciones_cliente_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.suscripciones_cliente ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.suscripciones_cliente_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: suscripciones_items; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.suscripciones_items (
    id bigint NOT NULL,
    id_suscripcion_cliente bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    cantidad integer NOT NULL,
    precio_congelado_suscripcion numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_ventas_si_cant CHECK ((cantidad >= 1))
);


--
-- Name: suscripciones_items_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.suscripciones_items ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.suscripciones_items_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tipos_descuento; Type: TABLE; Schema: ventas; Owner: -
--

CREATE TABLE ventas.tipos_descuento (
    id bigint NOT NULL,
    codigo_descuento character varying(20) NOT NULL,
    nombre character varying(50) NOT NULL,
    descripcion character varying(200) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: tipos_descuento_id_seq; Type: SEQUENCE; Schema: ventas; Owner: -
--

ALTER TABLE ventas.tipos_descuento ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME ventas.tipos_descuento_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: alertas_caducidad_proxima; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.alertas_caducidad_proxima (
    id bigint NOT NULL,
    id_lote bigint NOT NULL,
    dias_restantes_vida_util integer NOT NULL,
    nivel_urgencia character varying(20) NOT NULL,
    accion_comercial_sugerida character varying(150) NOT NULL,
    atendida boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_wms_acp_urg CHECK (((nivel_urgencia)::text = ANY ((ARRAY['PREVENTIVA_90D'::character varying, 'MODERADA_60D'::character varying, 'CRITICA_30D'::character varying, 'EXPIRADO'::character varying])::text[])))
);


--
-- Name: alertas_caducidad_proxima_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.alertas_caducidad_proxima ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.alertas_caducidad_proxima_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: almacenes_cedis; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.almacenes_cedis (
    id bigint NOT NULL,
    codigo_almacen character varying(20) NOT NULL,
    nombre_almacen character varying(100) NOT NULL,
    calle_numero character varying(150) NOT NULL,
    codigo_postal character varying(10) NOT NULL,
    ciudad character varying(80) NOT NULL,
    capacidad_volumetrica_m3 numeric(10,2) NOT NULL,
    cuenta_con_cadena_frio boolean DEFAULT true NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: almacenes_cedis_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.almacenes_cedis ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.almacenes_cedis_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: conteos_ciclicos_auditoria; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.conteos_ciclicos_auditoria (
    id bigint NOT NULL,
    folio_auditoria character varying(35) NOT NULL,
    id_almacen bigint NOT NULL,
    fecha_conteo date NOT NULL,
    tipo_conteo character varying(20) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_wms_cca_tipo CHECK (((tipo_conteo)::text = ANY ((ARRAY['ALEATORIO'::character varying, 'ALTO_VALOR_SKU'::character varying, 'PROXIMO_A_CADUCAR'::character varying])::text[])))
);


--
-- Name: conteos_ciclicos_auditoria_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.conteos_ciclicos_auditoria ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.conteos_ciclicos_auditoria_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: conteos_ciclicos_detalles; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.conteos_ciclicos_detalles (
    id bigint NOT NULL,
    id_conteo_ciclico bigint NOT NULL,
    id_inventario_stock bigint NOT NULL,
    stock_sistema_teorico integer NOT NULL,
    stock_conteo_fisico integer NOT NULL,
    diferencia_piezas integer NOT NULL,
    justificacion_ajuste character varying(250),
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: conteos_ciclicos_detalles_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.conteos_ciclicos_detalles ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.conteos_ciclicos_detalles_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: inventario_lotes_ubicacion; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.inventario_lotes_ubicacion (
    id bigint NOT NULL,
    id_lote bigint NOT NULL,
    id_ubicacion bigint NOT NULL,
    stock_disponible integer NOT NULL,
    stock_apartado_pedidos integer DEFAULT 0 NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_wms_ilu_disp CHECK ((stock_disponible >= 0))
);


--
-- Name: inventario_lotes_ubicacion_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.inventario_lotes_ubicacion ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.inventario_lotes_ubicacion_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: kardex_movimientos; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.kardex_movimientos (
    id bigint NOT NULL,
    id_inventario_stock bigint NOT NULL,
    id_tipo_movimiento bigint NOT NULL,
    cantidad_movimiento integer NOT NULL,
    saldo_anterior integer NOT NULL,
    saldo_resultante integer NOT NULL,
    folio_documento_origen character varying(50) NOT NULL,
    costo_unitario_movimiento numeric(12,2) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_wms_km_cant CHECK ((cantidad_movimiento > 0))
);


--
-- Name: kardex_movimientos_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.kardex_movimientos ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.kardex_movimientos_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: lotes_fabricacion_sanitaria; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.lotes_fabricacion_sanitaria (
    id bigint NOT NULL,
    id_variante_sku bigint NOT NULL,
    numero_lote_fabricante character varying(60) NOT NULL,
    fecha_fabricacion date NOT NULL,
    fecha_caducidad date NOT NULL,
    certificado_calidad_lote_url character varying(300) CONSTRAINT lotes_fabricacion_sanitaria_certificado_calidad_lote_u_not_null NOT NULL,
    cuarentena_sanitaria boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: lotes_fabricacion_sanitaria_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.lotes_fabricacion_sanitaria ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.lotes_fabricacion_sanitaria_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: mermas_destruccion_sanitaria; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.mermas_destruccion_sanitaria (
    id bigint NOT NULL,
    folio_acta_destruccion character varying(35) NOT NULL,
    id_lote bigint NOT NULL,
    cantidad_unidades_destruidas integer CONSTRAINT mermas_destruccion_sanitari_cantidad_unidades_destruid_not_null NOT NULL,
    motivo_sanitario character varying(200) NOT NULL,
    empresa_manifiesto_ecologico character varying(120) CONSTRAINT mermas_destruccion_sanitari_empresa_manifiesto_ecologi_not_null NOT NULL,
    acta_circunstanciada_url character varying(300) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_wms_mds_cant CHECK ((cantidad_unidades_destruidas >= 1))
);


--
-- Name: mermas_destruccion_sanitaria_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.mermas_destruccion_sanitaria ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.mermas_destruccion_sanitaria_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: monitoreo_temperatura_humedad; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.monitoreo_temperatura_humedad (
    id bigint NOT NULL,
    id_zona_almacen bigint NOT NULL,
    codigo_sensor_iot character varying(30) NOT NULL,
    temperatura_registrada_celsius numeric(4,1) CONSTRAINT monitoreo_temperatura_humed_temperatura_registrada_cel_not_null NOT NULL,
    humedad_relativa_porcentaje numeric(4,1) CONSTRAINT monitoreo_temperatura_humed_humedad_relativa_porcentaj_not_null NOT NULL,
    alerta_fuera_de_rango boolean DEFAULT false NOT NULL,
    fecha_hora_lectura timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: monitoreo_temperatura_humedad_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.monitoreo_temperatura_humedad ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.monitoreo_temperatura_humedad_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: pasillos_ubicaciones; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.pasillos_ubicaciones (
    id bigint NOT NULL,
    id_zona_almacen bigint NOT NULL,
    codigo_ubicacion character varying(30) NOT NULL,
    peso_maximo_kg numeric(8,2) NOT NULL,
    es_bloqueada_auditoria boolean DEFAULT false NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: pasillos_ubicaciones_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.pasillos_ubicaciones ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.pasillos_ubicaciones_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: tipos_movimiento_inventario; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.tipos_movimiento_inventario (
    id bigint NOT NULL,
    codigo_movimiento character varying(20) NOT NULL,
    nombre_movimiento character varying(60) NOT NULL,
    signo_afectacion integer NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_wms_tmi_signo CHECK ((signo_afectacion = ANY (ARRAY[1, '-1'::integer])))
);


--
-- Name: tipos_movimiento_inventario_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.tipos_movimiento_inventario ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.tipos_movimiento_inventario_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: transferencias_almacenes; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.transferencias_almacenes (
    id bigint NOT NULL,
    folio_transferencia character varying(35) NOT NULL,
    id_almacen_origen bigint NOT NULL,
    id_almacen_destino bigint NOT NULL,
    estado_transferencia character varying(20) NOT NULL,
    fecha_despacho timestamp(3) without time zone,
    fecha_arribo timestamp(3) without time zone,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_wms_ta_est CHECK (((estado_transferencia)::text = ANY ((ARRAY['SOLICITADA'::character varying, 'EN_TRANSITO'::character varying, 'RECIBIDA_COMPLETA'::character varying, 'DISCREPANCIA'::character varying])::text[])))
);


--
-- Name: transferencias_almacenes_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.transferencias_almacenes ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.transferencias_almacenes_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: transferencias_detalles; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.transferencias_detalles (
    id bigint NOT NULL,
    id_transferencia bigint NOT NULL,
    id_lote bigint NOT NULL,
    cantidad_enviada integer NOT NULL,
    cantidad_recibida integer DEFAULT 0 NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint,
    CONSTRAINT ck_wms_td_cant CHECK ((cantidad_enviada >= 1))
);


--
-- Name: transferencias_detalles_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.transferencias_detalles ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.transferencias_detalles_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: zonas_almacen; Type: TABLE; Schema: wms; Owner: -
--

CREATE TABLE wms.zonas_almacen (
    id bigint NOT NULL,
    id_almacen bigint NOT NULL,
    codigo_zona character varying(20) NOT NULL,
    descripcion character varying(150) NOT NULL,
    temperatura_min_celsius numeric(4,1) NOT NULL,
    temperatura_max_celsius numeric(4,1) NOT NULL,
    activo boolean DEFAULT true NOT NULL,
    fecha_creacion timestamp(3) without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    creado_por bigint NOT NULL,
    fecha_modificacion timestamp(3) without time zone,
    modificado_por bigint,
    fecha_baja timestamp(3) without time zone,
    eliminado_por bigint
);


--
-- Name: zonas_almacen_id_seq; Type: SEQUENCE; Schema: wms; Owner: -
--

ALTER TABLE wms.zonas_almacen ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME wms.zonas_almacen_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: bitacora_cambios_datos pk_auditoria_cambios; Type: CONSTRAINT; Schema: auditoria; Owner: -
--

ALTER TABLE ONLY auditoria.bitacora_cambios_datos
    ADD CONSTRAINT pk_auditoria_cambios PRIMARY KEY (id);


--
-- Name: bitacora_seguridad_global pk_auditoria_seguridad; Type: CONSTRAINT; Schema: auditoria; Owner: -
--

ALTER TABLE ONLY auditoria.bitacora_seguridad_global
    ADD CONSTRAINT pk_auditoria_seguridad PRIMARY KEY (id);


--
-- Name: tipos_evento_sistema pk_auditoria_tipos_evento; Type: CONSTRAINT; Schema: auditoria; Owner: -
--

ALTER TABLE ONLY auditoria.tipos_evento_sistema
    ADD CONSTRAINT pk_auditoria_tipos_evento PRIMARY KEY (id);


--
-- Name: tipos_evento_sistema uq_auditoria_tes_codigo; Type: CONSTRAINT; Schema: auditoria; Owner: -
--

ALTER TABLE ONLY auditoria.tipos_evento_sistema
    ADD CONSTRAINT uq_auditoria_tes_codigo UNIQUE (codigo_evento);


--
-- Name: acabados_maquillaje pk_catalogo_acabados_maquillaje; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.acabados_maquillaje
    ADD CONSTRAINT pk_catalogo_acabados_maquillaje PRIMARY KEY (id);


--
-- Name: advertencias_contraindicaciones pk_catalogo_advertencias_contraindicaciones; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.advertencias_contraindicaciones
    ADD CONSTRAINT pk_catalogo_advertencias_contraindicaciones PRIMARY KEY (id);


--
-- Name: alergenos_ingrediente pk_catalogo_alergenos_ingrediente; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.alergenos_ingrediente
    ADD CONSTRAINT pk_catalogo_alergenos_ingrediente PRIMARY KEY (id);


--
-- Name: categorias pk_catalogo_categorias; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.categorias
    ADD CONSTRAINT pk_catalogo_categorias PRIMARY KEY (id);


--
-- Name: certificaciones_sanitarias pk_catalogo_certificaciones_sanitarias; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.certificaciones_sanitarias
    ADD CONSTRAINT pk_catalogo_certificaciones_sanitarias PRIMARY KEY (id);


--
-- Name: formula_ingredientes pk_catalogo_formula_ingredientes; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.formula_ingredientes
    ADD CONSTRAINT pk_catalogo_formula_ingredientes PRIMARY KEY (id);


--
-- Name: historial_precios_base pk_catalogo_historial_precios_base; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.historial_precios_base
    ADD CONSTRAINT pk_catalogo_historial_precios_base PRIMARY KEY (id);


--
-- Name: ingredientes_inci pk_catalogo_ingredientes_inci; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.ingredientes_inci
    ADD CONSTRAINT pk_catalogo_ingredientes_inci PRIMARY KEY (id);


--
-- Name: kits_items pk_catalogo_kits_items; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.kits_items
    ADD CONSTRAINT pk_catalogo_kits_items PRIMARY KEY (id);


--
-- Name: kits_sets pk_catalogo_kits_sets; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.kits_sets
    ADD CONSTRAINT pk_catalogo_kits_sets PRIMARY KEY (id);


--
-- Name: laboratorios_fabricantes pk_catalogo_laboratorios_fabricantes; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.laboratorios_fabricantes
    ADD CONSTRAINT pk_catalogo_laboratorios_fabricantes PRIMARY KEY (id);


--
-- Name: marcas pk_catalogo_marcas; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.marcas
    ADD CONSTRAINT pk_catalogo_marcas PRIMARY KEY (id);


--
-- Name: multimedia_variantes pk_catalogo_multimedia_variantes; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.multimedia_variantes
    ADD CONSTRAINT pk_catalogo_multimedia_variantes PRIMARY KEY (id);


--
-- Name: productos_maestros pk_catalogo_productos_maestros; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.productos_maestros
    ADD CONSTRAINT pk_catalogo_productos_maestros PRIMARY KEY (id);


--
-- Name: productos_relacionados pk_catalogo_productos_relacionados; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.productos_relacionados
    ADD CONSTRAINT pk_catalogo_productos_relacionados PRIMARY KEY (id);


--
-- Name: registros_sanitarios_cofepris pk_catalogo_registros_sanitarios_cofepris; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.registros_sanitarios_cofepris
    ADD CONSTRAINT pk_catalogo_registros_sanitarios_cofepris PRIMARY KEY (id);


--
-- Name: subcategorias pk_catalogo_subcategorias; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.subcategorias
    ADD CONSTRAINT pk_catalogo_subcategorias PRIMARY KEY (id);


--
-- Name: subtonos_maquillaje pk_catalogo_subtonos_maquillaje; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.subtonos_maquillaje
    ADD CONSTRAINT pk_catalogo_subtonos_maquillaje PRIMARY KEY (id);


--
-- Name: tipos_aplicacion pk_catalogo_tipos_aplicacion; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.tipos_aplicacion
    ADD CONSTRAINT pk_catalogo_tipos_aplicacion PRIMARY KEY (id);


--
-- Name: tonos_variante pk_catalogo_tonos_variante; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.tonos_variante
    ADD CONSTRAINT pk_catalogo_tonos_variante PRIMARY KEY (id);


--
-- Name: variantes_sku pk_catalogo_variantes_sku; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.variantes_sku
    ADD CONSTRAINT pk_catalogo_variantes_sku PRIMARY KEY (id);


--
-- Name: acabados_maquillaje uq_catalogo_acab_codigo; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.acabados_maquillaje
    ADD CONSTRAINT uq_catalogo_acab_codigo UNIQUE (codigo_acabado);


--
-- Name: categorias uq_catalogo_cat_codigo; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.categorias
    ADD CONSTRAINT uq_catalogo_cat_codigo UNIQUE (codigo_categoria);


--
-- Name: certificaciones_sanitarias uq_catalogo_cert_codigo; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.certificaciones_sanitarias
    ADD CONSTRAINT uq_catalogo_cert_codigo UNIQUE (codigo_certificacion);


--
-- Name: registros_sanitarios_cofepris uq_catalogo_cof_numero; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.registros_sanitarios_cofepris
    ADD CONSTRAINT uq_catalogo_cof_numero UNIQUE (numero_registro_sanitario);


--
-- Name: registros_sanitarios_cofepris uq_catalogo_cof_producto; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.registros_sanitarios_cofepris
    ADD CONSTRAINT uq_catalogo_cof_producto UNIQUE (id_producto);


--
-- Name: formula_ingredientes uq_catalogo_fi_producto_ingrediente; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.formula_ingredientes
    ADD CONSTRAINT uq_catalogo_fi_producto_ingrediente UNIQUE (id_producto, id_ingrediente);


--
-- Name: ingredientes_inci uq_catalogo_inci_nombre; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.ingredientes_inci
    ADD CONSTRAINT uq_catalogo_inci_nombre UNIQUE (nombre_inci);


--
-- Name: kits_items uq_catalogo_ki_kit_sku; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.kits_items
    ADD CONSTRAINT uq_catalogo_ki_kit_sku UNIQUE (id_kit, id_variante_sku);


--
-- Name: kits_sets uq_catalogo_kit_codigo; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.kits_sets
    ADD CONSTRAINT uq_catalogo_kit_codigo UNIQUE (codigo_kit);


--
-- Name: laboratorios_fabricantes uq_catalogo_lab_clave; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.laboratorios_fabricantes
    ADD CONSTRAINT uq_catalogo_lab_clave UNIQUE (clave_laboratorio);


--
-- Name: marcas uq_catalogo_marcas_codigo; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.marcas
    ADD CONSTRAINT uq_catalogo_marcas_codigo UNIQUE (codigo_marca);


--
-- Name: multimedia_variantes uq_catalogo_mv_sku_orden; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.multimedia_variantes
    ADD CONSTRAINT uq_catalogo_mv_sku_orden UNIQUE (id_variante_sku, numero_orden);


--
-- Name: productos_maestros uq_catalogo_pm_codigo; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.productos_maestros
    ADD CONSTRAINT uq_catalogo_pm_codigo UNIQUE (codigo_producto);


--
-- Name: productos_relacionados uq_catalogo_pr_origen_destino; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.productos_relacionados
    ADD CONSTRAINT uq_catalogo_pr_origen_destino UNIQUE (id_producto_origen, id_producto_destino);


--
-- Name: subcategorias uq_catalogo_subcat_codigo; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.subcategorias
    ADD CONSTRAINT uq_catalogo_subcat_codigo UNIQUE (codigo_subcategoria);


--
-- Name: subtonos_maquillaje uq_catalogo_subt_codigo; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.subtonos_maquillaje
    ADD CONSTRAINT uq_catalogo_subt_codigo UNIQUE (codigo_subtono);


--
-- Name: tipos_aplicacion uq_catalogo_ta_codigo; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.tipos_aplicacion
    ADD CONSTRAINT uq_catalogo_ta_codigo UNIQUE (codigo_aplicacion);


--
-- Name: tonos_variante uq_catalogo_tv_sku; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.tonos_variante
    ADD CONSTRAINT uq_catalogo_tv_sku UNIQUE (id_variante_sku);


--
-- Name: variantes_sku uq_catalogo_vsku_codigo; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.variantes_sku
    ADD CONSTRAINT uq_catalogo_vsku_codigo UNIQUE (sku_codigo);


--
-- Name: variantes_sku uq_catalogo_vsku_ean; Type: CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.variantes_sku
    ADD CONSTRAINT uq_catalogo_vsku_ean UNIQUE (codigo_barras_ean13);


--
-- Name: cliente_condiciones pk_clientes_cliente_condiciones; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.cliente_condiciones
    ADD CONSTRAINT pk_clientes_cliente_condiciones PRIMARY KEY (id);


--
-- Name: clientes pk_clientes_clientes; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.clientes
    ADD CONSTRAINT pk_clientes_clientes PRIMARY KEY (id);


--
-- Name: condiciones_dermatologicas pk_clientes_condiciones_dermatologicas; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.condiciones_dermatologicas
    ADD CONSTRAINT pk_clientes_condiciones_dermatologicas PRIMARY KEY (id);


--
-- Name: consentimientos_privacidad pk_clientes_consentimientos_privacidad; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.consentimientos_privacidad
    ADD CONSTRAINT pk_clientes_consentimientos_privacidad PRIMARY KEY (id);


--
-- Name: cuestionarios_diagnostico pk_clientes_cuestionarios_diagnostico; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.cuestionarios_diagnostico
    ADD CONSTRAINT pk_clientes_cuestionarios_diagnostico PRIMARY KEY (id);


--
-- Name: direcciones pk_clientes_direcciones; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.direcciones
    ADD CONSTRAINT pk_clientes_direcciones PRIMARY KEY (id);


--
-- Name: evaluaciones_diagnostico pk_clientes_evaluaciones_diagnostico; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.evaluaciones_diagnostico
    ADD CONSTRAINT pk_clientes_evaluaciones_diagnostico PRIMARY KEY (id);


--
-- Name: metodos_pago_tokenizados pk_clientes_metodos_pago_tokenizados; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.metodos_pago_tokenizados
    ADD CONSTRAINT pk_clientes_metodos_pago_tokenizados PRIMARY KEY (id);


--
-- Name: opciones_pregunta pk_clientes_opciones_pregunta; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.opciones_pregunta
    ADD CONSTRAINT pk_clientes_opciones_pregunta PRIMARY KEY (id);


--
-- Name: perfil_cutaneo pk_clientes_perfil_cutaneo; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.perfil_cutaneo
    ADD CONSTRAINT pk_clientes_perfil_cutaneo PRIMARY KEY (id);


--
-- Name: preferencias_comunicacion pk_clientes_preferencias_comunicacion; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.preferencias_comunicacion
    ADD CONSTRAINT pk_clientes_preferencias_comunicacion PRIMARY KEY (id);


--
-- Name: preguntas_diagnostico pk_clientes_preguntas_diagnostico; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.preguntas_diagnostico
    ADD CONSTRAINT pk_clientes_preguntas_diagnostico PRIMARY KEY (id);


--
-- Name: respuestas_evaluacion pk_clientes_respuestas_evaluacion; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.respuestas_evaluacion
    ADD CONSTRAINT pk_clientes_respuestas_evaluacion PRIMARY KEY (id);


--
-- Name: solicitudes_arco pk_clientes_solicitudes_arco; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.solicitudes_arco
    ADD CONSTRAINT pk_clientes_solicitudes_arco PRIMARY KEY (id);


--
-- Name: tipos_piel pk_clientes_tipos_piel; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.tipos_piel
    ADD CONSTRAINT pk_clientes_tipos_piel PRIMARY KEY (id);


--
-- Name: solicitudes_arco uq_clientes_arco_folio; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.solicitudes_arco
    ADD CONSTRAINT uq_clientes_arco_folio UNIQUE (folio_solicitud);


--
-- Name: cliente_condiciones uq_clientes_cc_cliente_condicion; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.cliente_condiciones
    ADD CONSTRAINT uq_clientes_cc_cliente_condicion UNIQUE (id_cliente, id_condicion_dermatologica);


--
-- Name: condiciones_dermatologicas uq_clientes_cd_codigo; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.condiciones_dermatologicas
    ADD CONSTRAINT uq_clientes_cd_codigo UNIQUE (codigo_condicion);


--
-- Name: cuestionarios_diagnostico uq_clientes_cdiag_codigo; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.cuestionarios_diagnostico
    ADD CONSTRAINT uq_clientes_cdiag_codigo UNIQUE (codigo_cuestionario);


--
-- Name: clientes uq_clientes_cli_usuario; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.clientes
    ADD CONSTRAINT uq_clientes_cli_usuario UNIQUE (id_usuario);


--
-- Name: metodos_pago_tokenizados uq_clientes_mpt_token; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.metodos_pago_tokenizados
    ADD CONSTRAINT uq_clientes_mpt_token UNIQUE (token_tarjeta_pasarela);


--
-- Name: opciones_pregunta uq_clientes_op_pregunta_clave; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.opciones_pregunta
    ADD CONSTRAINT uq_clientes_op_pregunta_clave UNIQUE (id_pregunta, clave_opcion);


--
-- Name: perfil_cutaneo uq_clientes_pc_cliente; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.perfil_cutaneo
    ADD CONSTRAINT uq_clientes_pc_cliente UNIQUE (id_cliente);


--
-- Name: preferencias_comunicacion uq_clientes_pcom_cliente; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.preferencias_comunicacion
    ADD CONSTRAINT uq_clientes_pcom_cliente UNIQUE (id_cliente);


--
-- Name: preguntas_diagnostico uq_clientes_pd_orden; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.preguntas_diagnostico
    ADD CONSTRAINT uq_clientes_pd_orden UNIQUE (id_cuestionario, numero_orden);


--
-- Name: respuestas_evaluacion uq_clientes_re_eval_preg; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.respuestas_evaluacion
    ADD CONSTRAINT uq_clientes_re_eval_preg UNIQUE (id_evaluacion, id_pregunta, id_opcion_seleccionada);


--
-- Name: tipos_piel uq_clientes_tp_codigo; Type: CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.tipos_piel
    ADD CONSTRAINT uq_clientes_tp_codigo UNIQUE (codigo_piel);


--
-- Name: contactos_proveedor pk_compras_contactos_prov; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.contactos_proveedor
    ADD CONSTRAINT pk_compras_contactos_prov PRIMARY KEY (id);


--
-- Name: estados_orden_compra pk_compras_estados_oc; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.estados_orden_compra
    ADD CONSTRAINT pk_compras_estados_oc PRIMARY KEY (id);


--
-- Name: inspecciones_sanitarias_qa pk_compras_inspecciones_qa; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.inspecciones_sanitarias_qa
    ADD CONSTRAINT pk_compras_inspecciones_qa PRIMARY KEY (id);


--
-- Name: ordenes_compra_detalles pk_compras_oc_detalles; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.ordenes_compra_detalles
    ADD CONSTRAINT pk_compras_oc_detalles PRIMARY KEY (id);


--
-- Name: ordenes_compra pk_compras_ordenes_compra; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.ordenes_compra
    ADD CONSTRAINT pk_compras_ordenes_compra PRIMARY KEY (id);


--
-- Name: proveedor_productos pk_compras_proveedor_sku; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.proveedor_productos
    ADD CONSTRAINT pk_compras_proveedor_sku PRIMARY KEY (id);


--
-- Name: proveedores pk_compras_proveedores; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.proveedores
    ADD CONSTRAINT pk_compras_proveedores PRIMARY KEY (id);


--
-- Name: recepciones_mercancia pk_compras_recepciones; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.recepciones_mercancia
    ADD CONSTRAINT pk_compras_recepciones PRIMARY KEY (id);


--
-- Name: recepciones_detalles pk_compras_recepciones_det; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.recepciones_detalles
    ADD CONSTRAINT pk_compras_recepciones_det PRIMARY KEY (id);


--
-- Name: requisiciones pk_compras_requisiciones; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.requisiciones
    ADD CONSTRAINT pk_compras_requisiciones PRIMARY KEY (id);


--
-- Name: requisiciones_detalles pk_compras_requisiciones_det; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.requisiciones_detalles
    ADD CONSTRAINT pk_compras_requisiciones_det PRIMARY KEY (id);


--
-- Name: proveedor_slas pk_compras_slas; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.proveedor_slas
    ADD CONSTRAINT pk_compras_slas PRIMARY KEY (id);


--
-- Name: estados_orden_compra uq_compras_eoc_codigo; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.estados_orden_compra
    ADD CONSTRAINT uq_compras_eoc_codigo UNIQUE (codigo_estado);


--
-- Name: ordenes_compra uq_compras_oc_folio; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.ordenes_compra
    ADD CONSTRAINT uq_compras_oc_folio UNIQUE (folio_orden_compra);


--
-- Name: ordenes_compra_detalles uq_compras_ocd_oc_sku; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.ordenes_compra_detalles
    ADD CONSTRAINT uq_compras_ocd_oc_sku UNIQUE (id_orden_compra, id_variante_sku);


--
-- Name: proveedor_productos uq_compras_pp_prov_sku; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.proveedor_productos
    ADD CONSTRAINT uq_compras_pp_prov_sku UNIQUE (id_proveedor, id_variante_sku);


--
-- Name: proveedores uq_compras_prov_codigo; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.proveedores
    ADD CONSTRAINT uq_compras_prov_codigo UNIQUE (codigo_proveedor);


--
-- Name: proveedores uq_compras_prov_rfc; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.proveedores
    ADD CONSTRAINT uq_compras_prov_rfc UNIQUE (rfc_proveedor);


--
-- Name: requisiciones_detalles uq_compras_rd_req_sku; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.requisiciones_detalles
    ADD CONSTRAINT uq_compras_rd_req_sku UNIQUE (id_requisicion, id_variante_sku);


--
-- Name: requisiciones uq_compras_req_folio; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.requisiciones
    ADD CONSTRAINT uq_compras_req_folio UNIQUE (folio_requisicion);


--
-- Name: recepciones_mercancia uq_compras_rm_folio; Type: CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.recepciones_mercancia
    ADD CONSTRAINT uq_compras_rm_folio UNIQUE (folio_recepcion);


--
-- Name: listas_deseos pk_comunidad_listas_deseos; Type: CONSTRAINT; Schema: comunidad; Owner: -
--

ALTER TABLE ONLY comunidad.listas_deseos
    ADD CONSTRAINT pk_comunidad_listas_deseos PRIMARY KEY (id);


--
-- Name: rutinas_belleza pk_comunidad_rutinas_belleza; Type: CONSTRAINT; Schema: comunidad; Owner: -
--

ALTER TABLE ONLY comunidad.rutinas_belleza
    ADD CONSTRAINT pk_comunidad_rutinas_belleza PRIMARY KEY (id);


--
-- Name: rutinas_pasos pk_comunidad_rutinas_pasos; Type: CONSTRAINT; Schema: comunidad; Owner: -
--

ALTER TABLE ONLY comunidad.rutinas_pasos
    ADD CONSTRAINT pk_comunidad_rutinas_pasos PRIMARY KEY (id);


--
-- Name: rutinas_productos pk_comunidad_rutinas_productos; Type: CONSTRAINT; Schema: comunidad; Owner: -
--

ALTER TABLE ONLY comunidad.rutinas_productos
    ADD CONSTRAINT pk_comunidad_rutinas_productos PRIMARY KEY (id);


--
-- Name: rutinas_pasos uq_comunidad_rp_rutina_paso; Type: CONSTRAINT; Schema: comunidad; Owner: -
--

ALTER TABLE ONLY comunidad.rutinas_pasos
    ADD CONSTRAINT uq_comunidad_rp_rutina_paso UNIQUE (id_rutina, numero_paso);


--
-- Name: rutinas_productos uq_comunidad_rprod_paso_sku; Type: CONSTRAINT; Schema: comunidad; Owner: -
--

ALTER TABLE ONLY comunidad.rutinas_productos
    ADD CONSTRAINT uq_comunidad_rprod_paso_sku UNIQUE (id_rutina_paso, id_variante_sku);


--
-- Name: paquetes_contenido_lotes pk_envios_contenido_lotes; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.paquetes_contenido_lotes
    ADD CONSTRAINT pk_envios_contenido_lotes PRIMARY KEY (id);


--
-- Name: despachos_orden pk_envios_despachos; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.despachos_orden
    ADD CONSTRAINT pk_envios_despachos PRIMARY KEY (id);


--
-- Name: eventos_tracking_bitacora pk_envios_eventos_tracking; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.eventos_tracking_bitacora
    ADD CONSTRAINT pk_envios_eventos_tracking PRIMARY KEY (id);


--
-- Name: guias_rastreo pk_envios_guias; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.guias_rastreo
    ADD CONSTRAINT pk_envios_guias PRIMARY KEY (id);


--
-- Name: incidencias_logisticas pk_envios_incidencias; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.incidencias_logisticas
    ADD CONSTRAINT pk_envios_incidencias PRIMARY KEY (id);


--
-- Name: intentos_entrega_fallidos pk_envios_intentos_fallidos; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.intentos_entrega_fallidos
    ADD CONSTRAINT pk_envios_intentos_fallidos PRIMARY KEY (id);


--
-- Name: paquetes_bultos pk_envios_paquetes; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.paquetes_bultos
    ADD CONSTRAINT pk_envios_paquetes PRIMARY KEY (id);


--
-- Name: puntos_recoleccion_pickup pk_envios_pickup; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.puntos_recoleccion_pickup
    ADD CONSTRAINT pk_envios_pickup PRIMARY KEY (id);


--
-- Name: seguros_mercancia pk_envios_seguros; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.seguros_mercancia
    ADD CONSTRAINT pk_envios_seguros PRIMARY KEY (id);


--
-- Name: tarifas_zonas_postales pk_envios_tarifas; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.tarifas_zonas_postales
    ADD CONSTRAINT pk_envios_tarifas PRIMARY KEY (id);


--
-- Name: tipos_servicio_envio pk_envios_tipos_servicio; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.tipos_servicio_envio
    ADD CONSTRAINT pk_envios_tipos_servicio PRIMARY KEY (id);


--
-- Name: transportistas_paqueterias pk_envios_transportistas; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.transportistas_paqueterias
    ADD CONSTRAINT pk_envios_transportistas PRIMARY KEY (id);


--
-- Name: despachos_orden uq_envios_do_folio; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.despachos_orden
    ADD CONSTRAINT uq_envios_do_folio UNIQUE (folio_despacho);


--
-- Name: guias_rastreo uq_envios_gr_guia; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.guias_rastreo
    ADD CONSTRAINT uq_envios_gr_guia UNIQUE (numero_guia_tracking);


--
-- Name: paquetes_bultos uq_envios_pb_codigo; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.paquetes_bultos
    ADD CONSTRAINT uq_envios_pb_codigo UNIQUE (codigo_bulto);


--
-- Name: puntos_recoleccion_pickup uq_envios_prp_codigo; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.puntos_recoleccion_pickup
    ADD CONSTRAINT uq_envios_prp_codigo UNIQUE (codigo_locker);


--
-- Name: seguros_mercancia uq_envios_sm_despacho; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.seguros_mercancia
    ADD CONSTRAINT uq_envios_sm_despacho UNIQUE (id_despacho);


--
-- Name: transportistas_paqueterias uq_envios_tp_codigo; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.transportistas_paqueterias
    ADD CONSTRAINT uq_envios_tp_codigo UNIQUE (codigo_transportista);


--
-- Name: tipos_servicio_envio uq_envios_tse_codigo; Type: CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.tipos_servicio_envio
    ADD CONSTRAINT uq_envios_tse_codigo UNIQUE (codigo_servicio);


--
-- Name: cancelaciones_cfdi pk_fiscal_cancelaciones; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.cancelaciones_cfdi
    ADD CONSTRAINT pk_fiscal_cancelaciones PRIMARY KEY (id);


--
-- Name: complementos_pago pk_fiscal_complementos_pago; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.complementos_pago
    ADD CONSTRAINT pk_fiscal_complementos_pago PRIMARY KEY (id);


--
-- Name: datos_fiscales_cliente pk_fiscal_datos_fiscales; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.datos_fiscales_cliente
    ADD CONSTRAINT pk_fiscal_datos_fiscales PRIMARY KEY (id);


--
-- Name: facturas_cfdi pk_fiscal_facturas; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.facturas_cfdi
    ADD CONSTRAINT pk_fiscal_facturas PRIMARY KEY (id);


--
-- Name: facturas_partidas pk_fiscal_facturas_partidas; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.facturas_partidas
    ADD CONSTRAINT pk_fiscal_facturas_partidas PRIMARY KEY (id);


--
-- Name: notas_credito pk_fiscal_notas_credito; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.notas_credito
    ADD CONSTRAINT pk_fiscal_notas_credito PRIMARY KEY (id);


--
-- Name: regimenes_sat pk_fiscal_regimenes_sat; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.regimenes_sat
    ADD CONSTRAINT pk_fiscal_regimenes_sat PRIMARY KEY (id);


--
-- Name: usos_cfdi pk_fiscal_usos_cfdi; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.usos_cfdi
    ADD CONSTRAINT pk_fiscal_usos_cfdi PRIMARY KEY (id);


--
-- Name: complementos_pago uq_fiscal_cp_uuid; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.complementos_pago
    ADD CONSTRAINT uq_fiscal_cp_uuid UNIQUE (uuid_sat_complemento);


--
-- Name: facturas_cfdi uq_fiscal_fcfdi_uuid; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.facturas_cfdi
    ADD CONSTRAINT uq_fiscal_fcfdi_uuid UNIQUE (uuid_sat_fiscal);


--
-- Name: notas_credito uq_fiscal_nc_uuid; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.notas_credito
    ADD CONSTRAINT uq_fiscal_nc_uuid UNIQUE (uuid_sat_nota_credito);


--
-- Name: regimenes_sat uq_fiscal_rs_clave; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.regimenes_sat
    ADD CONSTRAINT uq_fiscal_rs_clave UNIQUE (clave_regimen_sat);


--
-- Name: usos_cfdi uq_fiscal_uc_clave; Type: CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.usos_cfdi
    ADD CONSTRAINT uq_fiscal_uc_clave UNIQUE (clave_uso_cfdi);


--
-- Name: billetera_electronica pk_pagos_billetera; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.billetera_electronica
    ADD CONSTRAINT pk_pagos_billetera PRIMARY KEY (id);


--
-- Name: contracargos_chargebacks pk_pagos_contracargos; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.contracargos_chargebacks
    ADD CONSTRAINT pk_pagos_contracargos PRIMARY KEY (id);


--
-- Name: evaluaciones_antifraude pk_pagos_evaluaciones_fraude; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.evaluaciones_antifraude
    ADD CONSTRAINT pk_pagos_evaluaciones_fraude PRIMARY KEY (id);


--
-- Name: tarjetas_regalo_giftcards pk_pagos_giftcards; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.tarjetas_regalo_giftcards
    ADD CONSTRAINT pk_pagos_giftcards PRIMARY KEY (id);


--
-- Name: intentos_cobro pk_pagos_intentos_cobro; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.intentos_cobro
    ADD CONSTRAINT pk_pagos_intentos_cobro PRIMARY KEY (id);


--
-- Name: metodos_pago pk_pagos_metodos_pago; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.metodos_pago
    ADD CONSTRAINT pk_pagos_metodos_pago PRIMARY KEY (id);


--
-- Name: movimientos_billetera pk_pagos_movimientos_billetera; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.movimientos_billetera
    ADD CONSTRAINT pk_pagos_movimientos_billetera PRIMARY KEY (id);


--
-- Name: proveedores_pasarela pk_pagos_proveedores_pasarela; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.proveedores_pasarela
    ADD CONSTRAINT pk_pagos_proveedores_pasarela PRIMARY KEY (id);


--
-- Name: redenciones_giftcards pk_pagos_redenciones_giftcard; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.redenciones_giftcards
    ADD CONSTRAINT pk_pagos_redenciones_giftcard PRIMARY KEY (id);


--
-- Name: reembolsos_transaccion pk_pagos_reembolsos; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.reembolsos_transaccion
    ADD CONSTRAINT pk_pagos_reembolsos PRIMARY KEY (id);


--
-- Name: reglas_antifraude pk_pagos_reglas_antifraude; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.reglas_antifraude
    ADD CONSTRAINT pk_pagos_reglas_antifraude PRIMARY KEY (id);


--
-- Name: split_multipagos pk_pagos_split_multipagos; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.split_multipagos
    ADD CONSTRAINT pk_pagos_split_multipagos PRIMARY KEY (id);


--
-- Name: transacciones pk_pagos_transacciones; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.transacciones
    ADD CONSTRAINT pk_pagos_transacciones PRIMARY KEY (id);


--
-- Name: billetera_electronica uq_pagos_be_cliente; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.billetera_electronica
    ADD CONSTRAINT uq_pagos_be_cliente UNIQUE (id_cliente);


--
-- Name: contracargos_chargebacks uq_pagos_cc_disputa; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.contracargos_chargebacks
    ADD CONSTRAINT uq_pagos_cc_disputa UNIQUE (folio_disputa_pasarela);


--
-- Name: evaluaciones_antifraude uq_pagos_ea_orden; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.evaluaciones_antifraude
    ADD CONSTRAINT uq_pagos_ea_orden UNIQUE (id_orden);


--
-- Name: tarjetas_regalo_giftcards uq_pagos_gc_hash; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.tarjetas_regalo_giftcards
    ADD CONSTRAINT uq_pagos_gc_hash UNIQUE (codigo_giftcard_hash);


--
-- Name: metodos_pago uq_pagos_mp_codigo; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.metodos_pago
    ADD CONSTRAINT uq_pagos_mp_codigo UNIQUE (codigo_metodo);


--
-- Name: proveedores_pasarela uq_pagos_pp_codigo; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.proveedores_pasarela
    ADD CONSTRAINT uq_pagos_pp_codigo UNIQUE (codigo_pasarela);


--
-- Name: reglas_antifraude uq_pagos_ra_codigo; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.reglas_antifraude
    ADD CONSTRAINT uq_pagos_ra_codigo UNIQUE (codigo_regla);


--
-- Name: reembolsos_transaccion uq_pagos_reemb_folio; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.reembolsos_transaccion
    ADD CONSTRAINT uq_pagos_reemb_folio UNIQUE (folio_reembolso_pasarela);


--
-- Name: transacciones uq_pagos_tx_folio; Type: CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.transacciones
    ADD CONSTRAINT uq_pagos_tx_folio UNIQUE (folio_transaccion);


--
-- Name: reportes_farmacovigilancia pk_postventa_farmacovigilancia; Type: CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.reportes_farmacovigilancia
    ADD CONSTRAINT pk_postventa_farmacovigilancia PRIMARY KEY (id);


--
-- Name: inspeccion_sanitaria_retorno pk_postventa_inspeccion_retorno; Type: CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.inspeccion_sanitaria_retorno
    ADD CONSTRAINT pk_postventa_inspeccion_retorno PRIMARY KEY (id);


--
-- Name: motivos_devolucion_rma pk_postventa_motivos_rma; Type: CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.motivos_devolucion_rma
    ADD CONSTRAINT pk_postventa_motivos_rma PRIMARY KEY (id);


--
-- Name: rma_detalles pk_postventa_rma_detalles; Type: CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.rma_detalles
    ADD CONSTRAINT pk_postventa_rma_detalles PRIMARY KEY (id);


--
-- Name: solicitudes_rma pk_postventa_solicitudes_rma; Type: CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.solicitudes_rma
    ADD CONSTRAINT pk_postventa_solicitudes_rma PRIMARY KEY (id);


--
-- Name: tickets_soporte pk_postventa_tickets; Type: CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.tickets_soporte
    ADD CONSTRAINT pk_postventa_tickets PRIMARY KEY (id);


--
-- Name: tickets_mensajes pk_postventa_tickets_mensajes; Type: CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.tickets_mensajes
    ADD CONSTRAINT pk_postventa_tickets_mensajes PRIMARY KEY (id);


--
-- Name: inspeccion_sanitaria_retorno uq_postventa_isr_rmadetalle; Type: CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.inspeccion_sanitaria_retorno
    ADD CONSTRAINT uq_postventa_isr_rmadetalle UNIQUE (id_rma_detalle);


--
-- Name: motivos_devolucion_rma uq_postventa_mr_codigo; Type: CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.motivos_devolucion_rma
    ADD CONSTRAINT uq_postventa_mr_codigo UNIQUE (codigo_motivo);


--
-- Name: reportes_farmacovigilancia uq_postventa_rf_folio; Type: CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.reportes_farmacovigilancia
    ADD CONSTRAINT uq_postventa_rf_folio UNIQUE (folio_cofepris_ram);


--
-- Name: solicitudes_rma uq_postventa_srma_folio; Type: CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.solicitudes_rma
    ADD CONSTRAINT uq_postventa_srma_folio UNIQUE (folio_rma);


--
-- Name: tickets_soporte uq_postventa_ts_folio; Type: CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.tickets_soporte
    ADD CONSTRAINT uq_postventa_ts_folio UNIQUE (folio_ticket);


--
-- Name: campanias pk_promos_campanias; Type: CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.campanias
    ADD CONSTRAINT pk_promos_campanias PRIMARY KEY (id);


--
-- Name: cupones pk_promos_cupones; Type: CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.cupones
    ADD CONSTRAINT pk_promos_cupones PRIMARY KEY (id);


--
-- Name: cupones_categorias_excluidas pk_promos_cupones_exclusiones; Type: CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.cupones_categorias_excluidas
    ADD CONSTRAINT pk_promos_cupones_exclusiones PRIMARY KEY (id);


--
-- Name: redenciones_cupones pk_promos_redenciones_cupones; Type: CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.redenciones_cupones
    ADD CONSTRAINT pk_promos_redenciones_cupones PRIMARY KEY (id);


--
-- Name: reglas_elegibilidad_cupon pk_promos_reglas_cupon; Type: CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.reglas_elegibilidad_cupon
    ADD CONSTRAINT pk_promos_reglas_cupon PRIMARY KEY (id);


--
-- Name: ventas_flash_horarias pk_promos_ventas_flash; Type: CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.ventas_flash_horarias
    ADD CONSTRAINT pk_promos_ventas_flash PRIMARY KEY (id);


--
-- Name: campanias uq_promos_camp_codigo; Type: CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.campanias
    ADD CONSTRAINT uq_promos_camp_codigo UNIQUE (codigo_campania);


--
-- Name: cupones_categorias_excluidas uq_promos_cce_cupon_cat; Type: CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.cupones_categorias_excluidas
    ADD CONSTRAINT uq_promos_cce_cupon_cat UNIQUE (id_cupon, id_categoria);


--
-- Name: cupones uq_promos_cup_codigo; Type: CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.cupones
    ADD CONSTRAINT uq_promos_cup_codigo UNIQUE (codigo_cupon);


--
-- Name: reglas_elegibilidad_cupon uq_promos_rec_cupon; Type: CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.reglas_elegibilidad_cupon
    ADD CONSTRAINT uq_promos_rec_cupon UNIQUE (id_cupon);


--
-- Name: dispositivos_confianza pk_seguridad_dispositivos_confianza; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.dispositivos_confianza
    ADD CONSTRAINT pk_seguridad_dispositivos_confianza PRIMARY KEY (id);


--
-- Name: historial_passwords pk_seguridad_historial_passwords; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.historial_passwords
    ADD CONSTRAINT pk_seguridad_historial_passwords PRIMARY KEY (id);


--
-- Name: intentos_login pk_seguridad_intentos_login; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.intentos_login
    ADD CONSTRAINT pk_seguridad_intentos_login PRIMARY KEY (id);


--
-- Name: permisos pk_seguridad_permisos; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.permisos
    ADD CONSTRAINT pk_seguridad_permisos PRIMARY KEY (id);


--
-- Name: roles pk_seguridad_roles; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.roles
    ADD CONSTRAINT pk_seguridad_roles PRIMARY KEY (id);


--
-- Name: roles_permisos pk_seguridad_roles_permisos; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.roles_permisos
    ADD CONSTRAINT pk_seguridad_roles_permisos PRIMARY KEY (id);


--
-- Name: sesiones_activas pk_seguridad_sesiones_activas; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.sesiones_activas
    ADD CONSTRAINT pk_seguridad_sesiones_activas PRIMARY KEY (id);


--
-- Name: tokens_recuperacion pk_seguridad_tokens_recuperacion; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.tokens_recuperacion
    ADD CONSTRAINT pk_seguridad_tokens_recuperacion PRIMARY KEY (id);


--
-- Name: usuarios pk_seguridad_usuarios; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.usuarios
    ADD CONSTRAINT pk_seguridad_usuarios PRIMARY KEY (id);


--
-- Name: usuarios_roles pk_seguridad_usuarios_roles; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.usuarios_roles
    ADD CONSTRAINT pk_seguridad_usuarios_roles PRIMARY KEY (id);


--
-- Name: dispositivos_confianza uq_seguridad_dc_fingerprint; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.dispositivos_confianza
    ADD CONSTRAINT uq_seguridad_dc_fingerprint UNIQUE (id_usuario, fingerprint_dispositivo);


--
-- Name: permisos uq_seguridad_permisos_clave; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.permisos
    ADD CONSTRAINT uq_seguridad_permisos_clave UNIQUE (clave_permiso);


--
-- Name: roles uq_seguridad_roles_codigo; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.roles
    ADD CONSTRAINT uq_seguridad_roles_codigo UNIQUE (codigo_rol);


--
-- Name: roles_permisos uq_seguridad_roles_permisos; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.roles_permisos
    ADD CONSTRAINT uq_seguridad_roles_permisos UNIQUE (id_rol, id_permiso);


--
-- Name: sesiones_activas uq_seguridad_sa_token; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.sesiones_activas
    ADD CONSTRAINT uq_seguridad_sa_token UNIQUE (token_sesion_hash);


--
-- Name: tokens_recuperacion uq_seguridad_tr_token; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.tokens_recuperacion
    ADD CONSTRAINT uq_seguridad_tr_token UNIQUE (token_hash);


--
-- Name: usuarios uq_seguridad_usuarios_email; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.usuarios
    ADD CONSTRAINT uq_seguridad_usuarios_email UNIQUE (email);


--
-- Name: usuarios_roles uq_seguridad_usuarios_roles; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.usuarios_roles
    ADD CONSTRAINT uq_seguridad_usuarios_roles UNIQUE (id_usuario, id_rol);


--
-- Name: usuarios uq_seguridad_usuarios_uuid; Type: CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.usuarios
    ADD CONSTRAINT uq_seguridad_usuarios_uuid UNIQUE (uuid_usuario);


--
-- Name: notificaciones_push_email pk_sistema_notificaciones; Type: CONSTRAINT; Schema: sistema; Owner: -
--

ALTER TABLE ONLY sistema.notificaciones_push_email
    ADD CONSTRAINT pk_sistema_notificaciones PRIMARY KEY (id);


--
-- Name: parametros_configuracion pk_sistema_parametros; Type: CONSTRAINT; Schema: sistema; Owner: -
--

ALTER TABLE ONLY sistema.parametros_configuracion
    ADD CONSTRAINT pk_sistema_parametros PRIMARY KEY (id);


--
-- Name: parametros_configuracion uq_sistema_pc_clave; Type: CONSTRAINT; Schema: sistema; Owner: -
--

ALTER TABLE ONLY sistema.parametros_configuracion
    ADD CONSTRAINT uq_sistema_pc_clave UNIQUE (clave_parametro);


--
-- Name: afiliados_influencers pk_ventas_afiliados; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.afiliados_influencers
    ADD CONSTRAINT pk_ventas_afiliados PRIMARY KEY (id);


--
-- Name: carritos pk_ventas_carritos; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.carritos
    ADD CONSTRAINT pk_ventas_carritos PRIMARY KEY (id);


--
-- Name: carritos_abandonados_seguimiento pk_ventas_carritos_abandonados; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.carritos_abandonados_seguimiento
    ADD CONSTRAINT pk_ventas_carritos_abandonados PRIMARY KEY (id);


--
-- Name: comisiones_afiliados pk_ventas_comisiones; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.comisiones_afiliados
    ADD CONSTRAINT pk_ventas_comisiones PRIMARY KEY (id);


--
-- Name: estados_orden pk_ventas_estados_orden; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.estados_orden
    ADD CONSTRAINT pk_ventas_estados_orden PRIMARY KEY (id);


--
-- Name: frecuencias_suscripcion pk_ventas_frecuencias_suscripcion; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.frecuencias_suscripcion
    ADD CONSTRAINT pk_ventas_frecuencias_suscripcion PRIMARY KEY (id);


--
-- Name: items_carrito pk_ventas_items_carrito; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.items_carrito
    ADD CONSTRAINT pk_ventas_items_carrito PRIMARY KEY (id);


--
-- Name: motivos_cancelacion_orden pk_ventas_motivos_cancelacion_orden; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.motivos_cancelacion_orden
    ADD CONSTRAINT pk_ventas_motivos_cancelacion_orden PRIMARY KEY (id);


--
-- Name: ordenes pk_ventas_ordenes; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes
    ADD CONSTRAINT pk_ventas_ordenes PRIMARY KEY (id);


--
-- Name: ordenes_descuentos pk_ventas_ordenes_descuentos; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_descuentos
    ADD CONSTRAINT pk_ventas_ordenes_descuentos PRIMARY KEY (id);


--
-- Name: ordenes_detalles pk_ventas_ordenes_detalles; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_detalles
    ADD CONSTRAINT pk_ventas_ordenes_detalles PRIMARY KEY (id);


--
-- Name: ordenes_historial_estados pk_ventas_ordenes_historial; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_historial_estados
    ADD CONSTRAINT pk_ventas_ordenes_historial PRIMARY KEY (id);


--
-- Name: ordenes_impuestos pk_ventas_ordenes_impuestos; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_impuestos
    ADD CONSTRAINT pk_ventas_ordenes_impuestos PRIMARY KEY (id);


--
-- Name: ordenes_notas_instrucciones pk_ventas_ordenes_notas; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_notas_instrucciones
    ADD CONSTRAINT pk_ventas_ordenes_notas PRIMARY KEY (id);


--
-- Name: ordenes_splits_almacen pk_ventas_ordenes_splits; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_splits_almacen
    ADD CONSTRAINT pk_ventas_ordenes_splits PRIMARY KEY (id);


--
-- Name: planes_suscripcion pk_ventas_planes_suscripcion; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.planes_suscripcion
    ADD CONSTRAINT pk_ventas_planes_suscripcion PRIMARY KEY (id);


--
-- Name: regalos_por_compra_gwp pk_ventas_regalos_gwp; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.regalos_por_compra_gwp
    ADD CONSTRAINT pk_ventas_regalos_gwp PRIMARY KEY (id);


--
-- Name: reservas_temporales_stock pk_ventas_reservas_stock; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.reservas_temporales_stock
    ADD CONSTRAINT pk_ventas_reservas_stock PRIMARY KEY (id);


--
-- Name: suscripciones_bitacora_estados pk_ventas_suscripciones_bitacora; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_bitacora_estados
    ADD CONSTRAINT pk_ventas_suscripciones_bitacora PRIMARY KEY (id);


--
-- Name: suscripciones_calendario_entregas pk_ventas_suscripciones_cal; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_calendario_entregas
    ADD CONSTRAINT pk_ventas_suscripciones_cal PRIMARY KEY (id);


--
-- Name: suscripciones_cliente pk_ventas_suscripciones_cliente; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_cliente
    ADD CONSTRAINT pk_ventas_suscripciones_cliente PRIMARY KEY (id);


--
-- Name: suscripciones_items pk_ventas_suscripciones_items; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_items
    ADD CONSTRAINT pk_ventas_suscripciones_items PRIMARY KEY (id);


--
-- Name: tipos_descuento pk_ventas_tipos_descuento; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.tipos_descuento
    ADD CONSTRAINT pk_ventas_tipos_descuento PRIMARY KEY (id);


--
-- Name: afiliados_influencers uq_ventas_ai_codigo; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.afiliados_influencers
    ADD CONSTRAINT uq_ventas_ai_codigo UNIQUE (codigo_afiliado);


--
-- Name: comisiones_afiliados uq_ventas_ca_orden; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.comisiones_afiliados
    ADD CONSTRAINT uq_ventas_ca_orden UNIQUE (id_orden);


--
-- Name: carritos uq_ventas_carr_token; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.carritos
    ADD CONSTRAINT uq_ventas_carr_token UNIQUE (token_sesion_carrito);


--
-- Name: carritos_abandonados_seguimiento uq_ventas_cas_carrito; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.carritos_abandonados_seguimiento
    ADD CONSTRAINT uq_ventas_cas_carrito UNIQUE (id_carrito);


--
-- Name: estados_orden uq_ventas_eo_codigo; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.estados_orden
    ADD CONSTRAINT uq_ventas_eo_codigo UNIQUE (codigo_estado);


--
-- Name: frecuencias_suscripcion uq_ventas_fs_codigo; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.frecuencias_suscripcion
    ADD CONSTRAINT uq_ventas_fs_codigo UNIQUE (codigo_frecuencia);


--
-- Name: regalos_por_compra_gwp uq_ventas_gwp_codigo; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.regalos_por_compra_gwp
    ADD CONSTRAINT uq_ventas_gwp_codigo UNIQUE (codigo_promocion_gwp);


--
-- Name: items_carrito uq_ventas_ic_carrito_sku; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.items_carrito
    ADD CONSTRAINT uq_ventas_ic_carrito_sku UNIQUE (id_carrito, id_variante_sku);


--
-- Name: motivos_cancelacion_orden uq_ventas_mc_codigo; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.motivos_cancelacion_orden
    ADD CONSTRAINT uq_ventas_mc_codigo UNIQUE (codigo_motivo);


--
-- Name: ordenes_detalles uq_ventas_od_partida; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_detalles
    ADD CONSTRAINT uq_ventas_od_partida UNIQUE (id_orden, numero_partida);


--
-- Name: ordenes_notas_instrucciones uq_ventas_oni_orden; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_notas_instrucciones
    ADD CONSTRAINT uq_ventas_oni_orden UNIQUE (id_orden);


--
-- Name: ordenes uq_ventas_ord_folio; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes
    ADD CONSTRAINT uq_ventas_ord_folio UNIQUE (folio_orden);


--
-- Name: ordenes_splits_almacen uq_ventas_osa_subfolio; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_splits_almacen
    ADD CONSTRAINT uq_ventas_osa_subfolio UNIQUE (sub_folio_split);


--
-- Name: planes_suscripcion uq_ventas_ps_codigo; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.planes_suscripcion
    ADD CONSTRAINT uq_ventas_ps_codigo UNIQUE (codigo_plan);


--
-- Name: suscripciones_cliente uq_ventas_sc_folio; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_cliente
    ADD CONSTRAINT uq_ventas_sc_folio UNIQUE (folio_suscripcion);


--
-- Name: suscripciones_calendario_entregas uq_ventas_sce_susc_ciclo; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_calendario_entregas
    ADD CONSTRAINT uq_ventas_sce_susc_ciclo UNIQUE (id_suscripcion_cliente, numero_ciclo_periodo);


--
-- Name: suscripciones_items uq_ventas_si_susc_sku; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_items
    ADD CONSTRAINT uq_ventas_si_susc_sku UNIQUE (id_suscripcion_cliente, id_variante_sku);


--
-- Name: tipos_descuento uq_ventas_td_codigo; Type: CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.tipos_descuento
    ADD CONSTRAINT uq_ventas_td_codigo UNIQUE (codigo_descuento);


--
-- Name: alertas_caducidad_proxima pk_wms_alertas_caducidad; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.alertas_caducidad_proxima
    ADD CONSTRAINT pk_wms_alertas_caducidad PRIMARY KEY (id);


--
-- Name: almacenes_cedis pk_wms_almacenes; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.almacenes_cedis
    ADD CONSTRAINT pk_wms_almacenes PRIMARY KEY (id);


--
-- Name: conteos_ciclicos_auditoria pk_wms_conteos_auditoria; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.conteos_ciclicos_auditoria
    ADD CONSTRAINT pk_wms_conteos_auditoria PRIMARY KEY (id);


--
-- Name: conteos_ciclicos_detalles pk_wms_conteos_detalles; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.conteos_ciclicos_detalles
    ADD CONSTRAINT pk_wms_conteos_detalles PRIMARY KEY (id);


--
-- Name: inventario_lotes_ubicacion pk_wms_inventario_stock; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.inventario_lotes_ubicacion
    ADD CONSTRAINT pk_wms_inventario_stock PRIMARY KEY (id);


--
-- Name: kardex_movimientos pk_wms_kardex; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.kardex_movimientos
    ADD CONSTRAINT pk_wms_kardex PRIMARY KEY (id);


--
-- Name: lotes_fabricacion_sanitaria pk_wms_lotes; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.lotes_fabricacion_sanitaria
    ADD CONSTRAINT pk_wms_lotes PRIMARY KEY (id);


--
-- Name: mermas_destruccion_sanitaria pk_wms_mermas_destruccion; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.mermas_destruccion_sanitaria
    ADD CONSTRAINT pk_wms_mermas_destruccion PRIMARY KEY (id);


--
-- Name: monitoreo_temperatura_humedad pk_wms_monitoreo_iot; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.monitoreo_temperatura_humedad
    ADD CONSTRAINT pk_wms_monitoreo_iot PRIMARY KEY (id);


--
-- Name: tipos_movimiento_inventario pk_wms_tipos_movimiento; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.tipos_movimiento_inventario
    ADD CONSTRAINT pk_wms_tipos_movimiento PRIMARY KEY (id);


--
-- Name: transferencias_almacenes pk_wms_transferencias; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.transferencias_almacenes
    ADD CONSTRAINT pk_wms_transferencias PRIMARY KEY (id);


--
-- Name: transferencias_detalles pk_wms_transferencias_det; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.transferencias_detalles
    ADD CONSTRAINT pk_wms_transferencias_det PRIMARY KEY (id);


--
-- Name: pasillos_ubicaciones pk_wms_ubicaciones; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.pasillos_ubicaciones
    ADD CONSTRAINT pk_wms_ubicaciones PRIMARY KEY (id);


--
-- Name: zonas_almacen pk_wms_zonas; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.zonas_almacen
    ADD CONSTRAINT pk_wms_zonas PRIMARY KEY (id);


--
-- Name: conteos_ciclicos_auditoria uq_wms_cca_folio; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.conteos_ciclicos_auditoria
    ADD CONSTRAINT uq_wms_cca_folio UNIQUE (folio_auditoria);


--
-- Name: almacenes_cedis uq_wms_cedis_codigo; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.almacenes_cedis
    ADD CONSTRAINT uq_wms_cedis_codigo UNIQUE (codigo_almacen);


--
-- Name: inventario_lotes_ubicacion uq_wms_ilu_lote_ubic; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.inventario_lotes_ubicacion
    ADD CONSTRAINT uq_wms_ilu_lote_ubic UNIQUE (id_lote, id_ubicacion);


--
-- Name: lotes_fabricacion_sanitaria uq_wms_lfs_sku_lote; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.lotes_fabricacion_sanitaria
    ADD CONSTRAINT uq_wms_lfs_sku_lote UNIQUE (id_variante_sku, numero_lote_fabricante);


--
-- Name: mermas_destruccion_sanitaria uq_wms_mds_folio; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.mermas_destruccion_sanitaria
    ADD CONSTRAINT uq_wms_mds_folio UNIQUE (folio_acta_destruccion);


--
-- Name: pasillos_ubicaciones uq_wms_pu_codigo; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.pasillos_ubicaciones
    ADD CONSTRAINT uq_wms_pu_codigo UNIQUE (codigo_ubicacion);


--
-- Name: transferencias_almacenes uq_wms_ta_folio; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.transferencias_almacenes
    ADD CONSTRAINT uq_wms_ta_folio UNIQUE (folio_transferencia);


--
-- Name: tipos_movimiento_inventario uq_wms_tmi_codigo; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.tipos_movimiento_inventario
    ADD CONSTRAINT uq_wms_tmi_codigo UNIQUE (codigo_movimiento);


--
-- Name: zonas_almacen uq_wms_za_almacen_zona; Type: CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.zonas_almacen
    ADD CONSTRAINT uq_wms_za_almacen_zona UNIQUE (id_almacen, codigo_zona);


--
-- Name: ix_auditoria_cambios_tipo_fecha; Type: INDEX; Schema: auditoria; Owner: -
--

CREATE INDEX ix_auditoria_cambios_tipo_fecha ON auditoria.bitacora_cambios_datos USING btree (tipo_operacion, fecha_creacion);


--
-- Name: ix_catalogo_alergenos_ing_riesgo; Type: INDEX; Schema: catalogo; Owner: -
--

CREATE INDEX ix_catalogo_alergenos_ing_riesgo ON catalogo.alergenos_ingrediente USING btree (id_ingrediente, clasificacion_riesgo);


--
-- Name: ix_catalogo_formula_prod_ing; Type: INDEX; Schema: catalogo; Owner: -
--

CREATE INDEX ix_catalogo_formula_prod_ing ON catalogo.formula_ingredientes USING btree (id_producto, id_ingrediente);


--
-- Name: ix_catalogo_productos_marca_sub; Type: INDEX; Schema: catalogo; Owner: -
--

CREATE INDEX ix_catalogo_productos_marca_sub ON catalogo.productos_maestros USING btree (id_marca, id_subcategoria, id_laboratorio);


--
-- Name: ix_catalogo_variantes_prod_act; Type: INDEX; Schema: catalogo; Owner: -
--

CREATE INDEX ix_catalogo_variantes_prod_act ON catalogo.variantes_sku USING btree (id_producto, activo);


--
-- Name: ix_clientes_clientes_usuario_act; Type: INDEX; Schema: clientes; Owner: -
--

CREATE INDEX ix_clientes_clientes_usuario_act ON clientes.clientes USING btree (id_usuario, activo);


--
-- Name: ix_clientes_condiciones_cli; Type: INDEX; Schema: clientes; Owner: -
--

CREATE INDEX ix_clientes_condiciones_cli ON clientes.cliente_condiciones USING btree (id_cliente, id_condicion_dermatologica);


--
-- Name: ix_compras_oc_prov_fecha; Type: INDEX; Schema: compras; Owner: -
--

CREATE INDEX ix_compras_oc_prov_fecha ON compras.ordenes_compra USING btree (id_proveedor, fecha_emision);


--
-- Name: ix_compras_qa_detalle_dictamen; Type: INDEX; Schema: compras; Owner: -
--

CREATE INDEX ix_compras_qa_detalle_dictamen ON compras.inspecciones_sanitarias_qa USING btree (id_recepcion_detalle, dictamen_qa);


--
-- Name: ix_compras_recep_oc_fecha; Type: INDEX; Schema: compras; Owner: -
--

CREATE INDEX ix_compras_recep_oc_fecha ON compras.recepciones_mercancia USING btree (id_orden_compra, fecha_ingreso_muelle);


--
-- Name: ix_envios_despachos_split_est; Type: INDEX; Schema: envios; Owner: -
--

CREATE INDEX ix_envios_despachos_split_est ON envios.despachos_orden USING btree (id_orden_split, estado_envio);


--
-- Name: ix_fiscal_facturas_orden_estado; Type: INDEX; Schema: fiscal; Owner: -
--

CREATE INDEX ix_fiscal_facturas_orden_estado ON fiscal.facturas_cfdi USING btree (id_orden, estado_cfdi);


--
-- Name: ix_pagos_antifraude_orden_riesgo; Type: INDEX; Schema: pagos; Owner: -
--

CREATE INDEX ix_pagos_antifraude_orden_riesgo ON pagos.evaluaciones_antifraude USING btree (id_orden, nivel_riesgo, score_riesgo_total);


--
-- Name: ix_pagos_tx_orden_estado; Type: INDEX; Schema: pagos; Owner: -
--

CREATE INDEX ix_pagos_tx_orden_estado ON pagos.transacciones USING btree (id_orden, estado_pago);


--
-- Name: ix_postventa_rma_orden_motivo; Type: INDEX; Schema: postventa; Owner: -
--

CREATE INDEX ix_postventa_rma_orden_motivo ON postventa.solicitudes_rma USING btree (id_orden, id_motivo_rma, estado_rma);


--
-- Name: ix_promos_cupones_camp_activo; Type: INDEX; Schema: promos; Owner: -
--

CREATE INDEX ix_promos_cupones_camp_activo ON promos.cupones USING btree (id_campania, activo);


--
-- Name: ix_promos_redenciones_cup_ord; Type: INDEX; Schema: promos; Owner: -
--

CREATE INDEX ix_promos_redenciones_cup_ord ON promos.redenciones_cupones USING btree (id_cupon, id_orden);


--
-- Name: ix_seguridad_intentos_login_ip; Type: INDEX; Schema: seguridad; Owner: -
--

CREATE INDEX ix_seguridad_intentos_login_ip ON seguridad.intentos_login USING btree (direccion_ip, fecha_creacion);


--
-- Name: ix_seguridad_sesiones_usuario_rev; Type: INDEX; Schema: seguridad; Owner: -
--

CREATE INDEX ix_seguridad_sesiones_usuario_rev ON seguridad.sesiones_activas USING btree (id_usuario, revocada, fecha_expiracion);


--
-- Name: ix_seguridad_usuarios_activo_email; Type: INDEX; Schema: seguridad; Owner: -
--

CREATE INDEX ix_seguridad_usuarios_activo_email ON seguridad.usuarios USING btree (activo, email);


--
-- Name: ix_seguridad_usuarios_roles_ur; Type: INDEX; Schema: seguridad; Owner: -
--

CREATE INDEX ix_seguridad_usuarios_roles_ur ON seguridad.usuarios_roles USING btree (id_usuario, id_rol);


--
-- Name: ix_ventas_ordenes_cliente_fecha; Type: INDEX; Schema: ventas; Owner: -
--

CREATE INDEX ix_ventas_ordenes_cliente_fecha ON ventas.ordenes USING btree (id_cliente, fecha_orden);


--
-- Name: ix_ventas_ordenes_det_orden_sku; Type: INDEX; Schema: ventas; Owner: -
--

CREATE INDEX ix_ventas_ordenes_det_orden_sku ON ventas.ordenes_detalles USING btree (id_orden, id_variante_sku);


--
-- Name: ix_ventas_ordenes_estado_activo; Type: INDEX; Schema: ventas; Owner: -
--

CREATE INDEX ix_ventas_ordenes_estado_activo ON ventas.ordenes USING btree (id_estado_orden, activo);


--
-- Name: ix_ventas_suscrip_cal_susc_est; Type: INDEX; Schema: ventas; Owner: -
--

CREATE INDEX ix_ventas_suscrip_cal_susc_est ON ventas.suscripciones_calendario_entregas USING btree (id_suscripcion_cliente, estado_despacho);


--
-- Name: ix_ventas_suscrip_cliente_est; Type: INDEX; Schema: ventas; Owner: -
--

CREATE INDEX ix_ventas_suscrip_cliente_est ON ventas.suscripciones_cliente USING btree (id_cliente, estado_suscripcion);


--
-- Name: ix_wms_alertas_lote_atendida; Type: INDEX; Schema: wms; Owner: -
--

CREATE INDEX ix_wms_alertas_lote_atendida ON wms.alertas_caducidad_proxima USING btree (id_lote, atendida, dias_restantes_vida_util);


--
-- Name: ix_wms_inv_lote_ubicacion; Type: INDEX; Schema: wms; Owner: -
--

CREATE INDEX ix_wms_inv_lote_ubicacion ON wms.inventario_lotes_ubicacion USING btree (id_lote, id_ubicacion);


--
-- Name: ix_wms_lotes_sku_caducidad; Type: INDEX; Schema: wms; Owner: -
--

CREATE INDEX ix_wms_lotes_sku_caducidad ON wms.lotes_fabricacion_sanitaria USING btree (id_variante_sku, fecha_caducidad);


--
-- Name: ix_wms_telemetria_zona_fecha; Type: INDEX; Schema: wms; Owner: -
--

CREATE INDEX ix_wms_telemetria_zona_fecha ON wms.monitoreo_temperatura_humedad USING btree (id_zona_almacen, alerta_fuera_de_rango, fecha_hora_lectura);


--
-- Name: bitacora_cambios_datos fk_auditoria_bcd_usuario; Type: FK CONSTRAINT; Schema: auditoria; Owner: -
--

ALTER TABLE ONLY auditoria.bitacora_cambios_datos
    ADD CONSTRAINT fk_auditoria_bcd_usuario FOREIGN KEY (creado_por) REFERENCES seguridad.usuarios(id);


--
-- Name: bitacora_seguridad_global fk_auditoria_bsg_tipo; Type: FK CONSTRAINT; Schema: auditoria; Owner: -
--

ALTER TABLE ONLY auditoria.bitacora_seguridad_global
    ADD CONSTRAINT fk_auditoria_bsg_tipo FOREIGN KEY (id_tipo_evento) REFERENCES auditoria.tipos_evento_sistema(id);


--
-- Name: bitacora_seguridad_global fk_auditoria_bsg_usuario; Type: FK CONSTRAINT; Schema: auditoria; Owner: -
--

ALTER TABLE ONLY auditoria.bitacora_seguridad_global
    ADD CONSTRAINT fk_auditoria_bsg_usuario FOREIGN KEY (id_usuario) REFERENCES seguridad.usuarios(id);


--
-- Name: advertencias_contraindicaciones fk_catalogo_adv_producto; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.advertencias_contraindicaciones
    ADD CONSTRAINT fk_catalogo_adv_producto FOREIGN KEY (id_producto) REFERENCES catalogo.productos_maestros(id);


--
-- Name: alergenos_ingrediente fk_catalogo_ai_ingrediente; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.alergenos_ingrediente
    ADD CONSTRAINT fk_catalogo_ai_ingrediente FOREIGN KEY (id_ingrediente) REFERENCES catalogo.ingredientes_inci(id);


--
-- Name: categorias fk_catalogo_cat_padre; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.categorias
    ADD CONSTRAINT fk_catalogo_cat_padre FOREIGN KEY (id_categoria_padre) REFERENCES catalogo.categorias(id);


--
-- Name: registros_sanitarios_cofepris fk_catalogo_cof_producto; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.registros_sanitarios_cofepris
    ADD CONSTRAINT fk_catalogo_cof_producto FOREIGN KEY (id_producto) REFERENCES catalogo.productos_maestros(id);


--
-- Name: formula_ingredientes fk_catalogo_fi_ingrediente; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.formula_ingredientes
    ADD CONSTRAINT fk_catalogo_fi_ingrediente FOREIGN KEY (id_ingrediente) REFERENCES catalogo.ingredientes_inci(id);


--
-- Name: formula_ingredientes fk_catalogo_fi_producto; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.formula_ingredientes
    ADD CONSTRAINT fk_catalogo_fi_producto FOREIGN KEY (id_producto) REFERENCES catalogo.productos_maestros(id);


--
-- Name: historial_precios_base fk_catalogo_hp_sku; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.historial_precios_base
    ADD CONSTRAINT fk_catalogo_hp_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: kits_items fk_catalogo_ki_kit; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.kits_items
    ADD CONSTRAINT fk_catalogo_ki_kit FOREIGN KEY (id_kit) REFERENCES catalogo.kits_sets(id);


--
-- Name: kits_items fk_catalogo_ki_sku; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.kits_items
    ADD CONSTRAINT fk_catalogo_ki_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: multimedia_variantes fk_catalogo_mv_sku; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.multimedia_variantes
    ADD CONSTRAINT fk_catalogo_mv_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: productos_maestros fk_catalogo_pm_aplicacion; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.productos_maestros
    ADD CONSTRAINT fk_catalogo_pm_aplicacion FOREIGN KEY (id_tipo_aplicacion) REFERENCES catalogo.tipos_aplicacion(id);


--
-- Name: productos_maestros fk_catalogo_pm_certificacion; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.productos_maestros
    ADD CONSTRAINT fk_catalogo_pm_certificacion FOREIGN KEY (id_certificacion_sanitaria) REFERENCES catalogo.certificaciones_sanitarias(id);


--
-- Name: productos_maestros fk_catalogo_pm_lab; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.productos_maestros
    ADD CONSTRAINT fk_catalogo_pm_lab FOREIGN KEY (id_laboratorio) REFERENCES catalogo.laboratorios_fabricantes(id);


--
-- Name: productos_maestros fk_catalogo_pm_marca; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.productos_maestros
    ADD CONSTRAINT fk_catalogo_pm_marca FOREIGN KEY (id_marca) REFERENCES catalogo.marcas(id);


--
-- Name: productos_maestros fk_catalogo_pm_subcat; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.productos_maestros
    ADD CONSTRAINT fk_catalogo_pm_subcat FOREIGN KEY (id_subcategoria) REFERENCES catalogo.subcategorias(id);


--
-- Name: productos_relacionados fk_catalogo_pr_destino; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.productos_relacionados
    ADD CONSTRAINT fk_catalogo_pr_destino FOREIGN KEY (id_producto_destino) REFERENCES catalogo.productos_maestros(id);


--
-- Name: productos_relacionados fk_catalogo_pr_origen; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.productos_relacionados
    ADD CONSTRAINT fk_catalogo_pr_origen FOREIGN KEY (id_producto_origen) REFERENCES catalogo.productos_maestros(id);


--
-- Name: subcategorias fk_catalogo_subcat_categoria; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.subcategorias
    ADD CONSTRAINT fk_catalogo_subcat_categoria FOREIGN KEY (id_categoria) REFERENCES catalogo.categorias(id);


--
-- Name: tonos_variante fk_catalogo_tv_acabado; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.tonos_variante
    ADD CONSTRAINT fk_catalogo_tv_acabado FOREIGN KEY (id_acabado) REFERENCES catalogo.acabados_maquillaje(id);


--
-- Name: tonos_variante fk_catalogo_tv_sku; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.tonos_variante
    ADD CONSTRAINT fk_catalogo_tv_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: tonos_variante fk_catalogo_tv_subtono; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.tonos_variante
    ADD CONSTRAINT fk_catalogo_tv_subtono FOREIGN KEY (id_subtono) REFERENCES catalogo.subtonos_maquillaje(id);


--
-- Name: variantes_sku fk_catalogo_vsku_producto; Type: FK CONSTRAINT; Schema: catalogo; Owner: -
--

ALTER TABLE ONLY catalogo.variantes_sku
    ADD CONSTRAINT fk_catalogo_vsku_producto FOREIGN KEY (id_producto) REFERENCES catalogo.productos_maestros(id);


--
-- Name: solicitudes_arco fk_clientes_arco_cliente; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.solicitudes_arco
    ADD CONSTRAINT fk_clientes_arco_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: cliente_condiciones fk_clientes_cc_cliente; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.cliente_condiciones
    ADD CONSTRAINT fk_clientes_cc_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: cliente_condiciones fk_clientes_cc_condicion; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.cliente_condiciones
    ADD CONSTRAINT fk_clientes_cc_condicion FOREIGN KEY (id_condicion_dermatologica) REFERENCES clientes.condiciones_dermatologicas(id);


--
-- Name: clientes fk_clientes_cli_usuario; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.clientes
    ADD CONSTRAINT fk_clientes_cli_usuario FOREIGN KEY (id_usuario) REFERENCES seguridad.usuarios(id);


--
-- Name: consentimientos_privacidad fk_clientes_cp_cliente; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.consentimientos_privacidad
    ADD CONSTRAINT fk_clientes_cp_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: direcciones fk_clientes_dir_cliente; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.direcciones
    ADD CONSTRAINT fk_clientes_dir_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: evaluaciones_diagnostico fk_clientes_ed_cliente; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.evaluaciones_diagnostico
    ADD CONSTRAINT fk_clientes_ed_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: evaluaciones_diagnostico fk_clientes_ed_cuestionario; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.evaluaciones_diagnostico
    ADD CONSTRAINT fk_clientes_ed_cuestionario FOREIGN KEY (id_cuestionario) REFERENCES clientes.cuestionarios_diagnostico(id);


--
-- Name: metodos_pago_tokenizados fk_clientes_mpt_cliente; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.metodos_pago_tokenizados
    ADD CONSTRAINT fk_clientes_mpt_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: opciones_pregunta fk_clientes_op_pregunta; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.opciones_pregunta
    ADD CONSTRAINT fk_clientes_op_pregunta FOREIGN KEY (id_pregunta) REFERENCES clientes.preguntas_diagnostico(id);


--
-- Name: perfil_cutaneo fk_clientes_pc_cliente; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.perfil_cutaneo
    ADD CONSTRAINT fk_clientes_pc_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: perfil_cutaneo fk_clientes_pc_tipo_piel; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.perfil_cutaneo
    ADD CONSTRAINT fk_clientes_pc_tipo_piel FOREIGN KEY (id_tipo_piel) REFERENCES clientes.tipos_piel(id);


--
-- Name: preferencias_comunicacion fk_clientes_pcom_cliente; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.preferencias_comunicacion
    ADD CONSTRAINT fk_clientes_pcom_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: preguntas_diagnostico fk_clientes_pd_cuestionario; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.preguntas_diagnostico
    ADD CONSTRAINT fk_clientes_pd_cuestionario FOREIGN KEY (id_cuestionario) REFERENCES clientes.cuestionarios_diagnostico(id);


--
-- Name: respuestas_evaluacion fk_clientes_re_evaluacion; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.respuestas_evaluacion
    ADD CONSTRAINT fk_clientes_re_evaluacion FOREIGN KEY (id_evaluacion) REFERENCES clientes.evaluaciones_diagnostico(id);


--
-- Name: respuestas_evaluacion fk_clientes_re_opcion; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.respuestas_evaluacion
    ADD CONSTRAINT fk_clientes_re_opcion FOREIGN KEY (id_opcion_seleccionada) REFERENCES clientes.opciones_pregunta(id);


--
-- Name: respuestas_evaluacion fk_clientes_re_pregunta; Type: FK CONSTRAINT; Schema: clientes; Owner: -
--

ALTER TABLE ONLY clientes.respuestas_evaluacion
    ADD CONSTRAINT fk_clientes_re_pregunta FOREIGN KEY (id_pregunta) REFERENCES clientes.preguntas_diagnostico(id);


--
-- Name: contactos_proveedor fk_compras_cp_proveedor; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.contactos_proveedor
    ADD CONSTRAINT fk_compras_cp_proveedor FOREIGN KEY (id_proveedor) REFERENCES compras.proveedores(id);


--
-- Name: ordenes_compra fk_compras_oc_estado; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.ordenes_compra
    ADD CONSTRAINT fk_compras_oc_estado FOREIGN KEY (id_estado_oc) REFERENCES compras.estados_orden_compra(id);


--
-- Name: ordenes_compra fk_compras_oc_proveedor; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.ordenes_compra
    ADD CONSTRAINT fk_compras_oc_proveedor FOREIGN KEY (id_proveedor) REFERENCES compras.proveedores(id);


--
-- Name: ordenes_compra_detalles fk_compras_ocd_oc; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.ordenes_compra_detalles
    ADD CONSTRAINT fk_compras_ocd_oc FOREIGN KEY (id_orden_compra) REFERENCES compras.ordenes_compra(id);


--
-- Name: ordenes_compra_detalles fk_compras_ocd_sku; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.ordenes_compra_detalles
    ADD CONSTRAINT fk_compras_ocd_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: proveedor_productos fk_compras_pp_proveedor; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.proveedor_productos
    ADD CONSTRAINT fk_compras_pp_proveedor FOREIGN KEY (id_proveedor) REFERENCES compras.proveedores(id);


--
-- Name: proveedor_productos fk_compras_pp_sku; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.proveedor_productos
    ADD CONSTRAINT fk_compras_pp_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: inspecciones_sanitarias_qa fk_compras_qa_recdetalle; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.inspecciones_sanitarias_qa
    ADD CONSTRAINT fk_compras_qa_recdetalle FOREIGN KEY (id_recepcion_detalle) REFERENCES compras.recepciones_detalles(id);


--
-- Name: requisiciones_detalles fk_compras_rd_requisicion; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.requisiciones_detalles
    ADD CONSTRAINT fk_compras_rd_requisicion FOREIGN KEY (id_requisicion) REFERENCES compras.requisiciones(id);


--
-- Name: requisiciones_detalles fk_compras_rd_sku; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.requisiciones_detalles
    ADD CONSTRAINT fk_compras_rd_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: recepciones_detalles fk_compras_recd_recepcion; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.recepciones_detalles
    ADD CONSTRAINT fk_compras_recd_recepcion FOREIGN KEY (id_recepcion) REFERENCES compras.recepciones_mercancia(id);


--
-- Name: recepciones_detalles fk_compras_recd_sku; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.recepciones_detalles
    ADD CONSTRAINT fk_compras_recd_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: recepciones_mercancia fk_compras_rm_oc; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.recepciones_mercancia
    ADD CONSTRAINT fk_compras_rm_oc FOREIGN KEY (id_orden_compra) REFERENCES compras.ordenes_compra(id);


--
-- Name: proveedor_slas fk_compras_sla_proveedor; Type: FK CONSTRAINT; Schema: compras; Owner: -
--

ALTER TABLE ONLY compras.proveedor_slas
    ADD CONSTRAINT fk_compras_sla_proveedor FOREIGN KEY (id_proveedor) REFERENCES compras.proveedores(id);


--
-- Name: listas_deseos fk_comunidad_ld_cliente; Type: FK CONSTRAINT; Schema: comunidad; Owner: -
--

ALTER TABLE ONLY comunidad.listas_deseos
    ADD CONSTRAINT fk_comunidad_ld_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: rutinas_belleza fk_comunidad_rb_cliente; Type: FK CONSTRAINT; Schema: comunidad; Owner: -
--

ALTER TABLE ONLY comunidad.rutinas_belleza
    ADD CONSTRAINT fk_comunidad_rb_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: rutinas_pasos fk_comunidad_rp_rutina; Type: FK CONSTRAINT; Schema: comunidad; Owner: -
--

ALTER TABLE ONLY comunidad.rutinas_pasos
    ADD CONSTRAINT fk_comunidad_rp_rutina FOREIGN KEY (id_rutina) REFERENCES comunidad.rutinas_belleza(id);


--
-- Name: rutinas_productos fk_comunidad_rprod_paso; Type: FK CONSTRAINT; Schema: comunidad; Owner: -
--

ALTER TABLE ONLY comunidad.rutinas_productos
    ADD CONSTRAINT fk_comunidad_rprod_paso FOREIGN KEY (id_rutina_paso) REFERENCES comunidad.rutinas_pasos(id);


--
-- Name: rutinas_productos fk_comunidad_rprod_sku; Type: FK CONSTRAINT; Schema: comunidad; Owner: -
--

ALTER TABLE ONLY comunidad.rutinas_productos
    ADD CONSTRAINT fk_comunidad_rprod_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: despachos_orden fk_envios_do_servicio; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.despachos_orden
    ADD CONSTRAINT fk_envios_do_servicio FOREIGN KEY (id_servicio_envio) REFERENCES envios.tipos_servicio_envio(id);


--
-- Name: despachos_orden fk_envios_do_split; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.despachos_orden
    ADD CONSTRAINT fk_envios_do_split FOREIGN KEY (id_orden_split) REFERENCES ventas.ordenes_splits_almacen(id);


--
-- Name: despachos_orden fk_envios_do_transp; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.despachos_orden
    ADD CONSTRAINT fk_envios_do_transp FOREIGN KEY (id_transportista) REFERENCES envios.transportistas_paqueterias(id);


--
-- Name: eventos_tracking_bitacora fk_envios_etb_guia; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.eventos_tracking_bitacora
    ADD CONSTRAINT fk_envios_etb_guia FOREIGN KEY (id_guia_rastreo) REFERENCES envios.guias_rastreo(id);


--
-- Name: guias_rastreo fk_envios_gr_paquete; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.guias_rastreo
    ADD CONSTRAINT fk_envios_gr_paquete FOREIGN KEY (id_paquete_bulto) REFERENCES envios.paquetes_bultos(id);


--
-- Name: intentos_entrega_fallidos fk_envios_ief_despacho; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.intentos_entrega_fallidos
    ADD CONSTRAINT fk_envios_ief_despacho FOREIGN KEY (id_despacho) REFERENCES envios.despachos_orden(id);


--
-- Name: incidencias_logisticas fk_envios_il_despacho; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.incidencias_logisticas
    ADD CONSTRAINT fk_envios_il_despacho FOREIGN KEY (id_despacho) REFERENCES envios.despachos_orden(id);


--
-- Name: paquetes_bultos fk_envios_pb_despacho; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.paquetes_bultos
    ADD CONSTRAINT fk_envios_pb_despacho FOREIGN KEY (id_despacho) REFERENCES envios.despachos_orden(id);


--
-- Name: paquetes_contenido_lotes fk_envios_pcl_lote; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.paquetes_contenido_lotes
    ADD CONSTRAINT fk_envios_pcl_lote FOREIGN KEY (id_lote) REFERENCES wms.lotes_fabricacion_sanitaria(id);


--
-- Name: paquetes_contenido_lotes fk_envios_pcl_ordendet; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.paquetes_contenido_lotes
    ADD CONSTRAINT fk_envios_pcl_ordendet FOREIGN KEY (id_orden_detalle) REFERENCES ventas.ordenes_detalles(id);


--
-- Name: paquetes_contenido_lotes fk_envios_pcl_paquete; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.paquetes_contenido_lotes
    ADD CONSTRAINT fk_envios_pcl_paquete FOREIGN KEY (id_paquete_bulto) REFERENCES envios.paquetes_bultos(id);


--
-- Name: puntos_recoleccion_pickup fk_envios_prp_almacen; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.puntos_recoleccion_pickup
    ADD CONSTRAINT fk_envios_prp_almacen FOREIGN KEY (id_almacen_origen) REFERENCES wms.almacenes_cedis(id);


--
-- Name: puntos_recoleccion_pickup fk_envios_prp_transp; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.puntos_recoleccion_pickup
    ADD CONSTRAINT fk_envios_prp_transp FOREIGN KEY (id_transportista) REFERENCES envios.transportistas_paqueterias(id);


--
-- Name: seguros_mercancia fk_envios_sm_despacho; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.seguros_mercancia
    ADD CONSTRAINT fk_envios_sm_despacho FOREIGN KEY (id_despacho) REFERENCES envios.despachos_orden(id);


--
-- Name: tarifas_zonas_postales fk_envios_tzp_servicio; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.tarifas_zonas_postales
    ADD CONSTRAINT fk_envios_tzp_servicio FOREIGN KEY (id_servicio_envio) REFERENCES envios.tipos_servicio_envio(id);


--
-- Name: tarifas_zonas_postales fk_envios_tzp_transp; Type: FK CONSTRAINT; Schema: envios; Owner: -
--

ALTER TABLE ONLY envios.tarifas_zonas_postales
    ADD CONSTRAINT fk_envios_tzp_transp FOREIGN KEY (id_transportista) REFERENCES envios.transportistas_paqueterias(id);


--
-- Name: cancelaciones_cfdi fk_fiscal_ccfdi_factura; Type: FK CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.cancelaciones_cfdi
    ADD CONSTRAINT fk_fiscal_ccfdi_factura FOREIGN KEY (id_factura) REFERENCES fiscal.facturas_cfdi(id);


--
-- Name: complementos_pago fk_fiscal_cp_factura; Type: FK CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.complementos_pago
    ADD CONSTRAINT fk_fiscal_cp_factura FOREIGN KEY (id_factura) REFERENCES fiscal.facturas_cfdi(id);


--
-- Name: complementos_pago fk_fiscal_cp_transaccion; Type: FK CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.complementos_pago
    ADD CONSTRAINT fk_fiscal_cp_transaccion FOREIGN KEY (id_transaccion) REFERENCES pagos.transacciones(id);


--
-- Name: datos_fiscales_cliente fk_fiscal_dfc_cliente; Type: FK CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.datos_fiscales_cliente
    ADD CONSTRAINT fk_fiscal_dfc_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: datos_fiscales_cliente fk_fiscal_dfc_regimen; Type: FK CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.datos_fiscales_cliente
    ADD CONSTRAINT fk_fiscal_dfc_regimen FOREIGN KEY (id_regimen_sat) REFERENCES fiscal.regimenes_sat(id);


--
-- Name: datos_fiscales_cliente fk_fiscal_dfc_uso; Type: FK CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.datos_fiscales_cliente
    ADD CONSTRAINT fk_fiscal_dfc_uso FOREIGN KEY (id_uso_cfdi_predeterminado) REFERENCES fiscal.usos_cfdi(id);


--
-- Name: facturas_cfdi fk_fiscal_fcfdi_df; Type: FK CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.facturas_cfdi
    ADD CONSTRAINT fk_fiscal_fcfdi_df FOREIGN KEY (id_dato_fiscal) REFERENCES fiscal.datos_fiscales_cliente(id);


--
-- Name: facturas_cfdi fk_fiscal_fcfdi_orden; Type: FK CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.facturas_cfdi
    ADD CONSTRAINT fk_fiscal_fcfdi_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: facturas_partidas fk_fiscal_fp_factura; Type: FK CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.facturas_partidas
    ADD CONSTRAINT fk_fiscal_fp_factura FOREIGN KEY (id_factura) REFERENCES fiscal.facturas_cfdi(id);


--
-- Name: notas_credito fk_fiscal_nc_factura; Type: FK CONSTRAINT; Schema: fiscal; Owner: -
--

ALTER TABLE ONLY fiscal.notas_credito
    ADD CONSTRAINT fk_fiscal_nc_factura FOREIGN KEY (id_factura) REFERENCES fiscal.facturas_cfdi(id);


--
-- Name: billetera_electronica fk_pagos_be_cliente; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.billetera_electronica
    ADD CONSTRAINT fk_pagos_be_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: contracargos_chargebacks fk_pagos_cc_transaccion; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.contracargos_chargebacks
    ADD CONSTRAINT fk_pagos_cc_transaccion FOREIGN KEY (id_transaccion) REFERENCES pagos.transacciones(id);


--
-- Name: evaluaciones_antifraude fk_pagos_ea_orden; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.evaluaciones_antifraude
    ADD CONSTRAINT fk_pagos_ea_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: evaluaciones_antifraude fk_pagos_ea_regla; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.evaluaciones_antifraude
    ADD CONSTRAINT fk_pagos_ea_regla FOREIGN KEY (id_regla_antifraude) REFERENCES pagos.reglas_antifraude(id);


--
-- Name: tarjetas_regalo_giftcards fk_pagos_gc_comprador; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.tarjetas_regalo_giftcards
    ADD CONSTRAINT fk_pagos_gc_comprador FOREIGN KEY (id_cliente_comprador) REFERENCES clientes.clientes(id);


--
-- Name: intentos_cobro fk_pagos_ic_transaccion; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.intentos_cobro
    ADD CONSTRAINT fk_pagos_ic_transaccion FOREIGN KEY (id_transaccion) REFERENCES pagos.transacciones(id);


--
-- Name: movimientos_billetera fk_pagos_mb_billetera; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.movimientos_billetera
    ADD CONSTRAINT fk_pagos_mb_billetera FOREIGN KEY (id_billetera) REFERENCES pagos.billetera_electronica(id);


--
-- Name: reembolsos_transaccion fk_pagos_reemb_transaccion; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.reembolsos_transaccion
    ADD CONSTRAINT fk_pagos_reemb_transaccion FOREIGN KEY (id_transaccion) REFERENCES pagos.transacciones(id);


--
-- Name: redenciones_giftcards fk_pagos_rg_giftcard; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.redenciones_giftcards
    ADD CONSTRAINT fk_pagos_rg_giftcard FOREIGN KEY (id_giftcard) REFERENCES pagos.tarjetas_regalo_giftcards(id);


--
-- Name: redenciones_giftcards fk_pagos_rg_orden; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.redenciones_giftcards
    ADD CONSTRAINT fk_pagos_rg_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: split_multipagos fk_pagos_smp_metodo; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.split_multipagos
    ADD CONSTRAINT fk_pagos_smp_metodo FOREIGN KEY (id_metodo_pago) REFERENCES pagos.metodos_pago(id);


--
-- Name: split_multipagos fk_pagos_smp_orden; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.split_multipagos
    ADD CONSTRAINT fk_pagos_smp_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: transacciones fk_pagos_tx_metodo; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.transacciones
    ADD CONSTRAINT fk_pagos_tx_metodo FOREIGN KEY (id_metodo_pago) REFERENCES pagos.metodos_pago(id);


--
-- Name: transacciones fk_pagos_tx_orden; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.transacciones
    ADD CONSTRAINT fk_pagos_tx_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: transacciones fk_pagos_tx_pasarela; Type: FK CONSTRAINT; Schema: pagos; Owner: -
--

ALTER TABLE ONLY pagos.transacciones
    ADD CONSTRAINT fk_pagos_tx_pasarela FOREIGN KEY (id_proveedor_pasarela) REFERENCES pagos.proveedores_pasarela(id);


--
-- Name: inspeccion_sanitaria_retorno fk_postventa_isr_rmadetalle; Type: FK CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.inspeccion_sanitaria_retorno
    ADD CONSTRAINT fk_postventa_isr_rmadetalle FOREIGN KEY (id_rma_detalle) REFERENCES postventa.rma_detalles(id);


--
-- Name: rma_detalles fk_postventa_rd_ordendet; Type: FK CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.rma_detalles
    ADD CONSTRAINT fk_postventa_rd_ordendet FOREIGN KEY (id_orden_detalle) REFERENCES ventas.ordenes_detalles(id);


--
-- Name: rma_detalles fk_postventa_rd_rma; Type: FK CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.rma_detalles
    ADD CONSTRAINT fk_postventa_rd_rma FOREIGN KEY (id_solicitud_rma) REFERENCES postventa.solicitudes_rma(id);


--
-- Name: reportes_farmacovigilancia fk_postventa_rf_cliente; Type: FK CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.reportes_farmacovigilancia
    ADD CONSTRAINT fk_postventa_rf_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: reportes_farmacovigilancia fk_postventa_rf_lote; Type: FK CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.reportes_farmacovigilancia
    ADD CONSTRAINT fk_postventa_rf_lote FOREIGN KEY (id_lote) REFERENCES wms.lotes_fabricacion_sanitaria(id);


--
-- Name: reportes_farmacovigilancia fk_postventa_rf_producto; Type: FK CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.reportes_farmacovigilancia
    ADD CONSTRAINT fk_postventa_rf_producto FOREIGN KEY (id_producto) REFERENCES catalogo.productos_maestros(id);


--
-- Name: solicitudes_rma fk_postventa_srma_motivo; Type: FK CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.solicitudes_rma
    ADD CONSTRAINT fk_postventa_srma_motivo FOREIGN KEY (id_motivo_rma) REFERENCES postventa.motivos_devolucion_rma(id);


--
-- Name: solicitudes_rma fk_postventa_srma_orden; Type: FK CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.solicitudes_rma
    ADD CONSTRAINT fk_postventa_srma_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: tickets_mensajes fk_postventa_tm_ticket; Type: FK CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.tickets_mensajes
    ADD CONSTRAINT fk_postventa_tm_ticket FOREIGN KEY (id_ticket) REFERENCES postventa.tickets_soporte(id);


--
-- Name: tickets_mensajes fk_postventa_tm_usuario; Type: FK CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.tickets_mensajes
    ADD CONSTRAINT fk_postventa_tm_usuario FOREIGN KEY (id_usuario_emisor) REFERENCES seguridad.usuarios(id);


--
-- Name: tickets_soporte fk_postventa_ts_cliente; Type: FK CONSTRAINT; Schema: postventa; Owner: -
--

ALTER TABLE ONLY postventa.tickets_soporte
    ADD CONSTRAINT fk_postventa_ts_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: cupones_categorias_excluidas fk_promos_cce_categoria; Type: FK CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.cupones_categorias_excluidas
    ADD CONSTRAINT fk_promos_cce_categoria FOREIGN KEY (id_categoria) REFERENCES catalogo.categorias(id);


--
-- Name: cupones_categorias_excluidas fk_promos_cce_cupon; Type: FK CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.cupones_categorias_excluidas
    ADD CONSTRAINT fk_promos_cce_cupon FOREIGN KEY (id_cupon) REFERENCES promos.cupones(id);


--
-- Name: cupones fk_promos_cup_campania; Type: FK CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.cupones
    ADD CONSTRAINT fk_promos_cup_campania FOREIGN KEY (id_campania) REFERENCES promos.campanias(id);


--
-- Name: cupones fk_promos_cup_tipo; Type: FK CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.cupones
    ADD CONSTRAINT fk_promos_cup_tipo FOREIGN KEY (id_tipo_descuento) REFERENCES ventas.tipos_descuento(id);


--
-- Name: redenciones_cupones fk_promos_rcup_cliente; Type: FK CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.redenciones_cupones
    ADD CONSTRAINT fk_promos_rcup_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: redenciones_cupones fk_promos_rcup_cupon; Type: FK CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.redenciones_cupones
    ADD CONSTRAINT fk_promos_rcup_cupon FOREIGN KEY (id_cupon) REFERENCES promos.cupones(id);


--
-- Name: redenciones_cupones fk_promos_rcup_orden; Type: FK CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.redenciones_cupones
    ADD CONSTRAINT fk_promos_rcup_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: reglas_elegibilidad_cupon fk_promos_rec_cupon; Type: FK CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.reglas_elegibilidad_cupon
    ADD CONSTRAINT fk_promos_rec_cupon FOREIGN KEY (id_cupon) REFERENCES promos.cupones(id);


--
-- Name: ventas_flash_horarias fk_promos_vfh_sku; Type: FK CONSTRAINT; Schema: promos; Owner: -
--

ALTER TABLE ONLY promos.ventas_flash_horarias
    ADD CONSTRAINT fk_promos_vfh_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: dispositivos_confianza fk_seguridad_dc_usuario; Type: FK CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.dispositivos_confianza
    ADD CONSTRAINT fk_seguridad_dc_usuario FOREIGN KEY (id_usuario) REFERENCES seguridad.usuarios(id);


--
-- Name: historial_passwords fk_seguridad_hp_usuario; Type: FK CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.historial_passwords
    ADD CONSTRAINT fk_seguridad_hp_usuario FOREIGN KEY (id_usuario) REFERENCES seguridad.usuarios(id);


--
-- Name: intentos_login fk_seguridad_il_usuario; Type: FK CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.intentos_login
    ADD CONSTRAINT fk_seguridad_il_usuario FOREIGN KEY (id_usuario) REFERENCES seguridad.usuarios(id);


--
-- Name: roles_permisos fk_seguridad_rp_permiso; Type: FK CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.roles_permisos
    ADD CONSTRAINT fk_seguridad_rp_permiso FOREIGN KEY (id_permiso) REFERENCES seguridad.permisos(id);


--
-- Name: roles_permisos fk_seguridad_rp_rol; Type: FK CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.roles_permisos
    ADD CONSTRAINT fk_seguridad_rp_rol FOREIGN KEY (id_rol) REFERENCES seguridad.roles(id);


--
-- Name: sesiones_activas fk_seguridad_sa_usuario; Type: FK CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.sesiones_activas
    ADD CONSTRAINT fk_seguridad_sa_usuario FOREIGN KEY (id_usuario) REFERENCES seguridad.usuarios(id);


--
-- Name: tokens_recuperacion fk_seguridad_tr_usuario; Type: FK CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.tokens_recuperacion
    ADD CONSTRAINT fk_seguridad_tr_usuario FOREIGN KEY (id_usuario) REFERENCES seguridad.usuarios(id);


--
-- Name: usuarios_roles fk_seguridad_ur_rol; Type: FK CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.usuarios_roles
    ADD CONSTRAINT fk_seguridad_ur_rol FOREIGN KEY (id_rol) REFERENCES seguridad.roles(id);


--
-- Name: usuarios_roles fk_seguridad_ur_usuario; Type: FK CONSTRAINT; Schema: seguridad; Owner: -
--

ALTER TABLE ONLY seguridad.usuarios_roles
    ADD CONSTRAINT fk_seguridad_ur_usuario FOREIGN KEY (id_usuario) REFERENCES seguridad.usuarios(id);


--
-- Name: notificaciones_push_email fk_sistema_npe_usuario; Type: FK CONSTRAINT; Schema: sistema; Owner: -
--

ALTER TABLE ONLY sistema.notificaciones_push_email
    ADD CONSTRAINT fk_sistema_npe_usuario FOREIGN KEY (id_usuario_destinatario) REFERENCES seguridad.usuarios(id);


--
-- Name: parametros_configuracion fk_sistema_pc_usuario; Type: FK CONSTRAINT; Schema: sistema; Owner: -
--

ALTER TABLE ONLY sistema.parametros_configuracion
    ADD CONSTRAINT fk_sistema_pc_usuario FOREIGN KEY (creado_por) REFERENCES seguridad.usuarios(id);


--
-- Name: afiliados_influencers fk_ventas_ai_usuario; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.afiliados_influencers
    ADD CONSTRAINT fk_ventas_ai_usuario FOREIGN KEY (id_usuario) REFERENCES seguridad.usuarios(id);


--
-- Name: comisiones_afiliados fk_ventas_ca_afiliado; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.comisiones_afiliados
    ADD CONSTRAINT fk_ventas_ca_afiliado FOREIGN KEY (id_afiliado) REFERENCES ventas.afiliados_influencers(id);


--
-- Name: comisiones_afiliados fk_ventas_ca_orden; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.comisiones_afiliados
    ADD CONSTRAINT fk_ventas_ca_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: carritos fk_ventas_carr_cliente; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.carritos
    ADD CONSTRAINT fk_ventas_carr_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: carritos_abandonados_seguimiento fk_ventas_cas_carrito; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.carritos_abandonados_seguimiento
    ADD CONSTRAINT fk_ventas_cas_carrito FOREIGN KEY (id_carrito) REFERENCES ventas.carritos(id);


--
-- Name: regalos_por_compra_gwp fk_ventas_gwp_sku; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.regalos_por_compra_gwp
    ADD CONSTRAINT fk_ventas_gwp_sku FOREIGN KEY (id_variante_sku_regalo) REFERENCES catalogo.variantes_sku(id);


--
-- Name: items_carrito fk_ventas_ic_carrito; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.items_carrito
    ADD CONSTRAINT fk_ventas_ic_carrito FOREIGN KEY (id_carrito) REFERENCES ventas.carritos(id);


--
-- Name: items_carrito fk_ventas_ic_sku; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.items_carrito
    ADD CONSTRAINT fk_ventas_ic_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: ordenes_detalles fk_ventas_od_orden; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_detalles
    ADD CONSTRAINT fk_ventas_od_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: ordenes_detalles fk_ventas_od_sku; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_detalles
    ADD CONSTRAINT fk_ventas_od_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: ordenes_descuentos fk_ventas_odesc_orden; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_descuentos
    ADD CONSTRAINT fk_ventas_odesc_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: ordenes_descuentos fk_ventas_odesc_tipo; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_descuentos
    ADD CONSTRAINT fk_ventas_odesc_tipo FOREIGN KEY (id_tipo_descuento) REFERENCES ventas.tipos_descuento(id);


--
-- Name: ordenes_historial_estados fk_ventas_ohe_estado; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_historial_estados
    ADD CONSTRAINT fk_ventas_ohe_estado FOREIGN KEY (id_estado_orden) REFERENCES ventas.estados_orden(id);


--
-- Name: ordenes_historial_estados fk_ventas_ohe_orden; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_historial_estados
    ADD CONSTRAINT fk_ventas_ohe_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: ordenes_impuestos fk_ventas_oi_orden; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_impuestos
    ADD CONSTRAINT fk_ventas_oi_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: ordenes_notas_instrucciones fk_ventas_oni_orden; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_notas_instrucciones
    ADD CONSTRAINT fk_ventas_oni_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: ordenes fk_ventas_ord_cliente; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes
    ADD CONSTRAINT fk_ventas_ord_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: ordenes fk_ventas_ord_direnvio; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes
    ADD CONSTRAINT fk_ventas_ord_direnvio FOREIGN KEY (id_direccion_envio) REFERENCES clientes.direcciones(id);


--
-- Name: ordenes fk_ventas_ord_dirfact; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes
    ADD CONSTRAINT fk_ventas_ord_dirfact FOREIGN KEY (id_direccion_facturacion) REFERENCES clientes.direcciones(id);


--
-- Name: ordenes fk_ventas_ord_estado; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes
    ADD CONSTRAINT fk_ventas_ord_estado FOREIGN KEY (id_estado_orden) REFERENCES ventas.estados_orden(id);


--
-- Name: ordenes fk_ventas_ord_motivo_cancel; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes
    ADD CONSTRAINT fk_ventas_ord_motivo_cancel FOREIGN KEY (id_motivo_cancelacion) REFERENCES ventas.motivos_cancelacion_orden(id);


--
-- Name: ordenes_splits_almacen fk_ventas_osa_orden; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.ordenes_splits_almacen
    ADD CONSTRAINT fk_ventas_osa_orden FOREIGN KEY (id_orden) REFERENCES ventas.ordenes(id);


--
-- Name: reservas_temporales_stock fk_ventas_rts_carrito; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.reservas_temporales_stock
    ADD CONSTRAINT fk_ventas_rts_carrito FOREIGN KEY (id_carrito) REFERENCES ventas.carritos(id);


--
-- Name: reservas_temporales_stock fk_ventas_rts_sku; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.reservas_temporales_stock
    ADD CONSTRAINT fk_ventas_rts_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: suscripciones_bitacora_estados fk_ventas_sbe_suscripcion; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_bitacora_estados
    ADD CONSTRAINT fk_ventas_sbe_suscripcion FOREIGN KEY (id_suscripcion_cliente) REFERENCES ventas.suscripciones_cliente(id);


--
-- Name: suscripciones_cliente fk_ventas_sc_cliente; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_cliente
    ADD CONSTRAINT fk_ventas_sc_cliente FOREIGN KEY (id_cliente) REFERENCES clientes.clientes(id);


--
-- Name: suscripciones_cliente fk_ventas_sc_direccion; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_cliente
    ADD CONSTRAINT fk_ventas_sc_direccion FOREIGN KEY (id_direccion_entrega) REFERENCES clientes.direcciones(id);


--
-- Name: suscripciones_cliente fk_ventas_sc_frecuencia; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_cliente
    ADD CONSTRAINT fk_ventas_sc_frecuencia FOREIGN KEY (id_frecuencia_suscripcion) REFERENCES ventas.frecuencias_suscripcion(id);


--
-- Name: suscripciones_cliente fk_ventas_sc_metodo; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_cliente
    ADD CONSTRAINT fk_ventas_sc_metodo FOREIGN KEY (id_metodo_tokenizado) REFERENCES clientes.metodos_pago_tokenizados(id);


--
-- Name: suscripciones_cliente fk_ventas_sc_plan; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_cliente
    ADD CONSTRAINT fk_ventas_sc_plan FOREIGN KEY (id_plan_suscripcion) REFERENCES ventas.planes_suscripcion(id);


--
-- Name: suscripciones_calendario_entregas fk_ventas_sce_suscripcion; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_calendario_entregas
    ADD CONSTRAINT fk_ventas_sce_suscripcion FOREIGN KEY (id_suscripcion_cliente) REFERENCES ventas.suscripciones_cliente(id);


--
-- Name: suscripciones_items fk_ventas_si_sku; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_items
    ADD CONSTRAINT fk_ventas_si_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: suscripciones_items fk_ventas_si_suscripcion; Type: FK CONSTRAINT; Schema: ventas; Owner: -
--

ALTER TABLE ONLY ventas.suscripciones_items
    ADD CONSTRAINT fk_ventas_si_suscripcion FOREIGN KEY (id_suscripcion_cliente) REFERENCES ventas.suscripciones_cliente(id);


--
-- Name: alertas_caducidad_proxima fk_wms_acp_lote; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.alertas_caducidad_proxima
    ADD CONSTRAINT fk_wms_acp_lote FOREIGN KEY (id_lote) REFERENCES wms.lotes_fabricacion_sanitaria(id);


--
-- Name: conteos_ciclicos_auditoria fk_wms_cca_almacen; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.conteos_ciclicos_auditoria
    ADD CONSTRAINT fk_wms_cca_almacen FOREIGN KEY (id_almacen) REFERENCES wms.almacenes_cedis(id);


--
-- Name: conteos_ciclicos_detalles fk_wms_ccd_conteo; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.conteos_ciclicos_detalles
    ADD CONSTRAINT fk_wms_ccd_conteo FOREIGN KEY (id_conteo_ciclico) REFERENCES wms.conteos_ciclicos_auditoria(id);


--
-- Name: conteos_ciclicos_detalles fk_wms_ccd_stock; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.conteos_ciclicos_detalles
    ADD CONSTRAINT fk_wms_ccd_stock FOREIGN KEY (id_inventario_stock) REFERENCES wms.inventario_lotes_ubicacion(id);


--
-- Name: inventario_lotes_ubicacion fk_wms_ilu_lote; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.inventario_lotes_ubicacion
    ADD CONSTRAINT fk_wms_ilu_lote FOREIGN KEY (id_lote) REFERENCES wms.lotes_fabricacion_sanitaria(id);


--
-- Name: inventario_lotes_ubicacion fk_wms_ilu_ubicacion; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.inventario_lotes_ubicacion
    ADD CONSTRAINT fk_wms_ilu_ubicacion FOREIGN KEY (id_ubicacion) REFERENCES wms.pasillos_ubicaciones(id);


--
-- Name: kardex_movimientos fk_wms_km_stock; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.kardex_movimientos
    ADD CONSTRAINT fk_wms_km_stock FOREIGN KEY (id_inventario_stock) REFERENCES wms.inventario_lotes_ubicacion(id);


--
-- Name: kardex_movimientos fk_wms_km_tipo; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.kardex_movimientos
    ADD CONSTRAINT fk_wms_km_tipo FOREIGN KEY (id_tipo_movimiento) REFERENCES wms.tipos_movimiento_inventario(id);


--
-- Name: lotes_fabricacion_sanitaria fk_wms_lfs_sku; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.lotes_fabricacion_sanitaria
    ADD CONSTRAINT fk_wms_lfs_sku FOREIGN KEY (id_variante_sku) REFERENCES catalogo.variantes_sku(id);


--
-- Name: mermas_destruccion_sanitaria fk_wms_mds_lote; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.mermas_destruccion_sanitaria
    ADD CONSTRAINT fk_wms_mds_lote FOREIGN KEY (id_lote) REFERENCES wms.lotes_fabricacion_sanitaria(id);


--
-- Name: monitoreo_temperatura_humedad fk_wms_mth_zona; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.monitoreo_temperatura_humedad
    ADD CONSTRAINT fk_wms_mth_zona FOREIGN KEY (id_zona_almacen) REFERENCES wms.zonas_almacen(id);


--
-- Name: pasillos_ubicaciones fk_wms_pu_zona; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.pasillos_ubicaciones
    ADD CONSTRAINT fk_wms_pu_zona FOREIGN KEY (id_zona_almacen) REFERENCES wms.zonas_almacen(id);


--
-- Name: transferencias_almacenes fk_wms_ta_destino; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.transferencias_almacenes
    ADD CONSTRAINT fk_wms_ta_destino FOREIGN KEY (id_almacen_destino) REFERENCES wms.almacenes_cedis(id);


--
-- Name: transferencias_almacenes fk_wms_ta_origen; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.transferencias_almacenes
    ADD CONSTRAINT fk_wms_ta_origen FOREIGN KEY (id_almacen_origen) REFERENCES wms.almacenes_cedis(id);


--
-- Name: transferencias_detalles fk_wms_td_lote; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.transferencias_detalles
    ADD CONSTRAINT fk_wms_td_lote FOREIGN KEY (id_lote) REFERENCES wms.lotes_fabricacion_sanitaria(id);


--
-- Name: transferencias_detalles fk_wms_td_transf; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.transferencias_detalles
    ADD CONSTRAINT fk_wms_td_transf FOREIGN KEY (id_transferencia) REFERENCES wms.transferencias_almacenes(id);


--
-- Name: zonas_almacen fk_wms_za_almacen; Type: FK CONSTRAINT; Schema: wms; Owner: -
--

ALTER TABLE ONLY wms.zonas_almacen
    ADD CONSTRAINT fk_wms_za_almacen FOREIGN KEY (id_almacen) REFERENCES wms.almacenes_cedis(id);


--
-- PostgreSQL database dump complete
--

\unrestrict 20WA4UCvXmCMVIOMx6olSgeTEgwgR0tTUQpSL2az6lukLcMboI9CgxXS1XJo5Us

