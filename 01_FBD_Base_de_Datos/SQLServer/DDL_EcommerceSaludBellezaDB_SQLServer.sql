-- =================================================================================================
-- DERMA-ECOM (DermaCare) - SCRIPT DDL COMPLETO (150 TABLAS SINCRONIZADAS CON LA WEB MVC)
-- Base de Datos: EcommerceSaludBellezaDB | Motor: Microsoft SQL Server
-- =================================================================================================
USE master;
GO

IF DB_ID(N'EcommerceSaludBellezaDB') IS NOT NULL
BEGIN
    ALTER DATABASE EcommerceSaludBellezaDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE EcommerceSaludBellezaDB;
END
GO

CREATE DATABASE EcommerceSaludBellezaDB;
GO

USE EcommerceSaludBellezaDB;
GO

IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'auditoria') EXEC('CREATE SCHEMA [auditoria]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'catalogo') EXEC('CREATE SCHEMA [catalogo]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'clientes') EXEC('CREATE SCHEMA [clientes]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'compras') EXEC('CREATE SCHEMA [compras]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'comunidad') EXEC('CREATE SCHEMA [comunidad]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'db_accessadmin') EXEC('CREATE SCHEMA [db_accessadmin]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'db_backupoperator') EXEC('CREATE SCHEMA [db_backupoperator]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'db_datareader') EXEC('CREATE SCHEMA [db_datareader]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'db_datawriter') EXEC('CREATE SCHEMA [db_datawriter]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'db_ddladmin') EXEC('CREATE SCHEMA [db_ddladmin]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'db_denydatareader') EXEC('CREATE SCHEMA [db_denydatareader]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'db_denydatawriter') EXEC('CREATE SCHEMA [db_denydatawriter]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'db_owner') EXEC('CREATE SCHEMA [db_owner]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'db_securityadmin') EXEC('CREATE SCHEMA [db_securityadmin]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'envios') EXEC('CREATE SCHEMA [envios]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'fiscal') EXEC('CREATE SCHEMA [fiscal]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'pagos') EXEC('CREATE SCHEMA [pagos]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'postventa') EXEC('CREATE SCHEMA [postventa]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'promos') EXEC('CREATE SCHEMA [promos]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'seguridad') EXEC('CREATE SCHEMA [seguridad]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'sistema') EXEC('CREATE SCHEMA [sistema]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'ventas') EXEC('CREATE SCHEMA [ventas]');
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'wms') EXEC('CREATE SCHEMA [wms]');
GO

-- 001. [auditoria].[bitacora_cambios_datos]
CREATE TABLE [auditoria].[bitacora_cambios_datos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [nombre_tabla] NVARCHAR(100) NOT NULL,
    [id_registro_afectado] BIGINT NOT NULL,
    [tipo_operacion] NVARCHAR(15) NOT NULL,
    [valores_anteriores_json] NVARCHAR(MAX) NULL,
    [valores_nuevos_json] NVARCHAR(MAX) NOT NULL,
    [motivo_cambio] NVARCHAR(250) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_auditoria_bcd_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_auditoria_bcd_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_auditoria_cambios] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_auditoria_bcd_tipo] CHECK ([tipo_operacion]=N'SOFT_DELETE' OR [tipo_operacion]=N'UPDATE' OR [tipo_operacion]=N'INSERT')
);
GO

-- 002. [auditoria].[bitacora_seguridad_global]
CREATE TABLE [auditoria].[bitacora_seguridad_global] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_tipo_evento] BIGINT NOT NULL,
    [ID_usuario] BIGINT NULL,
    [direccion_ip] NVARCHAR(45) NOT NULL,
    [user_agent] NVARCHAR(350) NOT NULL,
    [modulo_origen] NVARCHAR(60) NOT NULL,
    [descripcion_evento] NVARCHAR(500) NOT NULL,
    [firma_integridad_hash] NVARCHAR(128) NOT NULL,
    [fecha_evento] DATETIME2(3) NOT NULL CONSTRAINT [DF_auditoria_bsg_fev] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_auditoria_bsg_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_auditoria_bsg_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_auditoria_seguridad] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 003. [auditoria].[tipos_evento_sistema]
CREATE TABLE [auditoria].[tipos_evento_sistema] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_evento] NVARCHAR(30) NOT NULL,
    [nombre_evento] NVARCHAR(80) NOT NULL,
    [nivel_severidad] NVARCHAR(20) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_auditoria_tes_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_auditoria_tes_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_auditoria_tipos_evento] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_auditoria_tes_codigo] UNIQUE ([codigo_evento]),
    CONSTRAINT [CK_auditoria_tes_sev] CHECK ([nivel_severidad]=N'CRITICO_SEGURIDAD' OR [nivel_severidad]=N'ADVERTENCIA' OR [nivel_severidad]=N'INFO')
);
GO

-- 004. [catalogo].[acabados_maquillaje]
CREATE TABLE [catalogo].[acabados_maquillaje] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_acabado] NVARCHAR(20) NOT NULL,
    [nombre_acabado] NVARCHAR(50) NOT NULL,
    [descripcion] NVARCHAR(200) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_acab_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_acab_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_acabados_maquillaje] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_acab_codigo] UNIQUE ([codigo_acabado])
);
GO

-- 005. [catalogo].[advertencias_contraindicaciones]
CREATE TABLE [catalogo].[advertencias_contraindicaciones] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_producto] BIGINT NOT NULL,
    [tipo_advertencia] NVARCHAR(30) NOT NULL,
    [texto_advertencia] NVARCHAR(350) NOT NULL,
    [medida_en_caso_ingestion] NVARCHAR(350) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_adv_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_adv_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_advertencias_contraindicaciones] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_catalogo_adv_tipo] CHECK ([tipo_advertencia]=N'EVITAR_OJOS' OR [tipo_advertencia]=N'HERIDAS_ABIERTAS' OR [tipo_advertencia]=N'USO_EXTERNO_EXCLUSIVO' OR [tipo_advertencia]=N'FOTOSENSIBLE' OR [tipo_advertencia]=N'EMBARAZO_LACTANCIA')
);
GO

-- 006. [catalogo].[alergenos_ingrediente]
CREATE TABLE [catalogo].[alergenos_ingrediente] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_ingrediente] BIGINT NOT NULL,
    [nombre_alergeno] NVARCHAR(80) NOT NULL,
    [clasificacion_riesgo] NVARCHAR(30) NOT NULL,
    [advertencia_etiqueta] NVARCHAR(255) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_ai_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_ai_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_alergenos_ingrediente] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_catalogo_ai_riesgo] CHECK ([clasificacion_riesgo]=N'MUY_SEVERO' OR [clasificacion_riesgo]=N'ALTO' OR [clasificacion_riesgo]=N'MEDIO' OR [clasificacion_riesgo]=N'BAJO')
);
GO

-- 007. [catalogo].[categorias]
CREATE TABLE [catalogo].[categorias] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_categoria] NVARCHAR(30) NOT NULL,
    [nombre_categoria] NVARCHAR(80) NOT NULL,
    [descripcion] NVARCHAR(255) NOT NULL,
    [ID_categoria_padre] BIGINT NULL,
    [nivel_arbol] INT NOT NULL CONSTRAINT [DF_catalogo_cat_nivel] DEFAULT ((1)),
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_cat_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_cat_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_categorias] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_cat_codigo] UNIQUE ([codigo_categoria])
);
GO

-- 008. [catalogo].[certificaciones_sanitarias]
CREATE TABLE [catalogo].[certificaciones_sanitarias] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_certificacion] NVARCHAR(30) NOT NULL,
    [nombre_certificacion] NVARCHAR(80) NOT NULL,
    [organismo_certificador] NVARCHAR(100) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_cert_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_cert_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_certificaciones_sanitarias] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_cert_codigo] UNIQUE ([codigo_certificacion])
);
GO

-- 009. [catalogo].[formula_ingredientes]
CREATE TABLE [catalogo].[formula_ingredientes] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_producto] BIGINT NOT NULL,
    [ID_ingrediente] BIGINT NOT NULL,
    [orden_en_etiqueta] INT NOT NULL,
    [porcentaje_concentracion] DECIMAL(5, 2) NULL,
    [es_principio_activo] BIT NOT NULL CONSTRAINT [DF_catalogo_fi_pa] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_fi_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_fi_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_formula_ingredientes] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_fi_producto_ingrediente] UNIQUE ([ID_producto], [ID_ingrediente]),
    CONSTRAINT [CK_catalogo_fi_porc] CHECK ([porcentaje_concentracion] IS NULL OR [porcentaje_concentracion]>=(0.01) AND [porcentaje_concentracion]<=(100.00))
);
GO

-- 010. [catalogo].[historial_precios_base]
CREATE TABLE [catalogo].[historial_precios_base] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [precio_anterior] DECIMAL(12, 2) NOT NULL,
    [precio_nuevo] DECIMAL(12, 2) NOT NULL,
    [motivo_cambio] NVARCHAR(200) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_hp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_hp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_historial_precios_base] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 011. [catalogo].[ingredientes_inci]
CREATE TABLE [catalogo].[ingredientes_inci] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_cas] VARCHAR(30) NULL,
    [nombre_inci] NVARCHAR(120) NOT NULL,
    [nombre_comun] NVARCHAR(120) NOT NULL,
    [funcion_principal] NVARCHAR(150) NOT NULL,
    [es_comedogenico] BIT NOT NULL CONSTRAINT [DF_catalogo_inci_com] DEFAULT ((0)),
    [indice_comedogenico] INT NOT NULL,
    [es_alergeno_frecuente] BIT NOT NULL CONSTRAINT [DF_catalogo_inci_aler] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_inci_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_inci_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_ingredientes_inci] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_inci_nombre] UNIQUE ([nombre_inci]),
    CONSTRAINT [CK_catalogo_inci_ic] CHECK ([indice_comedogenico]>=(0) AND [indice_comedogenico]<=(5))
);
GO

-- 012. [catalogo].[kits_items]
CREATE TABLE [catalogo].[kits_items] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_kit] BIGINT NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [cantidad_unidades] INT NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_ki_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_ki_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_kits_items] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_ki_kit_sku] UNIQUE ([ID_kit], [ID_variante_sku]),
    CONSTRAINT [CK_catalogo_ki_cant] CHECK ([cantidad_unidades]>=(1))
);
GO

-- 013. [catalogo].[kits_sets]
CREATE TABLE [catalogo].[kits_sets] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_kit] NVARCHAR(40) NOT NULL,
    [nombre_kit] NVARCHAR(120) NOT NULL,
    [descripcion] NVARCHAR(300) NOT NULL,
    [descuento_porcentual_kit] DECIMAL(5, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_kit_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_kit_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_kits_sets] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_kit_codigo] UNIQUE ([codigo_kit]),
    CONSTRAINT [CK_catalogo_kit_desc] CHECK ([descuento_porcentual_kit]>=(0.00) AND [descuento_porcentual_kit]<=(80.00))
);
GO

-- 014. [catalogo].[laboratorios_fabricantes]
CREATE TABLE [catalogo].[laboratorios_fabricantes] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [clave_laboratorio] NVARCHAR(30) NOT NULL,
    [razon_social] NVARCHAR(150) NOT NULL,
    [licencia_sanitaria] NVARCHAR(80) NOT NULL,
    [pais] NVARCHAR(60) NOT NULL,
    [certificacion_gmp_vigente] BIT NOT NULL CONSTRAINT [DF_catalogo_lab_gmp] DEFAULT ((1)),
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_lab_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_lab_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_laboratorios_fabricantes] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_lab_clave] UNIQUE ([clave_laboratorio])
);
GO

-- 015. [catalogo].[marcas]
CREATE TABLE [catalogo].[marcas] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_marca] NVARCHAR(30) NOT NULL,
    [nombre_marca] NVARCHAR(100) NOT NULL,
    [pais_origen] NVARCHAR(60) NOT NULL,
    [sitio_web] NVARCHAR(200) NULL,
    [es_dermocosmetica] BIT NOT NULL CONSTRAINT [DF_catalogo_marcas_dermo] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_marcas_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_marcas_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_marcas] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_marcas_codigo] UNIQUE ([codigo_marca])
);
GO

-- 016. [catalogo].[multimedia_variantes]
CREATE TABLE [catalogo].[multimedia_variantes] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [tipo_archivo] NVARCHAR(20) NOT NULL,
    [url_recurso] NVARCHAR(350) NOT NULL,
    [texto_alternativo_accesibilidad] NVARCHAR(150) NOT NULL,
    [numero_orden] INT NOT NULL,
    [es_imagen_principal] BIT NOT NULL CONSTRAINT [DF_catalogo_mv_princ] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_mv_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_mv_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_multimedia_variantes] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_mv_sku_orden] UNIQUE ([ID_variante_sku], [numero_orden]),
    CONSTRAINT [CK_catalogo_mv_tipo] CHECK ([tipo_archivo]=N'VIDEO_TUTORIAL' OR [tipo_archivo]=N'FOTO_EMPAQUE' OR [tipo_archivo]=N'FOTO_SWATCH_PIEL' OR [tipo_archivo]=N'FOTO_FRONTAL')
);
GO

-- 017. [catalogo].[productos_maestros]
CREATE TABLE [catalogo].[productos_maestros] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_marca] BIGINT NOT NULL,
    [ID_subcategoria] BIGINT NOT NULL,
    [ID_laboratorio] BIGINT NOT NULL,
    [ID_tipo_aplicacion] BIGINT NOT NULL,
    [ID_certificacion_sanitaria] BIGINT NULL,
    [codigo_producto] NVARCHAR(40) NOT NULL,
    [nombre_comercial] NVARCHAR(150) NOT NULL,
    [descripcion_corta] NVARCHAR(300) NOT NULL,
    [descripcion_detallada] NVARCHAR(MAX) NOT NULL,
    [modo_empleo] NVARCHAR(1000) NOT NULL,
    [requiere_prescripcion_medica] BIT NOT NULL CONSTRAINT [DF_catalogo_pm_rpm] DEFAULT ((0)),
    [factor_proteccion_solar_fps] INT NULL,
    [es_sensible_temperatura] BIT NOT NULL CONSTRAINT [DF_catalogo_pm_temp] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_pm_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_pm_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_productos_maestros] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_pm_codigo] UNIQUE ([codigo_producto]),
    CONSTRAINT [CK_catalogo_pm_fps] CHECK ([factor_proteccion_solar_fps] IS NULL OR [factor_proteccion_solar_fps]>=(0) AND [factor_proteccion_solar_fps]<=(100))
);
GO

-- 018. [catalogo].[productos_relacionados]
CREATE TABLE [catalogo].[productos_relacionados] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_producto_origen] BIGINT NOT NULL,
    [ID_producto_destino] BIGINT NOT NULL,
    [tipo_relacion] NVARCHAR(30) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_pr_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_pr_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_productos_relacionados] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_pr_origen_destino] UNIQUE ([ID_producto_origen], [ID_producto_destino]),
    CONSTRAINT [CK_catalogo_pr_tipo] CHECK ([tipo_relacion]=N'PASO_SIGUIENTE_RUTINA' OR [tipo_relacion]=N'SUSTITUTO' OR [tipo_relacion]=N'COMPLEMENTARIO')
);
GO

-- 019. [catalogo].[registros_sanitarios_cofepris]
CREATE TABLE [catalogo].[registros_sanitarios_cofepris] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_producto] BIGINT NOT NULL,
    [numero_registro_sanitario] NVARCHAR(60) NOT NULL,
    [folio_ingreso_tramite] NVARCHAR(60) NOT NULL,
    [fecha_emision] DATE NOT NULL,
    [fecha_vencimiento] DATE NOT NULL,
    [estatus_regulatorio] NVARCHAR(30) NOT NULL,
    [documento_oficial_url] NVARCHAR(300) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_cof_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_cof_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_registros_sanitarios_cofepris] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_cof_numero] UNIQUE ([numero_registro_sanitario]),
    CONSTRAINT [UQ_catalogo_cof_producto] UNIQUE ([ID_producto]),
    CONSTRAINT [CK_catalogo_cof_est] CHECK ([estatus_regulatorio]=N'VENCIDO' OR [estatus_regulatorio]=N'SUSPENDIDO' OR [estatus_regulatorio]=N'EN_RENOVACION' OR [estatus_regulatorio]=N'VIGENTE')
);
GO

-- 020. [catalogo].[subcategorias]
CREATE TABLE [catalogo].[subcategorias] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_categoria] BIGINT NOT NULL,
    [codigo_subcategoria] NVARCHAR(30) NOT NULL,
    [nombre_subcategoria] NVARCHAR(80) NOT NULL,
    [descripcion] NVARCHAR(255) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_subcat_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_subcat_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_subcategorias] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_subcat_codigo] UNIQUE ([codigo_subcategoria])
);
GO

-- 021. [catalogo].[subtonos_maquillaje]
CREATE TABLE [catalogo].[subtonos_maquillaje] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_subtono] NVARCHAR(20) NOT NULL,
    [nombre_subtono] NVARCHAR(50) NOT NULL,
    [descripcion] NVARCHAR(200) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_subt_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_subt_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_subtonos_maquillaje] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_subt_codigo] UNIQUE ([codigo_subtono])
);
GO

-- 022. [catalogo].[tipos_aplicacion]
CREATE TABLE [catalogo].[tipos_aplicacion] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_aplicacion] NVARCHAR(20) NOT NULL,
    [nombre] NVARCHAR(50) NOT NULL,
    [descripcion] NVARCHAR(200) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_ta_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_ta_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_tipos_aplicacion] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_ta_codigo] UNIQUE ([codigo_aplicacion])
);
GO

-- 023. [catalogo].[tonos_variante]
CREATE TABLE [catalogo].[tonos_variante] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [ID_subtono] BIGINT NOT NULL,
    [ID_acabado] BIGINT NOT NULL,
    [codigo_tono_color] NVARCHAR(30) NOT NULL,
    [nombre_tono] NVARCHAR(60) NOT NULL,
    [color_hexadecimal] VARCHAR(7) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_tv_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_tv_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_tonos_variante] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_tv_sku] UNIQUE ([ID_variante_sku]),
    CONSTRAINT [CK_catalogo_tv_hex] CHECK ([color_hexadecimal] like '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]')
);
GO

-- 024. [catalogo].[variantes_sku]
CREATE TABLE [catalogo].[variantes_sku] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_producto] BIGINT NOT NULL,
    [sku_codigo] VARCHAR(50) NOT NULL,
    [codigo_barras_ean13] VARCHAR(14) NOT NULL,
    [nombre_presentacion] NVARCHAR(100) NOT NULL,
    [contenido_neto_gramos_ml] DECIMAL(8, 2) NOT NULL,
    [unidad_medida] VARCHAR(10) NOT NULL,
    [precio_base_menudeo] DECIMAL(12, 2) NOT NULL,
    [costo_estandar_compra] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_catalogo_vsku_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_catalogo_vsku_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_catalogo_variantes_sku] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_catalogo_vsku_codigo] UNIQUE ([sku_codigo]),
    CONSTRAINT [UQ_catalogo_vsku_ean] UNIQUE ([codigo_barras_ean13]),
    CONSTRAINT [CK_catalogo_vsku_precio] CHECK ([precio_base_menudeo]>(0)),
    CONSTRAINT [CK_catalogo_vsku_um] CHECK ([unidad_medida]='PZ' OR [unidad_medida]='OZ' OR [unidad_medida]='G' OR [unidad_medida]='ML')
);
GO

-- 025. [clientes].[cliente_condiciones]
CREATE TABLE [clientes].[cliente_condiciones] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [ID_condicion_dermatologica] BIGINT NOT NULL,
    [diagnosticada_por_medico] BIT NOT NULL CONSTRAINT [DF_clientes_cc_dpm] DEFAULT ((0)),
    [notas_paciente] NVARCHAR(255) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_cc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_cc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_cliente_condiciones] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_clientes_cc_cliente_condicion] UNIQUE ([ID_cliente], [ID_condicion_dermatologica])
);
GO

-- 026. [clientes].[clientes]
CREATE TABLE [clientes].[clientes] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_usuario] BIGINT NOT NULL,
    [nombres] NVARCHAR(80) NOT NULL,
    [primer_apellido] NVARCHAR(60) NOT NULL,
    [segundo_apellido] NVARCHAR(60) NULL,
    [fecha_nacimiento] DATE NOT NULL,
    [genero] NVARCHAR(20) NULL,
    [curp] NVARCHAR(18) NULL,
    [rfc] NVARCHAR(13) NULL,
    [telefono_fijo] NVARCHAR(20) NULL,
    [acepta_terminos] BIT NOT NULL CONSTRAINT [DF_clientes_cli_at] DEFAULT ((1)),
    [fecha_aceptacion_terminos] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_cli_fat] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_cli_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_cli_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_clientes] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_clientes_cli_usuario] UNIQUE ([ID_usuario]),
    CONSTRAINT [CK_clientes_cli_gen] CHECK ([genero]=N'PREFIERO_NO_DECIR' OR [genero]=N'NO_BINARIO' OR [genero]=N'MASCULINO' OR [genero]=N'FEMENINO')
);
GO

-- 027. [clientes].[condiciones_dermatologicas]
CREATE TABLE [clientes].[condiciones_dermatologicas] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_condicion] NVARCHAR(30) NOT NULL,
    [nombre_condicion] NVARCHAR(80) NOT NULL,
    [descripcion_patologica] NVARCHAR(255) NOT NULL,
    [nivel_severidad_tipica] NVARCHAR(20) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_cd_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_cd_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_condiciones_dermatologicas] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_clientes_cd_codigo] UNIQUE ([codigo_condicion]),
    CONSTRAINT [CK_clientes_cd_sev] CHECK ([nivel_severidad_tipica]=N'SEVERA' OR [nivel_severidad_tipica]=N'MODERADA' OR [nivel_severidad_tipica]=N'LEVE')
);
GO

-- 028. [clientes].[consentimientos_privacidad]
CREATE TABLE [clientes].[consentimientos_privacidad] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [version_aviso_privacidad] NVARCHAR(20) NOT NULL,
    [acepta_finalidades_primarias] BIT NOT NULL CONSTRAINT [DF_clientes_cp_fp] DEFAULT ((1)),
    [acepta_finalidades_secundarias_marketing] BIT NOT NULL CONSTRAINT [DF_clientes_cp_fs] DEFAULT ((0)),
    [acepta_tratamiento_datos_salud_sensibles] BIT NOT NULL CONSTRAINT [DF_clientes_cp_dss] DEFAULT ((1)),
    [direccion_ip_firma] NVARCHAR(45) NOT NULL,
    [medio_consentimiento] NVARCHAR(30) NOT NULL,
    [fecha_consentimiento] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_cp_fc] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_cp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_cp_fcreacion] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_consentimientos_privacidad] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_clientes_cp_medio] CHECK ([medio_consentimiento]=N'EN_SUCURSAL' OR [medio_consentimiento]=N'FIRMA_ELECTRONICA' OR [medio_consentimiento]=N'CHECKBOX_DIGITAL')
);
GO

-- 029. [clientes].[cuestionarios_diagnostico]
CREATE TABLE [clientes].[cuestionarios_diagnostico] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_cuestionario] NVARCHAR(30) NOT NULL,
    [titulo] NVARCHAR(120) NOT NULL,
    [descripcion] NVARCHAR(255) NOT NULL,
    [version_clinica] NVARCHAR(10) NOT NULL,
    [vigente_desde] DATE NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_cdiag_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_cdiag_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_cuestionarios_diagnostico] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_clientes_cdiag_codigo] UNIQUE ([codigo_cuestionario])
);
GO

-- 030. [clientes].[direcciones]
CREATE TABLE [clientes].[direcciones] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [alias_direccion] NVARCHAR(50) NOT NULL,
    [calle] NVARCHAR(120) NOT NULL,
    [numero_exterior] NVARCHAR(20) NOT NULL,
    [numero_interior] NVARCHAR(20) NULL,
    [colonia] NVARCHAR(100) NOT NULL,
    [codigo_postal] NVARCHAR(10) NOT NULL,
    [municipio_alcaldia] NVARCHAR(100) NOT NULL,
    [estado] NVARCHAR(80) NOT NULL,
    [pais] NVARCHAR(60) NOT NULL CONSTRAINT [DF_clientes_dir_pais] DEFAULT (N'México'),
    [referencias] NVARCHAR(255) NULL,
    [es_predeterminada_envio] BIT NOT NULL CONSTRAINT [DF_clientes_dir_pe] DEFAULT ((0)),
    [es_predeterminada_facturacion] BIT NOT NULL CONSTRAINT [DF_clientes_dir_pf] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_dir_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_dir_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_direcciones] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 031. [clientes].[evaluaciones_diagnostico]
CREATE TABLE [clientes].[evaluaciones_diagnostico] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [ID_cuestionario] BIGINT NOT NULL,
    [fecha_realizacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_ed_fr] DEFAULT (sysdatetime()),
    [puntaje_total] INT NOT NULL,
    [diagnostico_sugerido] NVARCHAR(150) NOT NULL,
    [observaciones_dermoconsultor] NVARCHAR(500) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_ed_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_ed_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_evaluaciones_diagnostico] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 032. [clientes].[metodos_pago_tokenizados]
CREATE TABLE [clientes].[metodos_pago_tokenizados] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [pasarela_emisor] NVARCHAR(30) NOT NULL,
    [token_tarjeta_pasarela] NVARCHAR(120) NOT NULL,
    [marca_tarjeta] NVARCHAR(30) NOT NULL,
    [ultimos_cuatro_digitos] VARCHAR(4) NOT NULL,
    [mes_expiracion] INT NOT NULL,
    [anio_expiracion] INT NOT NULL,
    [titular_tarjeta_hash] NVARCHAR(128) NOT NULL,
    [es_predeterminada] BIT NOT NULL CONSTRAINT [DF_clientes_mpt_pred] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_mpt_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_mpt_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_metodos_pago_tokenizados] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_clientes_mpt_token] UNIQUE ([token_tarjeta_pasarela]),
    CONSTRAINT [CK_clientes_mpt_anio] CHECK ([anio_expiracion]>=(2026)),
    CONSTRAINT [CK_clientes_mpt_mes] CHECK ([mes_expiracion]>=(1) AND [mes_expiracion]<=(12))
);
GO

-- 033. [clientes].[opciones_pregunta]
CREATE TABLE [clientes].[opciones_pregunta] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_pregunta] BIGINT NOT NULL,
    [clave_opcion] NVARCHAR(20) NOT NULL,
    [texto_opcion] NVARCHAR(150) NOT NULL,
    [peso_clinico_puntos] INT NOT NULL CONSTRAINT [DF_clientes_op_peso] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_op_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_op_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_opciones_pregunta] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_clientes_op_pregunta_clave] UNIQUE ([ID_pregunta], [clave_opcion])
);
GO

-- 034. [clientes].[perfil_cutaneo]
CREATE TABLE [clientes].[perfil_cutaneo] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [ID_tipo_piel] BIGINT NOT NULL,
    [sensibilidad_solar] NVARCHAR(30) NOT NULL,
    [nivel_oleosidad] NVARCHAR(20) NOT NULL,
    [poros_dilatados] BIT NOT NULL CONSTRAINT [DF_clientes_pc_poros] DEFAULT ((0)),
    [propension_acne] BIT NOT NULL CONSTRAINT [DF_clientes_pc_acne] DEFAULT ((0)),
    [manchas_hiperpigmentacion] BIT NOT NULL CONSTRAINT [DF_clientes_pc_manchas] DEFAULT ((0)),
    [lineas_expresion] BIT NOT NULL CONSTRAINT [DF_clientes_pc_lineas] DEFAULT ((0)),
    [consentimiento_datos_sensibles] BIT NOT NULL CONSTRAINT [DF_clientes_pc_cds] DEFAULT ((1)),
    [fecha_declaracion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_pc_fd] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_pc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_pc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_perfil_cutaneo] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_clientes_pc_cliente] UNIQUE ([ID_cliente]),
    CONSTRAINT [CK_clientes_pc_oleo] CHECK ([nivel_oleosidad]=N'GRASA_TOTAL' OR [nivel_oleosidad]=N'ZONA_T' OR [nivel_oleosidad]=N'EQUILIBRADA' OR [nivel_oleosidad]=N'SECA'),
    CONSTRAINT [CK_clientes_pc_solar] CHECK ([sensibilidad_solar]=N'EXTREMA' OR [sensibilidad_solar]=N'ALTA' OR [sensibilidad_solar]=N'MODERADA' OR [sensibilidad_solar]=N'MUY_BAJA')
);
GO

-- 035. [clientes].[preferencias_comunicacion]
CREATE TABLE [clientes].[preferencias_comunicacion] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [canal_email] BIT NOT NULL CONSTRAINT [DF_clientes_pcom_email] DEFAULT ((1)),
    [canal_sms] BIT NOT NULL CONSTRAINT [DF_clientes_pcom_sms] DEFAULT ((0)),
    [canal_whatsapp] BIT NOT NULL CONSTRAINT [DF_clientes_pcom_wa] DEFAULT ((0)),
    [notificaciones_ofertas] BIT NOT NULL CONSTRAINT [DF_clientes_pcom_ofertas] DEFAULT ((1)),
    [alertas_reabastecimiento_rutina] BIT NOT NULL CONSTRAINT [DF_clientes_pcom_reab] DEFAULT ((1)),
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_pcom_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_pcom_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_preferencias_comunicacion] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_clientes_pcom_cliente] UNIQUE ([ID_cliente])
);
GO

-- 036. [clientes].[preguntas_diagnostico]
CREATE TABLE [clientes].[preguntas_diagnostico] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cuestionario] BIGINT NOT NULL,
    [numero_orden] INT NOT NULL,
    [enunciado_pregunta] NVARCHAR(255) NOT NULL,
    [tipo_respuesta] NVARCHAR(30) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_pd_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_pd_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_preguntas_diagnostico] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_clientes_pd_orden] UNIQUE ([ID_cuestionario], [numero_orden]),
    CONSTRAINT [CK_clientes_pd_tr] CHECK ([tipo_respuesta]=N'ESCALA_NUMERICA' OR [tipo_respuesta]=N'OPCION_MULTIPLE' OR [tipo_respuesta]=N'OPCION_UNICA')
);
GO

-- 037. [clientes].[respuestas_evaluacion]
CREATE TABLE [clientes].[respuestas_evaluacion] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_evaluacion] BIGINT NOT NULL,
    [ID_pregunta] BIGINT NOT NULL,
    [ID_opcion_seleccionada] BIGINT NOT NULL,
    [valor_texto_adicional] NVARCHAR(255) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_re_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_re_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_respuestas_evaluacion] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_clientes_re_eval_preg] UNIQUE ([ID_evaluacion], [ID_pregunta], [ID_opcion_seleccionada])
);
GO

-- 038. [clientes].[solicitudes_arco]
CREATE TABLE [clientes].[solicitudes_arco] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_solicitud] NVARCHAR(35) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [tipo_derecho] NVARCHAR(20) NOT NULL,
    [motivo_solicitud] NVARCHAR(500) NOT NULL,
    [estado_tramite] NVARCHAR(20) NOT NULL,
    [fecha_limite_respuesta] DATE NOT NULL,
    [resolucion_juridica] NVARCHAR(1000) NULL,
    [fecha_resolucion] DATETIME2(3) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_arco_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_arco_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_solicitudes_arco] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_clientes_arco_folio] UNIQUE ([folio_solicitud]),
    CONSTRAINT [CK_clientes_arco_est] CHECK ([estado_tramite]=N'CONCLUIDA' OR [estado_tramite]=N'IMPROCEDENTE' OR [estado_tramite]=N'PROCEDENTE' OR [estado_tramite]=N'DOCUMENTACION_REQUERIDA' OR [estado_tramite]=N'EN_REVISION' OR [estado_tramite]=N'RECIBIDA'),
    CONSTRAINT [CK_clientes_arco_tipo] CHECK ([tipo_derecho]=N'OPOSICION' OR [tipo_derecho]=N'CANCELACION' OR [tipo_derecho]=N'RECTIFICACION' OR [tipo_derecho]=N'ACCESO')
);
GO

-- 039. [clientes].[tipos_piel]
CREATE TABLE [clientes].[tipos_piel] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_piel] NVARCHAR(20) NOT NULL,
    [nombre] NVARCHAR(50) NOT NULL,
    [descripcion_clinica] NVARCHAR(255) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_clientes_tp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_clientes_tp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_clientes_tipos_piel] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_clientes_tp_codigo] UNIQUE ([codigo_piel])
);
GO

-- 040. [compras].[contactos_proveedor]
CREATE TABLE [compras].[contactos_proveedor] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_proveedor] BIGINT NOT NULL,
    [nombre_contacto] NVARCHAR(100) NOT NULL,
    [puesto_cargo] NVARCHAR(80) NOT NULL,
    [email_contacto] NVARCHAR(150) NOT NULL,
    [telefono_directo] NVARCHAR(20) NOT NULL,
    [es_contacto_principal] BIT NOT NULL CONSTRAINT [DF_compras_cp_princ] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_compras_cp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_cp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_compras_contactos_prov] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 041. [compras].[estados_orden_compra]
CREATE TABLE [compras].[estados_orden_compra] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_estado] NVARCHAR(20) NOT NULL,
    [nombre_estado] NVARCHAR(50) NOT NULL,
    [descripcion] NVARCHAR(200) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_compras_eoc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_eoc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_compras_estados_oc] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_compras_eoc_codigo] UNIQUE ([codigo_estado])
);
GO

-- 042. [compras].[inspecciones_sanitarias_qa]
CREATE TABLE [compras].[inspecciones_sanitarias_qa] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_recepcion_detalle] BIGINT NOT NULL,
    [sellos_sanitarios_intactos] BIT NOT NULL,
    [empaque_sin_derrames] BIT NOT NULL,
    [codigo_lote_laboratorio] NVARCHAR(50) NOT NULL,
    [fecha_caducidad_impresa] DATE NOT NULL,
    [dictamen_qa] NVARCHAR(20) NOT NULL,
    [justificacion_sanitaria] NVARCHAR(300) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_compras_qa_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_qa_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_compras_inspecciones_qa] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_compras_qa_dict] CHECK ([dictamen_qa]=N'RETENIDO_EN_CUARENTENA' OR [dictamen_qa]=N'RECHAZADO_DEVOLVER' OR [dictamen_qa]=N'APROBADO')
);
GO

-- 043. [compras].[ordenes_compra]
CREATE TABLE [compras].[ordenes_compra] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_orden_compra] NVARCHAR(35) NOT NULL,
    [ID_proveedor] BIGINT NOT NULL,
    [ID_estado_oc] BIGINT NOT NULL,
    [fecha_emision] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_oc_fe] DEFAULT (sysdatetime()),
    [fecha_entrega_esperada] DATE NOT NULL,
    [subtotal] DECIMAL(12, 2) NOT NULL,
    [total_iva] DECIMAL(12, 2) NOT NULL,
    [total_orden_compra] DECIMAL(12, 2) NOT NULL,
    [condiciones_pago] NVARCHAR(150) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_compras_oc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_oc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_compras_ordenes_compra] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_compras_oc_folio] UNIQUE ([folio_orden_compra])
);
GO

-- 044. [compras].[ordenes_compra_detalles]
CREATE TABLE [compras].[ordenes_compra_detalles] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_orden_compra] BIGINT NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [cantidad_pedida] INT NOT NULL,
    [cantidad_recibida] INT NOT NULL CONSTRAINT [DF_compras_ocd_cr] DEFAULT ((0)),
    [costo_unitario_compra] DECIMAL(12, 2) NOT NULL,
    [importe_total_linea] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_compras_ocd_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_ocd_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_compras_oc_detalles] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_compras_ocd_oc_sku] UNIQUE ([ID_orden_compra], [ID_variante_sku]),
    CONSTRAINT [CK_compras_ocd_cp] CHECK ([cantidad_pedida]>=(1))
);
GO

-- 045. [compras].[proveedor_productos]
CREATE TABLE [compras].[proveedor_productos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_proveedor] BIGINT NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [codigo_articulo_proveedor] NVARCHAR(50) NOT NULL,
    [costo_negociado_unitario] DECIMAL(12, 2) NOT NULL,
    [lote_minimo_compra] INT NOT NULL CONSTRAINT [DF_compras_pp_lmin] DEFAULT ((1)),
    [activo] BIT NOT NULL CONSTRAINT [DF_compras_pp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_pp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_compras_proveedor_sku] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_compras_pp_prov_sku] UNIQUE ([ID_proveedor], [ID_variante_sku]),
    CONSTRAINT [CK_compras_pp_costo] CHECK ([costo_negociado_unitario]>(0))
);
GO

-- 046. [compras].[proveedor_slas]
CREATE TABLE [compras].[proveedor_slas] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_proveedor] BIGINT NOT NULL,
    [tiempo_promedio_entrega_dias] INT NOT NULL,
    [porcentaje_tolerancia_mermas] DECIMAL(4, 2) NOT NULL CONSTRAINT [DF_compras_sla_mermas] DEFAULT ((0.50)),
    [penalizacion_por_dia_retraso_porc] DECIMAL(4, 2) NOT NULL CONSTRAINT [DF_compras_sla_penal] DEFAULT ((1.00)),
    [vigencia_acuerdo_fin] DATE NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_compras_sla_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_sla_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_compras_slas] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_compras_sla_dias] CHECK ([tiempo_promedio_entrega_dias]>=(1))
);
GO

-- 047. [compras].[proveedores]
CREATE TABLE [compras].[proveedores] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_proveedor] NVARCHAR(30) NOT NULL,
    [razon_social] NVARCHAR(150) NOT NULL,
    [nombre_comercial] NVARCHAR(120) NOT NULL,
    [rfc_proveedor] VARCHAR(13) NOT NULL,
    [pais_origen] NVARCHAR(60) NOT NULL,
    [dias_credito_pago] INT NOT NULL CONSTRAINT [DF_compras_prov_cred] DEFAULT ((30)),
    [calificacion_calidad_sanitaria] DECIMAL(3, 2) NOT NULL CONSTRAINT [DF_compras_prov_calif] DEFAULT ((5.00)),
    [activo] BIT NOT NULL CONSTRAINT [DF_compras_prov_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_prov_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_compras_proveedores] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_compras_prov_codigo] UNIQUE ([codigo_proveedor]),
    CONSTRAINT [UQ_compras_prov_rfc] UNIQUE ([rfc_proveedor])
);
GO

-- 048. [compras].[recepciones_detalles]
CREATE TABLE [compras].[recepciones_detalles] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_recepcion] BIGINT NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [cantidad_recibida_bultos] INT NOT NULL,
    [cantidad_unidades_inspeccionadas] INT NOT NULL,
    [temperatura_llegada_celsius] DECIMAL(4, 1) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_compras_recd_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_recd_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_compras_recepciones_det] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 049. [compras].[recepciones_mercancia]
CREATE TABLE [compras].[recepciones_mercancia] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_recepcion] NVARCHAR(35) NOT NULL,
    [ID_orden_compra] BIGINT NOT NULL,
    [numero_remision_proveedor] NVARCHAR(60) NOT NULL,
    [fecha_ingreso_muelle] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_rm_fim] DEFAULT (sysdatetime()),
    [observaciones_chofer_transporte] NVARCHAR(250) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_compras_rm_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_rm_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_compras_recepciones] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_compras_rm_folio] UNIQUE ([folio_recepcion])
);
GO

-- 050. [compras].[requisiciones]
CREATE TABLE [compras].[requisiciones] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_requisicion] NVARCHAR(35) NOT NULL,
    [departamento_solicitante] NVARCHAR(80) NOT NULL,
    [prioridad] NVARCHAR(20) NOT NULL,
    [motivo_solicitud] NVARCHAR(300) NOT NULL,
    [fecha_limite_requerida] DATE NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_compras_req_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_req_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_compras_requisiciones] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_compras_req_folio] UNIQUE ([folio_requisicion]),
    CONSTRAINT [CK_compras_req_prio] CHECK ([prioridad]=N'URGENTE_DESABASTO' OR [prioridad]=N'MEDIA' OR [prioridad]=N'BAJA')
);
GO

-- 051. [compras].[requisiciones_detalles]
CREATE TABLE [compras].[requisiciones_detalles] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_requisicion] BIGINT NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [cantidad_requerida] INT NOT NULL,
    [cantidad_aprobada] INT NOT NULL CONSTRAINT [DF_compras_rd_aprob] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_compras_rd_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_compras_rd_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_compras_requisiciones_det] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_compras_rd_req_sku] UNIQUE ([ID_requisicion], [ID_variante_sku]),
    CONSTRAINT [CK_compras_rd_cant] CHECK ([cantidad_requerida]>=(1))
);
GO

-- 052. [comunidad].[listas_deseos]
CREATE TABLE [comunidad].[listas_deseos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [nombre_lista] NVARCHAR(80) NOT NULL,
    [es_publica] BIT NOT NULL CONSTRAINT [DF_comunidad_ld_pub] DEFAULT ((0)),
    [token_compartir] NVARCHAR(64) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_comunidad_ld_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_comunidad_ld_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_comunidad_listas_deseos] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 053. [comunidad].[rutinas_belleza]
CREATE TABLE [comunidad].[rutinas_belleza] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [nombre_rutina] NVARCHAR(100) NOT NULL,
    [momento_dia] NVARCHAR(20) NOT NULL,
    [es_publica] BIT NOT NULL CONSTRAINT [DF_comunidad_rb_pub] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_comunidad_rb_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_comunidad_rb_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_comunidad_rutinas_belleza] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_comunidad_rb_momento] CHECK ([momento_dia]=N'SEMANAL' OR [momento_dia]=N'NOCHE' OR [momento_dia]=N'MAÑANA')
);
GO

-- 054. [comunidad].[rutinas_pasos]
CREATE TABLE [comunidad].[rutinas_pasos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_rutina] BIGINT NOT NULL,
    [numero_paso] INT NOT NULL,
    [nombre_fase] NVARCHAR(60) NOT NULL,
    [instrucciones_aplicacion] NVARCHAR(255) NULL,
    [tiempo_espera_segundos] INT NOT NULL CONSTRAINT [DF_comunidad_rp_tespera] DEFAULT ((60)),
    [activo] BIT NOT NULL CONSTRAINT [DF_comunidad_rp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_comunidad_rp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_comunidad_rutinas_pasos] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_comunidad_rp_rutina_paso] UNIQUE ([ID_rutina], [numero_paso]),
    CONSTRAINT [CK_comunidad_rp_paso] CHECK ([numero_paso]>=(1) AND [numero_paso]<=(15))
);
GO

-- 055. [comunidad].[rutinas_productos]
CREATE TABLE [comunidad].[rutinas_productos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_rutina_paso] BIGINT NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [es_producto_principal] BIT NOT NULL CONSTRAINT [DF_comunidad_rprod_princ] DEFAULT ((1)),
    [activo] BIT NOT NULL CONSTRAINT [DF_comunidad_rprod_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_comunidad_rprod_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_comunidad_rutinas_productos] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_comunidad_rprod_paso_sku] UNIQUE ([ID_rutina_paso], [ID_variante_sku])
);
GO

-- 056. [envios].[despachos_orden]
CREATE TABLE [envios].[despachos_orden] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_despacho] NVARCHAR(35) NOT NULL,
    [ID_orden_split] BIGINT NOT NULL,
    [ID_transportista] BIGINT NOT NULL,
    [ID_servicio_envio] BIGINT NOT NULL,
    [fecha_recoleccion_paqueteria] DATETIME2(3) NULL,
    [fecha_promesa_entrega] DATE NOT NULL,
    [fecha_entrega_real] DATETIME2(3) NULL,
    [estado_envio] NVARCHAR(25) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_envios_do_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_do_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_envios_despachos] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_envios_do_folio] UNIQUE ([folio_despacho]),
    CONSTRAINT [CK_envios_do_est] CHECK ([estado_envio]=N'INCIDENCIA' OR [estado_envio]=N'ENTREGADO' OR [estado_envio]=N'EN_RUTA_LOCAL' OR [estado_envio]=N'EN_TRANSITO' OR [estado_envio]=N'RECOLECTADO' OR [estado_envio]=N'PREPARANDO_PAQUETE')
);
GO

-- 057. [envios].[eventos_tracking_bitacora]
CREATE TABLE [envios].[eventos_tracking_bitacora] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_guia_rastreo] BIGINT NOT NULL,
    [codigo_estatus_paqueteria] NVARCHAR(40) NOT NULL,
    [descripcion_evento] NVARCHAR(250) NOT NULL,
    [ubicacion_ciudad_evento] NVARCHAR(100) NOT NULL,
    [fecha_hora_evento] DATETIME2(3) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_envios_etb_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_etb_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_envios_eventos_tracking] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 058. [envios].[guias_rastreo]
CREATE TABLE [envios].[guias_rastreo] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_paquete_bulto] BIGINT NOT NULL,
    [numero_guia_tracking] NVARCHAR(80) NOT NULL,
    [url_rastreo_directo] NVARCHAR(300) NOT NULL,
    [etiqueta_pdf_base64_url] NVARCHAR(300) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_envios_gr_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_gr_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_envios_guias] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_envios_gr_guia] UNIQUE ([numero_guia_tracking])
);
GO

-- 059. [envios].[incidencias_logisticas]
CREATE TABLE [envios].[incidencias_logisticas] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_despacho] BIGINT NOT NULL,
    [tipo_incidencia] NVARCHAR(30) NOT NULL,
    [descripcion_hechos] NVARCHAR(500) NOT NULL,
    [indemnizacion_reclamada] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_envios_il_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_il_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_envios_incidencias] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_envios_il_tipo] CHECK ([tipo_incidencia]=N'DIRECCION_INEXISTENTE' OR [tipo_incidencia]=N'ROBO_EN_TRANSITO' OR [tipo_incidencia]=N'PAQUETE_DANADO_DERRAME' OR [tipo_incidencia]=N'EXTRAVIO_TOTAL')
);
GO

-- 060. [envios].[intentos_entrega_fallidos]
CREATE TABLE [envios].[intentos_entrega_fallidos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_despacho] BIGINT NOT NULL,
    [numero_visita] INT NOT NULL,
    [motivo_no_entrega] NVARCHAR(150) NOT NULL,
    [fecha_intento] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_ief_fi] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_envios_ief_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_ief_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_envios_intentos_fallidos] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_envios_ief_visita] CHECK ([numero_visita]>=(1) AND [numero_visita]<=(3))
);
GO

-- 061. [envios].[paquetes_bultos]
CREATE TABLE [envios].[paquetes_bultos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_despacho] BIGINT NOT NULL,
    [codigo_bulto] NVARCHAR(40) NOT NULL,
    [peso_bruto_kg] DECIMAL(6, 2) NOT NULL,
    [alto_cm] DECIMAL(5, 1) NOT NULL,
    [ancho_cm] DECIMAL(5, 1) NOT NULL,
    [largo_cm] DECIMAL(5, 1) NOT NULL,
    [peso_volumetrico_kg] NUMERIC(24, 9) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_envios_pb_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_pb_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_envios_paquetes] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_envios_pb_codigo] UNIQUE ([codigo_bulto])
);
GO

-- 062. [envios].[paquetes_contenido_lotes]
CREATE TABLE [envios].[paquetes_contenido_lotes] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_paquete_bulto] BIGINT NOT NULL,
    [ID_orden_detalle] BIGINT NOT NULL,
    [ID_lote] BIGINT NOT NULL,
    [cantidad_piezas_en_paquete] INT NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_envios_pcl_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_pcl_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_envios_contenido_lotes] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_envios_pcl_cant] CHECK ([cantidad_piezas_en_paquete]>=(1))
);
GO

-- 063. [envios].[puntos_recoleccion_pickup]
CREATE TABLE [envios].[puntos_recoleccion_pickup] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_transportista] BIGINT NOT NULL,
    [ID_almacen_origen] BIGINT NOT NULL,
    [codigo_locker] NVARCHAR(30) NOT NULL,
    [nombre_establecimiento] NVARCHAR(100) NOT NULL,
    [direccion_completa] NVARCHAR(200) NOT NULL,
    [horario_atencion] NVARCHAR(100) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_envios_prp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_prp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_envios_pickup] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_envios_prp_codigo] UNIQUE ([codigo_locker])
);
GO

-- 064. [envios].[seguros_mercancia]
CREATE TABLE [envios].[seguros_mercancia] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_despacho] BIGINT NOT NULL,
    [aseguradora] NVARCHAR(100) NOT NULL,
    [numero_poliza] NVARCHAR(60) NOT NULL,
    [valor_asegurado] DECIMAL(12, 2) NOT NULL,
    [costo_prima] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_envios_sm_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_sm_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_envios_seguros] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_envios_sm_despacho] UNIQUE ([ID_despacho])
);
GO

-- 065. [envios].[tarifas_zonas_postales]
CREATE TABLE [envios].[tarifas_zonas_postales] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_transportista] BIGINT NOT NULL,
    [ID_servicio_envio] BIGINT NOT NULL,
    [codigo_postal_origen_prefijo] VARCHAR(3) NOT NULL,
    [codigo_postal_destino_prefijo] VARCHAR(3) NOT NULL,
    [peso_limite_kg] DECIMAL(6, 2) NOT NULL,
    [costo_base_envio] DECIMAL(12, 2) NOT NULL,
    [costo_kg_adicional] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_envios_tzp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_tzp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_envios_tarifas] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 066. [envios].[tipos_servicio_envio]
CREATE TABLE [envios].[tipos_servicio_envio] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_servicio] NVARCHAR(20) NOT NULL,
    [nombre_servicio] NVARCHAR(60) NOT NULL,
    [tiempo_garantizado_horas] INT NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_envios_tse_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_tse_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_envios_tipos_servicio] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_envios_tse_codigo] UNIQUE ([codigo_servicio])
);
GO

-- 067. [envios].[transportistas_paqueterias]
CREATE TABLE [envios].[transportistas_paqueterias] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_transportista] NVARCHAR(20) NOT NULL,
    [nombre_comercial] NVARCHAR(60) NOT NULL,
    [api_endpoint_tracking] NVARCHAR(250) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_envios_tp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_envios_tp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_envios_transportistas] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_envios_tp_codigo] UNIQUE ([codigo_transportista])
);
GO

-- 068. [fiscal].[cancelaciones_cfdi]
CREATE TABLE [fiscal].[cancelaciones_cfdi] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_factura] BIGINT NOT NULL,
    [motivo_cancelacion_sat] VARCHAR(4) NOT NULL,
    [uuid_sustitucion] UNIQUEIDENTIFIER NULL,
    [acuse_cancelacion_sat] NVARCHAR(MAX) NOT NULL,
    [fecha_solicitud_cancelacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_fiscal_ccfdi_fsol] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_fiscal_ccfdi_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_fiscal_ccfdi_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_fiscal_cancelaciones] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_fiscal_ccfdi_mot] CHECK ([motivo_cancelacion_sat]='04' OR [motivo_cancelacion_sat]='03' OR [motivo_cancelacion_sat]='02' OR [motivo_cancelacion_sat]='01')
);
GO

-- 069. [fiscal].[complementos_pago]
CREATE TABLE [fiscal].[complementos_pago] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_factura] BIGINT NOT NULL,
    [ID_transaccion] BIGINT NOT NULL,
    [uuid_sat_complemento] UNIQUEIDENTIFIER NOT NULL,
    [numero_parcialidad] INT NOT NULL CONSTRAINT [DF_fiscal_cp_parc] DEFAULT ((1)),
    [saldo_anterior] DECIMAL(12, 2) NOT NULL,
    [monto_pagado] DECIMAL(12, 2) NOT NULL,
    [saldo_insoluto] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_fiscal_cp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_fiscal_cp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_fiscal_complementos_pago] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_fiscal_cp_uuid] UNIQUE ([uuid_sat_complemento])
);
GO

-- 070. [fiscal].[datos_fiscales_cliente]
CREATE TABLE [fiscal].[datos_fiscales_cliente] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [rfc_emisor] VARCHAR(13) NOT NULL,
    [razon_social] NVARCHAR(150) NOT NULL,
    [codigo_postal_fiscal] VARCHAR(10) NOT NULL,
    [ID_regimen_sat] BIGINT NOT NULL,
    [ID_uso_cfdi_predeterminado] BIGINT NOT NULL,
    [correo_envio_cfdi] NVARCHAR(150) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_fiscal_dfc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_fiscal_dfc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_fiscal_datos_fiscales] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 071. [fiscal].[facturas_cfdi]
CREATE TABLE [fiscal].[facturas_cfdi] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [ID_dato_fiscal] BIGINT NOT NULL,
    [serie_factura] VARCHAR(10) NOT NULL,
    [folio_factura] VARCHAR(20) NOT NULL,
    [uuid_sat_fiscal] UNIQUEIDENTIFIER NOT NULL,
    [sello_digital_cfdi] NVARCHAR(MAX) NOT NULL,
    [sello_sat] NVARCHAR(MAX) NOT NULL,
    [cadena_original_timbre] NVARCHAR(MAX) NOT NULL,
    [numero_certificado_sat] VARCHAR(20) NOT NULL,
    [fecha_timbrado] DATETIME2(3) NOT NULL,
    [monto_total_facturado] DECIMAL(12, 2) NOT NULL,
    [estado_cfdi] NVARCHAR(20) NOT NULL,
    [xml_comprobante_url] NVARCHAR(300) NOT NULL,
    [pdf_representacion_url] NVARCHAR(300) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_fiscal_fcfdi_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_fiscal_fcfdi_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_fiscal_facturas] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_fiscal_fcfdi_uuid] UNIQUE ([uuid_sat_fiscal]),
    CONSTRAINT [CK_fiscal_fcfdi_est] CHECK ([estado_cfdi]=N'ERROR_TIMBRADO' OR [estado_cfdi]=N'CANCELADA_SAT' OR [estado_cfdi]=N'TIMBRADA_VIGENTE')
);
GO

-- 072. [fiscal].[facturas_partidas]
CREATE TABLE [fiscal].[facturas_partidas] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_factura] BIGINT NOT NULL,
    [clave_producto_servicio_sat] VARCHAR(10) NOT NULL,
    [clave_unidad_sat] VARCHAR(5) NOT NULL,
    [cantidad] DECIMAL(12, 2) NOT NULL,
    [valor_unitario] DECIMAL(12, 2) NOT NULL,
    [importe_neto] DECIMAL(12, 2) NOT NULL,
    [objeto_impuesto] VARCHAR(3) NOT NULL CONSTRAINT [DF_fiscal_fp_obj] DEFAULT ('02'),
    [activo] BIT NOT NULL CONSTRAINT [DF_fiscal_fp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_fiscal_fp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_fiscal_facturas_partidas] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 073. [fiscal].[notas_credito]
CREATE TABLE [fiscal].[notas_credito] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_factura] BIGINT NOT NULL,
    [uuid_sat_nota_credito] UNIQUEIDENTIFIER NOT NULL,
    [motivo_devolucion_sat] VARCHAR(3) NOT NULL,
    [subtotal_acreditado] DECIMAL(12, 2) NOT NULL,
    [iva_acreditado] DECIMAL(12, 2) NOT NULL,
    [total_acreditado] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_fiscal_nc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_fiscal_nc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_fiscal_notas_credito] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_fiscal_nc_uuid] UNIQUE ([uuid_sat_nota_credito])
);
GO

-- 074. [fiscal].[regimenes_sat]
CREATE TABLE [fiscal].[regimenes_sat] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [clave_regimen_sat] VARCHAR(4) NOT NULL,
    [descripcion] NVARCHAR(200) NOT NULL,
    [aplica_persona_fisica] BIT NOT NULL,
    [aplica_persona_moral] BIT NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_fiscal_rs_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_fiscal_rs_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_fiscal_regimenes_sat] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_fiscal_rs_clave] UNIQUE ([clave_regimen_sat])
);
GO

-- 075. [fiscal].[usos_cfdi]
CREATE TABLE [fiscal].[usos_cfdi] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [clave_uso_cfdi] VARCHAR(5) NOT NULL,
    [descripcion] NVARCHAR(150) NOT NULL,
    [aplica_fisica] BIT NOT NULL,
    [aplica_moral] BIT NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_fiscal_uc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_fiscal_uc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_fiscal_usos_cfdi] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_fiscal_uc_clave] UNIQUE ([clave_uso_cfdi])
);
GO

-- 076. [pagos].[billetera_electronica]
CREATE TABLE [pagos].[billetera_electronica] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [saldo_disponible] DECIMAL(12, 2) NOT NULL CONSTRAINT [DF_pagos_be_saldo] DEFAULT ((0.00)),
    [saldo_bloqueado_retenido] DECIMAL(12, 2) NOT NULL CONSTRAINT [DF_pagos_be_bloq] DEFAULT ((0.00)),
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_be_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_be_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_billetera] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_pagos_be_cliente] UNIQUE ([ID_cliente])
);
GO

-- 077. [pagos].[contracargos_chargebacks]
CREATE TABLE [pagos].[contracargos_chargebacks] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_transaccion] BIGINT NOT NULL,
    [folio_disputa_pasarela] NVARCHAR(60) NOT NULL,
    [motivo_disputa] NVARCHAR(150) NOT NULL,
    [monto_disputado] DECIMAL(12, 2) NOT NULL,
    [fecha_notificacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_cc_fn] DEFAULT (sysdatetime()),
    [fecha_limite_evidencia] DATE NOT NULL,
    [estatus_disputa] NVARCHAR(20) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_cc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_cc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_contracargos] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_pagos_cc_disputa] UNIQUE ([folio_disputa_pasarela]),
    CONSTRAINT [CK_pagos_cc_est] CHECK ([estatus_disputa]=N'PERDIDA_POR_COMERCIO' OR [estatus_disputa]=N'GANADA_POR_COMERCIO' OR [estatus_disputa]=N'EN_REVISION' OR [estatus_disputa]=N'ABIERTA')
);
GO

-- 078. [pagos].[evaluaciones_antifraude]
CREATE TABLE [pagos].[evaluaciones_antifraude] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [ID_regla_antifraude] BIGINT NULL,
    [score_riesgo_total] INT NOT NULL,
    [nivel_riesgo] NVARCHAR(20) NOT NULL,
    [ip_origen] NVARCHAR(45) NOT NULL,
    [distancia_geografica_km] INT NULL,
    [dispositivo_sospechoso] BIT NOT NULL CONSTRAINT [DF_pagos_ea_disp] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_ea_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_ea_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_evaluaciones_fraude] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_pagos_ea_orden] UNIQUE ([ID_orden]),
    CONSTRAINT [CK_pagos_ea_nivel] CHECK ([nivel_riesgo]=N'CRITICO_RECHAZADO' OR [nivel_riesgo]=N'ALTO_REQUERIR_3DS' OR [nivel_riesgo]=N'MEDIO' OR [nivel_riesgo]=N'BAJO')
);
GO

-- 079. [pagos].[intentos_cobro]
CREATE TABLE [pagos].[intentos_cobro] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_transaccion] BIGINT NOT NULL,
    [numero_intento] INT NOT NULL,
    [codigo_respuesta_http] INT NOT NULL,
    [payload_solicitud_sanitizado] NVARCHAR(MAX) NOT NULL,
    [payload_respuesta_pasarela] NVARCHAR(MAX) NOT NULL,
    [mensaje_error_banco] NVARCHAR(250) NULL,
    [fecha_intento] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_ic_fi] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_ic_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_ic_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_intentos_cobro] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 080. [pagos].[metodos_pago]
CREATE TABLE [pagos].[metodos_pago] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_metodo] NVARCHAR(20) NOT NULL,
    [nombre_metodo] NVARCHAR(60) NOT NULL,
    [comision_porcentual_fija] DECIMAL(5, 2) NOT NULL CONSTRAINT [DF_pagos_mp_comfija] DEFAULT ((2.90)),
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_mp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_mp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_metodos_pago] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_pagos_mp_codigo] UNIQUE ([codigo_metodo])
);
GO

-- 081. [pagos].[movimientos_billetera]
CREATE TABLE [pagos].[movimientos_billetera] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_billetera] BIGINT NOT NULL,
    [tipo_movimiento] NVARCHAR(20) NOT NULL,
    [monto] DECIMAL(12, 2) NOT NULL,
    [saldo_anterior] DECIMAL(12, 2) NOT NULL,
    [saldo_posterior] DECIMAL(12, 2) NOT NULL,
    [descripcion_motivo] NVARCHAR(200) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_mb_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_mb_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_movimientos_billetera] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_pagos_mb_monto] CHECK ([monto]>(0)),
    CONSTRAINT [CK_pagos_mb_tipo] CHECK ([tipo_movimiento]=N'BONIFICACION_FIDELIDAD' OR [tipo_movimiento]=N'REEMBOLSO_DEVOLUCION' OR [tipo_movimiento]=N'PAGO_ORDEN' OR [tipo_movimiento]=N'CARGA_SALDO')
);
GO

-- 082. [pagos].[proveedores_pasarela]
CREATE TABLE [pagos].[proveedores_pasarela] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_pasarela] NVARCHAR(20) NOT NULL,
    [nombre_comercial] NVARCHAR(60) NOT NULL,
    [url_webhook] NVARCHAR(250) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_pp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_pp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_proveedores_pasarela] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_pagos_pp_codigo] UNIQUE ([codigo_pasarela])
);
GO

-- 083. [pagos].[redenciones_giftcards]
CREATE TABLE [pagos].[redenciones_giftcards] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_giftcard] BIGINT NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [monto_redimido] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_rg_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_rg_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_redenciones_giftcard] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_pagos_rg_monto] CHECK ([monto_redimido]>(0))
);
GO

-- 084. [pagos].[reembolsos_transaccion]
CREATE TABLE [pagos].[reembolsos_transaccion] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_transaccion] BIGINT NOT NULL,
    [folio_reembolso_pasarela] NVARCHAR(80) NOT NULL,
    [monto_reembolsado] DECIMAL(12, 2) NOT NULL,
    [motivo_reembolso] NVARCHAR(250) NOT NULL,
    [fecha_reembolso] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_reemb_fr] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_reemb_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_reemb_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_reembolsos] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_pagos_reemb_folio] UNIQUE ([folio_reembolso_pasarela]),
    CONSTRAINT [CK_pagos_reemb_monto] CHECK ([monto_reembolsado]>(0))
);
GO

-- 085. [pagos].[reglas_antifraude]
CREATE TABLE [pagos].[reglas_antifraude] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_regla] NVARCHAR(30) NOT NULL,
    [descripcion] NVARCHAR(200) NOT NULL,
    [puntaje_riesgo_asignado] INT NOT NULL,
    [bloqueo_automatico] BIT NOT NULL CONSTRAINT [DF_pagos_ra_bloq] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_ra_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_ra_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_reglas_antifraude] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_pagos_ra_codigo] UNIQUE ([codigo_regla]),
    CONSTRAINT [CK_pagos_ra_pts] CHECK ([puntaje_riesgo_asignado]>=(1) AND [puntaje_riesgo_asignado]<=(100))
);
GO

-- 086. [pagos].[split_multipagos]
CREATE TABLE [pagos].[split_multipagos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [ID_metodo_pago] BIGINT NOT NULL,
    [monto_asignado] DECIMAL(12, 2) NOT NULL,
    [referencia_comprobante] NVARCHAR(80) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_smp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_smp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_split_multipagos] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 087. [pagos].[tarjetas_regalo_giftcards]
CREATE TABLE [pagos].[tarjetas_regalo_giftcards] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_giftcard_hash] NVARCHAR(128) NOT NULL,
    [monto_inicial] DECIMAL(12, 2) NOT NULL,
    [saldo_actual] DECIMAL(12, 2) NOT NULL,
    [fecha_vencimiento] DATE NOT NULL,
    [ID_cliente_comprador] BIGINT NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_gc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_gc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_giftcards] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_pagos_gc_hash] UNIQUE ([codigo_giftcard_hash]),
    CONSTRAINT [CK_pagos_gc_ini] CHECK ([monto_inicial]>(0)),
    CONSTRAINT [CK_pagos_gc_saldo] CHECK ([saldo_actual]>=(0))
);
GO

-- 088. [pagos].[transacciones]
CREATE TABLE [pagos].[transacciones] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_transaccion] NVARCHAR(45) NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [ID_proveedor_pasarela] BIGINT NOT NULL,
    [ID_metodo_pago] BIGINT NOT NULL,
    [id_transaccion_externa_pasarela] NVARCHAR(100) NOT NULL,
    [monto_transaccion] DECIMAL(12, 2) NOT NULL,
    [moneda] VARCHAR(3) NOT NULL CONSTRAINT [DF_pagos_tx_mon] DEFAULT ('MXN'),
    [estado_pago] NVARCHAR(20) NOT NULL,
    [codigo_autorizacion_bancaria] NVARCHAR(30) NULL,
    [fecha_pago_efectuado] DATETIME2(3) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_pagos_tx_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_pagos_tx_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_pagos_transacciones] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_pagos_tx_folio] UNIQUE ([folio_transaccion]),
    CONSTRAINT [CK_pagos_tx_est] CHECK ([estado_pago]=N'EN_MEDIACION' OR [estado_pago]=N'CANCELADA' OR [estado_pago]=N'RECHAZADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE'),
    CONSTRAINT [CK_pagos_tx_monto] CHECK ([monto_transaccion]>(0))
);
GO

-- 089. [postventa].[inspeccion_sanitaria_retorno]
CREATE TABLE [postventa].[inspeccion_sanitaria_retorno] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_rma_detalle] BIGINT NOT NULL,
    [sello_seguridad_fue_abierto] BIT NOT NULL,
    [contenido_usado_porcentaje] DECIMAL(4, 1) NOT NULL,
    [destino_sanitario_autorizado] NVARCHAR(30) NOT NULL,
    [dictamen_auditor] NVARCHAR(250) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_postventa_isr_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_postventa_isr_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_postventa_inspeccion_retorno] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_postventa_isr_rmadetalle] UNIQUE ([ID_rma_detalle]),
    CONSTRAINT [CK_postventa_isr_dest] CHECK ([destino_sanitario_autorizado]=N'REINGRESO_STOCK_SELLADO' OR [destino_sanitario_autorizado]=N'DONACION_REACONDICIONADA' OR [destino_sanitario_autorizado]=N'DESTRUCCION_INMEDIATA_RESIDUOS')
);
GO

-- 090. [postventa].[motivos_devolucion_rma]
CREATE TABLE [postventa].[motivos_devolucion_rma] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_motivo] NVARCHAR(20) NOT NULL,
    [descripcion_motivo] NVARCHAR(150) NOT NULL,
    [requiere_dictamen_medico] BIT NOT NULL CONSTRAINT [DF_postventa_mr_medico] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_postventa_mr_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_postventa_mr_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_postventa_motivos_rma] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_postventa_mr_codigo] UNIQUE ([codigo_motivo])
);
GO

-- 091. [postventa].[reportes_farmacovigilancia]
CREATE TABLE [postventa].[reportes_farmacovigilancia] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_cofepris_ram] NVARCHAR(45) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [ID_producto] BIGINT NOT NULL,
    [ID_lote] BIGINT NOT NULL,
    [sintomas_reaccion_adversa] NVARCHAR(MAX) NOT NULL,
    [requirio_atencion_hospitalaria] BIT NOT NULL,
    [fecha_aparicion_sintomas] DATE NOT NULL,
    [notificado_a_autoridad_sanitaria] BIT NOT NULL CONSTRAINT [DF_postventa_rf_notif] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_postventa_rf_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_postventa_rf_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_postventa_farmacovigilancia] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_postventa_rf_folio] UNIQUE ([folio_cofepris_ram])
);
GO

-- 092. [postventa].[rma_detalles]
CREATE TABLE [postventa].[rma_detalles] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_solicitud_rma] BIGINT NOT NULL,
    [ID_orden_detalle] BIGINT NOT NULL,
    [cantidad_devuelta] INT NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_postventa_rd_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_postventa_rd_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_postventa_rma_detalles] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_postventa_rd_cant] CHECK ([cantidad_devuelta]>=(1))
);
GO

-- 093. [postventa].[solicitudes_rma]
CREATE TABLE [postventa].[solicitudes_rma] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_rma] NVARCHAR(35) NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [ID_motivo_rma] BIGINT NOT NULL,
    [estado_rma] NVARCHAR(20) NOT NULL,
    [fotografia_evidencia_url] NVARCHAR(300) NOT NULL,
    [descripcion_caso_cliente] NVARCHAR(500) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_postventa_srma_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_postventa_srma_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_postventa_solicitudes_rma] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_postventa_srma_folio] UNIQUE ([folio_rma]),
    CONSTRAINT [CK_postventa_srma_est] CHECK ([estado_rma]=N'RECHAZADA_POR_HIGIENE' OR [estado_rma]=N'APROBADA_REEMBOLSAR' OR [estado_rma]=N'RECIBIDA_EN_QA' OR [estado_rma]=N'GUIA_RETORNO_EMITIDA' OR [estado_rma]=N'SOLICITADA')
);
GO

-- 094. [postventa].[tickets_mensajes]
CREATE TABLE [postventa].[tickets_mensajes] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_ticket] BIGINT NOT NULL,
    [ID_usuario_emisor] BIGINT NOT NULL,
    [mensaje_cuerpo] NVARCHAR(MAX) NOT NULL,
    [adjunto_url] NVARCHAR(300) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_postventa_tm_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_postventa_tm_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_postventa_tickets_mensajes] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 095. [postventa].[tickets_soporte]
CREATE TABLE [postventa].[tickets_soporte] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_ticket] NVARCHAR(35) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [asunto] NVARCHAR(120) NOT NULL,
    [categoria_ticket] NVARCHAR(30) NOT NULL,
    [prioridad] NVARCHAR(20) NOT NULL,
    [estado_ticket] NVARCHAR(20) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_postventa_ts_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_postventa_ts_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_postventa_tickets] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_postventa_ts_folio] UNIQUE ([folio_ticket]),
    CONSTRAINT [CK_postventa_ts_cat] CHECK ([categoria_ticket]=N'PRODUCTO_DEFECTUOSO' OR [categoria_ticket]=N'FACTURACION_CFDI' OR [categoria_ticket]=N'ASESORIA_DERMATOLOGICA' OR [categoria_ticket]=N'ENVIO_DEMORADO'),
    CONSTRAINT [CK_postventa_ts_est] CHECK ([estado_ticket]=N'CERRADO' OR [estado_ticket]=N'RESUELTO' OR [estado_ticket]=N'ESPERANDO_CLIENTE' OR [estado_ticket]=N'EN_PROCESO' OR [estado_ticket]=N'ABIERTO'),
    CONSTRAINT [CK_postventa_ts_prio] CHECK ([prioridad]=N'URGENTE' OR [prioridad]=N'ALTA' OR [prioridad]=N'MEDIA' OR [prioridad]=N'BAJA')
);
GO

-- 096. [promos].[campanias]
CREATE TABLE [promos].[campanias] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_campania] NVARCHAR(30) NOT NULL,
    [nombre_campania] NVARCHAR(100) NOT NULL,
    [fecha_inicio] DATETIME2(3) NOT NULL,
    [fecha_fin] DATETIME2(3) NOT NULL,
    [presupuesto_maximo_descuentos] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_promos_camp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_promos_camp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_promos_campanias] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_promos_camp_codigo] UNIQUE ([codigo_campania])
);
GO

-- 097. [promos].[cupones]
CREATE TABLE [promos].[cupones] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_campania] BIGINT NOT NULL,
    [codigo_cupon] NVARCHAR(30) NOT NULL,
    [ID_tipo_descuento] BIGINT NOT NULL,
    [valor_descuento] DECIMAL(12, 2) NOT NULL,
    [monto_minimo_compra] DECIMAL(12, 2) NOT NULL CONSTRAINT [DF_promos_cup_min] DEFAULT ((0.00)),
    [limite_usos_totales] INT NOT NULL,
    [usos_actuales] INT NOT NULL CONSTRAINT [DF_promos_cup_usos] DEFAULT ((0)),
    [limite_usos_por_cliente] INT NOT NULL CONSTRAINT [DF_promos_cup_ucli] DEFAULT ((1)),
    [fecha_expiracion] DATETIME2(3) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_promos_cup_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_promos_cup_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_promos_cupones] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_promos_cup_codigo] UNIQUE ([codigo_cupon]),
    CONSTRAINT [CK_promos_cup_val] CHECK ([valor_descuento]>(0))
);
GO

-- 098. [promos].[cupones_categorias_excluidas]
CREATE TABLE [promos].[cupones_categorias_excluidas] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cupon] BIGINT NOT NULL,
    [ID_categoria] BIGINT NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_promos_cce_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_promos_cce_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_promos_cupones_exclusiones] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_promos_cce_cupon_cat] UNIQUE ([ID_cupon], [ID_categoria])
);
GO

-- 099. [promos].[redenciones_cupones]
CREATE TABLE [promos].[redenciones_cupones] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cupon] BIGINT NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [monto_ahorrado] DECIMAL(12, 2) NOT NULL,
    [fecha_aplicacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_promos_rcup_fa] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_promos_rcup_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_promos_rcup_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_promos_redenciones_cupones] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 100. [promos].[reglas_elegibilidad_cupon]
CREATE TABLE [promos].[reglas_elegibilidad_cupon] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cupon] BIGINT NOT NULL,
    [solo_primera_compra] BIT NOT NULL CONSTRAINT [DF_promos_rec_pc] DEFAULT ((0)),
    [excluye_kits_promocionales] BIT NOT NULL CONSTRAINT [DF_promos_rec_ek] DEFAULT ((1)),
    [activo] BIT NOT NULL CONSTRAINT [DF_promos_rec_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_promos_rec_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_promos_reglas_cupon] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_promos_rec_cupon] UNIQUE ([ID_cupon])
);
GO

-- 101. [promos].[ventas_flash_horarias]
CREATE TABLE [promos].[ventas_flash_horarias] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [precio_oferta_flash] DECIMAL(12, 2) NOT NULL,
    [stock_destinado_flash] INT NOT NULL,
    [stock_vendido_flash] INT NOT NULL CONSTRAINT [DF_promos_vfh_vend] DEFAULT ((0)),
    [fecha_hora_inicio] DATETIME2(3) NOT NULL,
    [fecha_hora_fin] DATETIME2(3) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_promos_vfh_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_promos_vfh_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_promos_ventas_flash] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_promos_vfh_precio] CHECK ([precio_oferta_flash]>(0)),
    CONSTRAINT [CK_promos_vfh_stock] CHECK ([stock_destinado_flash]>=(1))
);
GO

-- 102. [seguridad].[dispositivos_confianza]
CREATE TABLE [seguridad].[dispositivos_confianza] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_usuario] BIGINT NOT NULL,
    [fingerprint_dispositivo] NVARCHAR(128) NOT NULL,
    [nombre_dispositivo] NVARCHAR(100) NOT NULL,
    [sistema_operativo] NVARCHAR(60) NOT NULL,
    [navegador] NVARCHAR(60) NOT NULL,
    [es_confiable] BIT NOT NULL CONSTRAINT [DF_seguridad_dc_confiable] DEFAULT ((1)),
    [ultimo_acceso] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_dc_ua] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_seguridad_dc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_dc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_seguridad_dispositivos_confianza] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_seguridad_dc_fingerprint] UNIQUE ([ID_usuario], [fingerprint_dispositivo])
);
GO

-- 103. [seguridad].[historial_passwords]
CREATE TABLE [seguridad].[historial_passwords] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_usuario] BIGINT NOT NULL,
    [password_hash] NVARCHAR(255) NOT NULL,
    [password_salt] NVARCHAR(128) NOT NULL,
    [algoritmo_hashing] NVARCHAR(30) NOT NULL CONSTRAINT [DF_seguridad_hp_alg] DEFAULT (N'Argon2id'),
    [activo] BIT NOT NULL CONSTRAINT [DF_seguridad_hp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_hp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_seguridad_historial_passwords] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 104. [seguridad].[intentos_login]
CREATE TABLE [seguridad].[intentos_login] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [email_ingresado] NVARCHAR(150) NOT NULL,
    [ID_usuario] BIGINT NULL,
    [direccion_ip] NVARCHAR(45) NOT NULL,
    [pais_origen_ip] NVARCHAR(60) NULL,
    [user_agent] NVARCHAR(350) NOT NULL,
    [resultado] NVARCHAR(20) NOT NULL,
    [mensaje_detalle] NVARCHAR(200) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_seguridad_il_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_il_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_seguridad_intentos_login] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_seguridad_il_res] CHECK ([resultado]=N'MFA_FALLIDO' OR [resultado]=N'CUENTA_BLOQUEADA' OR [resultado]=N'USUARIO_INEXISTENTE' OR [resultado]=N'PASSWORD_INVALIDO' OR [resultado]=N'EXITOSO')
);
GO

-- 105. [seguridad].[permisos]
CREATE TABLE [seguridad].[permisos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [clave_permiso] NVARCHAR(60) NOT NULL,
    [modulo_sistema] NVARCHAR(50) NOT NULL,
    [accion] NVARCHAR(30) NOT NULL,
    [descripcion] NVARCHAR(255) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_seguridad_permisos_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_permisos_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_seguridad_permisos] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_seguridad_permisos_clave] UNIQUE ([clave_permiso])
);
GO

-- 106. [seguridad].[roles]
CREATE TABLE [seguridad].[roles] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_rol] NVARCHAR(30) NOT NULL,
    [nombre_rol] NVARCHAR(80) NOT NULL,
    [descripcion] NVARCHAR(255) NOT NULL,
    [nivel_jerarquico] INT NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_seguridad_roles_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_roles_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_seguridad_roles] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_seguridad_roles_codigo] UNIQUE ([codigo_rol]),
    CONSTRAINT [CK_seguridad_roles_nivel] CHECK ([nivel_jerarquico]>=(1) AND [nivel_jerarquico]<=(10))
);
GO

-- 107. [seguridad].[roles_permisos]
CREATE TABLE [seguridad].[roles_permisos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_rol] BIGINT NOT NULL,
    [ID_permiso] BIGINT NOT NULL,
    [permitir] BIT NOT NULL CONSTRAINT [DF_seguridad_rp_permitir] DEFAULT ((1)),
    [activo] BIT NOT NULL CONSTRAINT [DF_seguridad_rp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_rp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_seguridad_roles_permisos] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_seguridad_roles_permisos] UNIQUE ([ID_rol], [ID_permiso])
);
GO

-- 108. [seguridad].[sesiones_activas]
CREATE TABLE [seguridad].[sesiones_activas] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_usuario] BIGINT NOT NULL,
    [token_sesion_hash] NVARCHAR(128) NOT NULL,
    [direccion_ip] NVARCHAR(45) NOT NULL,
    [user_agent] NVARCHAR(350) NOT NULL,
    [fecha_inicio] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_sa_fi] DEFAULT (sysdatetime()),
    [fecha_expiracion] DATETIME2(3) NOT NULL,
    [revocada] BIT NOT NULL CONSTRAINT [DF_seguridad_sa_revocada] DEFAULT ((0)),
    [fecha_revocacion] DATETIME2(3) NULL,
    [motivo_revocacion] NVARCHAR(100) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_seguridad_sa_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_sa_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_seguridad_sesiones_activas] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_seguridad_sa_token] UNIQUE ([token_sesion_hash])
);
GO

-- 109. [seguridad].[tokens_recuperacion]
CREATE TABLE [seguridad].[tokens_recuperacion] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_usuario] BIGINT NOT NULL,
    [token_hash] NVARCHAR(128) NOT NULL,
    [tipo_token] NVARCHAR(30) NOT NULL,
    [fecha_expiracion] DATETIME2(3) NOT NULL,
    [utilizado] BIT NOT NULL CONSTRAINT [DF_seguridad_tr_utilizado] DEFAULT ((0)),
    [fecha_utilizacion] DATETIME2(3) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_seguridad_tr_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_tr_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_seguridad_tokens_recuperacion] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_seguridad_tr_token] UNIQUE ([token_hash]),
    CONSTRAINT [CK_seguridad_tr_tipo] CHECK ([tipo_token]=N'MFA_BACKUP' OR [tipo_token]=N'VERIFICAR_EMAIL' OR [tipo_token]=N'RESET_PASSWORD')
);
GO

-- 110. [seguridad].[usuarios]
CREATE TABLE [seguridad].[usuarios] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [uuid_usuario] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_seguridad_usr_uuid] DEFAULT (newid()),
    [email] NVARCHAR(150) NOT NULL,
    [password_hash] NVARCHAR(255) NOT NULL,
    [password_salt] NVARCHAR(128) NOT NULL,
    [telefono_movil] NVARCHAR(20) NULL,
    [email_verificado] BIT NOT NULL CONSTRAINT [DF_seguridad_usr_ev] DEFAULT ((0)),
    [cuenta_bloqueada] BIT NOT NULL CONSTRAINT [DF_seguridad_usr_cb] DEFAULT ((0)),
    [fecha_bloqueo] DATETIME2(3) NULL,
    [intentos_fallidos_consecutivos] INT NOT NULL CONSTRAINT [DF_seguridad_usr_ifc] DEFAULT ((0)),
    [mfa_habilitado] BIT NOT NULL CONSTRAINT [DF_seguridad_usr_mfa] DEFAULT ((0)),
    [mfa_secreto] NVARCHAR(128) NULL,
    [ultimo_login_exitoso] DATETIME2(3) NULL,
    [ultimo_cambio_password] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_usr_ucp] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_seguridad_usr_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_usr_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_seguridad_usuarios] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_seguridad_usuarios_email] UNIQUE ([email]),
    CONSTRAINT [UQ_seguridad_usuarios_uuid] UNIQUE ([uuid_usuario])
);
GO

-- 111. [seguridad].[usuarios_roles]
CREATE TABLE [seguridad].[usuarios_roles] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_usuario] BIGINT NOT NULL,
    [ID_rol] BIGINT NOT NULL,
    [fecha_asignacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_ur_fa] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_seguridad_ur_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_seguridad_ur_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_seguridad_usuarios_roles] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_seguridad_usuarios_roles] UNIQUE ([ID_usuario], [ID_rol])
);
GO

-- 112. [sistema].[notificaciones_push_email]
CREATE TABLE [sistema].[notificaciones_push_email] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_usuario_destinatario] BIGINT NOT NULL,
    [tipo_canal] NVARCHAR(20) NOT NULL,
    [titulo_asunto] NVARCHAR(150) NOT NULL,
    [cuerpo_mensaje] NVARCHAR(MAX) NOT NULL,
    [enviada] BIT NOT NULL CONSTRAINT [DF_sistema_npe_env] DEFAULT ((0)),
    [fecha_envio] DATETIME2(3) NULL,
    [error_envio] NVARCHAR(300) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_sistema_npe_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_sistema_npe_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_sistema_notificaciones] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_sistema_npe_canal] CHECK ([tipo_canal]=N'WHATSAPP' OR [tipo_canal]=N'SMS' OR [tipo_canal]=N'PUSH_APP' OR [tipo_canal]=N'EMAIL')
);
GO

-- 113. [sistema].[parametros_configuracion]
CREATE TABLE [sistema].[parametros_configuracion] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [clave_parametro] NVARCHAR(60) NOT NULL,
    [valor_parametro] NVARCHAR(500) NOT NULL,
    [tipo_dato] NVARCHAR(20) NOT NULL,
    [descripcion] NVARCHAR(250) NOT NULL,
    [es_modificable_en_caliente] BIT NOT NULL CONSTRAINT [DF_sistema_pc_mc] DEFAULT ((1)),
    [activo] BIT NOT NULL CONSTRAINT [DF_sistema_pc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_sistema_pc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_sistema_parametros] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_sistema_pc_clave] UNIQUE ([clave_parametro]),
    CONSTRAINT [CK_sistema_pc_tipo] CHECK ([tipo_dato]=N'JSON' OR [tipo_dato]=N'BOOLEAN' OR [tipo_dato]=N'DECIMAL' OR [tipo_dato]=N'INTEGER' OR [tipo_dato]=N'STRING')
);
GO

-- 114. [ventas].[afiliados_influencers]
CREATE TABLE [ventas].[afiliados_influencers] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_afiliado] NVARCHAR(30) NOT NULL,
    [ID_usuario] BIGINT NOT NULL,
    [nombre_canal_red_social] NVARCHAR(100) NOT NULL,
    [porcentaje_comision] DECIMAL(5, 2) NOT NULL,
    [clabe_interbancaria] VARCHAR(18) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_ai_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_ai_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_afiliados] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_ai_codigo] UNIQUE ([codigo_afiliado]),
    CONSTRAINT [CK_ventas_ai_com] CHECK ([porcentaje_comision]>=(1.00) AND [porcentaje_comision]<=(30.00))
);
GO

-- 115. [ventas].[carritos]
CREATE TABLE [ventas].[carritos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [token_sesion_carrito] NVARCHAR(128) NOT NULL,
    [fecha_ultima_actividad] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_carr_fua] DEFAULT (sysdatetime()),
    [convertido_a_orden] BIT NOT NULL CONSTRAINT [DF_ventas_carr_conv] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_carr_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_carr_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_carritos] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_carr_token] UNIQUE ([token_sesion_carrito])
);
GO

-- 116. [ventas].[carritos_abandonados_seguimiento]
CREATE TABLE [ventas].[carritos_abandonados_seguimiento] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_carrito] BIGINT NOT NULL,
    [correo_recordatorio_enviado] BIT NOT NULL CONSTRAINT [DF_ventas_cas_correo] DEFAULT ((0)),
    [fecha_envio_recordatorio] DATETIME2(3) NULL,
    [recuperado] BIT NOT NULL CONSTRAINT [DF_ventas_cas_recup] DEFAULT ((0)),
    [monto_estimado_recuperable] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_cas_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_cas_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_carritos_abandonados] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_cas_carrito] UNIQUE ([ID_carrito])
);
GO

-- 117. [ventas].[comisiones_afiliados]
CREATE TABLE [ventas].[comisiones_afiliados] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_afiliado] BIGINT NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [monto_base_calculo] DECIMAL(12, 2) NOT NULL,
    [monto_comision] DECIMAL(12, 2) NOT NULL,
    [estado_pago] NVARCHAR(20) NOT NULL,
    [fecha_dispersion_pago] DATETIME2(3) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_ca_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_ca_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_comisiones] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_ca_orden] UNIQUE ([ID_orden]),
    CONSTRAINT [CK_ventas_ca_est] CHECK ([estado_pago]=N'CANCELADA_POR_DEVOLUCION' OR [estado_pago]=N'PAGADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE')
);
GO

-- 118. [ventas].[estados_orden]
CREATE TABLE [ventas].[estados_orden] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_estado] NVARCHAR(30) NOT NULL,
    [nombre_estado] NVARCHAR(60) NOT NULL,
    [descripcion] NVARCHAR(255) NOT NULL,
    [es_terminal] BIT NOT NULL CONSTRAINT [DF_ventas_eo_term] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_eo_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_eo_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_estados_orden] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_eo_codigo] UNIQUE ([codigo_estado])
);
GO

-- 119. [ventas].[frecuencias_suscripcion]
CREATE TABLE [ventas].[frecuencias_suscripcion] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_frecuencia] NVARCHAR(20) NOT NULL,
    [nombre] NVARCHAR(50) NOT NULL,
    [intervalo_dias] INT NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_fs_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_fs_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_frecuencias_suscripcion] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_fs_codigo] UNIQUE ([codigo_frecuencia]),
    CONSTRAINT [CK_ventas_fs_dias] CHECK ([intervalo_dias]>=(15) AND [intervalo_dias]<=(180))
);
GO

-- 120. [ventas].[items_carrito]
CREATE TABLE [ventas].[items_carrito] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_carrito] BIGINT NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [cantidad] INT NOT NULL,
    [precio_unitario_capturado] DECIMAL(12, 2) NOT NULL,
    [fecha_agregado] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_ic_fa] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_ic_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_ic_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_items_carrito] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_ic_carrito_sku] UNIQUE ([ID_carrito], [ID_variante_sku]),
    CONSTRAINT [CK_ventas_ic_cant] CHECK ([cantidad]>=(1))
);
GO

-- 121. [ventas].[motivos_cancelacion_orden]
CREATE TABLE [ventas].[motivos_cancelacion_orden] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_motivo] NVARCHAR(30) NOT NULL,
    [descripcion_motivo] NVARCHAR(200) NOT NULL,
    [es_atribuible_cliente] BIT NOT NULL CONSTRAINT [DF_ventas_mc_cli] DEFAULT ((1)),
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_mc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_mc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_motivos_cancelacion_orden] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_mc_codigo] UNIQUE ([codigo_motivo])
);
GO

-- 122. [ventas].[ordenes]
CREATE TABLE [ventas].[ordenes] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_orden] NVARCHAR(40) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [ID_estado_orden] BIGINT NOT NULL,
    [ID_motivo_cancelacion] BIGINT NULL,
    [ID_direccion_envio] BIGINT NOT NULL,
    [ID_direccion_facturacion] BIGINT NULL,
    [fecha_orden] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_ord_fo] DEFAULT (sysdatetime()),
    [subtotal_bruto] DECIMAL(12, 2) NOT NULL,
    [total_descuentos] DECIMAL(12, 2) NOT NULL CONSTRAINT [DF_ventas_ord_desc] DEFAULT ((0.00)),
    [total_impuestos_iva] DECIMAL(12, 2) NOT NULL,
    [costo_envio] DECIMAL(12, 2) NOT NULL CONSTRAINT [DF_ventas_ord_envio] DEFAULT ((0.00)),
    [total_neto] DECIMAL(12, 2) NOT NULL,
    [moneda] VARCHAR(3) NOT NULL CONSTRAINT [DF_ventas_ord_moneda] DEFAULT ('MXN'),
    [requiere_factura] BIT NOT NULL CONSTRAINT [DF_ventas_ord_rf] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_ord_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_ord_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_ordenes] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_ord_folio] UNIQUE ([folio_orden]),
    CONSTRAINT [CK_ventas_ord_iva] CHECK ([total_impuestos_iva]>=(0)),
    CONSTRAINT [CK_ventas_ord_sub] CHECK ([subtotal_bruto]>=(0)),
    CONSTRAINT [CK_ventas_ord_total] CHECK ([total_neto]>(0))
);
GO

-- 123. [ventas].[ordenes_descuentos]
CREATE TABLE [ventas].[ordenes_descuentos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [ID_tipo_descuento] BIGINT NOT NULL,
    [codigo_promocion_aplicado] NVARCHAR(40) NOT NULL,
    [monto_descontado] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_odesc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_odesc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_ordenes_descuentos] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 124. [ventas].[ordenes_detalles]
CREATE TABLE [ventas].[ordenes_detalles] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [numero_partida] INT NOT NULL,
    [cantidad_comprada] INT NOT NULL,
    [precio_unitario_venta] DECIMAL(12, 2) NOT NULL,
    [costo_unitario_historico] DECIMAL(12, 2) NOT NULL,
    [monto_descuento_aplicado] DECIMAL(12, 2) NOT NULL CONSTRAINT [DF_ventas_od_desc] DEFAULT ((0.00)),
    [subtotal_linea] DECIMAL(12, 2) NOT NULL,
    [tasa_iva_porcentual] DECIMAL(5, 2) NOT NULL CONSTRAINT [DF_ventas_od_tasa] DEFAULT ((16.00)),
    [monto_iva_linea] DECIMAL(12, 2) NOT NULL,
    [total_linea] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_od_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_od_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_ordenes_detalles] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_od_partida] UNIQUE ([ID_orden], [numero_partida]),
    CONSTRAINT [CK_ventas_od_cant] CHECK ([cantidad_comprada]>=(1))
);
GO

-- 125. [ventas].[ordenes_historial_estados]
CREATE TABLE [ventas].[ordenes_historial_estados] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [ID_estado_orden] BIGINT NOT NULL,
    [comentario_operativo] NVARCHAR(300) NOT NULL,
    [fecha_registro] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_ohe_fr] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_ohe_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_ohe_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_ordenes_historial] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 126. [ventas].[ordenes_impuestos]
CREATE TABLE [ventas].[ordenes_impuestos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [tipo_impuesto] VARCHAR(10) NOT NULL,
    [tasa_o_cuota] DECIMAL(6, 4) NOT NULL,
    [base_gravable] DECIMAL(12, 2) NOT NULL,
    [importe_impuesto] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_oi_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_oi_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_ordenes_impuestos] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_ventas_oi_tipo] CHECK ([tipo_impuesto]='003_IEPS' OR [tipo_impuesto]='002_IVA')
);
GO

-- 127. [ventas].[ordenes_notas_instrucciones]
CREATE TABLE [ventas].[ordenes_notas_instrucciones] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [es_para_regalo] BIT NOT NULL CONSTRAINT [DF_ventas_oni_regalo] DEFAULT ((0)),
    [mensaje_tarjeta_regalo] NVARCHAR(300) NULL,
    [instrucciones_entrega_repartidor] NVARCHAR(300) NULL,
    [empaque_especial_ecologico] BIT NOT NULL CONSTRAINT [DF_ventas_oni_eco] DEFAULT ((1)),
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_oni_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_oni_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_ordenes_notas] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_oni_orden] UNIQUE ([ID_orden])
);
GO

-- 128. [ventas].[ordenes_splits_almacen]
CREATE TABLE [ventas].[ordenes_splits_almacen] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_orden] BIGINT NOT NULL,
    [sub_folio_split] NVARCHAR(45) NOT NULL,
    [estado_split] NVARCHAR(30) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_osa_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_osa_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_ordenes_splits] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_osa_subfolio] UNIQUE ([sub_folio_split]),
    CONSTRAINT [CK_ventas_osa_est] CHECK ([estado_split]=N'EN_RUTA' OR [estado_split]=N'EMPAQUETADO' OR [estado_split]=N'SURTIENDO' OR [estado_split]=N'ASIGNADO' OR [estado_split]=N'PENDIENTE')
);
GO

-- 129. [ventas].[planes_suscripcion]
CREATE TABLE [ventas].[planes_suscripcion] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_plan] NVARCHAR(30) NOT NULL,
    [nombre_plan] NVARCHAR(100) NOT NULL,
    [descripcion] NVARCHAR(300) NOT NULL,
    [precio_recurrente_base] DECIMAL(12, 2) NOT NULL,
    [descuento_porcentual_fidelidad] DECIMAL(5, 2) NOT NULL CONSTRAINT [DF_ventas_ps_desc] DEFAULT ((10.00)),
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_ps_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_ps_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_planes_suscripcion] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_ps_codigo] UNIQUE ([codigo_plan]),
    CONSTRAINT [CK_ventas_ps_precio] CHECK ([precio_recurrente_base]>(0))
);
GO

-- 130. [ventas].[regalos_por_compra_gwp]
CREATE TABLE [ventas].[regalos_por_compra_gwp] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_promocion_gwp] NVARCHAR(30) NOT NULL,
    [nombre_promocion] NVARCHAR(100) NOT NULL,
    [monto_minimo_requerido] DECIMAL(12, 2) NOT NULL,
    [ID_variante_sku_regalo] BIGINT NOT NULL,
    [fecha_inicio] DATETIME2(3) NOT NULL,
    [fecha_fin] DATETIME2(3) NOT NULL,
    [stock_maximo_regalos] INT NOT NULL,
    [regalos_entregados] INT NOT NULL CONSTRAINT [DF_ventas_gwp_entregados] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_gwp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_gwp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_regalos_gwp] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_gwp_codigo] UNIQUE ([codigo_promocion_gwp])
);
GO

-- 131. [ventas].[reservas_temporales_stock]
CREATE TABLE [ventas].[reservas_temporales_stock] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_carrito] BIGINT NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [cantidad_reservada] INT NOT NULL,
    [fecha_reserva] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_rts_fres] DEFAULT (sysdatetime()),
    [fecha_expiracion_reserva] DATETIME2(3) NOT NULL,
    [liberada] BIT NOT NULL CONSTRAINT [DF_ventas_rts_lib] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_rts_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_rts_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_reservas_stock] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_ventas_rts_cant] CHECK ([cantidad_reservada]>=(1))
);
GO

-- 132. [ventas].[suscripciones_bitacora_estados]
CREATE TABLE [ventas].[suscripciones_bitacora_estados] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_suscripcion_cliente] BIGINT NOT NULL,
    [estado_anterior] NVARCHAR(20) NOT NULL,
    [estado_nuevo] NVARCHAR(20) NOT NULL,
    [motivo_cambio] NVARCHAR(255) NOT NULL,
    [fecha_cambio] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_sbe_fcamb] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_sbe_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_sbe_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_suscripciones_bitacora] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 133. [ventas].[suscripciones_calendario_entregas]
CREATE TABLE [ventas].[suscripciones_calendario_entregas] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_suscripcion_cliente] BIGINT NOT NULL,
    [fecha_programada_despacho] DATE NOT NULL,
    [numero_ciclo_periodo] INT NOT NULL,
    [estado_despacho] NVARCHAR(30) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_sce_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_sce_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_suscripciones_cal] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_sce_susc_ciclo] UNIQUE ([ID_suscripcion_cliente], [numero_ciclo_periodo]),
    CONSTRAINT [CK_ventas_sce_est] CHECK ([estado_despacho]=N'OMITIDO_POR_CLIENTE' OR [estado_despacho]=N'DESPACHADO' OR [estado_despacho]=N'COBRADO_PROCESANDO' OR [estado_despacho]=N'PROGRAMADO')
);
GO

-- 134. [ventas].[suscripciones_cliente]
CREATE TABLE [ventas].[suscripciones_cliente] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_suscripcion] NVARCHAR(35) NOT NULL,
    [ID_cliente] BIGINT NOT NULL,
    [ID_plan_suscripcion] BIGINT NOT NULL,
    [ID_frecuencia_suscripcion] BIGINT NOT NULL,
    [ID_direccion_entrega] BIGINT NOT NULL,
    [ID_metodo_tokenizado] BIGINT NOT NULL,
    [fecha_inicio] DATE NOT NULL,
    [proxima_fecha_cobro] DATE NOT NULL,
    [estado_suscripcion] NVARCHAR(20) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_sc_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_sc_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_suscripciones_cliente] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_sc_folio] UNIQUE ([folio_suscripcion]),
    CONSTRAINT [CK_ventas_sc_est] CHECK ([estado_suscripcion]=N'PAGO_FALLIDO' OR [estado_suscripcion]=N'CANCELADA' OR [estado_suscripcion]=N'PAUSADA' OR [estado_suscripcion]=N'ACTIVA')
);
GO

-- 135. [ventas].[suscripciones_items]
CREATE TABLE [ventas].[suscripciones_items] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_suscripcion_cliente] BIGINT NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [cantidad] INT NOT NULL,
    [precio_congelado_suscripcion] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_si_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_si_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_suscripciones_items] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_si_susc_sku] UNIQUE ([ID_suscripcion_cliente], [ID_variante_sku]),
    CONSTRAINT [CK_ventas_si_cant] CHECK ([cantidad]>=(1))
);
GO

-- 136. [ventas].[tipos_descuento]
CREATE TABLE [ventas].[tipos_descuento] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_descuento] NVARCHAR(20) NOT NULL,
    [nombre] NVARCHAR(50) NOT NULL,
    [descripcion] NVARCHAR(200) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_ventas_td_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_ventas_td_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_ventas_tipos_descuento] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_ventas_td_codigo] UNIQUE ([codigo_descuento])
);
GO

-- 137. [wms].[alertas_caducidad_proxima]
CREATE TABLE [wms].[alertas_caducidad_proxima] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_lote] BIGINT NOT NULL,
    [dias_restantes_vida_util] INT NOT NULL,
    [nivel_urgencia] NVARCHAR(20) NOT NULL,
    [accion_comercial_sugerida] NVARCHAR(150) NOT NULL,
    [atendida] BIT NOT NULL CONSTRAINT [DF_wms_acp_atendida] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_acp_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_acp_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_alertas_caducidad] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_wms_acp_urg] CHECK ([nivel_urgencia]=N'EXPIRADO' OR [nivel_urgencia]=N'CRITICA_30D' OR [nivel_urgencia]=N'MODERADA_60D' OR [nivel_urgencia]=N'PREVENTIVA_90D')
);
GO

-- 138. [wms].[almacenes_cedis]
CREATE TABLE [wms].[almacenes_cedis] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_almacen] NVARCHAR(20) NOT NULL,
    [nombre_almacen] NVARCHAR(100) NOT NULL,
    [calle_numero] NVARCHAR(150) NOT NULL,
    [codigo_postal] VARCHAR(10) NOT NULL,
    [ciudad] NVARCHAR(80) NOT NULL,
    [capacidad_volumetrica_m3] DECIMAL(10, 2) NOT NULL,
    [cuenta_con_cadena_frio] BIT NOT NULL CONSTRAINT [DF_wms_cedis_frio] DEFAULT ((1)),
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_cedis_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_cedis_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_almacenes] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_wms_cedis_codigo] UNIQUE ([codigo_almacen])
);
GO

-- 139. [wms].[conteos_ciclicos_auditoria]
CREATE TABLE [wms].[conteos_ciclicos_auditoria] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_auditoria] NVARCHAR(35) NOT NULL,
    [ID_almacen] BIGINT NOT NULL,
    [fecha_conteo] DATE NOT NULL,
    [tipo_conteo] NVARCHAR(20) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_cca_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_cca_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_conteos_auditoria] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_wms_cca_folio] UNIQUE ([folio_auditoria]),
    CONSTRAINT [CK_wms_cca_tipo] CHECK ([tipo_conteo]=N'PROXIMO_A_CADUCAR' OR [tipo_conteo]=N'ALTO_VALOR_SKU' OR [tipo_conteo]=N'ALEATORIO')
);
GO

-- 140. [wms].[conteos_ciclicos_detalles]
CREATE TABLE [wms].[conteos_ciclicos_detalles] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_conteo_ciclico] BIGINT NOT NULL,
    [ID_inventario_stock] BIGINT NOT NULL,
    [stock_sistema_teorico] INT NOT NULL,
    [stock_conteo_fisico] INT NOT NULL,
    [diferencia_piezas] INT NOT NULL,
    [justificacion_ajuste] NVARCHAR(250) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_ccd_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_ccd_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_conteos_detalles] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 141. [wms].[inventario_lotes_ubicacion]
CREATE TABLE [wms].[inventario_lotes_ubicacion] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_lote] BIGINT NOT NULL,
    [ID_ubicacion] BIGINT NOT NULL,
    [stock_disponible] INT NOT NULL,
    [stock_apartado_pedidos] INT NOT NULL CONSTRAINT [DF_wms_ilu_apart] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_ilu_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_ilu_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_inventario_stock] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_wms_ilu_lote_ubic] UNIQUE ([ID_lote], [ID_ubicacion]),
    CONSTRAINT [CK_wms_ilu_disp] CHECK ([stock_disponible]>=(0))
);
GO

-- 142. [wms].[kardex_movimientos]
CREATE TABLE [wms].[kardex_movimientos] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_inventario_stock] BIGINT NOT NULL,
    [ID_tipo_movimiento] BIGINT NOT NULL,
    [cantidad_movimiento] INT NOT NULL,
    [saldo_anterior] INT NOT NULL,
    [saldo_resultante] INT NOT NULL,
    [folio_documento_origen] NVARCHAR(50) NOT NULL,
    [costo_unitario_movimiento] DECIMAL(12, 2) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_km_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_km_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_kardex] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_wms_km_cant] CHECK ([cantidad_movimiento]>(0))
);
GO

-- 143. [wms].[lotes_fabricacion_sanitaria]
CREATE TABLE [wms].[lotes_fabricacion_sanitaria] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_variante_sku] BIGINT NOT NULL,
    [numero_lote_fabricante] NVARCHAR(60) NOT NULL,
    [fecha_fabricacion] DATE NOT NULL,
    [fecha_caducidad] DATE NOT NULL,
    [certificado_calidad_lote_url] NVARCHAR(300) NOT NULL,
    [cuarentena_sanitaria] BIT NOT NULL CONSTRAINT [DF_wms_lfs_cuarentena] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_lfs_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_lfs_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_lotes] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_wms_lfs_sku_lote] UNIQUE ([ID_variante_sku], [numero_lote_fabricante])
);
GO

-- 144. [wms].[mermas_destruccion_sanitaria]
CREATE TABLE [wms].[mermas_destruccion_sanitaria] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_acta_destruccion] NVARCHAR(35) NOT NULL,
    [ID_lote] BIGINT NOT NULL,
    [cantidad_unidades_destruidas] INT NOT NULL,
    [motivo_sanitario] NVARCHAR(200) NOT NULL,
    [empresa_manifiesto_ecologico] NVARCHAR(120) NOT NULL,
    [acta_circunstanciada_url] NVARCHAR(300) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_mds_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_mds_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_mermas_destruccion] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_wms_mds_folio] UNIQUE ([folio_acta_destruccion]),
    CONSTRAINT [CK_wms_mds_cant] CHECK ([cantidad_unidades_destruidas]>=(1))
);
GO

-- 145. [wms].[monitoreo_temperatura_humedad]
CREATE TABLE [wms].[monitoreo_temperatura_humedad] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_zona_almacen] BIGINT NOT NULL,
    [codigo_sensor_iot] NVARCHAR(30) NOT NULL,
    [temperatura_registrada_celsius] DECIMAL(4, 1) NOT NULL,
    [humedad_relativa_porcentaje] DECIMAL(4, 1) NOT NULL,
    [alerta_fuera_de_rango] BIT NOT NULL CONSTRAINT [DF_wms_mth_alerta] DEFAULT ((0)),
    [fecha_hora_lectura] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_mth_fhl] DEFAULT (sysdatetime()),
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_mth_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_mth_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_monitoreo_iot] PRIMARY KEY CLUSTERED ([ID])
);
GO

-- 146. [wms].[pasillos_ubicaciones]
CREATE TABLE [wms].[pasillos_ubicaciones] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_zona_almacen] BIGINT NOT NULL,
    [codigo_ubicacion] NVARCHAR(30) NOT NULL,
    [peso_maximo_kg] DECIMAL(8, 2) NOT NULL,
    [es_bloqueada_auditoria] BIT NOT NULL CONSTRAINT [DF_wms_pu_bloq] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_pu_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_pu_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_ubicaciones] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_wms_pu_codigo] UNIQUE ([codigo_ubicacion])
);
GO

-- 147. [wms].[tipos_movimiento_inventario]
CREATE TABLE [wms].[tipos_movimiento_inventario] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [codigo_movimiento] NVARCHAR(20) NOT NULL,
    [nombre_movimiento] NVARCHAR(60) NOT NULL,
    [signo_afectacion] INT NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_tmi_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_tmi_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_tipos_movimiento] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_wms_tmi_codigo] UNIQUE ([codigo_movimiento]),
    CONSTRAINT [CK_wms_tmi_signo] CHECK ([signo_afectacion]=(-1) OR [signo_afectacion]=(1))
);
GO

-- 148. [wms].[transferencias_almacenes]
CREATE TABLE [wms].[transferencias_almacenes] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [folio_transferencia] NVARCHAR(35) NOT NULL,
    [ID_almacen_origen] BIGINT NOT NULL,
    [ID_almacen_destino] BIGINT NOT NULL,
    [estado_transferencia] NVARCHAR(20) NOT NULL,
    [fecha_despacho] DATETIME2(3) NULL,
    [fecha_arribo] DATETIME2(3) NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_ta_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_ta_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_transferencias] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_wms_ta_folio] UNIQUE ([folio_transferencia]),
    CONSTRAINT [CK_wms_ta_est] CHECK ([estado_transferencia]=N'DISCREPANCIA' OR [estado_transferencia]=N'RECIBIDA_COMPLETA' OR [estado_transferencia]=N'EN_TRANSITO' OR [estado_transferencia]=N'SOLICITADA')
);
GO

-- 149. [wms].[transferencias_detalles]
CREATE TABLE [wms].[transferencias_detalles] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_transferencia] BIGINT NOT NULL,
    [ID_lote] BIGINT NOT NULL,
    [cantidad_enviada] INT NOT NULL,
    [cantidad_recibida] INT NOT NULL CONSTRAINT [DF_wms_td_recib] DEFAULT ((0)),
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_td_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_td_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_transferencias_det] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [CK_wms_td_cant] CHECK ([cantidad_enviada]>=(1))
);
GO

-- 150. [wms].[zonas_almacen]
CREATE TABLE [wms].[zonas_almacen] (
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [ID_almacen] BIGINT NOT NULL,
    [codigo_zona] NVARCHAR(20) NOT NULL,
    [descripcion] NVARCHAR(150) NOT NULL,
    [temperatura_min_celsius] DECIMAL(4, 1) NOT NULL,
    [temperatura_max_celsius] DECIMAL(4, 1) NOT NULL,
    [activo] BIT NOT NULL CONSTRAINT [DF_wms_za_activo] DEFAULT ((1)),
    [fecha_creacion] DATETIME2(3) NOT NULL CONSTRAINT [DF_wms_za_fc] DEFAULT (sysdatetime()),
    [creado_por] BIGINT NOT NULL,
    [fecha_modificacion] DATETIME2(3) NULL,
    [modificado_por] BIGINT NULL,
    [fecha_baja] DATETIME2(3) NULL,
    [eliminado_por] BIGINT NULL,
    CONSTRAINT [PK_wms_zonas] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_wms_za_almacen_zona] UNIQUE ([ID_almacen], [codigo_zona])
);
GO

GO

-- =================================================================================================
-- LLAVES FORÁNEAS (INTEGRIDAD REFERENCIAL)
-- =================================================================================================
ALTER TABLE [auditoria].[bitacora_cambios_datos] ADD CONSTRAINT [FK_auditoria_bcd_usuario] FOREIGN KEY ([creado_por]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [auditoria].[bitacora_seguridad_global] ADD CONSTRAINT [FK_auditoria_bsg_tipo] FOREIGN KEY ([ID_tipo_evento]) REFERENCES [auditoria].[tipos_evento_sistema] ([ID]);
ALTER TABLE [auditoria].[bitacora_seguridad_global] ADD CONSTRAINT [FK_auditoria_bsg_usuario] FOREIGN KEY ([ID_usuario]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [catalogo].[advertencias_contraindicaciones] ADD CONSTRAINT [FK_catalogo_adv_producto] FOREIGN KEY ([ID_producto]) REFERENCES [catalogo].[productos_maestros] ([ID]);
ALTER TABLE [catalogo].[alergenos_ingrediente] ADD CONSTRAINT [FK_catalogo_ai_ingrediente] FOREIGN KEY ([ID_ingrediente]) REFERENCES [catalogo].[ingredientes_inci] ([ID]);
ALTER TABLE [catalogo].[categorias] ADD CONSTRAINT [FK_catalogo_cat_padre] FOREIGN KEY ([ID_categoria_padre]) REFERENCES [catalogo].[categorias] ([ID]);
ALTER TABLE [catalogo].[formula_ingredientes] ADD CONSTRAINT [FK_catalogo_fi_ingrediente] FOREIGN KEY ([ID_ingrediente]) REFERENCES [catalogo].[ingredientes_inci] ([ID]);
ALTER TABLE [catalogo].[formula_ingredientes] ADD CONSTRAINT [FK_catalogo_fi_producto] FOREIGN KEY ([ID_producto]) REFERENCES [catalogo].[productos_maestros] ([ID]);
ALTER TABLE [catalogo].[historial_precios_base] ADD CONSTRAINT [FK_catalogo_hp_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [catalogo].[kits_items] ADD CONSTRAINT [FK_catalogo_ki_kit] FOREIGN KEY ([ID_kit]) REFERENCES [catalogo].[kits_sets] ([ID]);
ALTER TABLE [catalogo].[kits_items] ADD CONSTRAINT [FK_catalogo_ki_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [catalogo].[multimedia_variantes] ADD CONSTRAINT [FK_catalogo_mv_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [catalogo].[productos_maestros] ADD CONSTRAINT [FK_catalogo_pm_aplicacion] FOREIGN KEY ([ID_tipo_aplicacion]) REFERENCES [catalogo].[tipos_aplicacion] ([ID]);
ALTER TABLE [catalogo].[productos_maestros] ADD CONSTRAINT [FK_catalogo_pm_certificacion] FOREIGN KEY ([ID_certificacion_sanitaria]) REFERENCES [catalogo].[certificaciones_sanitarias] ([ID]);
ALTER TABLE [catalogo].[productos_maestros] ADD CONSTRAINT [FK_catalogo_pm_lab] FOREIGN KEY ([ID_laboratorio]) REFERENCES [catalogo].[laboratorios_fabricantes] ([ID]);
ALTER TABLE [catalogo].[productos_maestros] ADD CONSTRAINT [FK_catalogo_pm_marca] FOREIGN KEY ([ID_marca]) REFERENCES [catalogo].[marcas] ([ID]);
ALTER TABLE [catalogo].[productos_maestros] ADD CONSTRAINT [FK_catalogo_pm_subcat] FOREIGN KEY ([ID_subcategoria]) REFERENCES [catalogo].[subcategorias] ([ID]);
ALTER TABLE [catalogo].[productos_relacionados] ADD CONSTRAINT [FK_catalogo_pr_destino] FOREIGN KEY ([ID_producto_destino]) REFERENCES [catalogo].[productos_maestros] ([ID]);
ALTER TABLE [catalogo].[productos_relacionados] ADD CONSTRAINT [FK_catalogo_pr_origen] FOREIGN KEY ([ID_producto_origen]) REFERENCES [catalogo].[productos_maestros] ([ID]);
ALTER TABLE [catalogo].[registros_sanitarios_cofepris] ADD CONSTRAINT [FK_catalogo_cof_producto] FOREIGN KEY ([ID_producto]) REFERENCES [catalogo].[productos_maestros] ([ID]);
ALTER TABLE [catalogo].[subcategorias] ADD CONSTRAINT [FK_catalogo_subcat_categoria] FOREIGN KEY ([ID_categoria]) REFERENCES [catalogo].[categorias] ([ID]);
ALTER TABLE [catalogo].[tonos_variante] ADD CONSTRAINT [FK_catalogo_tv_acabado] FOREIGN KEY ([ID_acabado]) REFERENCES [catalogo].[acabados_maquillaje] ([ID]);
ALTER TABLE [catalogo].[tonos_variante] ADD CONSTRAINT [FK_catalogo_tv_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [catalogo].[tonos_variante] ADD CONSTRAINT [FK_catalogo_tv_subtono] FOREIGN KEY ([ID_subtono]) REFERENCES [catalogo].[subtonos_maquillaje] ([ID]);
ALTER TABLE [catalogo].[variantes_sku] ADD CONSTRAINT [FK_catalogo_vsku_producto] FOREIGN KEY ([ID_producto]) REFERENCES [catalogo].[productos_maestros] ([ID]);
ALTER TABLE [clientes].[cliente_condiciones] ADD CONSTRAINT [FK_clientes_cc_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [clientes].[cliente_condiciones] ADD CONSTRAINT [FK_clientes_cc_condicion] FOREIGN KEY ([ID_condicion_dermatologica]) REFERENCES [clientes].[condiciones_dermatologicas] ([ID]);
ALTER TABLE [clientes].[clientes] ADD CONSTRAINT [FK_clientes_cli_usuario] FOREIGN KEY ([ID_usuario]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [clientes].[consentimientos_privacidad] ADD CONSTRAINT [FK_clientes_cp_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [clientes].[direcciones] ADD CONSTRAINT [FK_clientes_dir_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [clientes].[evaluaciones_diagnostico] ADD CONSTRAINT [FK_clientes_ed_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [clientes].[evaluaciones_diagnostico] ADD CONSTRAINT [FK_clientes_ed_cuestionario] FOREIGN KEY ([ID_cuestionario]) REFERENCES [clientes].[cuestionarios_diagnostico] ([ID]);
ALTER TABLE [clientes].[metodos_pago_tokenizados] ADD CONSTRAINT [FK_clientes_mpt_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [clientes].[opciones_pregunta] ADD CONSTRAINT [FK_clientes_op_pregunta] FOREIGN KEY ([ID_pregunta]) REFERENCES [clientes].[preguntas_diagnostico] ([ID]);
ALTER TABLE [clientes].[perfil_cutaneo] ADD CONSTRAINT [FK_clientes_pc_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [clientes].[perfil_cutaneo] ADD CONSTRAINT [FK_clientes_pc_tipo_piel] FOREIGN KEY ([ID_tipo_piel]) REFERENCES [clientes].[tipos_piel] ([ID]);
ALTER TABLE [clientes].[preferencias_comunicacion] ADD CONSTRAINT [FK_clientes_pcom_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [clientes].[preguntas_diagnostico] ADD CONSTRAINT [FK_clientes_pd_cuestionario] FOREIGN KEY ([ID_cuestionario]) REFERENCES [clientes].[cuestionarios_diagnostico] ([ID]);
ALTER TABLE [clientes].[respuestas_evaluacion] ADD CONSTRAINT [FK_clientes_re_evaluacion] FOREIGN KEY ([ID_evaluacion]) REFERENCES [clientes].[evaluaciones_diagnostico] ([ID]);
ALTER TABLE [clientes].[respuestas_evaluacion] ADD CONSTRAINT [FK_clientes_re_opcion] FOREIGN KEY ([ID_opcion_seleccionada]) REFERENCES [clientes].[opciones_pregunta] ([ID]);
ALTER TABLE [clientes].[respuestas_evaluacion] ADD CONSTRAINT [FK_clientes_re_pregunta] FOREIGN KEY ([ID_pregunta]) REFERENCES [clientes].[preguntas_diagnostico] ([ID]);
ALTER TABLE [clientes].[solicitudes_arco] ADD CONSTRAINT [FK_clientes_arco_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [compras].[contactos_proveedor] ADD CONSTRAINT [FK_compras_cp_proveedor] FOREIGN KEY ([ID_proveedor]) REFERENCES [compras].[proveedores] ([ID]);
ALTER TABLE [compras].[inspecciones_sanitarias_qa] ADD CONSTRAINT [FK_compras_qa_recdetalle] FOREIGN KEY ([ID_recepcion_detalle]) REFERENCES [compras].[recepciones_detalles] ([ID]);
ALTER TABLE [compras].[ordenes_compra] ADD CONSTRAINT [FK_compras_oc_estado] FOREIGN KEY ([ID_estado_oc]) REFERENCES [compras].[estados_orden_compra] ([ID]);
ALTER TABLE [compras].[ordenes_compra] ADD CONSTRAINT [FK_compras_oc_proveedor] FOREIGN KEY ([ID_proveedor]) REFERENCES [compras].[proveedores] ([ID]);
ALTER TABLE [compras].[ordenes_compra_detalles] ADD CONSTRAINT [FK_compras_ocd_oc] FOREIGN KEY ([ID_orden_compra]) REFERENCES [compras].[ordenes_compra] ([ID]);
ALTER TABLE [compras].[ordenes_compra_detalles] ADD CONSTRAINT [FK_compras_ocd_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [compras].[proveedor_productos] ADD CONSTRAINT [FK_compras_pp_proveedor] FOREIGN KEY ([ID_proveedor]) REFERENCES [compras].[proveedores] ([ID]);
ALTER TABLE [compras].[proveedor_productos] ADD CONSTRAINT [FK_compras_pp_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [compras].[proveedor_slas] ADD CONSTRAINT [FK_compras_sla_proveedor] FOREIGN KEY ([ID_proveedor]) REFERENCES [compras].[proveedores] ([ID]);
ALTER TABLE [compras].[recepciones_detalles] ADD CONSTRAINT [FK_compras_recd_recepcion] FOREIGN KEY ([ID_recepcion]) REFERENCES [compras].[recepciones_mercancia] ([ID]);
ALTER TABLE [compras].[recepciones_detalles] ADD CONSTRAINT [FK_compras_recd_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [compras].[recepciones_mercancia] ADD CONSTRAINT [FK_compras_rm_oc] FOREIGN KEY ([ID_orden_compra]) REFERENCES [compras].[ordenes_compra] ([ID]);
ALTER TABLE [compras].[requisiciones_detalles] ADD CONSTRAINT [FK_compras_rd_requisicion] FOREIGN KEY ([ID_requisicion]) REFERENCES [compras].[requisiciones] ([ID]);
ALTER TABLE [compras].[requisiciones_detalles] ADD CONSTRAINT [FK_compras_rd_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [comunidad].[listas_deseos] ADD CONSTRAINT [FK_comunidad_ld_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [comunidad].[rutinas_belleza] ADD CONSTRAINT [FK_comunidad_rb_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [comunidad].[rutinas_pasos] ADD CONSTRAINT [FK_comunidad_rp_rutina] FOREIGN KEY ([ID_rutina]) REFERENCES [comunidad].[rutinas_belleza] ([ID]);
ALTER TABLE [comunidad].[rutinas_productos] ADD CONSTRAINT [FK_comunidad_rprod_paso] FOREIGN KEY ([ID_rutina_paso]) REFERENCES [comunidad].[rutinas_pasos] ([ID]);
ALTER TABLE [comunidad].[rutinas_productos] ADD CONSTRAINT [FK_comunidad_rprod_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [envios].[despachos_orden] ADD CONSTRAINT [FK_envios_do_servicio] FOREIGN KEY ([ID_servicio_envio]) REFERENCES [envios].[tipos_servicio_envio] ([ID]);
ALTER TABLE [envios].[despachos_orden] ADD CONSTRAINT [FK_envios_do_split] FOREIGN KEY ([ID_orden_split]) REFERENCES [ventas].[ordenes_splits_almacen] ([ID]);
ALTER TABLE [envios].[despachos_orden] ADD CONSTRAINT [FK_envios_do_transp] FOREIGN KEY ([ID_transportista]) REFERENCES [envios].[transportistas_paqueterias] ([ID]);
ALTER TABLE [envios].[eventos_tracking_bitacora] ADD CONSTRAINT [FK_envios_etb_guia] FOREIGN KEY ([ID_guia_rastreo]) REFERENCES [envios].[guias_rastreo] ([ID]);
ALTER TABLE [envios].[guias_rastreo] ADD CONSTRAINT [FK_envios_gr_paquete] FOREIGN KEY ([ID_paquete_bulto]) REFERENCES [envios].[paquetes_bultos] ([ID]);
ALTER TABLE [envios].[incidencias_logisticas] ADD CONSTRAINT [FK_envios_il_despacho] FOREIGN KEY ([ID_despacho]) REFERENCES [envios].[despachos_orden] ([ID]);
ALTER TABLE [envios].[intentos_entrega_fallidos] ADD CONSTRAINT [FK_envios_ief_despacho] FOREIGN KEY ([ID_despacho]) REFERENCES [envios].[despachos_orden] ([ID]);
ALTER TABLE [envios].[paquetes_bultos] ADD CONSTRAINT [FK_envios_pb_despacho] FOREIGN KEY ([ID_despacho]) REFERENCES [envios].[despachos_orden] ([ID]);
ALTER TABLE [envios].[paquetes_contenido_lotes] ADD CONSTRAINT [FK_envios_pcl_lote] FOREIGN KEY ([ID_lote]) REFERENCES [wms].[lotes_fabricacion_sanitaria] ([ID]);
ALTER TABLE [envios].[paquetes_contenido_lotes] ADD CONSTRAINT [FK_envios_pcl_ordendet] FOREIGN KEY ([ID_orden_detalle]) REFERENCES [ventas].[ordenes_detalles] ([ID]);
ALTER TABLE [envios].[paquetes_contenido_lotes] ADD CONSTRAINT [FK_envios_pcl_paquete] FOREIGN KEY ([ID_paquete_bulto]) REFERENCES [envios].[paquetes_bultos] ([ID]);
ALTER TABLE [envios].[puntos_recoleccion_pickup] ADD CONSTRAINT [FK_envios_prp_almacen] FOREIGN KEY ([ID_almacen_origen]) REFERENCES [wms].[almacenes_cedis] ([ID]);
ALTER TABLE [envios].[puntos_recoleccion_pickup] ADD CONSTRAINT [FK_envios_prp_transp] FOREIGN KEY ([ID_transportista]) REFERENCES [envios].[transportistas_paqueterias] ([ID]);
ALTER TABLE [envios].[seguros_mercancia] ADD CONSTRAINT [FK_envios_sm_despacho] FOREIGN KEY ([ID_despacho]) REFERENCES [envios].[despachos_orden] ([ID]);
ALTER TABLE [envios].[tarifas_zonas_postales] ADD CONSTRAINT [FK_envios_tzp_servicio] FOREIGN KEY ([ID_servicio_envio]) REFERENCES [envios].[tipos_servicio_envio] ([ID]);
ALTER TABLE [envios].[tarifas_zonas_postales] ADD CONSTRAINT [FK_envios_tzp_transp] FOREIGN KEY ([ID_transportista]) REFERENCES [envios].[transportistas_paqueterias] ([ID]);
ALTER TABLE [fiscal].[cancelaciones_cfdi] ADD CONSTRAINT [FK_fiscal_ccfdi_factura] FOREIGN KEY ([ID_factura]) REFERENCES [fiscal].[facturas_cfdi] ([ID]);
ALTER TABLE [fiscal].[complementos_pago] ADD CONSTRAINT [FK_fiscal_cp_factura] FOREIGN KEY ([ID_factura]) REFERENCES [fiscal].[facturas_cfdi] ([ID]);
ALTER TABLE [fiscal].[complementos_pago] ADD CONSTRAINT [FK_fiscal_cp_transaccion] FOREIGN KEY ([ID_transaccion]) REFERENCES [pagos].[transacciones] ([ID]);
ALTER TABLE [fiscal].[datos_fiscales_cliente] ADD CONSTRAINT [FK_fiscal_dfc_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [fiscal].[datos_fiscales_cliente] ADD CONSTRAINT [FK_fiscal_dfc_regimen] FOREIGN KEY ([ID_regimen_sat]) REFERENCES [fiscal].[regimenes_sat] ([ID]);
ALTER TABLE [fiscal].[datos_fiscales_cliente] ADD CONSTRAINT [FK_fiscal_dfc_uso] FOREIGN KEY ([ID_uso_cfdi_predeterminado]) REFERENCES [fiscal].[usos_cfdi] ([ID]);
ALTER TABLE [fiscal].[facturas_cfdi] ADD CONSTRAINT [FK_fiscal_fcfdi_df] FOREIGN KEY ([ID_dato_fiscal]) REFERENCES [fiscal].[datos_fiscales_cliente] ([ID]);
ALTER TABLE [fiscal].[facturas_cfdi] ADD CONSTRAINT [FK_fiscal_fcfdi_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [fiscal].[facturas_partidas] ADD CONSTRAINT [FK_fiscal_fp_factura] FOREIGN KEY ([ID_factura]) REFERENCES [fiscal].[facturas_cfdi] ([ID]);
ALTER TABLE [fiscal].[notas_credito] ADD CONSTRAINT [FK_fiscal_nc_factura] FOREIGN KEY ([ID_factura]) REFERENCES [fiscal].[facturas_cfdi] ([ID]);
ALTER TABLE [pagos].[billetera_electronica] ADD CONSTRAINT [FK_pagos_be_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [pagos].[contracargos_chargebacks] ADD CONSTRAINT [FK_pagos_cc_transaccion] FOREIGN KEY ([ID_transaccion]) REFERENCES [pagos].[transacciones] ([ID]);
ALTER TABLE [pagos].[evaluaciones_antifraude] ADD CONSTRAINT [FK_pagos_ea_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [pagos].[evaluaciones_antifraude] ADD CONSTRAINT [FK_pagos_ea_regla] FOREIGN KEY ([ID_regla_antifraude]) REFERENCES [pagos].[reglas_antifraude] ([ID]);
ALTER TABLE [pagos].[intentos_cobro] ADD CONSTRAINT [FK_pagos_ic_transaccion] FOREIGN KEY ([ID_transaccion]) REFERENCES [pagos].[transacciones] ([ID]);
ALTER TABLE [pagos].[movimientos_billetera] ADD CONSTRAINT [FK_pagos_mb_billetera] FOREIGN KEY ([ID_billetera]) REFERENCES [pagos].[billetera_electronica] ([ID]);
ALTER TABLE [pagos].[redenciones_giftcards] ADD CONSTRAINT [FK_pagos_rg_giftcard] FOREIGN KEY ([ID_giftcard]) REFERENCES [pagos].[tarjetas_regalo_giftcards] ([ID]);
ALTER TABLE [pagos].[redenciones_giftcards] ADD CONSTRAINT [FK_pagos_rg_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [pagos].[reembolsos_transaccion] ADD CONSTRAINT [FK_pagos_reemb_transaccion] FOREIGN KEY ([ID_transaccion]) REFERENCES [pagos].[transacciones] ([ID]);
ALTER TABLE [pagos].[split_multipagos] ADD CONSTRAINT [FK_pagos_smp_metodo] FOREIGN KEY ([ID_metodo_pago]) REFERENCES [pagos].[metodos_pago] ([ID]);
ALTER TABLE [pagos].[split_multipagos] ADD CONSTRAINT [FK_pagos_smp_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [pagos].[tarjetas_regalo_giftcards] ADD CONSTRAINT [FK_pagos_gc_comprador] FOREIGN KEY ([ID_cliente_comprador]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [pagos].[transacciones] ADD CONSTRAINT [FK_pagos_tx_metodo] FOREIGN KEY ([ID_metodo_pago]) REFERENCES [pagos].[metodos_pago] ([ID]);
ALTER TABLE [pagos].[transacciones] ADD CONSTRAINT [FK_pagos_tx_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [pagos].[transacciones] ADD CONSTRAINT [FK_pagos_tx_pasarela] FOREIGN KEY ([ID_proveedor_pasarela]) REFERENCES [pagos].[proveedores_pasarela] ([ID]);
ALTER TABLE [postventa].[inspeccion_sanitaria_retorno] ADD CONSTRAINT [FK_postventa_isr_rmadetalle] FOREIGN KEY ([ID_rma_detalle]) REFERENCES [postventa].[rma_detalles] ([ID]);
ALTER TABLE [postventa].[reportes_farmacovigilancia] ADD CONSTRAINT [FK_postventa_rf_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [postventa].[reportes_farmacovigilancia] ADD CONSTRAINT [FK_postventa_rf_lote] FOREIGN KEY ([ID_lote]) REFERENCES [wms].[lotes_fabricacion_sanitaria] ([ID]);
ALTER TABLE [postventa].[reportes_farmacovigilancia] ADD CONSTRAINT [FK_postventa_rf_producto] FOREIGN KEY ([ID_producto]) REFERENCES [catalogo].[productos_maestros] ([ID]);
ALTER TABLE [postventa].[rma_detalles] ADD CONSTRAINT [FK_postventa_rd_ordendet] FOREIGN KEY ([ID_orden_detalle]) REFERENCES [ventas].[ordenes_detalles] ([ID]);
ALTER TABLE [postventa].[rma_detalles] ADD CONSTRAINT [FK_postventa_rd_rma] FOREIGN KEY ([ID_solicitud_rma]) REFERENCES [postventa].[solicitudes_rma] ([ID]);
ALTER TABLE [postventa].[solicitudes_rma] ADD CONSTRAINT [FK_postventa_srma_motivo] FOREIGN KEY ([ID_motivo_rma]) REFERENCES [postventa].[motivos_devolucion_rma] ([ID]);
ALTER TABLE [postventa].[solicitudes_rma] ADD CONSTRAINT [FK_postventa_srma_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [postventa].[tickets_mensajes] ADD CONSTRAINT [FK_postventa_tm_ticket] FOREIGN KEY ([ID_ticket]) REFERENCES [postventa].[tickets_soporte] ([ID]);
ALTER TABLE [postventa].[tickets_mensajes] ADD CONSTRAINT [FK_postventa_tm_usuario] FOREIGN KEY ([ID_usuario_emisor]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [postventa].[tickets_soporte] ADD CONSTRAINT [FK_postventa_ts_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [promos].[cupones] ADD CONSTRAINT [FK_promos_cup_campania] FOREIGN KEY ([ID_campania]) REFERENCES [promos].[campanias] ([ID]);
ALTER TABLE [promos].[cupones] ADD CONSTRAINT [FK_promos_cup_tipo] FOREIGN KEY ([ID_tipo_descuento]) REFERENCES [ventas].[tipos_descuento] ([ID]);
ALTER TABLE [promos].[cupones_categorias_excluidas] ADD CONSTRAINT [FK_promos_cce_categoria] FOREIGN KEY ([ID_categoria]) REFERENCES [catalogo].[categorias] ([ID]);
ALTER TABLE [promos].[cupones_categorias_excluidas] ADD CONSTRAINT [FK_promos_cce_cupon] FOREIGN KEY ([ID_cupon]) REFERENCES [promos].[cupones] ([ID]);
ALTER TABLE [promos].[redenciones_cupones] ADD CONSTRAINT [FK_promos_rcup_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [promos].[redenciones_cupones] ADD CONSTRAINT [FK_promos_rcup_cupon] FOREIGN KEY ([ID_cupon]) REFERENCES [promos].[cupones] ([ID]);
ALTER TABLE [promos].[redenciones_cupones] ADD CONSTRAINT [FK_promos_rcup_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [promos].[reglas_elegibilidad_cupon] ADD CONSTRAINT [FK_promos_rec_cupon] FOREIGN KEY ([ID_cupon]) REFERENCES [promos].[cupones] ([ID]);
ALTER TABLE [promos].[ventas_flash_horarias] ADD CONSTRAINT [FK_promos_vfh_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [seguridad].[dispositivos_confianza] ADD CONSTRAINT [FK_seguridad_dc_usuario] FOREIGN KEY ([ID_usuario]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [seguridad].[historial_passwords] ADD CONSTRAINT [FK_seguridad_hp_usuario] FOREIGN KEY ([ID_usuario]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [seguridad].[intentos_login] ADD CONSTRAINT [FK_seguridad_il_usuario] FOREIGN KEY ([ID_usuario]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [seguridad].[roles_permisos] ADD CONSTRAINT [FK_seguridad_rp_permiso] FOREIGN KEY ([ID_permiso]) REFERENCES [seguridad].[permisos] ([ID]);
ALTER TABLE [seguridad].[roles_permisos] ADD CONSTRAINT [FK_seguridad_rp_rol] FOREIGN KEY ([ID_rol]) REFERENCES [seguridad].[roles] ([ID]);
ALTER TABLE [seguridad].[sesiones_activas] ADD CONSTRAINT [FK_seguridad_sa_usuario] FOREIGN KEY ([ID_usuario]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [seguridad].[tokens_recuperacion] ADD CONSTRAINT [FK_seguridad_tr_usuario] FOREIGN KEY ([ID_usuario]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [seguridad].[usuarios_roles] ADD CONSTRAINT [FK_seguridad_ur_rol] FOREIGN KEY ([ID_rol]) REFERENCES [seguridad].[roles] ([ID]);
ALTER TABLE [seguridad].[usuarios_roles] ADD CONSTRAINT [FK_seguridad_ur_usuario] FOREIGN KEY ([ID_usuario]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [sistema].[notificaciones_push_email] ADD CONSTRAINT [FK_sistema_npe_usuario] FOREIGN KEY ([ID_usuario_destinatario]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [sistema].[parametros_configuracion] ADD CONSTRAINT [FK_sistema_pc_usuario] FOREIGN KEY ([creado_por]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [ventas].[afiliados_influencers] ADD CONSTRAINT [FK_ventas_ai_usuario] FOREIGN KEY ([ID_usuario]) REFERENCES [seguridad].[usuarios] ([ID]);
ALTER TABLE [ventas].[carritos] ADD CONSTRAINT [FK_ventas_carr_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [ventas].[carritos_abandonados_seguimiento] ADD CONSTRAINT [FK_ventas_cas_carrito] FOREIGN KEY ([ID_carrito]) REFERENCES [ventas].[carritos] ([ID]);
ALTER TABLE [ventas].[comisiones_afiliados] ADD CONSTRAINT [FK_ventas_ca_afiliado] FOREIGN KEY ([ID_afiliado]) REFERENCES [ventas].[afiliados_influencers] ([ID]);
ALTER TABLE [ventas].[comisiones_afiliados] ADD CONSTRAINT [FK_ventas_ca_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [ventas].[items_carrito] ADD CONSTRAINT [FK_ventas_ic_carrito] FOREIGN KEY ([ID_carrito]) REFERENCES [ventas].[carritos] ([ID]);
ALTER TABLE [ventas].[items_carrito] ADD CONSTRAINT [FK_ventas_ic_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [ventas].[ordenes] ADD CONSTRAINT [FK_ventas_ord_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [ventas].[ordenes] ADD CONSTRAINT [FK_ventas_ord_direnvio] FOREIGN KEY ([ID_direccion_envio]) REFERENCES [clientes].[direcciones] ([ID]);
ALTER TABLE [ventas].[ordenes] ADD CONSTRAINT [FK_ventas_ord_dirfact] FOREIGN KEY ([ID_direccion_facturacion]) REFERENCES [clientes].[direcciones] ([ID]);
ALTER TABLE [ventas].[ordenes] ADD CONSTRAINT [FK_ventas_ord_estado] FOREIGN KEY ([ID_estado_orden]) REFERENCES [ventas].[estados_orden] ([ID]);
ALTER TABLE [ventas].[ordenes] ADD CONSTRAINT [FK_ventas_ord_motivo_cancel] FOREIGN KEY ([ID_motivo_cancelacion]) REFERENCES [ventas].[motivos_cancelacion_orden] ([ID]);
ALTER TABLE [ventas].[ordenes_descuentos] ADD CONSTRAINT [FK_ventas_odesc_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [ventas].[ordenes_descuentos] ADD CONSTRAINT [FK_ventas_odesc_tipo] FOREIGN KEY ([ID_tipo_descuento]) REFERENCES [ventas].[tipos_descuento] ([ID]);
ALTER TABLE [ventas].[ordenes_detalles] ADD CONSTRAINT [FK_ventas_od_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [ventas].[ordenes_detalles] ADD CONSTRAINT [FK_ventas_od_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [ventas].[ordenes_historial_estados] ADD CONSTRAINT [FK_ventas_ohe_estado] FOREIGN KEY ([ID_estado_orden]) REFERENCES [ventas].[estados_orden] ([ID]);
ALTER TABLE [ventas].[ordenes_historial_estados] ADD CONSTRAINT [FK_ventas_ohe_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [ventas].[ordenes_impuestos] ADD CONSTRAINT [FK_ventas_oi_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [ventas].[ordenes_notas_instrucciones] ADD CONSTRAINT [FK_ventas_oni_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [ventas].[ordenes_splits_almacen] ADD CONSTRAINT [FK_ventas_osa_orden] FOREIGN KEY ([ID_orden]) REFERENCES [ventas].[ordenes] ([ID]);
ALTER TABLE [ventas].[regalos_por_compra_gwp] ADD CONSTRAINT [FK_ventas_gwp_sku] FOREIGN KEY ([ID_variante_sku_regalo]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [ventas].[reservas_temporales_stock] ADD CONSTRAINT [FK_ventas_rts_carrito] FOREIGN KEY ([ID_carrito]) REFERENCES [ventas].[carritos] ([ID]);
ALTER TABLE [ventas].[reservas_temporales_stock] ADD CONSTRAINT [FK_ventas_rts_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [ventas].[suscripciones_bitacora_estados] ADD CONSTRAINT [FK_ventas_sbe_suscripcion] FOREIGN KEY ([ID_suscripcion_cliente]) REFERENCES [ventas].[suscripciones_cliente] ([ID]);
ALTER TABLE [ventas].[suscripciones_calendario_entregas] ADD CONSTRAINT [FK_ventas_sce_suscripcion] FOREIGN KEY ([ID_suscripcion_cliente]) REFERENCES [ventas].[suscripciones_cliente] ([ID]);
ALTER TABLE [ventas].[suscripciones_cliente] ADD CONSTRAINT [FK_ventas_sc_cliente] FOREIGN KEY ([ID_cliente]) REFERENCES [clientes].[clientes] ([ID]);
ALTER TABLE [ventas].[suscripciones_cliente] ADD CONSTRAINT [FK_ventas_sc_direccion] FOREIGN KEY ([ID_direccion_entrega]) REFERENCES [clientes].[direcciones] ([ID]);
ALTER TABLE [ventas].[suscripciones_cliente] ADD CONSTRAINT [FK_ventas_sc_frecuencia] FOREIGN KEY ([ID_frecuencia_suscripcion]) REFERENCES [ventas].[frecuencias_suscripcion] ([ID]);
ALTER TABLE [ventas].[suscripciones_cliente] ADD CONSTRAINT [FK_ventas_sc_metodo] FOREIGN KEY ([ID_metodo_tokenizado]) REFERENCES [clientes].[metodos_pago_tokenizados] ([ID]);
ALTER TABLE [ventas].[suscripciones_cliente] ADD CONSTRAINT [FK_ventas_sc_plan] FOREIGN KEY ([ID_plan_suscripcion]) REFERENCES [ventas].[planes_suscripcion] ([ID]);
ALTER TABLE [ventas].[suscripciones_items] ADD CONSTRAINT [FK_ventas_si_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [ventas].[suscripciones_items] ADD CONSTRAINT [FK_ventas_si_suscripcion] FOREIGN KEY ([ID_suscripcion_cliente]) REFERENCES [ventas].[suscripciones_cliente] ([ID]);
ALTER TABLE [wms].[alertas_caducidad_proxima] ADD CONSTRAINT [FK_wms_acp_lote] FOREIGN KEY ([ID_lote]) REFERENCES [wms].[lotes_fabricacion_sanitaria] ([ID]);
ALTER TABLE [wms].[conteos_ciclicos_auditoria] ADD CONSTRAINT [FK_wms_cca_almacen] FOREIGN KEY ([ID_almacen]) REFERENCES [wms].[almacenes_cedis] ([ID]);
ALTER TABLE [wms].[conteos_ciclicos_detalles] ADD CONSTRAINT [FK_wms_ccd_conteo] FOREIGN KEY ([ID_conteo_ciclico]) REFERENCES [wms].[conteos_ciclicos_auditoria] ([ID]);
ALTER TABLE [wms].[conteos_ciclicos_detalles] ADD CONSTRAINT [FK_wms_ccd_stock] FOREIGN KEY ([ID_inventario_stock]) REFERENCES [wms].[inventario_lotes_ubicacion] ([ID]);
ALTER TABLE [wms].[inventario_lotes_ubicacion] ADD CONSTRAINT [FK_wms_ilu_lote] FOREIGN KEY ([ID_lote]) REFERENCES [wms].[lotes_fabricacion_sanitaria] ([ID]);
ALTER TABLE [wms].[inventario_lotes_ubicacion] ADD CONSTRAINT [FK_wms_ilu_ubicacion] FOREIGN KEY ([ID_ubicacion]) REFERENCES [wms].[pasillos_ubicaciones] ([ID]);
ALTER TABLE [wms].[kardex_movimientos] ADD CONSTRAINT [FK_wms_km_stock] FOREIGN KEY ([ID_inventario_stock]) REFERENCES [wms].[inventario_lotes_ubicacion] ([ID]);
ALTER TABLE [wms].[kardex_movimientos] ADD CONSTRAINT [FK_wms_km_tipo] FOREIGN KEY ([ID_tipo_movimiento]) REFERENCES [wms].[tipos_movimiento_inventario] ([ID]);
ALTER TABLE [wms].[lotes_fabricacion_sanitaria] ADD CONSTRAINT [FK_wms_lfs_sku] FOREIGN KEY ([ID_variante_sku]) REFERENCES [catalogo].[variantes_sku] ([ID]);
ALTER TABLE [wms].[mermas_destruccion_sanitaria] ADD CONSTRAINT [FK_wms_mds_lote] FOREIGN KEY ([ID_lote]) REFERENCES [wms].[lotes_fabricacion_sanitaria] ([ID]);
ALTER TABLE [wms].[monitoreo_temperatura_humedad] ADD CONSTRAINT [FK_wms_mth_zona] FOREIGN KEY ([ID_zona_almacen]) REFERENCES [wms].[zonas_almacen] ([ID]);
ALTER TABLE [wms].[pasillos_ubicaciones] ADD CONSTRAINT [FK_wms_pu_zona] FOREIGN KEY ([ID_zona_almacen]) REFERENCES [wms].[zonas_almacen] ([ID]);
ALTER TABLE [wms].[transferencias_almacenes] ADD CONSTRAINT [FK_wms_ta_destino] FOREIGN KEY ([ID_almacen_destino]) REFERENCES [wms].[almacenes_cedis] ([ID]);
ALTER TABLE [wms].[transferencias_almacenes] ADD CONSTRAINT [FK_wms_ta_origen] FOREIGN KEY ([ID_almacen_origen]) REFERENCES [wms].[almacenes_cedis] ([ID]);
ALTER TABLE [wms].[transferencias_detalles] ADD CONSTRAINT [FK_wms_td_lote] FOREIGN KEY ([ID_lote]) REFERENCES [wms].[lotes_fabricacion_sanitaria] ([ID]);
ALTER TABLE [wms].[transferencias_detalles] ADD CONSTRAINT [FK_wms_td_transf] FOREIGN KEY ([ID_transferencia]) REFERENCES [wms].[transferencias_almacenes] ([ID]);
ALTER TABLE [wms].[zonas_almacen] ADD CONSTRAINT [FK_wms_za_almacen] FOREIGN KEY ([ID_almacen]) REFERENCES [wms].[almacenes_cedis] ([ID]);
GO
