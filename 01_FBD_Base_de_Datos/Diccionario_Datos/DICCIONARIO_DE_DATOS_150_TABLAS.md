# DICCIONARIO DE DATOS INTEGRAL CON CLASIFICACIÓN DE PRIVACIDAD LFPDPPP (150 TABLAS)
## PROYECTO INTEGRADOR V — TECNM / INSTITUTO TECNOLÓGICO SUPERIOR DE MONCLOVA
### ASIGNATURA: FUNDAMENTOS DE BASE DE DATOS (AEF-1031) — CRITERIO 2.3 (15%)
**Sistema:** DermaEcom — E-Commerce Especializado en Salud, Belleza Dermatológica y Cadena de Frío FEFO  
**Fuentes sincronizadas:** `EcommerceSaludBellezaDB` (Microsoft SQL Server) y `Ecomerce` (PostgreSQL 19)

> [!IMPORTANT]
> **Leyenda de Colores por Nivel de Privacidad y Confidencialidad (LFPDPPP):**
> - <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 8px;border-radius:4px;font-weight:bold;">🔴 DATO SENSIBLE (PRIVADO CRÍTICO)</span>: Datos clínicos de salud cutánea (`tipos_piel`, alergias, condiciones dermatológicas, diagnósticos, farmacovigilancia COFEPRIS) y credenciales criptográficas (`password_hash`, `password_salt`, `mfa_secreto`, tokens). Total: **66 campos**.
> - <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 8px;border-radius:4px;font-weight:bold;">🟣 DATO PERSONAL PRIVADO</span>: Nombres, apellidos, correos electrónicos, teléfonos, RFC/CURP, domicilios personales, datos financieros del titular e IPs/dispositivos. Total: **113 campos**.
> - **⚪ DATO OPERATIVO / CATÁLOGO**: Datos comerciales, SKUs, inventarios, almacenes, impuestos y metadatos de auditoría técnica. Total: **1841 campos**.

### Resumen de Cumplimiento de Rúbrica
- **Magnitud total:** `150` tablas normalizadas (`2020` columnas documentadas).
- **Asignación equitativa (3 integrantes):** `50` tablas asignadas por alumno (Integrante 1: `001–050`, Integrante 2: `051–100`, Integrante 3: `101–150`).
- **Estándar de auditoría:** Las 150 tablas cuentan con llave primaria `ID` (`BIGINT IDENTITY` / `GENERATED ALWAYS AS IDENTITY`) y las 7 columnas obligatorias de auditoría/soft delete.
- **Edición visual recomendada:** Para ver las filas completas resaltadas por color en cualquier navegador o exportar a PDF, abre también el archivo adjunto `00_DICCIONARIO_DE_DATOS_150_TABLAS.html`.

---

### FICHA 001: `seguridad.roles`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Catálogo (1)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Perfiles de acceso en el sistema (Admin, Dermoconsultor, Cliente, etc.).
- **Columnas:** `12` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_rol` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para rol. |
| 03 | `nombre_rol` | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | Operativo | `-` | Atributo `nombre_rol` perteneciente a la entidad `seguridad.roles`. |
| 04 | `descripcion` | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `seguridad.roles`. |
| 05 | `nivel_jerarquico` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [nivel_jerarquico]>=(1) AND [nivel_jerarquico]<=(10); [nivel_jerarquico]>=(1) AND [nivel_jerarquico]<=(10)` | Atributo `nivel_jerarquico` perteneciente a la entidad `seguridad.roles`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_seguridad_roles] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_seguridad_roles_codigo] UNIQUE ([codigo_rol])`
- `CONSTRAINT [CK_seguridad_roles_nivel] CHECK ([nivel_jerarquico]>=(1) AND [nivel_jerarquico]<=(10))`

---

### FICHA 002: `seguridad.permisos`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Catálogo (2)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Permisos atómicos sobre módulos y operaciones del software.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `clave_permiso` | `NVARCHAR(60)` | `character varying(60)` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `clave_permiso` perteneciente a la entidad `seguridad.permisos`. |
| 03 | `modulo_sistema` | `NVARCHAR(50)` | `character varying(50)` | NO | `-` | Operativo | `-` | Atributo `modulo_sistema` perteneciente a la entidad `seguridad.permisos`. |
| 04 | `accion` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `-` | Atributo `accion` perteneciente a la entidad `seguridad.permisos`. |
| 05 | `descripcion` | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `seguridad.permisos`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_seguridad_permisos] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_seguridad_permisos_clave] UNIQUE ([clave_permiso])`

---

### FICHA 003: `seguridad.roles_permisos`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Intermedia $N:M$
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Matriz RBAC de asignación de privilegios a roles.
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_rol` | `BIGINT` | `bigint` | NO | `FK → seguridad.roles(ID) / UQ` | Operativo | `UQ compuesta (id_rol, id_permiso); REF: seguridad.roles(ID)` | Llave foránea que referencia la entidad `seguridad.roles` manteniendo integridad referencial. |
| 03 | `ID_permiso` | `BIGINT` | `bigint` | NO | `FK → seguridad.permisos(ID) / UQ` | Operativo | `UQ compuesta (id_rol, id_permiso); REF: seguridad.permisos(ID)` | Llave foránea que referencia la entidad `seguridad.permisos` manteniendo integridad referencial. |
| 04 | `permitir` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Atributo `permitir` perteneciente a la entidad `seguridad.roles_permisos`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_seguridad_roles_permisos] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_seguridad_roles_permisos] UNIQUE ([ID_rol], [ID_permiso])`

---

### FICHA 004: `seguridad.usuarios`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Cuentas de usuario con hash seguro (bcrypt/Argon2id), salt y MFA.
- **Columnas:** `21` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 uuid_usuario</span> | `UNIQUEIDENTIFIER` | `uuid` | NO | `UQ` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT newid; UNIQUE` | Atributo `uuid_usuario` perteneciente a la entidad `seguridad.usuarios`. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 email</span> | `NVARCHAR(150)` | `character varying(150)` | NO | `UQ` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `UNIQUE` | Correo electrónico personal utilizado para autenticación, avisos y recuperación. |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 password_hash</span> | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Resumen criptográfico irreversible de la contraseña (Argon2id / PBKDF2-SHA512). |
| 05 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 password_salt</span> | `NVARCHAR(128)` | `character varying(128)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Valor aleatorio único (salt) combinado con la contraseña antes del hashing. |
| 06 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 telefono_movil</span> | `NVARCHAR(20)` | `character varying(20)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Número telefónico móvil personal para contacto, alertas SMS o 2FA. |
| 07 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 email_verificado</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT 0` | Atributo `email_verificado` perteneciente a la entidad `seguridad.usuarios`. |
| 08 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 cuenta_bloqueada</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT 0` | Indicador booleano que determina si cuenta bloqueada. |
| 09 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 fecha_bloqueo</span> | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Marca temporal correspondiente a bloqueo. |
| 10 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 intentos_fallidos_consecutivos</span> | `INT` | `integer` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT 0` | Atributo `intentos_fallidos_consecutivos` perteneciente a la entidad `seguridad.usuarios`. |
| 11 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 mfa_habilitado</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT 0` | Indica si el usuario activó verificación en dos pasos (MFA). |
| 12 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 mfa_secreto</span> | `NVARCHAR(128)` | `character varying(128)` | SÍ | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Semilla secreta TOTP cifrada para autenticación multifactor (2FA). |
| 13 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ultimo_login_exitoso</span> | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `ultimo_login_exitoso` perteneciente a la entidad `seguridad.usuarios`. |
| 14 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ultimo_cambio_password</span> | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT sysdatetime` | Atributo `ultimo_cambio_password` perteneciente a la entidad `seguridad.usuarios`. |
| 15 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 16 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 17 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 18 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 19 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 20 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 21 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_seguridad_usuarios] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_seguridad_usuarios_email] UNIQUE ([email])`
- `CONSTRAINT [UQ_seguridad_usuarios_uuid] UNIQUE ([uuid_usuario])`

---

### FICHA 005: `seguridad.usuarios_roles`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Intermedia $N:M$
- **Clasificación LFPDPPP:** Sin Datos Personales — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Asignación de roles a usuarios con historial de vigencia.
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_usuario</span> | `BIGINT` | `bigint` | NO | `FK → seguridad.usuarios(ID) / UQ` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `UQ compuesta (id_usuario, id_rol); REF: seguridad.usuarios(ID)` | Llave foránea que referencia la entidad `seguridad.usuarios` manteniendo integridad referencial. |
| 03 | `ID_rol` | `BIGINT` | `bigint` | NO | `FK → seguridad.roles(ID) / UQ` | Operativo | `UQ compuesta (id_usuario, id_rol); REF: seguridad.roles(ID)` | Llave foránea que referencia la entidad `seguridad.roles` manteniendo integridad referencial. |
| 04 | `fecha_asignacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a asignacion. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_seguridad_usuarios_roles] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_seguridad_usuarios_roles] UNIQUE ([ID_usuario], [ID_rol])`

---

### FICHA 006: `seguridad.sesiones_activas`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Control y revocación de tokens de sesión concurrentes e IP.
- **Columnas:** `17` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_usuario</span> | `BIGINT` | `bigint` | NO | `FK → seguridad.usuarios(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: seguridad.usuarios(ID)` | Llave foránea que referencia la entidad `seguridad.usuarios` manteniendo integridad referencial. |
| 03 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 token_sesion_hash</span> | `NVARCHAR(128)` | `character varying(128)` | NO | `UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UNIQUE` | Atributo `token_sesion_hash` perteneciente a la entidad `seguridad.sesiones_activas`. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 direccion_ip</span> | `NVARCHAR(45)` | `character varying(45)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Dirección IPv4/IPv6 de origen capturada durante la sesión o evento de seguridad. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 user_agent</span> | `NVARCHAR(350)` | `character varying(350)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Cadena identificadora de navegador, dispositivo y sistema operativo del usuario. |
| 06 | `fecha_inicio` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a inicio. |
| 07 | `fecha_expiracion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a expiracion. |
| 08 | `revocada` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `revocada` perteneciente a la entidad `seguridad.sesiones_activas`. |
| 09 | `fecha_revocacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Marca temporal correspondiente a revocacion. |
| 10 | `motivo_revocacion` | `NVARCHAR(100)` | `character varying(100)` | SÍ | `-` | Operativo | `-` | Atributo `motivo_revocacion` perteneciente a la entidad `seguridad.sesiones_activas`. |
| 11 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 12 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 13 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 14 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 15 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 16 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 17 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_seguridad_sesiones_activas] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_seguridad_sa_token] UNIQUE ([token_sesion_hash])`

---

### FICHA 007: `seguridad.historial_passwords`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Confidencial — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Almacenamiento seguro de hashes previos para evitar reutilización.
- **Columnas:** `12` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_usuario</span> | `BIGINT` | `bigint` | NO | `FK → seguridad.usuarios(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: seguridad.usuarios(ID)` | Llave foránea que referencia la entidad `seguridad.usuarios` manteniendo integridad referencial. |
| 03 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 password_hash</span> | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Resumen criptográfico irreversible de la contraseña (Argon2id / PBKDF2-SHA512). |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 password_salt</span> | `NVARCHAR(128)` | `character varying(128)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Valor aleatorio único (salt) combinado con la contraseña antes del hashing. |
| 05 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 algoritmo_hashing</span> | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT N'Argon2id'` | Atributo `algoritmo_hashing` perteneciente a la entidad `seguridad.historial_passwords`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_seguridad_historial_passwords] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 008: `seguridad.intentos_login`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Bitácora Forense
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Auditoría de accesos fallidos y defensa contra ataques de fuerza bruta.
- **Columnas:** `15` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 email_ingresado</span> | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `email_ingresado` perteneciente a la entidad `seguridad.intentos_login`. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_usuario</span> | `BIGINT` | `bigint` | SÍ | `FK → seguridad.usuarios(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: seguridad.usuarios(ID)` | Llave foránea que referencia la entidad `seguridad.usuarios` manteniendo integridad referencial. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 direccion_ip</span> | `NVARCHAR(45)` | `character varying(45)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Dirección IPv4/IPv6 de origen capturada durante la sesión o evento de seguridad. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 pais_origen_ip</span> | `NVARCHAR(60)` | `character varying(60)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `pais_origen_ip` perteneciente a la entidad `seguridad.intentos_login`. |
| 06 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 user_agent</span> | `NVARCHAR(350)` | `character varying(350)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Cadena identificadora de navegador, dispositivo y sistema operativo del usuario. |
| 07 | `resultado` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [resultado]=N'MFA_FALLIDO' OR [resultado]=N'CUENTA_BLOQUEADA' OR [resultado]=N'USUARIO_INEXISTENTE' OR [resultado]=N'PASSWORD_INVALIDO' OR [resultado]=N'EXITOSO'; [resultado]=N'MFA_FALLIDO' OR [resultado]=N'CUENTA_BLOQUEADA' OR [resultado]=N'USUARIO_INEXISTENTE' OR [resultado]=N'PASSWORD_INVALIDO' OR [resultado]=N'EXITOSO'; [resultado]=N'MFA_FALLIDO' OR [resultado]=N'CUENTA_BLOQUEADA' OR [resultado]=N'USUARIO_INEXISTENTE' OR [resultado]=N'PASSWORD_INVALIDO' OR [resultado]=N'EXITOSO'; [resultado]=N'MFA_FALLIDO' OR [resultado]=N'CUENTA_BLOQUEADA' OR [resultado]=N'USUARIO_INEXISTENTE' OR [resultado]=N'PASSWORD_INVALIDO' OR [resultado]=N'EXITOSO'; [resultado]=N'MFA_FALLIDO' OR [resultado]=N'CUENTA_BLOQUEADA' OR [resultado]=N'USUARIO_INEXISTENTE' OR [resultado]=N'PASSWORD_INVALIDO' OR [resultado]=N'EXITOSO'` | Atributo `resultado` perteneciente a la entidad `seguridad.intentos_login`. |
| 08 | `mensaje_detalle` | `NVARCHAR(200)` | `character varying(200)` | SÍ | `-` | Operativo | `-` | Atributo `mensaje_detalle` perteneciente a la entidad `seguridad.intentos_login`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_seguridad_intentos_login] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_seguridad_il_res] CHECK ([resultado]=N'MFA_FALLIDO' OR [resultado]=N'CUENTA_BLOQUEADA' OR [resultado]=N'USUARIO_INEXISTENTE' OR [resultado]=N'PASSWORD_INVALIDO' OR [resultado]=N'EXITOSO')`

---

### FICHA 009: `seguridad.tokens_recuperacion`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Confidencial — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Tokens criptográficos para restablecimiento de clave o validación de correo.
- **Columnas:** `14` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_usuario</span> | `BIGINT` | `bigint` | NO | `FK → seguridad.usuarios(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: seguridad.usuarios(ID)` | Llave foránea que referencia la entidad `seguridad.usuarios` manteniendo integridad referencial. |
| 03 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 token_hash</span> | `NVARCHAR(128)` | `character varying(128)` | NO | `UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UNIQUE` | Atributo `token_hash` perteneciente a la entidad `seguridad.tokens_recuperacion`. |
| 04 | `tipo_token` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `CHECK: [tipo_token]=N'MFA_BACKUP' OR [tipo_token]=N'VERIFICAR_EMAIL' OR [tipo_token]=N'RESET_PASSWORD'; [tipo_token]=N'MFA_BACKUP' OR [tipo_token]=N'VERIFICAR_EMAIL' OR [tipo_token]=N'RESET_PASSWORD'; [tipo_token]=N'MFA_BACKUP' OR [tipo_token]=N'VERIFICAR_EMAIL' OR [tipo_token]=N'RESET_PASSWORD'` | Atributo `tipo_token` perteneciente a la entidad `seguridad.tokens_recuperacion`. |
| 05 | `fecha_expiracion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a expiracion. |
| 06 | `utilizado` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `utilizado` perteneciente a la entidad `seguridad.tokens_recuperacion`. |
| 07 | `fecha_utilizacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Marca temporal correspondiente a utilizacion. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_seguridad_tokens_recuperacion] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_seguridad_tr_token] UNIQUE ([token_hash])`
- `CONSTRAINT [CK_seguridad_tr_tipo] CHECK ([tipo_token]=N'MFA_BACKUP' OR [tipo_token]=N'VERIFICAR_EMAIL' OR [tipo_token]=N'RESET_PASSWORD')`

---

### FICHA 010: `seguridad.dispositivos_confianza`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Fingerprint de navegadores/equipos autorizados para inicio de sesión.
- **Columnas:** `15` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_usuario</span> | `BIGINT` | `bigint` | NO | `FK → seguridad.usuarios(ID) / UQ` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `UQ compuesta (id_usuario, fingerprint_dispositivo); REF: seguridad.usuarios(ID)` | Llave foránea que referencia la entidad `seguridad.usuarios` manteniendo integridad referencial. |
| 03 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 fingerprint_dispositivo</span> | `NVARCHAR(128)` | `character varying(128)` | NO | `UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UQ compuesta (id_usuario, fingerprint_dispositivo)` | Atributo `fingerprint_dispositivo` perteneciente a la entidad `seguridad.dispositivos_confianza`. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 nombre_dispositivo</span> | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `nombre_dispositivo` perteneciente a la entidad `seguridad.dispositivos_confianza`. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 sistema_operativo</span> | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `sistema_operativo` perteneciente a la entidad `seguridad.dispositivos_confianza`. |
| 06 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 navegador</span> | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `navegador` perteneciente a la entidad `seguridad.dispositivos_confianza`. |
| 07 | `es_confiable` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Indicador booleano que determina si es confiable. |
| 08 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ultimo_acceso</span> | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT sysdatetime` | Atributo `ultimo_acceso` perteneciente a la entidad `seguridad.dispositivos_confianza`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_seguridad_dispositivos_confianza] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_seguridad_dc_fingerprint] UNIQUE ([ID_usuario], [fingerprint_dispositivo])`

---

### FICHA 011: `clientes.tipos_piel`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Catálogo (3)
- **Clasificación LFPDPPP:** Sin Datos Personales — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span>
- **Propósito Funcional:** Clasificación dermatológica (Grasa, Seca, Mixta, Sensible, Madura).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 codigo_piel</span> | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UNIQUE` | Código identificador único de negocio para piel. |
| 03 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 nombre</span> | `NVARCHAR(50)` | `character varying(50)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `nombre` perteneciente a la entidad `clientes.tipos_piel`. |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 descripcion_clinica</span> | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `descripcion_clinica` perteneciente a la entidad `clientes.tipos_piel`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_tipos_piel] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_clientes_tp_codigo] UNIQUE ([codigo_piel])`

---

### FICHA 012: `clientes.condiciones_dermatologicas`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Catálogo (4)
- **Clasificación LFPDPPP:** Sin Datos Personales — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span>
- **Propósito Funcional:** Afecciones cutáneas (Acné, Rosácea, Dermatitis, Melasma, etc.).
- **Columnas:** `12` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 codigo_condicion</span> | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UNIQUE` | Código identificador único de negocio para condicion. |
| 03 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 nombre_condicion</span> | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `nombre_condicion` perteneciente a la entidad `clientes.condiciones_dermatologicas`. |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 descripcion_patologica</span> | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `descripcion_patologica` perteneciente a la entidad `clientes.condiciones_dermatologicas`. |
| 05 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 nivel_severidad_tipica</span> | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `CHECK: [nivel_severidad_tipica]=N'SEVERA' OR [nivel_severidad_tipica]=N'MODERADA' OR [nivel_severidad_tipica]=N'LEVE'; [nivel_severidad_tipica]=N'SEVERA' OR [nivel_severidad_tipica]=N'MODERADA' OR [nivel_severidad_tipica]=N'LEVE'; [nivel_severidad_tipica]=N'SEVERA' OR [nivel_severidad_tipica]=N'MODERADA' OR [nivel_severidad_tipica]=N'LEVE'` | Atributo `nivel_severidad_tipica` perteneciente a la entidad `clientes.condiciones_dermatologicas`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_condiciones_dermatologicas] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_clientes_cd_codigo] UNIQUE ([codigo_condicion])`
- `CONSTRAINT [CK_clientes_cd_sev] CHECK ([nivel_severidad_tipica]=N'SEVERA' OR [nivel_severidad_tipica]=N'MODERADA' OR [nivel_severidad_tipica]=N'LEVE')`

---

### FICHA 013: `clientes.clientes`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Información de perfil de clientes, aceptación de términos y RFC/CURP.
- **Columnas:** `19` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_usuario</span> | `BIGINT` | `bigint` | NO | `FK → seguridad.usuarios(ID) / UQ` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `UNIQUE; REF: seguridad.usuarios(ID)` | Llave foránea que referencia la entidad `seguridad.usuarios` manteniendo integridad referencial. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 nombres</span> | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Nombre(s) propios reales de la persona física o paciente. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 primer_apellido</span> | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Apellido paterno o primer apellido legal de la persona. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 segundo_apellido</span> | `NVARCHAR(60)` | `character varying(60)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Apellido materno o segundo apellido legal (opcional). |
| 06 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 fecha_nacimiento</span> | `DATE` | `date` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Fecha de nacimiento del cliente para validación de mayoría de edad y perfil clínico. |
| 07 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 genero</span> | `NVARCHAR(20)` | `character varying(20)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `CHECK: [genero]=N'PREFIERO_NO_DECIR' OR [genero]=N'NO_BINARIO' OR [genero]=N'MASCULINO' OR [genero]=N'FEMENINO'; [genero]=N'PREFIERO_NO_DECIR' OR [genero]=N'NO_BINARIO' OR [genero]=N'MASCULINO' OR [genero]=N'FEMENINO'; [genero]=N'PREFIERO_NO_DECIR' OR [genero]=N'NO_BINARIO' OR [genero]=N'MASCULINO' OR [genero]=N'FEMENINO'; [genero]=N'PREFIERO_NO_DECIR' OR [genero]=N'NO_BINARIO' OR [genero]=N'MASCULINO' OR [genero]=N'FEMENINO'` | Género declarado por el cliente para personalización dermatológica. |
| 08 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 curp</span> | `NVARCHAR(18)` | `character varying(18)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Clave Única de Registro de Población (identificador oficial privado en México). |
| 09 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 rfc</span> | `NVARCHAR(13)` | `character varying(13)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Registro Federal de Contribuyentes asociado al titular. |
| 10 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 telefono_fijo</span> | `NVARCHAR(20)` | `character varying(20)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Número telefónico fijo personal registrado por el cliente. |
| 11 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 acepta_terminos</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT 1` | Indicador booleano que determina si acepta terminos. |
| 12 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 fecha_aceptacion_terminos</span> | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT sysdatetime` | Marca temporal correspondiente a aceptacion terminos. |
| 13 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 14 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 15 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 16 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 17 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 18 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 19 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_clientes] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_clientes_cli_usuario] UNIQUE ([ID_usuario])`
- `CONSTRAINT [CK_clientes_cli_gen] CHECK ([genero]=N'PREFIERO_NO_DECIR' OR [genero]=N'NO_BINARIO' OR [genero]=N'MASCULINO' OR [genero]=N'FEMENINO')`

---

### FICHA 014: `clientes.direcciones`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Domicilios de entrega y facturación con geolocalización postal.
- **Columnas:** `21` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 alias_direccion</span> | `NVARCHAR(50)` | `character varying(50)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `alias_direccion` perteneciente a la entidad `clientes.direcciones`. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 calle</span> | `NVARCHAR(120)` | `character varying(120)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `calle` perteneciente a la entidad `clientes.direcciones`. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 numero_exterior</span> | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `numero_exterior` perteneciente a la entidad `clientes.direcciones`. |
| 06 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 numero_interior</span> | `NVARCHAR(20)` | `character varying(20)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `numero_interior` perteneciente a la entidad `clientes.direcciones`. |
| 07 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 colonia</span> | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `colonia` perteneciente a la entidad `clientes.direcciones`. |
| 08 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 codigo_postal</span> | `NVARCHAR(10)` | `character varying(10)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Código identificador único de negocio para postal. |
| 09 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 municipio_alcaldia</span> | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `municipio_alcaldia` perteneciente a la entidad `clientes.direcciones`. |
| 10 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 estado</span> | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `estado` perteneciente a la entidad `clientes.direcciones`. |
| 11 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 pais</span> | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT N'México'` | Atributo `pais` perteneciente a la entidad `clientes.direcciones`. |
| 12 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 referencias</span> | `NVARCHAR(255)` | `character varying(255)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `referencias` perteneciente a la entidad `clientes.direcciones`. |
| 13 | `es_predeterminada_envio` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es predeterminada envio. |
| 14 | `es_predeterminada_facturacion` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es predeterminada facturacion. |
| 15 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 16 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 17 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 18 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 19 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 20 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 21 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_direcciones] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 015: `clientes.perfil_cutaneo`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal Sensible — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Datos de salud cutánea, sensibilidad solar, oleosidad y poros.
- **Columnas:** `18` | **Restricciones:** `4`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID) / UQ` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `UNIQUE; REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 03 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 ID_tipo_piel</span> | `BIGINT` | `bigint` | NO | `FK → clientes.tipos_piel(ID)` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `REF: clientes.tipos_piel(ID)` | Llave foránea que referencia la entidad `clientes.tipos_piel` manteniendo integridad referencial. |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 sensibilidad_solar</span> | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `CHECK: [sensibilidad_solar]=N'EXTREMA' OR [sensibilidad_solar]=N'ALTA' OR [sensibilidad_solar]=N'MODERADA' OR [sensibilidad_solar]=N'MUY_BAJA'; [sensibilidad_solar]=N'EXTREMA' OR [sensibilidad_solar]=N'ALTA' OR [sensibilidad_solar]=N'MODERADA' OR [sensibilidad_solar]=N'MUY_BAJA'; [sensibilidad_solar]=N'EXTREMA' OR [sensibilidad_solar]=N'ALTA' OR [sensibilidad_solar]=N'MODERADA' OR [sensibilidad_solar]=N'MUY_BAJA'; [sensibilidad_solar]=N'EXTREMA' OR [sensibilidad_solar]=N'ALTA' OR [sensibilidad_solar]=N'MODERADA' OR [sensibilidad_solar]=N'MUY_BAJA'` | Nivel clínico de fotosensibilidad cutánea ante radiación UV declarado por el cliente. |
| 05 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 nivel_oleosidad</span> | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `CHECK: [nivel_oleosidad]=N'GRASA_TOTAL' OR [nivel_oleosidad]=N'ZONA_T' OR [nivel_oleosidad]=N'EQUILIBRADA' OR [nivel_oleosidad]=N'SECA'; [nivel_oleosidad]=N'GRASA_TOTAL' OR [nivel_oleosidad]=N'ZONA_T' OR [nivel_oleosidad]=N'EQUILIBRADA' OR [nivel_oleosidad]=N'SECA'; [nivel_oleosidad]=N'GRASA_TOTAL' OR [nivel_oleosidad]=N'ZONA_T' OR [nivel_oleosidad]=N'EQUILIBRADA' OR [nivel_oleosidad]=N'SECA'; [nivel_oleosidad]=N'GRASA_TOTAL' OR [nivel_oleosidad]=N'ZONA_T' OR [nivel_oleosidad]=N'EQUILIBRADA' OR [nivel_oleosidad]=N'SECA'` | Grado de producción sebácea cutánea declarado en el perfil dermatológico. |
| 06 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 poros_dilatados</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT 0` | Indicador de presencia de poros dilatados en el rostro. |
| 07 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 propension_acne</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT 0` | Indicador clínico de tendencia acneica declarada. |
| 08 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 manchas_hiperpigmentacion</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT 0` | Indicador clínico de melasma o hiperpigmentación cutánea. |
| 09 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 lineas_expresion</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT 0` | Indicador de signos de envejecimiento o líneas de expresión. |
| 10 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 consentimiento_datos_sensibles</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT 1` | Atributo `consentimiento_datos_sensibles` perteneciente a la entidad `clientes.perfil_cutaneo`. |
| 11 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 fecha_declaracion</span> | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT sysdatetime` | Marca temporal correspondiente a declaracion. |
| 12 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 13 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 14 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 15 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 16 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 17 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 18 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_perfil_cutaneo] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_clientes_pc_cliente] UNIQUE ([ID_cliente])`
- `CONSTRAINT [CK_clientes_pc_oleo] CHECK ([nivel_oleosidad]=N'GRASA_TOTAL' OR [nivel_oleosidad]=N'ZONA_T' OR [nivel_oleosidad]=N'EQUILIBRADA' OR [nivel_oleosidad]=N'SECA')`
- `CONSTRAINT [CK_clientes_pc_solar] CHECK ([sensibilidad_solar]=N'EXTREMA' OR [sensibilidad_solar]=N'ALTA' OR [sensibilidad_solar]=N'MODERADA' OR [sensibilidad_solar]=N'MUY_BAJA')`

---

### FICHA 016: `clientes.cliente_condiciones`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Intermedia $N:M$
- **Clasificación LFPDPPP:** Dato Personal Sensible — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Diagnósticos dermatológicos padecidos por el cliente.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID) / UQ` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `UQ compuesta (id_cliente, id_condicion_dermatologica); REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 03 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 ID_condicion_dermatologica</span> | `BIGINT` | `bigint` | NO | `FK → clientes.condiciones_dermatologicas(ID) / UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UQ compuesta (id_cliente, id_condicion_dermatologica); REF: clientes.condiciones_dermatologicas(ID)` | Llave foránea que referencia la entidad `clientes.condiciones_dermatologicas` manteniendo integridad referencial. |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 diagnosticada_por_medico</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT 0` | Indica si la patología cutánea cuenta con diagnóstico emitido por dermatólogo. |
| 05 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 notas_paciente</span> | `NVARCHAR(255)` | `character varying(255)` | SÍ | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Observaciones clínicas o antecedentes reportados directamente por el paciente. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_cliente_condiciones] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_clientes_cc_cliente_condicion] UNIQUE ([ID_cliente], [ID_condicion_dermatologica])`

---

### FICHA 017: `clientes.cuestionarios_diagnostico`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Cuestionarios clínicos interactivos de evaluación de la piel.
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_cuestionario` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para cuestionario. |
| 03 | `titulo` | `NVARCHAR(120)` | `character varying(120)` | NO | `-` | Operativo | `-` | Atributo `titulo` perteneciente a la entidad `clientes.cuestionarios_diagnostico`. |
| 04 | `descripcion` | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `clientes.cuestionarios_diagnostico`. |
| 05 | `version_clinica` | `NVARCHAR(10)` | `character varying(10)` | NO | `-` | Operativo | `-` | Atributo `version_clinica` perteneciente a la entidad `clientes.cuestionarios_diagnostico`. |
| 06 | `vigente_desde` | `DATE` | `date` | NO | `-` | Operativo | `-` | Atributo `vigente_desde` perteneciente a la entidad `clientes.cuestionarios_diagnostico`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_cuestionarios_diagnostico] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_clientes_cdiag_codigo] UNIQUE ([codigo_cuestionario])`

---

### FICHA 018: `clientes.preguntas_diagnostico`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Reactivos y preguntas de test de piel/maquillaje.
- **Columnas:** `12` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_cuestionario` | `BIGINT` | `bigint` | NO | `FK → clientes.cuestionarios_diagnostico(ID) / UQ` | Operativo | `UQ compuesta (id_cuestionario, numero_orden); REF: clientes.cuestionarios_diagnostico(ID)` | Llave foránea que referencia la entidad `clientes.cuestionarios_diagnostico` manteniendo integridad referencial. |
| 03 | `numero_orden` | `INT` | `integer` | NO | `UQ` | Operativo | `UQ compuesta (id_cuestionario, numero_orden)` | Atributo `numero_orden` perteneciente a la entidad `clientes.preguntas_diagnostico`. |
| 04 | `enunciado_pregunta` | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | Operativo | `-` | Atributo `enunciado_pregunta` perteneciente a la entidad `clientes.preguntas_diagnostico`. |
| 05 | `tipo_respuesta` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `CHECK: [tipo_respuesta]=N'ESCALA_NUMERICA' OR [tipo_respuesta]=N'OPCION_MULTIPLE' OR [tipo_respuesta]=N'OPCION_UNICA'; [tipo_respuesta]=N'ESCALA_NUMERICA' OR [tipo_respuesta]=N'OPCION_MULTIPLE' OR [tipo_respuesta]=N'OPCION_UNICA'; [tipo_respuesta]=N'ESCALA_NUMERICA' OR [tipo_respuesta]=N'OPCION_MULTIPLE' OR [tipo_respuesta]=N'OPCION_UNICA'` | Atributo `tipo_respuesta` perteneciente a la entidad `clientes.preguntas_diagnostico`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_preguntas_diagnostico] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_clientes_pd_orden] UNIQUE ([ID_cuestionario], [numero_orden])`
- `CONSTRAINT [CK_clientes_pd_tr] CHECK ([tipo_respuesta]=N'ESCALA_NUMERICA' OR [tipo_respuesta]=N'OPCION_MULTIPLE' OR [tipo_respuesta]=N'OPCION_UNICA')`

---

### FICHA 019: `clientes.opciones_pregunta`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Opciones de respuesta con puntaje dermatológico asociado.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_pregunta` | `BIGINT` | `bigint` | NO | `FK → clientes.preguntas_diagnostico(ID) / UQ` | Operativo | `UQ compuesta (id_pregunta, clave_opcion); REF: clientes.preguntas_diagnostico(ID)` | Llave foránea que referencia la entidad `clientes.preguntas_diagnostico` manteniendo integridad referencial. |
| 03 | `clave_opcion` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UQ compuesta (id_pregunta, clave_opcion)` | Atributo `clave_opcion` perteneciente a la entidad `clientes.opciones_pregunta`. |
| 04 | `texto_opcion` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `texto_opcion` perteneciente a la entidad `clientes.opciones_pregunta`. |
| 05 | `peso_clinico_puntos` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `peso_clinico_puntos` perteneciente a la entidad `clientes.opciones_pregunta`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_opciones_pregunta] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_clientes_op_pregunta_clave] UNIQUE ([ID_pregunta], [clave_opcion])`

---

### FICHA 020: `clientes.evaluaciones_diagnostico`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal Sensible — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Test resueltos por clientes con diagnóstico y sugerencia cosmética.
- **Columnas:** `14` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 03 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 ID_cuestionario</span> | `BIGINT` | `bigint` | NO | `FK → clientes.cuestionarios_diagnostico(ID)` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `REF: clientes.cuestionarios_diagnostico(ID)` | Llave foránea que referencia la entidad `clientes.cuestionarios_diagnostico` manteniendo integridad referencial. |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 fecha_realizacion</span> | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT sysdatetime` | Marca temporal correspondiente a realizacion. |
| 05 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 puntaje_total</span> | `INT` | `integer` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `puntaje_total` perteneciente a la entidad `clientes.evaluaciones_diagnostico`. |
| 06 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 diagnostico_sugerido</span> | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `diagnostico_sugerido` perteneciente a la entidad `clientes.evaluaciones_diagnostico`. |
| 07 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 observaciones_dermoconsultor</span> | `NVARCHAR(500)` | `character varying(500)` | SÍ | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `observaciones_dermoconsultor` perteneciente a la entidad `clientes.evaluaciones_diagnostico`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_evaluaciones_diagnostico] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 021: `clientes.respuestas_evaluacion`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal Sensible — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span>
- **Propósito Funcional:** Detalle de respuestas seleccionadas en cada evaluación.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 ID_evaluacion</span> | `BIGINT` | `bigint` | NO | `FK → clientes.evaluaciones_diagnostico(ID) / UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UQ compuesta (id_evaluacion, id_pregunta, id_opcion_seleccionada); REF: clientes.evaluaciones_diagnostico(ID)` | Llave foránea que referencia la entidad `clientes.evaluaciones_diagnostico` manteniendo integridad referencial. |
| 03 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 ID_pregunta</span> | `BIGINT` | `bigint` | NO | `FK → clientes.preguntas_diagnostico(ID) / UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UQ compuesta (id_evaluacion, id_pregunta, id_opcion_seleccionada); REF: clientes.preguntas_diagnostico(ID)` | Llave foránea que referencia la entidad `clientes.preguntas_diagnostico` manteniendo integridad referencial. |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 ID_opcion_seleccionada</span> | `BIGINT` | `bigint` | NO | `FK → clientes.opciones_pregunta(ID) / UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UQ compuesta (id_evaluacion, id_pregunta, id_opcion_seleccionada); REF: clientes.opciones_pregunta(ID)` | Llave foránea que referencia la entidad `clientes.opciones_pregunta` manteniendo integridad referencial. |
| 05 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 valor_texto_adicional</span> | `NVARCHAR(255)` | `character varying(255)` | SÍ | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `valor_texto_adicional` perteneciente a la entidad `clientes.respuestas_evaluacion`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_respuestas_evaluacion] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_clientes_re_eval_preg] UNIQUE ([ID_evaluacion], [ID_pregunta], [ID_opcion_seleccionada])`

---

### FICHA 022: `clientes.consentimientos_privacidad`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Evidencia Legal — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Registro formal de consentimiento expreso para datos de salud (LFPDPPP).
- **Columnas:** `16` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 03 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 version_aviso_privacidad</span> | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `version_aviso_privacidad` perteneciente a la entidad `clientes.consentimientos_privacidad`. |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 acepta_finalidades_primarias</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT 1` | Indicador booleano que determina si acepta finalidades primarias. |
| 05 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 acepta_finalidades_secundarias_marketing</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT 0` | Indicador booleano que determina si acepta finalidades secundarias marketing. |
| 06 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 acepta_tratamiento_datos_salud_sensibles</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT 1` | Indicador booleano que determina si acepta tratamiento datos salud sensibles. |
| 07 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 direccion_ip_firma</span> | `NVARCHAR(45)` | `character varying(45)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `direccion_ip_firma` perteneciente a la entidad `clientes.consentimientos_privacidad`. |
| 08 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 medio_consentimiento</span> | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `CHECK: [medio_consentimiento]=N'EN_SUCURSAL' OR [medio_consentimiento]=N'FIRMA_ELECTRONICA' OR [medio_consentimiento]=N'CHECKBOX_DIGITAL'; [medio_consentimiento]=N'EN_SUCURSAL' OR [medio_consentimiento]=N'FIRMA_ELECTRONICA' OR [medio_consentimiento]=N'CHECKBOX_DIGITAL'; [medio_consentimiento]=N'EN_SUCURSAL' OR [medio_consentimiento]=N'FIRMA_ELECTRONICA' OR [medio_consentimiento]=N'CHECKBOX_DIGITAL'` | Atributo `medio_consentimiento` perteneciente a la entidad `clientes.consentimientos_privacidad`. |
| 09 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 fecha_consentimiento</span> | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT sysdatetime` | Marca temporal correspondiente a consentimiento. |
| 10 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 11 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 12 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 13 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 14 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 15 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 16 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_consentimientos_privacidad] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_clientes_cp_medio] CHECK ([medio_consentimiento]=N'EN_SUCURSAL' OR [medio_consentimiento]=N'FIRMA_ELECTRONICA' OR [medio_consentimiento]=N'CHECKBOX_DIGITAL')`

---

### FICHA 023: `clientes.solicitudes_arco`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Evidencia Legal — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Trámites formales de Derechos ARCO (Acceso, Rectificación, Cancelación).
- **Columnas:** `16` | **Restricciones:** `4`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 folio_solicitud</span> | `NVARCHAR(35)` | `character varying(35)` | NO | `UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UNIQUE` | Folio documental único asignado para trazabilidad de solicitud. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 tipo_derecho</span> | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `CHECK: [tipo_derecho]=N'OPOSICION' OR [tipo_derecho]=N'CANCELACION' OR [tipo_derecho]=N'RECTIFICACION' OR [tipo_derecho]=N'ACCESO'; [tipo_derecho]=N'OPOSICION' OR [tipo_derecho]=N'CANCELACION' OR [tipo_derecho]=N'RECTIFICACION' OR [tipo_derecho]=N'ACCESO'; [tipo_derecho]=N'OPOSICION' OR [tipo_derecho]=N'CANCELACION' OR [tipo_derecho]=N'RECTIFICACION' OR [tipo_derecho]=N'ACCESO'; [tipo_derecho]=N'OPOSICION' OR [tipo_derecho]=N'CANCELACION' OR [tipo_derecho]=N'RECTIFICACION' OR [tipo_derecho]=N'ACCESO'` | Atributo `tipo_derecho` perteneciente a la entidad `clientes.solicitudes_arco`. |
| 05 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 motivo_solicitud</span> | `NVARCHAR(500)` | `character varying(500)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `motivo_solicitud` perteneciente a la entidad `clientes.solicitudes_arco`. |
| 06 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 estado_tramite</span> | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `CHECK: [estado_tramite]=N'CONCLUIDA' OR [estado_tramite]=N'IMPROCEDENTE' OR [estado_tramite]=N'PROCEDENTE' OR [estado_tramite]=N'DOCUMENTACION_REQUERIDA' OR [estado_tramite]=N'EN_REVISION' OR [estado_tramite]=N'RECIBIDA'; [estado_tramite]=N'CONCLUIDA' OR [estado_tramite]=N'IMPROCEDENTE' OR [estado_tramite]=N'PROCEDENTE' OR [estado_tramite]=N'DOCUMENTACION_REQUERIDA' OR [estado_tramite]=N'EN_REVISION' OR [estado_tramite]=N'RECIBIDA'; [estado_tramite]=N'CONCLUIDA' OR [estado_tramite]=N'IMPROCEDENTE' OR [estado_tramite]=N'PROCEDENTE' OR [estado_tramite]=N'DOCUMENTACION_REQUERIDA' OR [estado_tramite]=N'EN_REVISION' OR [estado_tramite]=N'RECIBIDA'; [estado_tramite]=N'CONCLUIDA' OR [estado_tramite]=N'IMPROCEDENTE' OR [estado_tramite]=N'PROCEDENTE' OR [estado_tramite]=N'DOCUMENTACION_REQUERIDA' OR [estado_tramite]=N'EN_REVISION' OR [estado_tramite]=N'RECIBIDA'; [estado_tramite]=N'CONCLUIDA' OR [estado_tramite]=N'IMPROCEDENTE' OR [estado_tramite]=N'PROCEDENTE' OR [estado_tramite]=N'DOCUMENTACION_REQUERIDA' OR [estado_tramite]=N'EN_REVISION' OR [estado_tramite]=N'RECIBIDA'; [estado_tramite]=N'CONCLUIDA' OR [estado_tramite]=N'IMPROCEDENTE' OR [estado_tramite]=N'PROCEDENTE' OR [estado_tramite]=N'DOCUMENTACION_REQUERIDA' OR [estado_tramite]=N'EN_REVISION' OR [estado_tramite]=N'RECIBIDA'` | Atributo `estado_tramite` perteneciente a la entidad `clientes.solicitudes_arco`. |
| 07 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 fecha_limite_respuesta</span> | `DATE` | `date` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Marca temporal correspondiente a limite respuesta. |
| 08 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 resolucion_juridica</span> | `NVARCHAR(1000)` | `character varying(1000)` | SÍ | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `resolucion_juridica` perteneciente a la entidad `clientes.solicitudes_arco`. |
| 09 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 fecha_resolucion</span> | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Marca temporal correspondiente a resolucion. |
| 10 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 11 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 12 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 13 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 14 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 15 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 16 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_solicitudes_arco] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_clientes_arco_folio] UNIQUE ([folio_solicitud])`
- `CONSTRAINT [CK_clientes_arco_est] CHECK ([estado_tramite]=N'CONCLUIDA' OR [estado_tramite]=N'IMPROCEDENTE' OR [estado_tramite]=N'PROCEDENTE' OR [estado_tramite]=N'DOCUMENTACION_REQUERIDA' OR [estado_tramite]=N'EN_REVISION' OR [estado_tramite]=N'RECIBIDA')`
- `CONSTRAINT [CK_clientes_arco_tipo] CHECK ([tipo_derecho]=N'OPOSICION' OR [tipo_derecho]=N'CANCELACION' OR [tipo_derecho]=N'RECTIFICACION' OR [tipo_derecho]=N'ACCESO')`

---

### FICHA 024: `clientes.preferencias_comunicacion`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Opciones de contacto consentidas (Email, SMS, WhatsApp, Promos).
- **Columnas:** `14` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID) / UQ` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `UNIQUE; REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 canal_email</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT 1` | Atributo `canal_email` perteneciente a la entidad `clientes.preferencias_comunicacion`. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 canal_sms</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT 0` | Atributo `canal_sms` perteneciente a la entidad `clientes.preferencias_comunicacion`. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 canal_whatsapp</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT 0` | Atributo `canal_whatsapp` perteneciente a la entidad `clientes.preferencias_comunicacion`. |
| 06 | `notificaciones_ofertas` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Atributo `notificaciones_ofertas` perteneciente a la entidad `clientes.preferencias_comunicacion`. |
| 07 | `alertas_reabastecimiento_rutina` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Atributo `alertas_reabastecimiento_rutina` perteneciente a la entidad `clientes.preferencias_comunicacion`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_preferencias_comunicacion] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_clientes_pcom_cliente] UNIQUE ([ID_cliente])`

---

### FICHA 025: `clientes.metodos_pago_tokenizados`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Financiero — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Tokens seguros PCI-DSS de tarjetas de crédito/débito guardadas.
- **Columnas:** `17` | **Restricciones:** `4`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 pasarela_emisor</span> | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `pasarela_emisor` perteneciente a la entidad `clientes.metodos_pago_tokenizados`. |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 token_tarjeta_pasarela</span> | `NVARCHAR(120)` | `character varying(120)` | NO | `UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UNIQUE` | Atributo `token_tarjeta_pasarela` perteneciente a la entidad `clientes.metodos_pago_tokenizados`. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 marca_tarjeta</span> | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `marca_tarjeta` perteneciente a la entidad `clientes.metodos_pago_tokenizados`. |
| 06 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ultimos_cuatro_digitos</span> | `VARCHAR(4)` | `character varying(4)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `ultimos_cuatro_digitos` perteneciente a la entidad `clientes.metodos_pago_tokenizados`. |
| 07 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 mes_expiracion</span> | `INT` | `integer` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `CHECK: [mes_expiracion]>=(1) AND [mes_expiracion]<=(12); [mes_expiracion]>=(1) AND [mes_expiracion]<=(12)` | Atributo `mes_expiracion` perteneciente a la entidad `clientes.metodos_pago_tokenizados`. |
| 08 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 anio_expiracion</span> | `INT` | `integer` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `CHECK: [anio_expiracion]>=(2026)` | Atributo `anio_expiracion` perteneciente a la entidad `clientes.metodos_pago_tokenizados`. |
| 09 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 titular_tarjeta_hash</span> | `NVARCHAR(128)` | `character varying(128)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `titular_tarjeta_hash` perteneciente a la entidad `clientes.metodos_pago_tokenizados`. |
| 10 | `es_predeterminada` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es predeterminada. |
| 11 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 12 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 13 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 14 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 15 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 16 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 17 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_clientes_metodos_pago_tokenizados] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_clientes_mpt_token] UNIQUE ([token_tarjeta_pasarela])`
- `CONSTRAINT [CK_clientes_mpt_anio] CHECK ([anio_expiracion]>=(2026))`
- `CONSTRAINT [CK_clientes_mpt_mes] CHECK ([mes_expiracion]>=(1) AND [mes_expiracion]<=(12))`

---

### FICHA 026: `catalogo.marcas`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Marcas comerciales cosméticas y dermocosméticas.
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_marca` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para marca. |
| 03 | `nombre_marca` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `nombre_marca` perteneciente a la entidad `catalogo.marcas`. |
| 04 | `pais_origen` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `pais_origen` perteneciente a la entidad `catalogo.marcas`. |
| 05 | `sitio_web` | `NVARCHAR(200)` | `character varying(200)` | SÍ | `-` | Operativo | `-` | Atributo `sitio_web` perteneciente a la entidad `catalogo.marcas`. |
| 06 | `es_dermocosmetica` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es dermocosmetica. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_marcas] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_marcas_codigo] UNIQUE ([codigo_marca])`

---

### FICHA 027: `catalogo.laboratorios_fabricantes`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Laboratorios farmacéuticos y cosméticos con licencias sanitarias.
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `clave_laboratorio` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `clave_laboratorio` perteneciente a la entidad `catalogo.laboratorios_fabricantes`. |
| 03 | `razon_social` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `razon_social` perteneciente a la entidad `catalogo.laboratorios_fabricantes`. |
| 04 | `licencia_sanitaria` | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | Operativo | `-` | Atributo `licencia_sanitaria` perteneciente a la entidad `catalogo.laboratorios_fabricantes`. |
| 05 | `pais` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `pais` perteneciente a la entidad `catalogo.laboratorios_fabricantes`. |
| 06 | `certificacion_gmp_vigente` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Atributo `certificacion_gmp_vigente` perteneciente a la entidad `catalogo.laboratorios_fabricantes`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_laboratorios_fabricantes] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_lab_clave] UNIQUE ([clave_laboratorio])`

---

### FICHA 028: `catalogo.categorias`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Categorías jerárquicas de productos (Cuidado Facial, Maquillaje, etc.).
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_categoria` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para categoria. |
| 03 | `nombre_categoria` | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | Operativo | `-` | Atributo `nombre_categoria` perteneciente a la entidad `catalogo.categorias`. |
| 04 | `descripcion` | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `catalogo.categorias`. |
| 05 | `ID_categoria_padre` | `BIGINT` | `bigint` | SÍ | `FK → catalogo.categorias(ID)` | Operativo | `REF: catalogo.categorias(ID)` | Llave foránea que referencia la entidad `catalogo.categorias` manteniendo integridad referencial. |
| 06 | `nivel_arbol` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 1` | Atributo `nivel_arbol` perteneciente a la entidad `catalogo.categorias`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_categorias] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_cat_codigo] UNIQUE ([codigo_categoria])`

---

### FICHA 029: `catalogo.subcategorias`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Subcategorías específicas (Sérums, Labiales, Bases, Protectores Solares).
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_categoria` | `BIGINT` | `bigint` | NO | `FK → catalogo.categorias(ID)` | Operativo | `REF: catalogo.categorias(ID)` | Llave foránea que referencia la entidad `catalogo.categorias` manteniendo integridad referencial. |
| 03 | `codigo_subcategoria` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para subcategoria. |
| 04 | `nombre_subcategoria` | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | Operativo | `-` | Atributo `nombre_subcategoria` perteneciente a la entidad `catalogo.subcategorias`. |
| 05 | `descripcion` | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `catalogo.subcategorias`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_subcategorias] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_subcat_codigo] UNIQUE ([codigo_subcategoria])`

---

### FICHA 030: `catalogo.tipos_aplicacion`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Catálogo (5)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Zonas de aplicación cosmética (Rostro, Ojos, Labios, Cuello, Cuerpo).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_aplicacion` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para aplicacion. |
| 03 | `nombre` | `NVARCHAR(50)` | `character varying(50)` | NO | `-` | Operativo | `-` | Atributo `nombre` perteneciente a la entidad `catalogo.tipos_aplicacion`. |
| 04 | `descripcion` | `NVARCHAR(200)` | `character varying(200)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `catalogo.tipos_aplicacion`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_tipos_aplicacion] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_ta_codigo] UNIQUE ([codigo_aplicacion])`

---

### FICHA 031: `catalogo.certificaciones_sanitarias`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Catálogo (6)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Sellos oficiales (Cruelty-Free, Vegano, Orgánico, Hipoalergénico).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_certificacion` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para certificacion. |
| 03 | `nombre_certificacion` | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | Operativo | `-` | Atributo `nombre_certificacion` perteneciente a la entidad `catalogo.certificaciones_sanitarias`. |
| 04 | `organismo_certificador` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `organismo_certificador` perteneciente a la entidad `catalogo.certificaciones_sanitarias`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_certificaciones_sanitarias] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_cert_codigo] UNIQUE ([codigo_certificacion])`

---

### FICHA 032: `catalogo.productos_maestros`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Ficha técnica principal del producto cosmético o de salud.
- **Columnas:** `21` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_marca` | `BIGINT` | `bigint` | NO | `FK → catalogo.marcas(ID)` | Operativo | `REF: catalogo.marcas(ID)` | Llave foránea que referencia la entidad `catalogo.marcas` manteniendo integridad referencial. |
| 03 | `ID_subcategoria` | `BIGINT` | `bigint` | NO | `FK → catalogo.subcategorias(ID)` | Operativo | `REF: catalogo.subcategorias(ID)` | Llave foránea que referencia la entidad `catalogo.subcategorias` manteniendo integridad referencial. |
| 04 | `ID_laboratorio` | `BIGINT` | `bigint` | NO | `FK → catalogo.laboratorios_fabricantes(ID)` | Operativo | `REF: catalogo.laboratorios_fabricantes(ID)` | Llave foránea que referencia la entidad `catalogo.laboratorios_fabricantes` manteniendo integridad referencial. |
| 05 | `ID_tipo_aplicacion` | `BIGINT` | `bigint` | NO | `FK → catalogo.tipos_aplicacion(ID)` | Operativo | `REF: catalogo.tipos_aplicacion(ID)` | Llave foránea que referencia la entidad `catalogo.tipos_aplicacion` manteniendo integridad referencial. |
| 06 | `ID_certificacion_sanitaria` | `BIGINT` | `bigint` | SÍ | `FK → catalogo.certificaciones_sanitarias(ID)` | Operativo | `REF: catalogo.certificaciones_sanitarias(ID)` | Llave foránea que referencia la entidad `catalogo.certificaciones_sanitarias` manteniendo integridad referencial. |
| 07 | `codigo_producto` | `NVARCHAR(40)` | `character varying(40)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para producto. |
| 08 | `nombre_comercial` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `nombre_comercial` perteneciente a la entidad `catalogo.productos_maestros`. |
| 09 | `descripcion_corta` | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | Operativo | `-` | Atributo `descripcion_corta` perteneciente a la entidad `catalogo.productos_maestros`. |
| 10 | `descripcion_detallada` | `NVARCHAR(MAX)` | `text` | NO | `-` | Operativo | `-` | Atributo `descripcion_detallada` perteneciente a la entidad `catalogo.productos_maestros`. |
| 11 | `modo_empleo` | `NVARCHAR(1000)` | `character varying(1000)` | NO | `-` | Operativo | `-` | Atributo `modo_empleo` perteneciente a la entidad `catalogo.productos_maestros`. |
| 12 | `requiere_prescripcion_medica` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si requiere prescripcion medica. |
| 13 | `factor_proteccion_solar_fps` | `INT` | `integer` | SÍ | `-` | Operativo | `CHECK: [factor_proteccion_solar_fps] IS NULL OR [factor_proteccion_solar_fps]>=(0) AND [factor_proteccion_solar_fps]<=(100); [factor_proteccion_solar_fps] IS NULL OR [factor_proteccion_solar_fps]>=(0) AND [factor_proteccion_solar_fps]<=(100); [factor_proteccion_solar_fps] IS NULL OR [factor_proteccion_solar_fps]>=(0) AND [factor_proteccion_solar_fps]<=(100)` | Atributo `factor_proteccion_solar_fps` perteneciente a la entidad `catalogo.productos_maestros`. |
| 14 | `es_sensible_temperatura` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es sensible temperatura. |
| 15 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 16 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 17 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 18 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 19 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 20 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 21 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_productos_maestros] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_pm_codigo] UNIQUE ([codigo_producto])`
- `CONSTRAINT [CK_catalogo_pm_fps] CHECK ([factor_proteccion_solar_fps] IS NULL OR [factor_proteccion_solar_fps]>=(0) AND [factor_proteccion_solar_fps]<=(100))`

---

### FICHA 033: `catalogo.subtonos_maquillaje`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Catálogo (7)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Subtonos de piel para maquillaje (Cálido, Frío, Neutro, Oliva).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_subtono` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para subtono. |
| 03 | `nombre_subtono` | `NVARCHAR(50)` | `character varying(50)` | NO | `-` | Operativo | `-` | Atributo `nombre_subtono` perteneciente a la entidad `catalogo.subtonos_maquillaje`. |
| 04 | `descripcion` | `NVARCHAR(200)` | `character varying(200)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `catalogo.subtonos_maquillaje`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_subtonos_maquillaje] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_subt_codigo] UNIQUE ([codigo_subtono])`

---

### FICHA 034: `catalogo.acabados_maquillaje`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Catálogo (8)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Acabados de maquillaje (Mate, Satinado, Glow, Terciopelo).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_acabado` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para acabado. |
| 03 | `nombre_acabado` | `NVARCHAR(50)` | `character varying(50)` | NO | `-` | Operativo | `-` | Atributo `nombre_acabado` perteneciente a la entidad `catalogo.acabados_maquillaje`. |
| 04 | `descripcion` | `NVARCHAR(200)` | `character varying(200)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `catalogo.acabados_maquillaje`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_acabados_maquillaje] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_acab_codigo] UNIQUE ([codigo_acabado])`

---

### FICHA 035: `catalogo.variantes_sku`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** SKU específico por presentación, gramaje/mililitros, precio y código EAN.
- **Columnas:** `16` | **Restricciones:** `5`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_producto` | `BIGINT` | `bigint` | NO | `FK → catalogo.productos_maestros(ID)` | Operativo | `REF: catalogo.productos_maestros(ID)` | Llave foránea que referencia la entidad `catalogo.productos_maestros` manteniendo integridad referencial. |
| 03 | `sku_codigo` | `VARCHAR(50)` | `character varying(50)` | NO | `UQ` | Operativo | `UNIQUE` | Código único de variante comercializable (Stock Keeping Unit). |
| 04 | `codigo_barras_ean13` | `VARCHAR(14)` | `character varying(14)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para barras ean13. |
| 05 | `nombre_presentacion` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `nombre_presentacion` perteneciente a la entidad `catalogo.variantes_sku`. |
| 06 | `contenido_neto_gramos_ml` | `DECIMAL(8, 2)` | `numeric(8,2)` | NO | `-` | Operativo | `-` | Atributo `contenido_neto_gramos_ml` perteneciente a la entidad `catalogo.variantes_sku`. |
| 07 | `unidad_medida` | `VARCHAR(10)` | `character varying(10)` | NO | `-` | Operativo | `CHECK: [unidad_medida]='PZ' OR [unidad_medida]='OZ' OR [unidad_medida]='G' OR [unidad_medida]='ML'; [unidad_medida]='PZ' OR [unidad_medida]='OZ' OR [unidad_medida]='G' OR [unidad_medida]='ML'; [unidad_medida]='PZ' OR [unidad_medida]='OZ' OR [unidad_medida]='G' OR [unidad_medida]='ML'; [unidad_medida]='PZ' OR [unidad_medida]='OZ' OR [unidad_medida]='G' OR [unidad_medida]='ML'` | Atributo `unidad_medida` perteneciente a la entidad `catalogo.variantes_sku`. |
| 08 | `precio_base_menudeo` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [precio_base_menudeo]>(0)` | Atributo `precio_base_menudeo` perteneciente a la entidad `catalogo.variantes_sku`. |
| 09 | `costo_estandar_compra` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `costo_estandar_compra` perteneciente a la entidad `catalogo.variantes_sku`. |
| 10 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 11 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 12 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 13 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 14 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 15 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 16 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_variantes_sku] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_vsku_codigo] UNIQUE ([sku_codigo])`
- `CONSTRAINT [UQ_catalogo_vsku_ean] UNIQUE ([codigo_barras_ean13])`
- `CONSTRAINT [CK_catalogo_vsku_precio] CHECK ([precio_base_menudeo]>(0))`
- `CONSTRAINT [CK_catalogo_vsku_um] CHECK ([unidad_medida]='PZ' OR [unidad_medida]='OZ' OR [unidad_medida]='G' OR [unidad_medida]='ML')`

---

### FICHA 036: `catalogo.tonos_variante`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Tono específico, nombre comercial y código hexadecimal del color.
- **Columnas:** `14` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID) / UQ` | Operativo | `UNIQUE; REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 03 | `ID_subtono` | `BIGINT` | `bigint` | NO | `FK → catalogo.subtonos_maquillaje(ID)` | Operativo | `REF: catalogo.subtonos_maquillaje(ID)` | Llave foránea que referencia la entidad `catalogo.subtonos_maquillaje` manteniendo integridad referencial. |
| 04 | `ID_acabado` | `BIGINT` | `bigint` | NO | `FK → catalogo.acabados_maquillaje(ID)` | Operativo | `REF: catalogo.acabados_maquillaje(ID)` | Llave foránea que referencia la entidad `catalogo.acabados_maquillaje` manteniendo integridad referencial. |
| 05 | `codigo_tono_color` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `-` | Código identificador único de negocio para tono color. |
| 06 | `nombre_tono` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `nombre_tono` perteneciente a la entidad `catalogo.tonos_variante`. |
| 07 | `color_hexadecimal` | `VARCHAR(7)` | `character varying(7)` | NO | `-` | Operativo | `CHECK: [color_hexadecimal] like '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]'` | Atributo `color_hexadecimal` perteneciente a la entidad `catalogo.tonos_variante`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_tonos_variante] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_tv_sku] UNIQUE ([ID_variante_sku])`
- `CONSTRAINT [CK_catalogo_tv_hex] CHECK ([color_hexadecimal] like '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]')`

---

### FICHA 037: `catalogo.ingredientes_inci`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Nomenclatura Internacional de Ingredientes Cosméticos e índice comedogénico.
- **Columnas:** `15` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_cas` | `VARCHAR(30)` | `character varying(30)` | SÍ | `-` | Operativo | `-` | Código identificador único de negocio para cas. |
| 03 | `nombre_inci` | `NVARCHAR(120)` | `character varying(120)` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `nombre_inci` perteneciente a la entidad `catalogo.ingredientes_inci`. |
| 04 | `nombre_comun` | `NVARCHAR(120)` | `character varying(120)` | NO | `-` | Operativo | `-` | Atributo `nombre_comun` perteneciente a la entidad `catalogo.ingredientes_inci`. |
| 05 | `funcion_principal` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `funcion_principal` perteneciente a la entidad `catalogo.ingredientes_inci`. |
| 06 | `es_comedogenico` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es comedogenico. |
| 07 | `indice_comedogenico` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [indice_comedogenico]>=(0) AND [indice_comedogenico]<=(5); [indice_comedogenico]>=(0) AND [indice_comedogenico]<=(5)` | Atributo `indice_comedogenico` perteneciente a la entidad `catalogo.ingredientes_inci`. |
| 08 | `es_alergeno_frecuente` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es alergeno frecuente. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_ingredientes_inci] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_inci_nombre] UNIQUE ([nombre_inci])`
- `CONSTRAINT [CK_catalogo_inci_ic] CHECK ([indice_comedogenico]>=(0) AND [indice_comedogenico]<=(5))`

---

### FICHA 038: `catalogo.alergenos_ingrediente`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Clasificación de riesgo de reacciones alérgicas por componente químico.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_ingrediente` | `BIGINT` | `bigint` | NO | `FK → catalogo.ingredientes_inci(ID)` | Operativo | `REF: catalogo.ingredientes_inci(ID)` | Llave foránea que referencia la entidad `catalogo.ingredientes_inci` manteniendo integridad referencial. |
| 03 | `nombre_alergeno` | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | Operativo | `-` | Atributo `nombre_alergeno` perteneciente a la entidad `catalogo.alergenos_ingrediente`. |
| 04 | `clasificacion_riesgo` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `CHECK: [clasificacion_riesgo]=N'MUY_SEVERO' OR [clasificacion_riesgo]=N'ALTO' OR [clasificacion_riesgo]=N'MEDIO' OR [clasificacion_riesgo]=N'BAJO'; [clasificacion_riesgo]=N'MUY_SEVERO' OR [clasificacion_riesgo]=N'ALTO' OR [clasificacion_riesgo]=N'MEDIO' OR [clasificacion_riesgo]=N'BAJO'; [clasificacion_riesgo]=N'MUY_SEVERO' OR [clasificacion_riesgo]=N'ALTO' OR [clasificacion_riesgo]=N'MEDIO' OR [clasificacion_riesgo]=N'BAJO'; [clasificacion_riesgo]=N'MUY_SEVERO' OR [clasificacion_riesgo]=N'ALTO' OR [clasificacion_riesgo]=N'MEDIO' OR [clasificacion_riesgo]=N'BAJO'` | Atributo `clasificacion_riesgo` perteneciente a la entidad `catalogo.alergenos_ingrediente`. |
| 05 | `advertencia_etiqueta` | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | Operativo | `-` | Atributo `advertencia_etiqueta` perteneciente a la entidad `catalogo.alergenos_ingrediente`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_alergenos_ingrediente] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_catalogo_ai_riesgo] CHECK ([clasificacion_riesgo]=N'MUY_SEVERO' OR [clasificacion_riesgo]=N'ALTO' OR [clasificacion_riesgo]=N'MEDIO' OR [clasificacion_riesgo]=N'BAJO')`

---

### FICHA 039: `catalogo.formula_ingredientes`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Intermedia $N:M$ (4FN)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Composición porcentual y principios activos ordenados por concentración.
- **Columnas:** `13` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_producto` | `BIGINT` | `bigint` | NO | `FK → catalogo.productos_maestros(ID) / UQ` | Operativo | `UQ compuesta (id_producto, id_ingrediente); REF: catalogo.productos_maestros(ID)` | Llave foránea que referencia la entidad `catalogo.productos_maestros` manteniendo integridad referencial. |
| 03 | `ID_ingrediente` | `BIGINT` | `bigint` | NO | `FK → catalogo.ingredientes_inci(ID) / UQ` | Operativo | `UQ compuesta (id_producto, id_ingrediente); REF: catalogo.ingredientes_inci(ID)` | Llave foránea que referencia la entidad `catalogo.ingredientes_inci` manteniendo integridad referencial. |
| 04 | `orden_en_etiqueta` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `orden_en_etiqueta` perteneciente a la entidad `catalogo.formula_ingredientes`. |
| 05 | `porcentaje_concentracion` | `DECIMAL(5, 2)` | `numeric(5,2)` | SÍ | `-` | Operativo | `CHECK: [porcentaje_concentracion] IS NULL OR [porcentaje_concentracion]>=(0.01) AND [porcentaje_concentracion]<=(100.00); [porcentaje_concentracion] IS NULL OR [porcentaje_concentracion]>=(0.01) AND [porcentaje_concentracion]<=(100.00); [porcentaje_concentracion] IS NULL OR [porcentaje_concentracion]>=(0.01) AND [porcentaje_concentracion]<=(100.00)` | Atributo `porcentaje_concentracion` perteneciente a la entidad `catalogo.formula_ingredientes`. |
| 06 | `es_principio_activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es principio activo. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_formula_ingredientes] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_fi_producto_ingrediente] UNIQUE ([ID_producto], [ID_ingrediente])`
- `CONSTRAINT [CK_catalogo_fi_porc] CHECK ([porcentaje_concentracion] IS NULL OR [porcentaje_concentracion]>=(0.01) AND [porcentaje_concentracion]<=(100.00))`

---

### FICHA 040: `catalogo.registros_sanitarios_cofepris`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Regulatoria Legal — Sin datos personales directos
- **Propósito Funcional:** Folios oficiales de registro sanitario COFEPRIS y fechas de vigencia.
- **Columnas:** `15` | **Restricciones:** `4`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_producto` | `BIGINT` | `bigint` | NO | `FK → catalogo.productos_maestros(ID) / UQ` | Operativo | `UNIQUE; REF: catalogo.productos_maestros(ID)` | Llave foránea que referencia la entidad `catalogo.productos_maestros` manteniendo integridad referencial. |
| 03 | `numero_registro_sanitario` | `NVARCHAR(60)` | `character varying(60) CONSTRAINT registros_sanitarios_cofepri_numero_registro_sanitario_not_null` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `numero_registro_sanitario` perteneciente a la entidad `catalogo.registros_sanitarios_cofepris`. |
| 04 | `folio_ingreso_tramite` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Folio documental único asignado para trazabilidad de ingreso tramite. |
| 05 | `fecha_emision` | `DATE` | `date` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a emision. |
| 06 | `fecha_vencimiento` | `DATE` | `date` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a vencimiento. |
| 07 | `estatus_regulatorio` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `CHECK: [estatus_regulatorio]=N'VENCIDO' OR [estatus_regulatorio]=N'SUSPENDIDO' OR [estatus_regulatorio]=N'EN_RENOVACION' OR [estatus_regulatorio]=N'VIGENTE'; [estatus_regulatorio]=N'VENCIDO' OR [estatus_regulatorio]=N'SUSPENDIDO' OR [estatus_regulatorio]=N'EN_RENOVACION' OR [estatus_regulatorio]=N'VIGENTE'; [estatus_regulatorio]=N'VENCIDO' OR [estatus_regulatorio]=N'SUSPENDIDO' OR [estatus_regulatorio]=N'EN_RENOVACION' OR [estatus_regulatorio]=N'VIGENTE'; [estatus_regulatorio]=N'VENCIDO' OR [estatus_regulatorio]=N'SUSPENDIDO' OR [estatus_regulatorio]=N'EN_RENOVACION' OR [estatus_regulatorio]=N'VIGENTE'` | Atributo `estatus_regulatorio` perteneciente a la entidad `catalogo.registros_sanitarios_cofepris`. |
| 08 | `documento_oficial_url` | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | Operativo | `-` | Atributo `documento_oficial_url` perteneciente a la entidad `catalogo.registros_sanitarios_cofepris`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_registros_sanitarios_cofepris] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_cof_numero] UNIQUE ([numero_registro_sanitario])`
- `CONSTRAINT [UQ_catalogo_cof_producto] UNIQUE ([ID_producto])`
- `CONSTRAINT [CK_catalogo_cof_est] CHECK ([estatus_regulatorio]=N'VENCIDO' OR [estatus_regulatorio]=N'SUSPENDIDO' OR [estatus_regulatorio]=N'EN_RENOVACION' OR [estatus_regulatorio]=N'VIGENTE')`

---

### FICHA 041: `catalogo.advertencias_contraindicaciones`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Médica / Sanitaria — Sin datos personales directos
- **Propósito Funcional:** Contraindicaciones de uso (embarazo, fotosensibilidad, contacto ocular).
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_producto` | `BIGINT` | `bigint` | NO | `FK → catalogo.productos_maestros(ID)` | Operativo | `REF: catalogo.productos_maestros(ID)` | Llave foránea que referencia la entidad `catalogo.productos_maestros` manteniendo integridad referencial. |
| 03 | `tipo_advertencia` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `CHECK: [tipo_advertencia]=N'EVITAR_OJOS' OR [tipo_advertencia]=N'HERIDAS_ABIERTAS' OR [tipo_advertencia]=N'USO_EXTERNO_EXCLUSIVO' OR [tipo_advertencia]=N'FOTOSENSIBLE' OR [tipo_advertencia]=N'EMBARAZO_LACTANCIA'; [tipo_advertencia]=N'EVITAR_OJOS' OR [tipo_advertencia]=N'HERIDAS_ABIERTAS' OR [tipo_advertencia]=N'USO_EXTERNO_EXCLUSIVO' OR [tipo_advertencia]=N'FOTOSENSIBLE' OR [tipo_advertencia]=N'EMBARAZO_LACTANCIA'; [tipo_advertencia]=N'EVITAR_OJOS' OR [tipo_advertencia]=N'HERIDAS_ABIERTAS' OR [tipo_advertencia]=N'USO_EXTERNO_EXCLUSIVO' OR [tipo_advertencia]=N'FOTOSENSIBLE' OR [tipo_advertencia]=N'EMBARAZO_LACTANCIA'; [tipo_advertencia]=N'EVITAR_OJOS' OR [tipo_advertencia]=N'HERIDAS_ABIERTAS' OR [tipo_advertencia]=N'USO_EXTERNO_EXCLUSIVO' OR [tipo_advertencia]=N'FOTOSENSIBLE' OR [tipo_advertencia]=N'EMBARAZO_LACTANCIA'; [tipo_advertencia]=N'EVITAR_OJOS' OR [tipo_advertencia]=N'HERIDAS_ABIERTAS' OR [tipo_advertencia]=N'USO_EXTERNO_EXCLUSIVO' OR [tipo_advertencia]=N'FOTOSENSIBLE' OR [tipo_advertencia]=N'EMBARAZO_LACTANCIA'` | Atributo `tipo_advertencia` perteneciente a la entidad `catalogo.advertencias_contraindicaciones`. |
| 04 | `texto_advertencia` | `NVARCHAR(350)` | `character varying(350)` | NO | `-` | Operativo | `-` | Atributo `texto_advertencia` perteneciente a la entidad `catalogo.advertencias_contraindicaciones`. |
| 05 | `medida_en_caso_ingestion` | `NVARCHAR(350)` | `character varying(350) CONSTRAINT advertencias_contraindicacion_medida_en_caso_ingestion_not_null` | NO | `-` | Operativo | `-` | Atributo `medida_en_caso_ingestion` perteneciente a la entidad `catalogo.advertencias_contraindicaciones`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_advertencias_contraindicaciones] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_catalogo_adv_tipo] CHECK ([tipo_advertencia]=N'EVITAR_OJOS' OR [tipo_advertencia]=N'HERIDAS_ABIERTAS' OR [tipo_advertencia]=N'USO_EXTERNO_EXCLUSIVO' OR [tipo_advertencia]=N'FOTOSENSIBLE' OR [tipo_advertencia]=N'EMBARAZO_LACTANCIA')`

---

### FICHA 042: `catalogo.multimedia_variantes`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Fotos oficiales, muestras en piel (swatches) y videos demostrativos.
- **Columnas:** `14` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID) / UQ` | Operativo | `UQ compuesta (id_variante_sku, numero_orden); REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 03 | `tipo_archivo` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [tipo_archivo]=N'VIDEO_TUTORIAL' OR [tipo_archivo]=N'FOTO_EMPAQUE' OR [tipo_archivo]=N'FOTO_SWATCH_PIEL' OR [tipo_archivo]=N'FOTO_FRONTAL'; [tipo_archivo]=N'VIDEO_TUTORIAL' OR [tipo_archivo]=N'FOTO_EMPAQUE' OR [tipo_archivo]=N'FOTO_SWATCH_PIEL' OR [tipo_archivo]=N'FOTO_FRONTAL'; [tipo_archivo]=N'VIDEO_TUTORIAL' OR [tipo_archivo]=N'FOTO_EMPAQUE' OR [tipo_archivo]=N'FOTO_SWATCH_PIEL' OR [tipo_archivo]=N'FOTO_FRONTAL'; [tipo_archivo]=N'VIDEO_TUTORIAL' OR [tipo_archivo]=N'FOTO_EMPAQUE' OR [tipo_archivo]=N'FOTO_SWATCH_PIEL' OR [tipo_archivo]=N'FOTO_FRONTAL'` | Atributo `tipo_archivo` perteneciente a la entidad `catalogo.multimedia_variantes`. |
| 04 | `url_recurso` | `NVARCHAR(350)` | `character varying(350)` | NO | `-` | Operativo | `-` | Atributo `url_recurso` perteneciente a la entidad `catalogo.multimedia_variantes`. |
| 05 | `texto_alternativo_accesibilidad` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `texto_alternativo_accesibilidad` perteneciente a la entidad `catalogo.multimedia_variantes`. |
| 06 | `numero_orden` | `INT` | `integer` | NO | `UQ` | Operativo | `UQ compuesta (id_variante_sku, numero_orden)` | Atributo `numero_orden` perteneciente a la entidad `catalogo.multimedia_variantes`. |
| 07 | `es_imagen_principal` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es imagen principal. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_multimedia_variantes] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_mv_sku_orden] UNIQUE ([ID_variante_sku], [numero_orden])`
- `CONSTRAINT [CK_catalogo_mv_tipo] CHECK ([tipo_archivo]=N'VIDEO_TUTORIAL' OR [tipo_archivo]=N'FOTO_EMPAQUE' OR [tipo_archivo]=N'FOTO_SWATCH_PIEL' OR [tipo_archivo]=N'FOTO_FRONTAL')`

---

### FICHA 043: `catalogo.kits_sets`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Sets armados de rutina o combos promocionales.
- **Columnas:** `12` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_kit` | `NVARCHAR(40)` | `character varying(40)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para kit. |
| 03 | `nombre_kit` | `NVARCHAR(120)` | `character varying(120)` | NO | `-` | Operativo | `-` | Atributo `nombre_kit` perteneciente a la entidad `catalogo.kits_sets`. |
| 04 | `descripcion` | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `catalogo.kits_sets`. |
| 05 | `descuento_porcentual_kit` | `DECIMAL(5, 2)` | `numeric(5,2)` | NO | `-` | Operativo | `CHECK: [descuento_porcentual_kit]>=(0.00) AND [descuento_porcentual_kit]<=(80.00); [descuento_porcentual_kit]>=(0.00) AND [descuento_porcentual_kit]<=(80.00)` | Atributo `descuento_porcentual_kit` perteneciente a la entidad `catalogo.kits_sets`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_kits_sets] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_kit_codigo] UNIQUE ([codigo_kit])`
- `CONSTRAINT [CK_catalogo_kit_desc] CHECK ([descuento_porcentual_kit]>=(0.00) AND [descuento_porcentual_kit]<=(80.00))`

---

### FICHA 044: `catalogo.kits_items`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Intermedia $N:M$
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Desglose de SKUs y piezas que componen cada kit.
- **Columnas:** `11` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_kit` | `BIGINT` | `bigint` | NO | `FK → catalogo.kits_sets(ID) / UQ` | Operativo | `UQ compuesta (id_kit, id_variante_sku); REF: catalogo.kits_sets(ID)` | Llave foránea que referencia la entidad `catalogo.kits_sets` manteniendo integridad referencial. |
| 03 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID) / UQ` | Operativo | `UQ compuesta (id_kit, id_variante_sku); REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 04 | `cantidad_unidades` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [cantidad_unidades]>=(1)` | Atributo `cantidad_unidades` perteneciente a la entidad `catalogo.kits_items`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_kits_items] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_ki_kit_sku] UNIQUE ([ID_kit], [ID_variante_sku])`
- `CONSTRAINT [CK_catalogo_ki_cant] CHECK ([cantidad_unidades]>=(1))`

---

### FICHA 045: `catalogo.productos_relacionados`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Intermedia $N:M$
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Relaciones de cross-selling (sustitutos, complementarios, paso siguiente).
- **Columnas:** `11` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_producto_origen` | `BIGINT` | `bigint` | NO | `FK → catalogo.productos_maestros(ID) / UQ` | Operativo | `UQ compuesta (id_producto_origen, id_producto_destino); REF: catalogo.productos_maestros(ID)` | Llave foránea que referencia la entidad `catalogo.productos_maestros` manteniendo integridad referencial. |
| 03 | `ID_producto_destino` | `BIGINT` | `bigint` | NO | `FK → catalogo.productos_maestros(ID) / UQ` | Operativo | `UQ compuesta (id_producto_origen, id_producto_destino); REF: catalogo.productos_maestros(ID)` | Llave foránea que referencia la entidad `catalogo.productos_maestros` manteniendo integridad referencial. |
| 04 | `tipo_relacion` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `CHECK: [tipo_relacion]=N'PASO_SIGUIENTE_RUTINA' OR [tipo_relacion]=N'SUSTITUTO' OR [tipo_relacion]=N'COMPLEMENTARIO'; [tipo_relacion]=N'PASO_SIGUIENTE_RUTINA' OR [tipo_relacion]=N'SUSTITUTO' OR [tipo_relacion]=N'COMPLEMENTARIO'; [tipo_relacion]=N'PASO_SIGUIENTE_RUTINA' OR [tipo_relacion]=N'SUSTITUTO' OR [tipo_relacion]=N'COMPLEMENTARIO'` | Atributo `tipo_relacion` perteneciente a la entidad `catalogo.productos_relacionados`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_productos_relacionados] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_catalogo_pr_origen_destino] UNIQUE ([ID_producto_origen], [ID_producto_destino])`
- `CONSTRAINT [CK_catalogo_pr_tipo] CHECK ([tipo_relacion]=N'PASO_SIGUIENTE_RUTINA' OR [tipo_relacion]=N'SUSTITUTO' OR [tipo_relacion]=N'COMPLEMENTARIO')`

---

### FICHA 046: `catalogo.historial_precios_base`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Bitácora
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Historial de variaciones de precio base y justificación comercial.
- **Columnas:** `12` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID)` | Operativo | `REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 03 | `precio_anterior` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `precio_anterior` perteneciente a la entidad `catalogo.historial_precios_base`. |
| 04 | `precio_nuevo` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `precio_nuevo` perteneciente a la entidad `catalogo.historial_precios_base`. |
| 05 | `motivo_cambio` | `NVARCHAR(200)` | `character varying(200)` | NO | `-` | Operativo | `-` | Atributo `motivo_cambio` perteneciente a la entidad `catalogo.historial_precios_base`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_catalogo_historial_precios_base] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 047: `comunidad.rutinas_belleza`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Rutinas de cuidado de la piel creadas por clientes o dermatólogos.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 03 | `nombre_rutina` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `nombre_rutina` perteneciente a la entidad `comunidad.rutinas_belleza`. |
| 04 | `momento_dia` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [momento_dia]=N'SEMANAL' OR [momento_dia]=N'NOCHE' OR [momento_dia]=N'MAÑANA'; [momento_dia]=N'SEMANAL' OR [momento_dia]=N'NOCHE' OR [momento_dia]=N'MAÑANA'; [momento_dia]=N'SEMANAL' OR [momento_dia]=N'NOCHE' OR [momento_dia]=N'MAÑANA'` | Atributo `momento_dia` perteneciente a la entidad `comunidad.rutinas_belleza`. |
| 05 | `es_publica` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es publica. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_comunidad_rutinas_belleza] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_comunidad_rb_momento] CHECK ([momento_dia]=N'SEMANAL' OR [momento_dia]=N'NOCHE' OR [momento_dia]=N'MAÑANA')`

---

### FICHA 048: `comunidad.rutinas_pasos`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Fases cronológicas de la rutina (Limpieza, Sérum, Hidratación, FPS).
- **Columnas:** `13` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_rutina` | `BIGINT` | `bigint` | NO | `FK → comunidad.rutinas_belleza(ID) / UQ` | Operativo | `UQ compuesta (id_rutina, numero_paso); REF: comunidad.rutinas_belleza(ID)` | Llave foránea que referencia la entidad `comunidad.rutinas_belleza` manteniendo integridad referencial. |
| 03 | `numero_paso` | `INT` | `integer` | NO | `UQ` | Operativo | `UQ compuesta (id_rutina, numero_paso); CHECK: [numero_paso]>=(1) AND [numero_paso]<=(15); [numero_paso]>=(1) AND [numero_paso]<=(15)` | Atributo `numero_paso` perteneciente a la entidad `comunidad.rutinas_pasos`. |
| 04 | `nombre_fase` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `nombre_fase` perteneciente a la entidad `comunidad.rutinas_pasos`. |
| 05 | `instrucciones_aplicacion` | `NVARCHAR(255)` | `character varying(255)` | SÍ | `-` | Operativo | `-` | Atributo `instrucciones_aplicacion` perteneciente a la entidad `comunidad.rutinas_pasos`. |
| 06 | `tiempo_espera_segundos` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 60` | Atributo `tiempo_espera_segundos` perteneciente a la entidad `comunidad.rutinas_pasos`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_comunidad_rutinas_pasos] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_comunidad_rp_rutina_paso] UNIQUE ([ID_rutina], [numero_paso])`
- `CONSTRAINT [CK_comunidad_rp_paso] CHECK ([numero_paso]>=(1) AND [numero_paso]<=(15))`

---

### FICHA 049: `comunidad.rutinas_productos`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Intermedia $N:M$
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** SKUs asignados a cada paso de la rutina.
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_rutina_paso` | `BIGINT` | `bigint` | NO | `FK → comunidad.rutinas_pasos(ID) / UQ` | Operativo | `UQ compuesta (id_rutina_paso, id_variante_sku); REF: comunidad.rutinas_pasos(ID)` | Llave foránea que referencia la entidad `comunidad.rutinas_pasos` manteniendo integridad referencial. |
| 03 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID) / UQ` | Operativo | `UQ compuesta (id_rutina_paso, id_variante_sku); REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 04 | `es_producto_principal` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Indicador booleano que determina si es producto principal. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_comunidad_rutinas_productos] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_comunidad_rprod_paso_sku] UNIQUE ([ID_rutina_paso], [ID_variante_sku])`

---

### FICHA 050: `comunidad.listas_deseos`
- **Autor Responsable:** Integrante 1 (Tablas 001–050)
- **Módulo:** Submódulo 1: Identidad, RBAC, Perfil Cutáneo, Catálogo y COFEPRIS | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Wishlists de productos favoritos guardados por el cliente.
- **Columnas:** `12` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 03 | `nombre_lista` | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | Operativo | `-` | Atributo `nombre_lista` perteneciente a la entidad `comunidad.listas_deseos`. |
| 04 | `es_publica` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es publica. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 token_compartir</span> | `NVARCHAR(64)` | `character varying(64)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `token_compartir` perteneciente a la entidad `comunidad.listas_deseos`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_comunidad_listas_deseos] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 051: `ventas.tipos_descuento`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Catálogo (9)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Reglas de descuento (Porcentaje, Monto Fijo, Envío Gratis, 2x1).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_descuento` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para descuento. |
| 03 | `nombre` | `NVARCHAR(50)` | `character varying(50)` | NO | `-` | Operativo | `-` | Atributo `nombre` perteneciente a la entidad `ventas.tipos_descuento`. |
| 04 | `descripcion` | `NVARCHAR(200)` | `character varying(200)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `ventas.tipos_descuento`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_tipos_descuento] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_td_codigo] UNIQUE ([codigo_descuento])`

---

### FICHA 052: `ventas.estados_orden`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Catálogo (10)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Flujo de estados de pedido (Pendiente, Pagada, Preparando, Entregada).
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_estado` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para estado. |
| 03 | `nombre_estado` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `nombre_estado` perteneciente a la entidad `ventas.estados_orden`. |
| 04 | `descripcion` | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `ventas.estados_orden`. |
| 05 | `es_terminal` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es terminal. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_estados_orden] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_eo_codigo] UNIQUE ([codigo_estado])`

---

### FICHA 053: `ventas.motivos_cancelacion_orden`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Catálogo (11)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Razones documentadas de anulación de pedidos.
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_motivo` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para motivo. |
| 03 | `descripcion_motivo` | `NVARCHAR(200)` | `character varying(200)` | NO | `-` | Operativo | `-` | Atributo `descripcion_motivo` perteneciente a la entidad `ventas.motivos_cancelacion_orden`. |
| 04 | `es_atribuible_cliente` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Indicador booleano que determina si es atribuible cliente. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_motivos_cancelacion_orden] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_mc_codigo] UNIQUE ([codigo_motivo])`

---

### FICHA 054: `ventas.carritos`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Carritos de compra en línea persistentes por cliente.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 token_sesion_carrito</span> | `NVARCHAR(128)` | `character varying(128)` | NO | `UQ` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `UNIQUE` | Atributo `token_sesion_carrito` perteneciente a la entidad `ventas.carritos`. |
| 04 | `fecha_ultima_actividad` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a ultima actividad. |
| 05 | `convertido_a_orden` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `convertido_a_orden` perteneciente a la entidad `ventas.carritos`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_carritos] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_carr_token] UNIQUE ([token_sesion_carrito])`

---

### FICHA 055: `ventas.items_carrito`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Artículos, variantes y cantidades agregadas al carrito.
- **Columnas:** `13` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_carrito` | `BIGINT` | `bigint` | NO | `FK → ventas.carritos(ID) / UQ` | Operativo | `UQ compuesta (id_carrito, id_variante_sku); REF: ventas.carritos(ID)` | Llave foránea que referencia la entidad `ventas.carritos` manteniendo integridad referencial. |
| 03 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID) / UQ` | Operativo | `UQ compuesta (id_carrito, id_variante_sku); REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 04 | `cantidad` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [cantidad]>=(1)` | Atributo `cantidad` perteneciente a la entidad `ventas.items_carrito`. |
| 05 | `precio_unitario_capturado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `precio_unitario_capturado` perteneciente a la entidad `ventas.items_carrito`. |
| 06 | `fecha_agregado` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a agregado. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_items_carrito] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_ic_carrito_sku] UNIQUE ([ID_carrito], [ID_variante_sku])`
- `CONSTRAINT [CK_ventas_ic_cant] CHECK ([cantidad]>=(1))`

---

### FICHA 056: `ventas.carritos_abandonados_seguimiento`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal — Sin datos personales directos
- **Propósito Funcional:** Registro para campañas de recuperación de carritos sin finalizar.
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_carrito` | `BIGINT` | `bigint` | NO | `FK → ventas.carritos(ID) / UQ` | Operativo | `UNIQUE; REF: ventas.carritos(ID)` | Llave foránea que referencia la entidad `ventas.carritos` manteniendo integridad referencial. |
| 03 | `correo_recordatorio_enviado` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `correo_recordatorio_enviado` perteneciente a la entidad `ventas.carritos_abandonados_seguimiento`. |
| 04 | `fecha_envio_recordatorio` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Marca temporal correspondiente a envio recordatorio. |
| 05 | `recuperado` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `recuperado` perteneciente a la entidad `ventas.carritos_abandonados_seguimiento`. |
| 06 | `monto_estimado_recuperable` | `DECIMAL(12, 2)` | `numeric(12,2) CONSTRAINT carritos_abandonados_seguim_monto_estimado_recuperable_not_null` | NO | `-` | Operativo | `-` | Atributo `monto_estimado_recuperable` perteneciente a la entidad `ventas.carritos_abandonados_seguimiento`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_carritos_abandonados] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_cas_carrito] UNIQUE ([ID_carrito])`

---

### FICHA 057: `ventas.planes_suscripcion`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Planes recurrentes (Beauty Box mensual, reposición de dermocosmética).
- **Columnas:** `13` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_plan` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para plan. |
| 03 | `nombre_plan` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `nombre_plan` perteneciente a la entidad `ventas.planes_suscripcion`. |
| 04 | `descripcion` | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `ventas.planes_suscripcion`. |
| 05 | `precio_recurrente_base` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [precio_recurrente_base]>(0)` | Atributo `precio_recurrente_base` perteneciente a la entidad `ventas.planes_suscripcion`. |
| 06 | `descuento_porcentual_fidelidad` | `DECIMAL(5, 2)` | `numeric(5,2)` | NO | `-` | Operativo | `DEFAULT 10.00` | Atributo `descuento_porcentual_fidelidad` perteneciente a la entidad `ventas.planes_suscripcion`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_planes_suscripcion] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_ps_codigo] UNIQUE ([codigo_plan])`
- `CONSTRAINT [CK_ventas_ps_precio] CHECK ([precio_recurrente_base]>(0))`

---

### FICHA 058: `ventas.frecuencias_suscripcion`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Catálogo (12)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Frecuencias de entrega (Mensual, Bimestral, Trimestral).
- **Columnas:** `11` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_frecuencia` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para frecuencia. |
| 03 | `nombre` | `NVARCHAR(50)` | `character varying(50)` | NO | `-` | Operativo | `-` | Atributo `nombre` perteneciente a la entidad `ventas.frecuencias_suscripcion`. |
| 04 | `intervalo_dias` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [intervalo_dias]>=(15) AND [intervalo_dias]<=(180); [intervalo_dias]>=(15) AND [intervalo_dias]<=(180)` | Atributo `intervalo_dias` perteneciente a la entidad `ventas.frecuencias_suscripcion`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_frecuencias_suscripcion] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_fs_codigo] UNIQUE ([codigo_frecuencia])`
- `CONSTRAINT [CK_ventas_fs_dias] CHECK ([intervalo_dias]>=(15) AND [intervalo_dias]<=(180))`

---

### FICHA 059: `ventas.suscripciones_cliente`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal / Financiero — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Suscripciones activas con cargo automático y periodicidad.
- **Columnas:** `17` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `folio_suscripcion` | `NVARCHAR(35)` | `character varying(35)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de suscripcion. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 04 | `ID_plan_suscripcion` | `BIGINT` | `bigint` | NO | `FK → ventas.planes_suscripcion(ID)` | Operativo | `REF: ventas.planes_suscripcion(ID)` | Llave foránea que referencia la entidad `ventas.planes_suscripcion` manteniendo integridad referencial. |
| 05 | `ID_frecuencia_suscripcion` | `BIGINT` | `bigint` | NO | `FK → ventas.frecuencias_suscripcion(ID)` | Operativo | `REF: ventas.frecuencias_suscripcion(ID)` | Llave foránea que referencia la entidad `ventas.frecuencias_suscripcion` manteniendo integridad referencial. |
| 06 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_direccion_entrega</span> | `BIGINT` | `bigint` | NO | `FK → clientes.direcciones(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.direcciones(ID)` | Llave foránea que referencia la entidad `clientes.direcciones` manteniendo integridad referencial. |
| 07 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_metodo_tokenizado</span> | `BIGINT` | `bigint` | NO | `FK → clientes.metodos_pago_tokenizados(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.metodos_pago_tokenizados(ID)` | Llave foránea que referencia la entidad `clientes.metodos_pago_tokenizados` manteniendo integridad referencial. |
| 08 | `fecha_inicio` | `DATE` | `date` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a inicio. |
| 09 | `proxima_fecha_cobro` | `DATE` | `date` | NO | `-` | Operativo | `-` | Atributo `proxima_fecha_cobro` perteneciente a la entidad `ventas.suscripciones_cliente`. |
| 10 | `estado_suscripcion` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [estado_suscripcion]=N'PAGO_FALLIDO' OR [estado_suscripcion]=N'CANCELADA' OR [estado_suscripcion]=N'PAUSADA' OR [estado_suscripcion]=N'ACTIVA'; [estado_suscripcion]=N'PAGO_FALLIDO' OR [estado_suscripcion]=N'CANCELADA' OR [estado_suscripcion]=N'PAUSADA' OR [estado_suscripcion]=N'ACTIVA'; [estado_suscripcion]=N'PAGO_FALLIDO' OR [estado_suscripcion]=N'CANCELADA' OR [estado_suscripcion]=N'PAUSADA' OR [estado_suscripcion]=N'ACTIVA'; [estado_suscripcion]=N'PAGO_FALLIDO' OR [estado_suscripcion]=N'CANCELADA' OR [estado_suscripcion]=N'PAUSADA' OR [estado_suscripcion]=N'ACTIVA'` | Atributo `estado_suscripcion` perteneciente a la entidad `ventas.suscripciones_cliente`. |
| 11 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 12 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 13 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 14 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 15 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 16 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 17 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_suscripciones_cliente] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_sc_folio] UNIQUE ([folio_suscripcion])`
- `CONSTRAINT [CK_ventas_sc_est] CHECK ([estado_suscripcion]=N'PAGO_FALLIDO' OR [estado_suscripcion]=N'CANCELADA' OR [estado_suscripcion]=N'PAUSADA' OR [estado_suscripcion]=N'ACTIVA')`

---

### FICHA 060: `ventas.suscripciones_items`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Intermedia $N:M$
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Productos incluidos a precio congelado en la suscripción.
- **Columnas:** `12` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_suscripcion_cliente` | `BIGINT` | `bigint` | NO | `FK → ventas.suscripciones_cliente(ID) / UQ` | Operativo | `UQ compuesta (id_suscripcion_cliente, id_variante_sku); REF: ventas.suscripciones_cliente(ID)` | Llave foránea que referencia la entidad `ventas.suscripciones_cliente` manteniendo integridad referencial. |
| 03 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID) / UQ` | Operativo | `UQ compuesta (id_suscripcion_cliente, id_variante_sku); REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 04 | `cantidad` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [cantidad]>=(1)` | Atributo `cantidad` perteneciente a la entidad `ventas.suscripciones_items`. |
| 05 | `precio_congelado_suscripcion` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `precio_congelado_suscripcion` perteneciente a la entidad `ventas.suscripciones_items`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_suscripciones_items] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_si_susc_sku] UNIQUE ([ID_suscripcion_cliente], [ID_variante_sku])`
- `CONSTRAINT [CK_ventas_si_cant] CHECK ([cantidad]>=(1))`

---

### FICHA 061: `ventas.suscripciones_calendario_entregas`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Cronograma de despachos periódicos proyectados.
- **Columnas:** `12` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_suscripcion_cliente` | `BIGINT` | `bigint CONSTRAINT suscripciones_calendario_entreg_id_suscripcion_cliente_not_null` | NO | `FK → ventas.suscripciones_cliente(ID) / UQ` | Operativo | `UQ compuesta (id_suscripcion_cliente, numero_ciclo_periodo); REF: ventas.suscripciones_cliente(ID)` | Llave foránea que referencia la entidad `ventas.suscripciones_cliente` manteniendo integridad referencial. |
| 03 | `fecha_programada_despacho` | `DATE` | `date CONSTRAINT suscripciones_calendario_ent_fecha_programada_despacho_not_null` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a programada despacho. |
| 04 | `numero_ciclo_periodo` | `INT` | `integer` | NO | `UQ` | Operativo | `UQ compuesta (id_suscripcion_cliente, numero_ciclo_periodo)` | Atributo `numero_ciclo_periodo` perteneciente a la entidad `ventas.suscripciones_calendario_entregas`. |
| 05 | `estado_despacho` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `CHECK: [estado_despacho]=N'OMITIDO_POR_CLIENTE' OR [estado_despacho]=N'DESPACHADO' OR [estado_despacho]=N'COBRADO_PROCESANDO' OR [estado_despacho]=N'PROGRAMADO'; [estado_despacho]=N'OMITIDO_POR_CLIENTE' OR [estado_despacho]=N'DESPACHADO' OR [estado_despacho]=N'COBRADO_PROCESANDO' OR [estado_despacho]=N'PROGRAMADO'; [estado_despacho]=N'OMITIDO_POR_CLIENTE' OR [estado_despacho]=N'DESPACHADO' OR [estado_despacho]=N'COBRADO_PROCESANDO' OR [estado_despacho]=N'PROGRAMADO'; [estado_despacho]=N'OMITIDO_POR_CLIENTE' OR [estado_despacho]=N'DESPACHADO' OR [estado_despacho]=N'COBRADO_PROCESANDO' OR [estado_despacho]=N'PROGRAMADO'` | Atributo `estado_despacho` perteneciente a la entidad `ventas.suscripciones_calendario_entregas`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_suscripciones_cal] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_sce_susc_ciclo] UNIQUE ([ID_suscripcion_cliente], [numero_ciclo_periodo])`
- `CONSTRAINT [CK_ventas_sce_est] CHECK ([estado_despacho]=N'OMITIDO_POR_CLIENTE' OR [estado_despacho]=N'DESPACHADO' OR [estado_despacho]=N'COBRADO_PROCESANDO' OR [estado_despacho]=N'PROGRAMADO')`

---

### FICHA 062: `ventas.suscripciones_bitacora_estados`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Bitácora
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Registro histórico de pausas, reactivaciones y cancelaciones.
- **Columnas:** `13` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_suscripcion_cliente` | `BIGINT` | `bigint` | NO | `FK → ventas.suscripciones_cliente(ID)` | Operativo | `REF: ventas.suscripciones_cliente(ID)` | Llave foránea que referencia la entidad `ventas.suscripciones_cliente` manteniendo integridad referencial. |
| 03 | `estado_anterior` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `-` | Atributo `estado_anterior` perteneciente a la entidad `ventas.suscripciones_bitacora_estados`. |
| 04 | `estado_nuevo` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `-` | Atributo `estado_nuevo` perteneciente a la entidad `ventas.suscripciones_bitacora_estados`. |
| 05 | `motivo_cambio` | `NVARCHAR(255)` | `character varying(255)` | NO | `-` | Operativo | `-` | Atributo `motivo_cambio` perteneciente a la entidad `ventas.suscripciones_bitacora_estados`. |
| 06 | `fecha_cambio` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a cambio. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_suscripciones_bitacora] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 063: `ventas.regalos_por_compra_gwp`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Promociones de muestras gratis (Gift With Purchase) por monto mínimo.
- **Columnas:** `16` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_promocion_gwp` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para promocion gwp. |
| 03 | `nombre_promocion` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `nombre_promocion` perteneciente a la entidad `ventas.regalos_por_compra_gwp`. |
| 04 | `monto_minimo_requerido` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `monto_minimo_requerido` perteneciente a la entidad `ventas.regalos_por_compra_gwp`. |
| 05 | `ID_variante_sku_regalo` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID)` | Operativo | `REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 06 | `fecha_inicio` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a inicio. |
| 07 | `fecha_fin` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a fin. |
| 08 | `stock_maximo_regalos` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `stock_maximo_regalos` perteneciente a la entidad `ventas.regalos_por_compra_gwp`. |
| 09 | `regalos_entregados` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `regalos_entregados` perteneciente a la entidad `ventas.regalos_por_compra_gwp`. |
| 10 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 11 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 12 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 13 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 14 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 15 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 16 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_regalos_gwp] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_gwp_codigo] UNIQUE ([codigo_promocion_gwp])`

---

### FICHA 064: `ventas.ordenes`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Maestra Transaccional
- **Clasificación LFPDPPP:** Dato Personal / Financiero — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Encabezado principal de la orden de compra con subtotales y totales.
- **Columnas:** `22` | **Restricciones:** `5`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `folio_orden` | `NVARCHAR(40)` | `character varying(40)` | NO | `UQ` | Operativo | `UNIQUE` | Folio comercial único de la orden de compra generada en el e-commerce. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 04 | `ID_estado_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.estados_orden(ID)` | Operativo | `REF: ventas.estados_orden(ID)` | Llave foránea que referencia la entidad `ventas.estados_orden` manteniendo integridad referencial. |
| 05 | `ID_motivo_cancelacion` | `BIGINT` | `bigint` | SÍ | `FK → ventas.motivos_cancelacion_orden(ID)` | Operativo | `REF: ventas.motivos_cancelacion_orden(ID)` | Llave foránea que referencia la entidad `ventas.motivos_cancelacion_orden` manteniendo integridad referencial. |
| 06 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_direccion_envio</span> | `BIGINT` | `bigint` | NO | `FK → clientes.direcciones(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.direcciones(ID)` | Llave foránea que referencia la entidad `clientes.direcciones` manteniendo integridad referencial. |
| 07 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_direccion_facturacion</span> | `BIGINT` | `bigint` | SÍ | `FK → clientes.direcciones(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.direcciones(ID)` | Llave foránea que referencia la entidad `clientes.direcciones` manteniendo integridad referencial. |
| 08 | `fecha_orden` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a orden. |
| 09 | `subtotal_bruto` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [subtotal_bruto]>=(0)` | Importe acumulado antes de descuentos e impuestos. |
| 10 | `total_descuentos` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `DEFAULT 0.00` | Suma total de descuentos y cupones aplicados. |
| 11 | `total_impuestos_iva` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [total_impuestos_iva]>=(0)` | Monto total de IVA calculado sobre la operación. |
| 12 | `costo_envio` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `DEFAULT 0.00` | Atributo `costo_envio` perteneciente a la entidad `ventas.ordenes`. |
| 13 | `total_neto` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [total_neto]>(0)` | Importe neto final a pagar por el cliente. |
| 14 | `moneda` | `VARCHAR(3)` | `character varying(3)` | NO | `-` | Operativo | `DEFAULT 'MXN'` | Atributo `moneda` perteneciente a la entidad `ventas.ordenes`. |
| 15 | `requiere_factura` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si requiere factura. |
| 16 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 17 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 18 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 19 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 20 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 21 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 22 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_ordenes] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_ord_folio] UNIQUE ([folio_orden])`
- `CONSTRAINT [CK_ventas_ord_iva] CHECK ([total_impuestos_iva]>=(0))`
- `CONSTRAINT [CK_ventas_ord_sub] CHECK ([subtotal_bruto]>=(0))`
- `CONSTRAINT [CK_ventas_ord_total] CHECK ([total_neto]>(0))`

---

### FICHA 065: `ventas.ordenes_detalles`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Partidas de productos comprados, precios históricos e IVA desglosado.
- **Columnas:** `19` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID) / UQ` | Operativo | `UQ compuesta (id_orden, numero_partida); REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 03 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID)` | Operativo | `REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 04 | `numero_partida` | `INT` | `integer` | NO | `UQ` | Operativo | `UQ compuesta (id_orden, numero_partida)` | Atributo `numero_partida` perteneciente a la entidad `ventas.ordenes_detalles`. |
| 05 | `cantidad_comprada` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [cantidad_comprada]>=(1)` | Atributo `cantidad_comprada` perteneciente a la entidad `ventas.ordenes_detalles`. |
| 06 | `precio_unitario_venta` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `precio_unitario_venta` perteneciente a la entidad `ventas.ordenes_detalles`. |
| 07 | `costo_unitario_historico` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `costo_unitario_historico` perteneciente a la entidad `ventas.ordenes_detalles`. |
| 08 | `monto_descuento_aplicado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `DEFAULT 0.00` | Atributo `monto_descuento_aplicado` perteneciente a la entidad `ventas.ordenes_detalles`. |
| 09 | `subtotal_linea` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `subtotal_linea` perteneciente a la entidad `ventas.ordenes_detalles`. |
| 10 | `tasa_iva_porcentual` | `DECIMAL(5, 2)` | `numeric(5,2)` | NO | `-` | Operativo | `DEFAULT 16.00` | Atributo `tasa_iva_porcentual` perteneciente a la entidad `ventas.ordenes_detalles`. |
| 11 | `monto_iva_linea` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `monto_iva_linea` perteneciente a la entidad `ventas.ordenes_detalles`. |
| 12 | `total_linea` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `total_linea` perteneciente a la entidad `ventas.ordenes_detalles`. |
| 13 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 14 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 15 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 16 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 17 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 18 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 19 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_ordenes_detalles] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_od_partida] UNIQUE ([ID_orden], [numero_partida])`
- `CONSTRAINT [CK_ventas_od_cant] CHECK ([cantidad_comprada]>=(1))`

---

### FICHA 066: `ventas.ordenes_historial_estados`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Bitácora
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Trazabilidad temporal de cada cambio de estatus de la orden.
- **Columnas:** `12` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID)` | Operativo | `REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 03 | `ID_estado_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.estados_orden(ID)` | Operativo | `REF: ventas.estados_orden(ID)` | Llave foránea que referencia la entidad `ventas.estados_orden` manteniendo integridad referencial. |
| 04 | `comentario_operativo` | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | Operativo | `-` | Atributo `comentario_operativo` perteneciente a la entidad `ventas.ordenes_historial_estados`. |
| 05 | `fecha_registro` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a registro. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_ordenes_historial] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 067: `ventas.ordenes_splits_almacen`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** División de una orden cuando se surte desde múltiples almacenes.
- **Columnas:** `11` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID)` | Operativo | `REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 03 | `sub_folio_split` | `NVARCHAR(45)` | `character varying(45)` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `sub_folio_split` perteneciente a la entidad `ventas.ordenes_splits_almacen`. |
| 04 | `estado_split` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `CHECK: [estado_split]=N'EN_RUTA' OR [estado_split]=N'EMPAQUETADO' OR [estado_split]=N'SURTIENDO' OR [estado_split]=N'ASIGNADO' OR [estado_split]=N'PENDIENTE'; [estado_split]=N'EN_RUTA' OR [estado_split]=N'EMPAQUETADO' OR [estado_split]=N'SURTIENDO' OR [estado_split]=N'ASIGNADO' OR [estado_split]=N'PENDIENTE'; [estado_split]=N'EN_RUTA' OR [estado_split]=N'EMPAQUETADO' OR [estado_split]=N'SURTIENDO' OR [estado_split]=N'ASIGNADO' OR [estado_split]=N'PENDIENTE'; [estado_split]=N'EN_RUTA' OR [estado_split]=N'EMPAQUETADO' OR [estado_split]=N'SURTIENDO' OR [estado_split]=N'ASIGNADO' OR [estado_split]=N'PENDIENTE'; [estado_split]=N'EN_RUTA' OR [estado_split]=N'EMPAQUETADO' OR [estado_split]=N'SURTIENDO' OR [estado_split]=N'ASIGNADO' OR [estado_split]=N'PENDIENTE'` | Atributo `estado_split` perteneciente a la entidad `ventas.ordenes_splits_almacen`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_ordenes_splits] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_osa_subfolio] UNIQUE ([sub_folio_split])`
- `CONSTRAINT [CK_ventas_osa_est] CHECK ([estado_split]=N'EN_RUTA' OR [estado_split]=N'EMPAQUETADO' OR [estado_split]=N'SURTIENDO' OR [estado_split]=N'ASIGNADO' OR [estado_split]=N'PENDIENTE')`

---

### FICHA 068: `ventas.ordenes_impuestos`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Fiscal — Sin datos personales directos
- **Propósito Funcional:** Desglose oficial de impuestos gravados (IVA 16%, IEPS).
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID)` | Operativo | `REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 03 | `tipo_impuesto` | `VARCHAR(10)` | `character varying(10)` | NO | `-` | Operativo | `CHECK: [tipo_impuesto]='003_IEPS' OR [tipo_impuesto]='002_IVA'; [tipo_impuesto]='003_IEPS' OR [tipo_impuesto]='002_IVA'` | Atributo `tipo_impuesto` perteneciente a la entidad `ventas.ordenes_impuestos`. |
| 04 | `tasa_o_cuota` | `DECIMAL(6, 4)` | `numeric(6,4)` | NO | `-` | Operativo | `-` | Atributo `tasa_o_cuota` perteneciente a la entidad `ventas.ordenes_impuestos`. |
| 05 | `base_gravable` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `base_gravable` perteneciente a la entidad `ventas.ordenes_impuestos`. |
| 06 | `importe_impuesto` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `importe_impuesto` perteneciente a la entidad `ventas.ordenes_impuestos`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_ordenes_impuestos] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_ventas_oi_tipo] CHECK ([tipo_impuesto]='003_IEPS' OR [tipo_impuesto]='002_IVA')`

---

### FICHA 069: `ventas.ordenes_descuentos`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Descuentos y cupones aplicados a nivel de orden.
- **Columnas:** `12` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID)` | Operativo | `REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 03 | `ID_tipo_descuento` | `BIGINT` | `bigint` | NO | `FK → ventas.tipos_descuento(ID)` | Operativo | `REF: ventas.tipos_descuento(ID)` | Llave foránea que referencia la entidad `ventas.tipos_descuento` manteniendo integridad referencial. |
| 04 | `codigo_promocion_aplicado` | `NVARCHAR(40)` | `character varying(40)` | NO | `-` | Operativo | `-` | Código identificador único de negocio para promocion aplicado. |
| 05 | `monto_descontado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `monto_descontado` perteneciente a la entidad `ventas.ordenes_descuentos`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_ordenes_descuentos] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 070: `ventas.ordenes_notas_instrucciones`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Indicaciones para paquetería, empaque ecológico y dedicatorias de regalo.
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID) / UQ` | Operativo | `UNIQUE; REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 03 | `es_para_regalo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es para regalo. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 mensaje_tarjeta_regalo</span> | `NVARCHAR(300)` | `character varying(300)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `mensaje_tarjeta_regalo` perteneciente a la entidad `ventas.ordenes_notas_instrucciones`. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 instrucciones_entrega_repartidor</span> | `NVARCHAR(300)` | `character varying(300)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `instrucciones_entrega_repartidor` perteneciente a la entidad `ventas.ordenes_notas_instrucciones`. |
| 06 | `empaque_especial_ecologico` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Atributo `empaque_especial_ecologico` perteneciente a la entidad `ventas.ordenes_notas_instrucciones`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_ordenes_notas] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_oni_orden] UNIQUE ([ID_orden])`

---

### FICHA 071: `ventas.reservas_temporales_stock`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Bloqueo temporal de inventario durante el proceso de pago (15 min).
- **Columnas:** `14` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_carrito` | `BIGINT` | `bigint` | NO | `FK → ventas.carritos(ID)` | Operativo | `REF: ventas.carritos(ID)` | Llave foránea que referencia la entidad `ventas.carritos` manteniendo integridad referencial. |
| 03 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID)` | Operativo | `REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 04 | `cantidad_reservada` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [cantidad_reservada]>=(1)` | Atributo `cantidad_reservada` perteneciente a la entidad `ventas.reservas_temporales_stock`. |
| 05 | `fecha_reserva` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a reserva. |
| 06 | `fecha_expiracion_reserva` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a expiracion reserva. |
| 07 | `liberada` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `liberada` perteneciente a la entidad `ventas.reservas_temporales_stock`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_reservas_stock] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_ventas_rts_cant] CHECK ([cantidad_reservada]>=(1))`

---

### FICHA 072: `ventas.afiliados_influencers`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Dato Personal / Financiero — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Creadores de contenido afiliados con código y CLABE de dispersión.
- **Columnas:** `13` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_afiliado` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para afiliado. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_usuario</span> | `BIGINT` | `bigint` | NO | `FK → seguridad.usuarios(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: seguridad.usuarios(ID)` | Llave foránea que referencia la entidad `seguridad.usuarios` manteniendo integridad referencial. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 nombre_canal_red_social</span> | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `nombre_canal_red_social` perteneciente a la entidad `ventas.afiliados_influencers`. |
| 05 | `porcentaje_comision` | `DECIMAL(5, 2)` | `numeric(5,2)` | NO | `-` | Operativo | `CHECK: [porcentaje_comision]>=(1.00) AND [porcentaje_comision]<=(30.00); [porcentaje_comision]>=(1.00) AND [porcentaje_comision]<=(30.00)` | Atributo `porcentaje_comision` perteneciente a la entidad `ventas.afiliados_influencers`. |
| 06 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 clabe_interbancaria</span> | `VARCHAR(18)` | `character varying(18)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `clabe_interbancaria` perteneciente a la entidad `ventas.afiliados_influencers`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_afiliados] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_ai_codigo] UNIQUE ([codigo_afiliado])`
- `CONSTRAINT [CK_ventas_ai_com] CHECK ([porcentaje_comision]>=(1.00) AND [porcentaje_comision]<=(30.00))`

---

### FICHA 073: `ventas.comisiones_afiliados`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Financiero — Sin datos personales directos
- **Propósito Funcional:** Cálculo de comisiones devengadas por venta de cosméticos.
- **Columnas:** `14` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_afiliado` | `BIGINT` | `bigint` | NO | `FK → ventas.afiliados_influencers(ID)` | Operativo | `REF: ventas.afiliados_influencers(ID)` | Llave foránea que referencia la entidad `ventas.afiliados_influencers` manteniendo integridad referencial. |
| 03 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID) / UQ` | Operativo | `UNIQUE; REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 04 | `monto_base_calculo` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `monto_base_calculo` perteneciente a la entidad `ventas.comisiones_afiliados`. |
| 05 | `monto_comision` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `monto_comision` perteneciente a la entidad `ventas.comisiones_afiliados`. |
| 06 | `estado_pago` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [estado_pago]=N'CANCELADA_POR_DEVOLUCION' OR [estado_pago]=N'PAGADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE'; [estado_pago]=N'CANCELADA_POR_DEVOLUCION' OR [estado_pago]=N'PAGADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE'; [estado_pago]=N'CANCELADA_POR_DEVOLUCION' OR [estado_pago]=N'PAGADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE'; [estado_pago]=N'CANCELADA_POR_DEVOLUCION' OR [estado_pago]=N'PAGADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE'` | Atributo `estado_pago` perteneciente a la entidad `ventas.comisiones_afiliados`. |
| 07 | `fecha_dispersion_pago` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Marca temporal correspondiente a dispersion pago. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_ventas_comisiones] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_ventas_ca_orden] UNIQUE ([ID_orden])`
- `CONSTRAINT [CK_ventas_ca_est] CHECK ([estado_pago]=N'CANCELADA_POR_DEVOLUCION' OR [estado_pago]=N'PAGADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE')`

---

### FICHA 074: `pagos.proveedores_pasarela`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Catálogo (13)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Conectores API (Stripe, MercadoPago, PayPal, SPEI).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_pasarela` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para pasarela. |
| 03 | `nombre_comercial` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `nombre_comercial` perteneciente a la entidad `pagos.proveedores_pasarela`. |
| 04 | `url_webhook` | `NVARCHAR(250)` | `character varying(250)` | NO | `-` | Operativo | `-` | Atributo `url_webhook` perteneciente a la entidad `pagos.proveedores_pasarela`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_proveedores_pasarela] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_pagos_pp_codigo] UNIQUE ([codigo_pasarela])`

---

### FICHA 075: `pagos.metodos_pago`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Catálogo (14)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Métodos soportados (Crédito, Débito, SPEI, Billetera, Puntos).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_metodo` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para metodo. |
| 03 | `nombre_metodo` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `nombre_metodo` perteneciente a la entidad `pagos.metodos_pago`. |
| 04 | `comision_porcentual_fija` | `DECIMAL(5, 2)` | `numeric(5,2)` | NO | `-` | Operativo | `DEFAULT 2.90` | Atributo `comision_porcentual_fija` perteneciente a la entidad `pagos.metodos_pago`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_metodos_pago] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_pagos_mp_codigo] UNIQUE ([codigo_metodo])`

---

### FICHA 076: `pagos.transacciones`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Maestra Transaccional
- **Clasificación LFPDPPP:** Financiero — Sin datos personales directos
- **Propósito Funcional:** Registro central de cobros con folio bancario y estado de pago.
- **Columnas:** `18` | **Restricciones:** `4`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `folio_transaccion` | `NVARCHAR(45)` | `character varying(45)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de transaccion. |
| 03 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID)` | Operativo | `REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 04 | `ID_proveedor_pasarela` | `BIGINT` | `bigint` | NO | `FK → pagos.proveedores_pasarela(ID)` | Operativo | `REF: pagos.proveedores_pasarela(ID)` | Llave foránea que referencia la entidad `pagos.proveedores_pasarela` manteniendo integridad referencial. |
| 05 | `ID_metodo_pago` | `BIGINT` | `bigint` | NO | `FK → pagos.metodos_pago(ID)` | Operativo | `REF: pagos.metodos_pago(ID)` | Llave foránea que referencia la entidad `pagos.metodos_pago` manteniendo integridad referencial. |
| 06 | `id_transaccion_externa_pasarela` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `id_transaccion_externa_pasarela` perteneciente a la entidad `pagos.transacciones`. |
| 07 | `monto_transaccion` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [monto_transaccion]>(0)` | Atributo `monto_transaccion` perteneciente a la entidad `pagos.transacciones`. |
| 08 | `moneda` | `VARCHAR(3)` | `character varying(3)` | NO | `-` | Operativo | `DEFAULT 'MXN'` | Atributo `moneda` perteneciente a la entidad `pagos.transacciones`. |
| 09 | `estado_pago` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [estado_pago]=N'EN_MEDIACION' OR [estado_pago]=N'CANCELADA' OR [estado_pago]=N'RECHAZADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE'; [estado_pago]=N'EN_MEDIACION' OR [estado_pago]=N'CANCELADA' OR [estado_pago]=N'RECHAZADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE'; [estado_pago]=N'EN_MEDIACION' OR [estado_pago]=N'CANCELADA' OR [estado_pago]=N'RECHAZADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE'; [estado_pago]=N'EN_MEDIACION' OR [estado_pago]=N'CANCELADA' OR [estado_pago]=N'RECHAZADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE'; [estado_pago]=N'EN_MEDIACION' OR [estado_pago]=N'CANCELADA' OR [estado_pago]=N'RECHAZADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE'` | Atributo `estado_pago` perteneciente a la entidad `pagos.transacciones`. |
| 10 | `codigo_autorizacion_bancaria` | `NVARCHAR(30)` | `character varying(30)` | SÍ | `-` | Operativo | `-` | Código identificador único de negocio para autorizacion bancaria. |
| 11 | `fecha_pago_efectuado` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Marca temporal correspondiente a pago efectuado. |
| 12 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 13 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 14 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 15 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 16 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 17 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 18 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_transacciones] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_pagos_tx_folio] UNIQUE ([folio_transaccion])`
- `CONSTRAINT [CK_pagos_tx_est] CHECK ([estado_pago]=N'EN_MEDIACION' OR [estado_pago]=N'CANCELADA' OR [estado_pago]=N'RECHAZADA' OR [estado_pago]=N'APROBADA' OR [estado_pago]=N'PENDIENTE')`
- `CONSTRAINT [CK_pagos_tx_monto] CHECK ([monto_transaccion]>(0))`

---

### FICHA 077: `pagos.intentos_cobro`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Bitácora API
- **Clasificación LFPDPPP:** Financiero — Sin datos personales directos
- **Propósito Funcional:** Log de peticiones sanitizadas y respuestas HTTP de las pasarelas.
- **Columnas:** `15` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_transaccion` | `BIGINT` | `bigint` | NO | `FK → pagos.transacciones(ID)` | Operativo | `REF: pagos.transacciones(ID)` | Llave foránea que referencia la entidad `pagos.transacciones` manteniendo integridad referencial. |
| 03 | `numero_intento` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `numero_intento` perteneciente a la entidad `pagos.intentos_cobro`. |
| 04 | `codigo_respuesta_http` | `INT` | `integer` | NO | `-` | Operativo | `-` | Código identificador único de negocio para respuesta http. |
| 05 | `payload_solicitud_sanitizado` | `NVARCHAR(MAX)` | `text` | NO | `-` | Operativo | `-` | Atributo `payload_solicitud_sanitizado` perteneciente a la entidad `pagos.intentos_cobro`. |
| 06 | `payload_respuesta_pasarela` | `NVARCHAR(MAX)` | `text` | NO | `-` | Operativo | `-` | Atributo `payload_respuesta_pasarela` perteneciente a la entidad `pagos.intentos_cobro`. |
| 07 | `mensaje_error_banco` | `NVARCHAR(250)` | `character varying(250)` | SÍ | `-` | Operativo | `-` | Atributo `mensaje_error_banco` perteneciente a la entidad `pagos.intentos_cobro`. |
| 08 | `fecha_intento` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a intento. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_intentos_cobro] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 078: `pagos.split_multipagos`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Financiero — Sin datos personales directos
- **Propósito Funcional:** Soporte de pago combinado (ej. Tarjeta de crédito + Saldo Wallet).
- **Columnas:** `12` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID)` | Operativo | `REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 03 | `ID_metodo_pago` | `BIGINT` | `bigint` | NO | `FK → pagos.metodos_pago(ID)` | Operativo | `REF: pagos.metodos_pago(ID)` | Llave foránea que referencia la entidad `pagos.metodos_pago` manteniendo integridad referencial. |
| 04 | `monto_asignado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `monto_asignado` perteneciente a la entidad `pagos.split_multipagos`. |
| 05 | `referencia_comprobante` | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | Operativo | `-` | Atributo `referencia_comprobante` perteneciente a la entidad `pagos.split_multipagos`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_split_multipagos] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 079: `pagos.billetera_electronica`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Financiero — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Saldo a favor y monedero electrónico por cliente.
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID) / UQ` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `UNIQUE; REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 saldo_disponible</span> | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT 0.00` | Atributo `saldo_disponible` perteneciente a la entidad `pagos.billetera_electronica`. |
| 04 | `saldo_bloqueado_retenido` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `DEFAULT 0.00` | Atributo `saldo_bloqueado_retenido` perteneciente a la entidad `pagos.billetera_electronica`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_billetera] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_pagos_be_cliente] UNIQUE ([ID_cliente])`

---

### FICHA 080: `pagos.movimientos_billetera`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Financiero — Sin datos personales directos
- **Propósito Funcional:** Kardex de abonos, cargos y devoluciones a la billetera.
- **Columnas:** `14` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_billetera` | `BIGINT` | `bigint` | NO | `FK → pagos.billetera_electronica(ID)` | Operativo | `REF: pagos.billetera_electronica(ID)` | Llave foránea que referencia la entidad `pagos.billetera_electronica` manteniendo integridad referencial. |
| 03 | `tipo_movimiento` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [tipo_movimiento]=N'BONIFICACION_FIDELIDAD' OR [tipo_movimiento]=N'REEMBOLSO_DEVOLUCION' OR [tipo_movimiento]=N'PAGO_ORDEN' OR [tipo_movimiento]=N'CARGA_SALDO'; [tipo_movimiento]=N'BONIFICACION_FIDELIDAD' OR [tipo_movimiento]=N'REEMBOLSO_DEVOLUCION' OR [tipo_movimiento]=N'PAGO_ORDEN' OR [tipo_movimiento]=N'CARGA_SALDO'; [tipo_movimiento]=N'BONIFICACION_FIDELIDAD' OR [tipo_movimiento]=N'REEMBOLSO_DEVOLUCION' OR [tipo_movimiento]=N'PAGO_ORDEN' OR [tipo_movimiento]=N'CARGA_SALDO'; [tipo_movimiento]=N'BONIFICACION_FIDELIDAD' OR [tipo_movimiento]=N'REEMBOLSO_DEVOLUCION' OR [tipo_movimiento]=N'PAGO_ORDEN' OR [tipo_movimiento]=N'CARGA_SALDO'` | Atributo `tipo_movimiento` perteneciente a la entidad `pagos.movimientos_billetera`. |
| 04 | `monto` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [monto]>(0)` | Atributo `monto` perteneciente a la entidad `pagos.movimientos_billetera`. |
| 05 | `saldo_anterior` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `saldo_anterior` perteneciente a la entidad `pagos.movimientos_billetera`. |
| 06 | `saldo_posterior` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `saldo_posterior` perteneciente a la entidad `pagos.movimientos_billetera`. |
| 07 | `descripcion_motivo` | `NVARCHAR(200)` | `character varying(200)` | NO | `-` | Operativo | `-` | Atributo `descripcion_motivo` perteneciente a la entidad `pagos.movimientos_billetera`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_movimientos_billetera] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_pagos_mb_monto] CHECK ([monto]>(0))`
- `CONSTRAINT [CK_pagos_mb_tipo] CHECK ([tipo_movimiento]=N'BONIFICACION_FIDELIDAD' OR [tipo_movimiento]=N'REEMBOLSO_DEVOLUCION' OR [tipo_movimiento]=N'PAGO_ORDEN' OR [tipo_movimiento]=N'CARGA_SALDO')`

---

### FICHA 081: `pagos.tarjetas_regalo_giftcards`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Financiero — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Tarjetas de regalo digitales con código cifrado y saldo.
- **Columnas:** `13` | **Restricciones:** `4`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 codigo_giftcard_hash</span> | `NVARCHAR(128)` | `character varying(128)` | NO | `UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UNIQUE` | Código identificador único de negocio para giftcard hash. |
| 03 | `monto_inicial` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [monto_inicial]>(0)` | Atributo `monto_inicial` perteneciente a la entidad `pagos.tarjetas_regalo_giftcards`. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 saldo_actual</span> | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `CHECK: [saldo_actual]>=(0)` | Atributo `saldo_actual` perteneciente a la entidad `pagos.tarjetas_regalo_giftcards`. |
| 05 | `fecha_vencimiento` | `DATE` | `date` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a vencimiento. |
| 06 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente_comprador</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_giftcards] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_pagos_gc_hash] UNIQUE ([codigo_giftcard_hash])`
- `CONSTRAINT [CK_pagos_gc_ini] CHECK ([monto_inicial]>(0))`
- `CONSTRAINT [CK_pagos_gc_saldo] CHECK ([saldo_actual]>=(0))`

---

### FICHA 082: `pagos.redenciones_giftcards`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Financiero — Sin datos personales directos
- **Propósito Funcional:** Aplicación del saldo de giftcards en el pago de pedidos.
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_giftcard` | `BIGINT` | `bigint` | NO | `FK → pagos.tarjetas_regalo_giftcards(ID)` | Operativo | `REF: pagos.tarjetas_regalo_giftcards(ID)` | Llave foránea que referencia la entidad `pagos.tarjetas_regalo_giftcards` manteniendo integridad referencial. |
| 03 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID)` | Operativo | `REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 04 | `monto_redimido` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [monto_redimido]>(0)` | Atributo `monto_redimido` perteneciente a la entidad `pagos.redenciones_giftcards`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_redenciones_giftcard] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_pagos_rg_monto] CHECK ([monto_redimido]>(0))`

---

### FICHA 083: `pagos.reglas_antifraude`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Ciberseguridad — Sin datos personales directos
- **Propósito Funcional:** Reglas de score de riesgo (IP sospechosa, montos altos, país emisor).
- **Columnas:** `12` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_regla` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para regla. |
| 03 | `descripcion` | `NVARCHAR(200)` | `character varying(200)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `pagos.reglas_antifraude`. |
| 04 | `puntaje_riesgo_asignado` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [puntaje_riesgo_asignado]>=(1) AND [puntaje_riesgo_asignado]<=(100); [puntaje_riesgo_asignado]>=(1) AND [puntaje_riesgo_asignado]<=(100)` | Atributo `puntaje_riesgo_asignado` perteneciente a la entidad `pagos.reglas_antifraude`. |
| 05 | `bloqueo_automatico` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `bloqueo_automatico` perteneciente a la entidad `pagos.reglas_antifraude`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_reglas_antifraude] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_pagos_ra_codigo] UNIQUE ([codigo_regla])`
- `CONSTRAINT [CK_pagos_ra_pts] CHECK ([puntaje_riesgo_asignado]>=(1) AND [puntaje_riesgo_asignado]<=(100))`

---

### FICHA 084: `pagos.evaluaciones_antifraude`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Ciberseguridad — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Evaluación de riesgo transaccional previo al cobro bancario.
- **Columnas:** `15` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID) / UQ` | Operativo | `UNIQUE; REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 03 | `ID_regla_antifraude` | `BIGINT` | `bigint` | SÍ | `FK → pagos.reglas_antifraude(ID)` | Operativo | `REF: pagos.reglas_antifraude(ID)` | Llave foránea que referencia la entidad `pagos.reglas_antifraude` manteniendo integridad referencial. |
| 04 | `score_riesgo_total` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `score_riesgo_total` perteneciente a la entidad `pagos.evaluaciones_antifraude`. |
| 05 | `nivel_riesgo` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [nivel_riesgo]=N'CRITICO_RECHAZADO' OR [nivel_riesgo]=N'ALTO_REQUERIR_3DS' OR [nivel_riesgo]=N'MEDIO' OR [nivel_riesgo]=N'BAJO'; [nivel_riesgo]=N'CRITICO_RECHAZADO' OR [nivel_riesgo]=N'ALTO_REQUERIR_3DS' OR [nivel_riesgo]=N'MEDIO' OR [nivel_riesgo]=N'BAJO'; [nivel_riesgo]=N'CRITICO_RECHAZADO' OR [nivel_riesgo]=N'ALTO_REQUERIR_3DS' OR [nivel_riesgo]=N'MEDIO' OR [nivel_riesgo]=N'BAJO'; [nivel_riesgo]=N'CRITICO_RECHAZADO' OR [nivel_riesgo]=N'ALTO_REQUERIR_3DS' OR [nivel_riesgo]=N'MEDIO' OR [nivel_riesgo]=N'BAJO'` | Atributo `nivel_riesgo` perteneciente a la entidad `pagos.evaluaciones_antifraude`. |
| 06 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ip_origen</span> | `NVARCHAR(45)` | `character varying(45)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `ip_origen` perteneciente a la entidad `pagos.evaluaciones_antifraude`. |
| 07 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 distancia_geografica_km</span> | `INT` | `integer` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `distancia_geografica_km` perteneciente a la entidad `pagos.evaluaciones_antifraude`. |
| 08 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 dispositivo_sospechoso</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `DEFAULT 0` | Atributo `dispositivo_sospechoso` perteneciente a la entidad `pagos.evaluaciones_antifraude`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_evaluaciones_fraude] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_pagos_ea_orden] UNIQUE ([ID_orden])`
- `CONSTRAINT [CK_pagos_ea_nivel] CHECK ([nivel_riesgo]=N'CRITICO_RECHAZADO' OR [nivel_riesgo]=N'ALTO_REQUERIR_3DS' OR [nivel_riesgo]=N'MEDIO' OR [nivel_riesgo]=N'BAJO')`

---

### FICHA 085: `pagos.contracargos_chargebacks`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Financiero / Legal — Sin datos personales directos
- **Propósito Funcional:** Gestión de disputas bancarias por cargos no reconocidos.
- **Columnas:** `15` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_transaccion` | `BIGINT` | `bigint` | NO | `FK → pagos.transacciones(ID)` | Operativo | `REF: pagos.transacciones(ID)` | Llave foránea que referencia la entidad `pagos.transacciones` manteniendo integridad referencial. |
| 03 | `folio_disputa_pasarela` | `NVARCHAR(60)` | `character varying(60)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de disputa pasarela. |
| 04 | `motivo_disputa` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `motivo_disputa` perteneciente a la entidad `pagos.contracargos_chargebacks`. |
| 05 | `monto_disputado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `monto_disputado` perteneciente a la entidad `pagos.contracargos_chargebacks`. |
| 06 | `fecha_notificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a notificacion. |
| 07 | `fecha_limite_evidencia` | `DATE` | `date` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a limite evidencia. |
| 08 | `estatus_disputa` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [estatus_disputa]=N'PERDIDA_POR_COMERCIO' OR [estatus_disputa]=N'GANADA_POR_COMERCIO' OR [estatus_disputa]=N'EN_REVISION' OR [estatus_disputa]=N'ABIERTA'; [estatus_disputa]=N'PERDIDA_POR_COMERCIO' OR [estatus_disputa]=N'GANADA_POR_COMERCIO' OR [estatus_disputa]=N'EN_REVISION' OR [estatus_disputa]=N'ABIERTA'; [estatus_disputa]=N'PERDIDA_POR_COMERCIO' OR [estatus_disputa]=N'GANADA_POR_COMERCIO' OR [estatus_disputa]=N'EN_REVISION' OR [estatus_disputa]=N'ABIERTA'; [estatus_disputa]=N'PERDIDA_POR_COMERCIO' OR [estatus_disputa]=N'GANADA_POR_COMERCIO' OR [estatus_disputa]=N'EN_REVISION' OR [estatus_disputa]=N'ABIERTA'` | Atributo `estatus_disputa` perteneciente a la entidad `pagos.contracargos_chargebacks`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_contracargos] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_pagos_cc_disputa] UNIQUE ([folio_disputa_pasarela])`
- `CONSTRAINT [CK_pagos_cc_est] CHECK ([estatus_disputa]=N'PERDIDA_POR_COMERCIO' OR [estatus_disputa]=N'GANADA_POR_COMERCIO' OR [estatus_disputa]=N'EN_REVISION' OR [estatus_disputa]=N'ABIERTA')`

---

### FICHA 086: `pagos.reembolsos_transaccion`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Financiero — Sin datos personales directos
- **Propósito Funcional:** Bitácora de devoluciones monetarias emitidas hacia pasarelas.
- **Columnas:** `13` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_transaccion` | `BIGINT` | `bigint` | NO | `FK → pagos.transacciones(ID)` | Operativo | `REF: pagos.transacciones(ID)` | Llave foránea que referencia la entidad `pagos.transacciones` manteniendo integridad referencial. |
| 03 | `folio_reembolso_pasarela` | `NVARCHAR(80)` | `character varying(80)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de reembolso pasarela. |
| 04 | `monto_reembolsado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [monto_reembolsado]>(0)` | Atributo `monto_reembolsado` perteneciente a la entidad `pagos.reembolsos_transaccion`. |
| 05 | `motivo_reembolso` | `NVARCHAR(250)` | `character varying(250)` | NO | `-` | Operativo | `-` | Atributo `motivo_reembolso` perteneciente a la entidad `pagos.reembolsos_transaccion`. |
| 06 | `fecha_reembolso` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a reembolso. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_pagos_reembolsos] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_pagos_reemb_folio] UNIQUE ([folio_reembolso_pasarela])`
- `CONSTRAINT [CK_pagos_reemb_monto] CHECK ([monto_reembolsado]>(0))`

---

### FICHA 087: `fiscal.regimenes_sat`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Catálogo (15)
- **Clasificación LFPDPPP:** Fiscal SAT — Sin datos personales directos
- **Propósito Funcional:** Catálogo oficial de regímenes fiscales del SAT (601, 605, 612, 626).
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `clave_regimen_sat` | `VARCHAR(4)` | `character varying(4)` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `clave_regimen_sat` perteneciente a la entidad `fiscal.regimenes_sat`. |
| 03 | `descripcion` | `NVARCHAR(200)` | `character varying(200)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `fiscal.regimenes_sat`. |
| 04 | `aplica_persona_fisica` | `BIT` | `boolean` | NO | `-` | Operativo | `-` | Atributo `aplica_persona_fisica` perteneciente a la entidad `fiscal.regimenes_sat`. |
| 05 | `aplica_persona_moral` | `BIT` | `boolean` | NO | `-` | Operativo | `-` | Atributo `aplica_persona_moral` perteneciente a la entidad `fiscal.regimenes_sat`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_fiscal_regimenes_sat] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_fiscal_rs_clave] UNIQUE ([clave_regimen_sat])`

---

### FICHA 088: `fiscal.usos_cfdi`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Catálogo (16)
- **Clasificación LFPDPPP:** Fiscal SAT — Sin datos personales directos
- **Propósito Funcional:** Catálogo oficial de Uso de CFDI (G01, G03, CP01, S01).
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `clave_uso_cfdi` | `VARCHAR(5)` | `character varying(5)` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `clave_uso_cfdi` perteneciente a la entidad `fiscal.usos_cfdi`. |
| 03 | `descripcion` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `fiscal.usos_cfdi`. |
| 04 | `aplica_fisica` | `BIT` | `boolean` | NO | `-` | Operativo | `-` | Atributo `aplica_fisica` perteneciente a la entidad `fiscal.usos_cfdi`. |
| 05 | `aplica_moral` | `BIT` | `boolean` | NO | `-` | Operativo | `-` | Atributo `aplica_moral` perteneciente a la entidad `fiscal.usos_cfdi`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_fiscal_usos_cfdi] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_fiscal_uc_clave] UNIQUE ([clave_uso_cfdi])`

---

### FICHA 089: `fiscal.datos_fiscales_cliente`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Fiscal / LFPDPPP — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** RFC, Razón Social, Domicilio Fiscal y Correo para facturación 4.0.
- **Columnas:** `15` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 rfc_emisor</span> | `VARCHAR(13)` | `character varying(13)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `rfc_emisor` perteneciente a la entidad `fiscal.datos_fiscales_cliente`. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 razon_social</span> | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `razon_social` perteneciente a la entidad `fiscal.datos_fiscales_cliente`. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 codigo_postal_fiscal</span> | `VARCHAR(10)` | `character varying(10)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Código identificador único de negocio para postal fiscal. |
| 06 | `ID_regimen_sat` | `BIGINT` | `bigint` | NO | `FK → fiscal.regimenes_sat(ID)` | Operativo | `REF: fiscal.regimenes_sat(ID)` | Llave foránea que referencia la entidad `fiscal.regimenes_sat` manteniendo integridad referencial. |
| 07 | `ID_uso_cfdi_predeterminado` | `BIGINT` | `bigint` | NO | `FK → fiscal.usos_cfdi(ID)` | Operativo | `REF: fiscal.usos_cfdi(ID)` | Llave foránea que referencia la entidad `fiscal.usos_cfdi` manteniendo integridad referencial. |
| 08 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 correo_envio_cfdi</span> | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `correo_envio_cfdi` perteneciente a la entidad `fiscal.datos_fiscales_cliente`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_fiscal_datos_fiscales] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 090: `fiscal.facturas_cfdi`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Maestra Transaccional
- **Clasificación LFPDPPP:** Fiscal SAT — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Facturas electrónicas timbradas con UUID SAT, sellos y XML/PDF.
- **Columnas:** `22` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID)` | Operativo | `REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_dato_fiscal</span> | `BIGINT` | `bigint` | NO | `FK → fiscal.datos_fiscales_cliente(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: fiscal.datos_fiscales_cliente(ID)` | Llave foránea que referencia la entidad `fiscal.datos_fiscales_cliente` manteniendo integridad referencial. |
| 04 | `serie_factura` | `VARCHAR(10)` | `character varying(10)` | NO | `-` | Operativo | `-` | Atributo `serie_factura` perteneciente a la entidad `fiscal.facturas_cfdi`. |
| 05 | `folio_factura` | `VARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `-` | Folio documental único asignado para trazabilidad de factura. |
| 06 | `uuid_sat_fiscal` | `UNIQUEIDENTIFIER` | `uuid` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `uuid_sat_fiscal` perteneciente a la entidad `fiscal.facturas_cfdi`. |
| 07 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 sello_digital_cfdi</span> | `NVARCHAR(MAX)` | `text` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `sello_digital_cfdi` perteneciente a la entidad `fiscal.facturas_cfdi`. |
| 08 | `sello_sat` | `NVARCHAR(MAX)` | `text` | NO | `-` | Operativo | `-` | Atributo `sello_sat` perteneciente a la entidad `fiscal.facturas_cfdi`. |
| 09 | `cadena_original_timbre` | `NVARCHAR(MAX)` | `text` | NO | `-` | Operativo | `-` | Atributo `cadena_original_timbre` perteneciente a la entidad `fiscal.facturas_cfdi`. |
| 10 | `numero_certificado_sat` | `VARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `-` | Atributo `numero_certificado_sat` perteneciente a la entidad `fiscal.facturas_cfdi`. |
| 11 | `fecha_timbrado` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a timbrado. |
| 12 | `monto_total_facturado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `monto_total_facturado` perteneciente a la entidad `fiscal.facturas_cfdi`. |
| 13 | `estado_cfdi` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [estado_cfdi]=N'ERROR_TIMBRADO' OR [estado_cfdi]=N'CANCELADA_SAT' OR [estado_cfdi]=N'TIMBRADA_VIGENTE'; [estado_cfdi]=N'ERROR_TIMBRADO' OR [estado_cfdi]=N'CANCELADA_SAT' OR [estado_cfdi]=N'TIMBRADA_VIGENTE'; [estado_cfdi]=N'ERROR_TIMBRADO' OR [estado_cfdi]=N'CANCELADA_SAT' OR [estado_cfdi]=N'TIMBRADA_VIGENTE'` | Atributo `estado_cfdi` perteneciente a la entidad `fiscal.facturas_cfdi`. |
| 14 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 xml_comprobante_url</span> | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `xml_comprobante_url` perteneciente a la entidad `fiscal.facturas_cfdi`. |
| 15 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 pdf_representacion_url</span> | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `pdf_representacion_url` perteneciente a la entidad `fiscal.facturas_cfdi`. |
| 16 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 17 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 18 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 19 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 20 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 21 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 22 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_fiscal_facturas] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_fiscal_fcfdi_uuid] UNIQUE ([uuid_sat_fiscal])`
- `CONSTRAINT [CK_fiscal_fcfdi_est] CHECK ([estado_cfdi]=N'ERROR_TIMBRADO' OR [estado_cfdi]=N'CANCELADA_SAT' OR [estado_cfdi]=N'TIMBRADA_VIGENTE')`

---

### FICHA 091: `fiscal.facturas_partidas`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Fiscal SAT — Sin datos personales directos
- **Propósito Funcional:** Conceptos facturados con clave SAT 53131600 (Cosméticos).
- **Columnas:** `15` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_factura` | `BIGINT` | `bigint` | NO | `FK → fiscal.facturas_cfdi(ID)` | Operativo | `REF: fiscal.facturas_cfdi(ID)` | Llave foránea que referencia la entidad `fiscal.facturas_cfdi` manteniendo integridad referencial. |
| 03 | `clave_producto_servicio_sat` | `VARCHAR(10)` | `character varying(10)` | NO | `-` | Operativo | `-` | Atributo `clave_producto_servicio_sat` perteneciente a la entidad `fiscal.facturas_partidas`. |
| 04 | `clave_unidad_sat` | `VARCHAR(5)` | `character varying(5)` | NO | `-` | Operativo | `-` | Atributo `clave_unidad_sat` perteneciente a la entidad `fiscal.facturas_partidas`. |
| 05 | `cantidad` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `cantidad` perteneciente a la entidad `fiscal.facturas_partidas`. |
| 06 | `valor_unitario` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `valor_unitario` perteneciente a la entidad `fiscal.facturas_partidas`. |
| 07 | `importe_neto` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `importe_neto` perteneciente a la entidad `fiscal.facturas_partidas`. |
| 08 | `objeto_impuesto` | `VARCHAR(3)` | `character varying(3)` | NO | `-` | Operativo | `DEFAULT '02'` | Atributo `objeto_impuesto` perteneciente a la entidad `fiscal.facturas_partidas`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_fiscal_facturas_partidas] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 092: `fiscal.complementos_pago`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Fiscal SAT — Sin datos personales directos
- **Propósito Funcional:** Recibos Electrónicos de Pago (REP) con UUID fiscal.
- **Columnas:** `15` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_factura` | `BIGINT` | `bigint` | NO | `FK → fiscal.facturas_cfdi(ID)` | Operativo | `REF: fiscal.facturas_cfdi(ID)` | Llave foránea que referencia la entidad `fiscal.facturas_cfdi` manteniendo integridad referencial. |
| 03 | `ID_transaccion` | `BIGINT` | `bigint` | NO | `FK → pagos.transacciones(ID)` | Operativo | `REF: pagos.transacciones(ID)` | Llave foránea que referencia la entidad `pagos.transacciones` manteniendo integridad referencial. |
| 04 | `uuid_sat_complemento` | `UNIQUEIDENTIFIER` | `uuid` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `uuid_sat_complemento` perteneciente a la entidad `fiscal.complementos_pago`. |
| 05 | `numero_parcialidad` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 1` | Atributo `numero_parcialidad` perteneciente a la entidad `fiscal.complementos_pago`. |
| 06 | `saldo_anterior` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `saldo_anterior` perteneciente a la entidad `fiscal.complementos_pago`. |
| 07 | `monto_pagado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `monto_pagado` perteneciente a la entidad `fiscal.complementos_pago`. |
| 08 | `saldo_insoluto` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `saldo_insoluto` perteneciente a la entidad `fiscal.complementos_pago`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_fiscal_complementos_pago] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_fiscal_cp_uuid] UNIQUE ([uuid_sat_complemento])`

---

### FICHA 093: `fiscal.notas_credito`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Fiscal SAT — Sin datos personales directos
- **Propósito Funcional:** CFDI de egreso por devoluciones de mercancía y cancelaciones.
- **Columnas:** `14` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_factura` | `BIGINT` | `bigint` | NO | `FK → fiscal.facturas_cfdi(ID)` | Operativo | `REF: fiscal.facturas_cfdi(ID)` | Llave foránea que referencia la entidad `fiscal.facturas_cfdi` manteniendo integridad referencial. |
| 03 | `uuid_sat_nota_credito` | `UNIQUEIDENTIFIER` | `uuid` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `uuid_sat_nota_credito` perteneciente a la entidad `fiscal.notas_credito`. |
| 04 | `motivo_devolucion_sat` | `VARCHAR(3)` | `character varying(3)` | NO | `-` | Operativo | `-` | Atributo `motivo_devolucion_sat` perteneciente a la entidad `fiscal.notas_credito`. |
| 05 | `subtotal_acreditado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `subtotal_acreditado` perteneciente a la entidad `fiscal.notas_credito`. |
| 06 | `iva_acreditado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `iva_acreditado` perteneciente a la entidad `fiscal.notas_credito`. |
| 07 | `total_acreditado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `total_acreditado` perteneciente a la entidad `fiscal.notas_credito`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_fiscal_notas_credito] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_fiscal_nc_uuid] UNIQUE ([uuid_sat_nota_credito])`

---

### FICHA 094: `fiscal.cancelaciones_cfdi`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Fiscal SAT — Sin datos personales directos
- **Propósito Funcional:** Motivos de cancelación SAT y acuses digitales de anulación.
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_factura` | `BIGINT` | `bigint` | NO | `FK → fiscal.facturas_cfdi(ID)` | Operativo | `REF: fiscal.facturas_cfdi(ID)` | Llave foránea que referencia la entidad `fiscal.facturas_cfdi` manteniendo integridad referencial. |
| 03 | `motivo_cancelacion_sat` | `VARCHAR(4)` | `character varying(4)` | NO | `-` | Operativo | `CHECK: [motivo_cancelacion_sat]='04' OR [motivo_cancelacion_sat]='03' OR [motivo_cancelacion_sat]='02' OR [motivo_cancelacion_sat]='01'; [motivo_cancelacion_sat]='04' OR [motivo_cancelacion_sat]='03' OR [motivo_cancelacion_sat]='02' OR [motivo_cancelacion_sat]='01'; [motivo_cancelacion_sat]='04' OR [motivo_cancelacion_sat]='03' OR [motivo_cancelacion_sat]='02' OR [motivo_cancelacion_sat]='01'; [motivo_cancelacion_sat]='04' OR [motivo_cancelacion_sat]='03' OR [motivo_cancelacion_sat]='02' OR [motivo_cancelacion_sat]='01'` | Atributo `motivo_cancelacion_sat` perteneciente a la entidad `fiscal.cancelaciones_cfdi`. |
| 04 | `uuid_sustitucion` | `UNIQUEIDENTIFIER` | `uuid` | SÍ | `-` | Operativo | `-` | Atributo `uuid_sustitucion` perteneciente a la entidad `fiscal.cancelaciones_cfdi`. |
| 05 | `acuse_cancelacion_sat` | `NVARCHAR(MAX)` | `text` | NO | `-` | Operativo | `-` | Atributo `acuse_cancelacion_sat` perteneciente a la entidad `fiscal.cancelaciones_cfdi`. |
| 06 | `fecha_solicitud_cancelacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a solicitud cancelacion. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_fiscal_cancelaciones] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_fiscal_ccfdi_mot] CHECK ([motivo_cancelacion_sat]='04' OR [motivo_cancelacion_sat]='03' OR [motivo_cancelacion_sat]='02' OR [motivo_cancelacion_sat]='01')`

---

### FICHA 095: `promos.campanias`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Campañas promocionales (Hot Sale, Black Friday Dermocosmético).
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_campania` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para campania. |
| 03 | `nombre_campania` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `nombre_campania` perteneciente a la entidad `promos.campanias`. |
| 04 | `fecha_inicio` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a inicio. |
| 05 | `fecha_fin` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a fin. |
| 06 | `presupuesto_maximo_descuentos` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `presupuesto_maximo_descuentos` perteneciente a la entidad `promos.campanias`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_promos_campanias] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_promos_camp_codigo] UNIQUE ([codigo_campania])`

---

### FICHA 096: `promos.cupones`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Cupones de descuento, fechas límite y límites de uso.
- **Columnas:** `17` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_campania` | `BIGINT` | `bigint` | NO | `FK → promos.campanias(ID)` | Operativo | `REF: promos.campanias(ID)` | Llave foránea que referencia la entidad `promos.campanias` manteniendo integridad referencial. |
| 03 | `codigo_cupon` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para cupon. |
| 04 | `ID_tipo_descuento` | `BIGINT` | `bigint` | NO | `FK → ventas.tipos_descuento(ID)` | Operativo | `REF: ventas.tipos_descuento(ID)` | Llave foránea que referencia la entidad `ventas.tipos_descuento` manteniendo integridad referencial. |
| 05 | `valor_descuento` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [valor_descuento]>(0)` | Atributo `valor_descuento` perteneciente a la entidad `promos.cupones`. |
| 06 | `monto_minimo_compra` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `DEFAULT 0.00` | Atributo `monto_minimo_compra` perteneciente a la entidad `promos.cupones`. |
| 07 | `limite_usos_totales` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `limite_usos_totales` perteneciente a la entidad `promos.cupones`. |
| 08 | `usos_actuales` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `usos_actuales` perteneciente a la entidad `promos.cupones`. |
| 09 | `limite_usos_por_cliente` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 1` | Atributo `limite_usos_por_cliente` perteneciente a la entidad `promos.cupones`. |
| 10 | `fecha_expiracion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a expiracion. |
| 11 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 12 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 13 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 14 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 15 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 16 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 17 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_promos_cupones] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_promos_cup_codigo] UNIQUE ([codigo_cupon])`
- `CONSTRAINT [CK_promos_cup_val] CHECK ([valor_descuento]>(0))`

---

### FICHA 097: `promos.reglas_elegibilidad_cupon`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Condiciones de validez (monto mínimo, exclusión de kits).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_cupon` | `BIGINT` | `bigint` | NO | `FK → promos.cupones(ID) / UQ` | Operativo | `UNIQUE; REF: promos.cupones(ID)` | Llave foránea que referencia la entidad `promos.cupones` manteniendo integridad referencial. |
| 03 | `solo_primera_compra` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `solo_primera_compra` perteneciente a la entidad `promos.reglas_elegibilidad_cupon`. |
| 04 | `excluye_kits_promocionales` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Atributo `excluye_kits_promocionales` perteneciente a la entidad `promos.reglas_elegibilidad_cupon`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_promos_reglas_cupon] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_promos_rec_cupon] UNIQUE ([ID_cupon])`

---

### FICHA 098: `promos.cupones_categorias_excluidas`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Intermedia $N:M$
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Categorías no aplicables para cupones específicos.
- **Columnas:** `10` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_cupon` | `BIGINT` | `bigint` | NO | `FK → promos.cupones(ID) / UQ` | Operativo | `UQ compuesta (id_cupon, id_categoria); REF: promos.cupones(ID)` | Llave foránea que referencia la entidad `promos.cupones` manteniendo integridad referencial. |
| 03 | `ID_categoria` | `BIGINT` | `bigint` | NO | `FK → catalogo.categorias(ID) / UQ` | Operativo | `UQ compuesta (id_cupon, id_categoria); REF: catalogo.categorias(ID)` | Llave foránea que referencia la entidad `catalogo.categorias` manteniendo integridad referencial. |
| 04 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 05 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 06 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 07 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 08 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 09 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 10 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_promos_cupones_exclusiones] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_promos_cce_cupon_cat] UNIQUE ([ID_cupon], [ID_categoria])`

---

### FICHA 099: `promos.redenciones_cupones`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Historial de cupones canjeados por cada cliente.
- **Columnas:** `13` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_cupon` | `BIGINT` | `bigint` | NO | `FK → promos.cupones(ID)` | Operativo | `REF: promos.cupones(ID)` | Llave foránea que referencia la entidad `promos.cupones` manteniendo integridad referencial. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 04 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID)` | Operativo | `REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 05 | `monto_ahorrado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `monto_ahorrado` perteneciente a la entidad `promos.redenciones_cupones`. |
| 06 | `fecha_aplicacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a aplicacion. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_promos_redenciones_cupones] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 100: `promos.ventas_flash_horarias`
- **Autor Responsable:** Integrante 2 (Tablas 051–100)
- **Módulo:** Submódulo 2: Carritos, Suscripciones, Órdenes, Pagos, Facturación CFDI 4.0 y Promociones | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Promociones relámpago con stock limitado y cuenta regresiva.
- **Columnas:** `14` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID)` | Operativo | `REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 03 | `precio_oferta_flash` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [precio_oferta_flash]>(0)` | Atributo `precio_oferta_flash` perteneciente a la entidad `promos.ventas_flash_horarias`. |
| 04 | `stock_destinado_flash` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [stock_destinado_flash]>=(1)` | Atributo `stock_destinado_flash` perteneciente a la entidad `promos.ventas_flash_horarias`. |
| 05 | `stock_vendido_flash` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `stock_vendido_flash` perteneciente a la entidad `promos.ventas_flash_horarias`. |
| 06 | `fecha_hora_inicio` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a hora inicio. |
| 07 | `fecha_hora_fin` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a hora fin. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_promos_ventas_flash] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_promos_vfh_precio] CHECK ([precio_oferta_flash]>(0))`
- `CONSTRAINT [CK_promos_vfh_stock] CHECK ([stock_destinado_flash]>=(1))`

---

### FICHA 101: `compras.estados_orden_compra`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Catálogo (17)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Fases de la orden de compra a laboratorios (Borrador, Enviada, Recibida).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_estado` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para estado. |
| 03 | `nombre_estado` | `NVARCHAR(50)` | `character varying(50)` | NO | `-` | Operativo | `-` | Atributo `nombre_estado` perteneciente a la entidad `compras.estados_orden_compra`. |
| 04 | `descripcion` | `NVARCHAR(200)` | `character varying(200)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `compras.estados_orden_compra`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_compras_estados_oc] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_compras_eoc_codigo] UNIQUE ([codigo_estado])`

---

### FICHA 102: `compras.proveedores`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Directorio de laboratorios proveedores con RFC y días de crédito.
- **Columnas:** `15` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_proveedor` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para proveedor. |
| 03 | `razon_social` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `razon_social` perteneciente a la entidad `compras.proveedores`. |
| 04 | `nombre_comercial` | `NVARCHAR(120)` | `character varying(120)` | NO | `-` | Operativo | `-` | Atributo `nombre_comercial` perteneciente a la entidad `compras.proveedores`. |
| 05 | `rfc_proveedor` | `VARCHAR(13)` | `character varying(13)` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `rfc_proveedor` perteneciente a la entidad `compras.proveedores`. |
| 06 | `pais_origen` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `pais_origen` perteneciente a la entidad `compras.proveedores`. |
| 07 | `dias_credito_pago` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 30` | Atributo `dias_credito_pago` perteneciente a la entidad `compras.proveedores`. |
| 08 | `calificacion_calidad_sanitaria` | `DECIMAL(3, 2)` | `numeric(3,2)` | NO | `-` | Operativo | `DEFAULT 5.00` | Atributo `calificacion_calidad_sanitaria` perteneciente a la entidad `compras.proveedores`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_compras_proveedores] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_compras_prov_codigo] UNIQUE ([codigo_proveedor])`
- `CONSTRAINT [UQ_compras_prov_rfc] UNIQUE ([rfc_proveedor])`

---

### FICHA 103: `compras.contactos_proveedor`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal Laboral — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Ejecutivos de cuenta y responsables técnicos de laboratorios.
- **Columnas:** `14` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_proveedor` | `BIGINT` | `bigint` | NO | `FK → compras.proveedores(ID)` | Operativo | `REF: compras.proveedores(ID)` | Llave foránea que referencia la entidad `compras.proveedores` manteniendo integridad referencial. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 nombre_contacto</span> | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `nombre_contacto` perteneciente a la entidad `compras.contactos_proveedor`. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 puesto_cargo</span> | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `puesto_cargo` perteneciente a la entidad `compras.contactos_proveedor`. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 email_contacto</span> | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `email_contacto` perteneciente a la entidad `compras.contactos_proveedor`. |
| 06 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 telefono_directo</span> | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `telefono_directo` perteneciente a la entidad `compras.contactos_proveedor`. |
| 07 | `es_contacto_principal` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es contacto principal. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_compras_contactos_prov] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 104: `compras.proveedor_slas`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Comercial / Legal — Sin datos personales directos
- **Propósito Funcional:** Acuerdos de nivel de servicio (tiempos de entrega y penalizaciones).
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_proveedor` | `BIGINT` | `bigint` | NO | `FK → compras.proveedores(ID)` | Operativo | `REF: compras.proveedores(ID)` | Llave foránea que referencia la entidad `compras.proveedores` manteniendo integridad referencial. |
| 03 | `tiempo_promedio_entrega_dias` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [tiempo_promedio_entrega_dias]>=(1)` | Atributo `tiempo_promedio_entrega_dias` perteneciente a la entidad `compras.proveedor_slas`. |
| 04 | `porcentaje_tolerancia_mermas` | `DECIMAL(4, 2)` | `numeric(4,2)` | NO | `-` | Operativo | `DEFAULT 0.50` | Atributo `porcentaje_tolerancia_mermas` perteneciente a la entidad `compras.proveedor_slas`. |
| 05 | `penalizacion_por_dia_retraso_porc` | `DECIMAL(4, 2)` | `numeric(4,2)` | NO | `-` | Operativo | `DEFAULT 1.00` | Atributo `penalizacion_por_dia_retraso_porc` perteneciente a la entidad `compras.proveedor_slas`. |
| 06 | `vigencia_acuerdo_fin` | `DATE` | `date` | NO | `-` | Operativo | `-` | Atributo `vigencia_acuerdo_fin` perteneciente a la entidad `compras.proveedor_slas`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_compras_slas] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_compras_sla_dias] CHECK ([tiempo_promedio_entrega_dias]>=(1))`

---

### FICHA 105: `compras.proveedor_productos`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Intermedia $N:M$
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Catálogo de precios mayoristas negociados por SKU y proveedor.
- **Columnas:** `13` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_proveedor` | `BIGINT` | `bigint` | NO | `FK → compras.proveedores(ID) / UQ` | Operativo | `UQ compuesta (id_proveedor, id_variante_sku); REF: compras.proveedores(ID)` | Llave foránea que referencia la entidad `compras.proveedores` manteniendo integridad referencial. |
| 03 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID) / UQ` | Operativo | `UQ compuesta (id_proveedor, id_variante_sku); REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 04 | `codigo_articulo_proveedor` | `NVARCHAR(50)` | `character varying(50)` | NO | `-` | Operativo | `-` | Código identificador único de negocio para articulo proveedor. |
| 05 | `costo_negociado_unitario` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `CHECK: [costo_negociado_unitario]>(0)` | Atributo `costo_negociado_unitario` perteneciente a la entidad `compras.proveedor_productos`. |
| 06 | `lote_minimo_compra` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 1` | Atributo `lote_minimo_compra` perteneciente a la entidad `compras.proveedor_productos`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_compras_proveedor_sku] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_compras_pp_prov_sku] UNIQUE ([ID_proveedor], [ID_variante_sku])`
- `CONSTRAINT [CK_compras_pp_costo] CHECK ([costo_negociado_unitario]>(0))`

---

### FICHA 106: `compras.requisiciones`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span>
- **Propósito Funcional:** Solicitudes de resurtido emitidas por el personal de almacén.
- **Columnas:** `13` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `folio_requisicion` | `NVARCHAR(35)` | `character varying(35)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de requisicion. |
| 03 | `departamento_solicitante` | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | Operativo | `-` | Atributo `departamento_solicitante` perteneciente a la entidad `compras.requisiciones`. |
| 04 | `prioridad` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [prioridad]=N'URGENTE_DESABASTO' OR [prioridad]=N'MEDIA' OR [prioridad]=N'BAJA'; [prioridad]=N'URGENTE_DESABASTO' OR [prioridad]=N'MEDIA' OR [prioridad]=N'BAJA'; [prioridad]=N'URGENTE_DESABASTO' OR [prioridad]=N'MEDIA' OR [prioridad]=N'BAJA'` | Atributo `prioridad` perteneciente a la entidad `compras.requisiciones`. |
| 05 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 motivo_solicitud</span> | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `motivo_solicitud` perteneciente a la entidad `compras.requisiciones`. |
| 06 | `fecha_limite_requerida` | `DATE` | `date` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a limite requerida. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_compras_requisiciones] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_compras_req_folio] UNIQUE ([folio_requisicion])`
- `CONSTRAINT [CK_compras_req_prio] CHECK ([prioridad]=N'URGENTE_DESABASTO' OR [prioridad]=N'MEDIA' OR [prioridad]=N'BAJA')`

---

### FICHA 107: `compras.requisiciones_detalles`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Desglose de piezas requeridas por SKU en cada requisición.
- **Columnas:** `12` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_requisicion` | `BIGINT` | `bigint` | NO | `FK → compras.requisiciones(ID) / UQ` | Operativo | `UQ compuesta (id_requisicion, id_variante_sku); REF: compras.requisiciones(ID)` | Llave foránea que referencia la entidad `compras.requisiciones` manteniendo integridad referencial. |
| 03 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID) / UQ` | Operativo | `UQ compuesta (id_requisicion, id_variante_sku); REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 04 | `cantidad_requerida` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [cantidad_requerida]>=(1)` | Atributo `cantidad_requerida` perteneciente a la entidad `compras.requisiciones_detalles`. |
| 05 | `cantidad_aprobada` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `cantidad_aprobada` perteneciente a la entidad `compras.requisiciones_detalles`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_compras_requisiciones_det] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_compras_rd_req_sku] UNIQUE ([ID_requisicion], [ID_variante_sku])`
- `CONSTRAINT [CK_compras_rd_cant] CHECK ([cantidad_requerida]>=(1))`

---

### FICHA 108: `compras.ordenes_compra`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Maestra Transaccional
- **Clasificación LFPDPPP:** Comercial / Financiero — Sin datos personales directos
- **Propósito Funcional:** Contratos de compra formal a laboratorios proveedores.
- **Columnas:** `17` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `folio_orden_compra` | `NVARCHAR(35)` | `character varying(35)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de orden compra. |
| 03 | `ID_proveedor` | `BIGINT` | `bigint` | NO | `FK → compras.proveedores(ID)` | Operativo | `REF: compras.proveedores(ID)` | Llave foránea que referencia la entidad `compras.proveedores` manteniendo integridad referencial. |
| 04 | `ID_estado_oc` | `BIGINT` | `bigint` | NO | `FK → compras.estados_orden_compra(ID)` | Operativo | `REF: compras.estados_orden_compra(ID)` | Llave foránea que referencia la entidad `compras.estados_orden_compra` manteniendo integridad referencial. |
| 05 | `fecha_emision` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a emision. |
| 06 | `fecha_entrega_esperada` | `DATE` | `date` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a entrega esperada. |
| 07 | `subtotal` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `subtotal` perteneciente a la entidad `compras.ordenes_compra`. |
| 08 | `total_iva` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `total_iva` perteneciente a la entidad `compras.ordenes_compra`. |
| 09 | `total_orden_compra` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `total_orden_compra` perteneciente a la entidad `compras.ordenes_compra`. |
| 10 | `condiciones_pago` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `condiciones_pago` perteneciente a la entidad `compras.ordenes_compra`. |
| 11 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 12 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 13 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 14 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 15 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 16 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 17 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_compras_ordenes_compra] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_compras_oc_folio] UNIQUE ([folio_orden_compra])`

---

### FICHA 109: `compras.ordenes_compra_detalles`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Líneas de producto pedidas, costos unitarios y cantidades.
- **Columnas:** `14` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_orden_compra` | `BIGINT` | `bigint` | NO | `FK → compras.ordenes_compra(ID) / UQ` | Operativo | `UQ compuesta (id_orden_compra, id_variante_sku); REF: compras.ordenes_compra(ID)` | Llave foránea que referencia la entidad `compras.ordenes_compra` manteniendo integridad referencial. |
| 03 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID) / UQ` | Operativo | `UQ compuesta (id_orden_compra, id_variante_sku); REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 04 | `cantidad_pedida` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [cantidad_pedida]>=(1)` | Atributo `cantidad_pedida` perteneciente a la entidad `compras.ordenes_compra_detalles`. |
| 05 | `cantidad_recibida` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `cantidad_recibida` perteneciente a la entidad `compras.ordenes_compra_detalles`. |
| 06 | `costo_unitario_compra` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `costo_unitario_compra` perteneciente a la entidad `compras.ordenes_compra_detalles`. |
| 07 | `importe_total_linea` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `importe_total_linea` perteneciente a la entidad `compras.ordenes_compra_detalles`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_compras_oc_detalles] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_compras_ocd_oc_sku] UNIQUE ([ID_orden_compra], [ID_variante_sku])`
- `CONSTRAINT [CK_compras_ocd_cp] CHECK ([cantidad_pedida]>=(1))`

---

### FICHA 110: `compras.recepciones_mercancia`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Registro de llegada de camiones al muelle de descarga del CEDIS.
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `folio_recepcion` | `NVARCHAR(35)` | `character varying(35)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de recepcion. |
| 03 | `ID_orden_compra` | `BIGINT` | `bigint` | NO | `FK → compras.ordenes_compra(ID)` | Operativo | `REF: compras.ordenes_compra(ID)` | Llave foránea que referencia la entidad `compras.ordenes_compra` manteniendo integridad referencial. |
| 04 | `numero_remision_proveedor` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `numero_remision_proveedor` perteneciente a la entidad `compras.recepciones_mercancia`. |
| 05 | `fecha_ingreso_muelle` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a ingreso muelle. |
| 06 | `observaciones_chofer_transporte` | `NVARCHAR(250)` | `character varying(250)` | SÍ | `-` | Operativo | `-` | Atributo `observaciones_chofer_transporte` perteneciente a la entidad `compras.recepciones_mercancia`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_compras_recepciones] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_compras_rm_folio] UNIQUE ([folio_recepcion])`

---

### FICHA 111: `compras.recepciones_detalles`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sanitaria — Sin datos personales directos
- **Propósito Funcional:** Bultos recibidos y control de temperatura de llegada en sueros.
- **Columnas:** `13` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_recepcion` | `BIGINT` | `bigint` | NO | `FK → compras.recepciones_mercancia(ID)` | Operativo | `REF: compras.recepciones_mercancia(ID)` | Llave foránea que referencia la entidad `compras.recepciones_mercancia` manteniendo integridad referencial. |
| 03 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID)` | Operativo | `REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 04 | `cantidad_recibida_bultos` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `cantidad_recibida_bultos` perteneciente a la entidad `compras.recepciones_detalles`. |
| 05 | `cantidad_unidades_inspeccionadas` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `cantidad_unidades_inspeccionadas` perteneciente a la entidad `compras.recepciones_detalles`. |
| 06 | `temperatura_llegada_celsius` | `DECIMAL(4, 1)` | `numeric(4,1)` | SÍ | `-` | Operativo | `-` | Atributo `temperatura_llegada_celsius` perteneciente a la entidad `compras.recepciones_detalles`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_compras_recepciones_det] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 112: `compras.inspecciones_sanitarias_qa`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sanitaria COFEPRIS — Sin datos personales directos
- **Propósito Funcional:** Validación de sellos intactos, empaques sin fugas y dictamen de QA.
- **Columnas:** `15` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_recepcion_detalle` | `BIGINT` | `bigint` | NO | `FK → compras.recepciones_detalles(ID)` | Operativo | `REF: compras.recepciones_detalles(ID)` | Llave foránea que referencia la entidad `compras.recepciones_detalles` manteniendo integridad referencial. |
| 03 | `sellos_sanitarios_intactos` | `BIT` | `boolean` | NO | `-` | Operativo | `-` | Atributo `sellos_sanitarios_intactos` perteneciente a la entidad `compras.inspecciones_sanitarias_qa`. |
| 04 | `empaque_sin_derrames` | `BIT` | `boolean` | NO | `-` | Operativo | `-` | Atributo `empaque_sin_derrames` perteneciente a la entidad `compras.inspecciones_sanitarias_qa`. |
| 05 | `codigo_lote_laboratorio` | `NVARCHAR(50)` | `character varying(50)` | NO | `-` | Operativo | `-` | Código identificador único de negocio para lote laboratorio. |
| 06 | `fecha_caducidad_impresa` | `DATE` | `date` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a caducidad impresa. |
| 07 | `dictamen_qa` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [dictamen_qa]=N'RETENIDO_EN_CUARENTENA' OR [dictamen_qa]=N'RECHAZADO_DEVOLVER' OR [dictamen_qa]=N'APROBADO'; [dictamen_qa]=N'RETENIDO_EN_CUARENTENA' OR [dictamen_qa]=N'RECHAZADO_DEVOLVER' OR [dictamen_qa]=N'APROBADO'; [dictamen_qa]=N'RETENIDO_EN_CUARENTENA' OR [dictamen_qa]=N'RECHAZADO_DEVOLVER' OR [dictamen_qa]=N'APROBADO'` | Atributo `dictamen_qa` perteneciente a la entidad `compras.inspecciones_sanitarias_qa`. |
| 08 | `justificacion_sanitaria` | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | Operativo | `-` | Atributo `justificacion_sanitaria` perteneciente a la entidad `compras.inspecciones_sanitarias_qa`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_compras_inspecciones_qa] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_compras_qa_dict] CHECK ([dictamen_qa]=N'RETENIDO_EN_CUARENTENA' OR [dictamen_qa]=N'RECHAZADO_DEVOLVER' OR [dictamen_qa]=N'APROBADO')`

---

### FICHA 113: `wms.almacenes_cedis`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** CEDIS principales y almacenes con capacidad volumétrica.
- **Columnas:** `15` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_almacen` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para almacen. |
| 03 | `nombre_almacen` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `nombre_almacen` perteneciente a la entidad `wms.almacenes_cedis`. |
| 04 | `calle_numero` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `calle_numero` perteneciente a la entidad `wms.almacenes_cedis`. |
| 05 | `codigo_postal` | `VARCHAR(10)` | `character varying(10)` | NO | `-` | Operativo | `-` | Código identificador único de negocio para postal. |
| 06 | `ciudad` | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | Operativo | `-` | Atributo `ciudad` perteneciente a la entidad `wms.almacenes_cedis`. |
| 07 | `capacidad_volumetrica_m3` | `DECIMAL(10, 2)` | `numeric(10,2)` | NO | `-` | Operativo | `-` | Atributo `capacidad_volumetrica_m3` perteneciente a la entidad `wms.almacenes_cedis`. |
| 08 | `cuenta_con_cadena_frio` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Indicador booleano que determina si cuenta con cadena frio. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_almacenes] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_wms_cedis_codigo] UNIQUE ([codigo_almacen])`

---

### FICHA 114: `wms.zonas_almacen`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sanitaria — Sin datos personales directos
- **Propósito Funcional:** Zonas operativas (Refrigerada, Cosméticos, Inflamables, Cuarentena).
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_almacen` | `BIGINT` | `bigint` | NO | `FK → wms.almacenes_cedis(ID) / UQ` | Operativo | `UQ compuesta (id_almacen, codigo_zona); REF: wms.almacenes_cedis(ID)` | Llave foránea que referencia la entidad `wms.almacenes_cedis` manteniendo integridad referencial. |
| 03 | `codigo_zona` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UQ compuesta (id_almacen, codigo_zona)` | Código identificador único de negocio para zona. |
| 04 | `descripcion` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `wms.zonas_almacen`. |
| 05 | `temperatura_min_celsius` | `DECIMAL(4, 1)` | `numeric(4,1)` | NO | `-` | Operativo | `-` | Atributo `temperatura_min_celsius` perteneciente a la entidad `wms.zonas_almacen`. |
| 06 | `temperatura_max_celsius` | `DECIMAL(4, 1)` | `numeric(4,1)` | NO | `-` | Operativo | `-` | Atributo `temperatura_max_celsius` perteneciente a la entidad `wms.zonas_almacen`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_zonas] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_wms_za_almacen_zona] UNIQUE ([ID_almacen], [codigo_zona])`

---

### FICHA 115: `wms.pasillos_ubicaciones`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Racks y bines con código de ubicación y capacidad en kilogramos.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_zona_almacen` | `BIGINT` | `bigint` | NO | `FK → wms.zonas_almacen(ID)` | Operativo | `REF: wms.zonas_almacen(ID)` | Llave foránea que referencia la entidad `wms.zonas_almacen` manteniendo integridad referencial. |
| 03 | `codigo_ubicacion` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para ubicacion. |
| 04 | `peso_maximo_kg` | `DECIMAL(8, 2)` | `numeric(8,2)` | NO | `-` | Operativo | `-` | Atributo `peso_maximo_kg` perteneciente a la entidad `wms.pasillos_ubicaciones`. |
| 05 | `es_bloqueada_auditoria` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si es bloqueada auditoria. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_ubicaciones] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_wms_pu_codigo] UNIQUE ([codigo_ubicacion])`

---

### FICHA 116: `wms.tipos_movimiento_inventario`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Catálogo (18)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Naturaleza del movimiento (Entrada, Venta, Merma, Ajuste).
- **Columnas:** `11` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_movimiento` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para movimiento. |
| 03 | `nombre_movimiento` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `nombre_movimiento` perteneciente a la entidad `wms.tipos_movimiento_inventario`. |
| 04 | `signo_afectacion` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [signo_afectacion]=(-1) OR [signo_afectacion]=(1); [signo_afectacion]=(-1) OR [signo_afectacion]=(1)` | Atributo `signo_afectacion` perteneciente a la entidad `wms.tipos_movimiento_inventario`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_tipos_movimiento] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_wms_tmi_codigo] UNIQUE ([codigo_movimiento])`
- `CONSTRAINT [CK_wms_tmi_signo] CHECK ([signo_afectacion]=(-1) OR [signo_afectacion]=(1))`

---

### FICHA 117: `wms.lotes_fabricacion_sanitaria`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sanitaria FEFO — Sin datos personales directos
- **Propósito Funcional:** Lotes de laboratorio con fechas de caducidad para despacho FEFO.
- **Columnas:** `14` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_variante_sku` | `BIGINT` | `bigint` | NO | `FK → catalogo.variantes_sku(ID) / UQ` | Operativo | `UQ compuesta (id_variante_sku, numero_lote_fabricante); REF: catalogo.variantes_sku(ID)` | Llave foránea que referencia la entidad `catalogo.variantes_sku` manteniendo integridad referencial. |
| 03 | `numero_lote_fabricante` | `NVARCHAR(60)` | `character varying(60)` | NO | `UQ` | Operativo | `UQ compuesta (id_variante_sku, numero_lote_fabricante)` | Identificador oficial de lote sanitario asignado por el laboratorio fabricante. |
| 04 | `fecha_fabricacion` | `DATE` | `date` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a fabricacion. |
| 05 | `fecha_caducidad` | `DATE` | `date` | NO | `-` | Operativo | `-` | Fecha de vencimiento sanitario del lote para control FEFO. |
| 06 | `certificado_calidad_lote_url` | `NVARCHAR(300)` | `character varying(300) CONSTRAINT lotes_fabricacion_sanitaria_certificado_calidad_lote_u_not_null` | NO | `-` | Operativo | `-` | Atributo `certificado_calidad_lote_url` perteneciente a la entidad `wms.lotes_fabricacion_sanitaria`. |
| 07 | `cuarentena_sanitaria` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Bloqueo preventivo sanitario que impide la venta del lote mientras se audita. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_lotes] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_wms_lfs_sku_lote] UNIQUE ([ID_variante_sku], [numero_lote_fabricante])`

---

### FICHA 118: `wms.inventario_lotes_ubicacion`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Stock físico disponible y apartado en cada rack por SKU y Lote.
- **Columnas:** `12` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_lote` | `BIGINT` | `bigint` | NO | `FK → wms.lotes_fabricacion_sanitaria(ID) / UQ` | Operativo | `UQ compuesta (id_lote, id_ubicacion); REF: wms.lotes_fabricacion_sanitaria(ID)` | Llave foránea que referencia la entidad `wms.lotes_fabricacion_sanitaria` manteniendo integridad referencial. |
| 03 | `ID_ubicacion` | `BIGINT` | `bigint` | NO | `FK → wms.pasillos_ubicaciones(ID) / UQ` | Operativo | `UQ compuesta (id_lote, id_ubicacion); REF: wms.pasillos_ubicaciones(ID)` | Llave foránea que referencia la entidad `wms.pasillos_ubicaciones` manteniendo integridad referencial. |
| 04 | `stock_disponible` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [stock_disponible]>=(0)` | Atributo `stock_disponible` perteneciente a la entidad `wms.inventario_lotes_ubicacion`. |
| 05 | `stock_apartado_pedidos` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `stock_apartado_pedidos` perteneciente a la entidad `wms.inventario_lotes_ubicacion`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_inventario_stock] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_wms_ilu_lote_ubic] UNIQUE ([ID_lote], [ID_ubicacion])`
- `CONSTRAINT [CK_wms_ilu_disp] CHECK ([stock_disponible]>=(0))`

---

### FICHA 119: `wms.kardex_movimientos`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Bitácora Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Kardex continuo de entradas y salidas con saldo resultante.
- **Columnas:** `15` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_inventario_stock` | `BIGINT` | `bigint` | NO | `FK → wms.inventario_lotes_ubicacion(ID)` | Operativo | `REF: wms.inventario_lotes_ubicacion(ID)` | Llave foránea que referencia la entidad `wms.inventario_lotes_ubicacion` manteniendo integridad referencial. |
| 03 | `ID_tipo_movimiento` | `BIGINT` | `bigint` | NO | `FK → wms.tipos_movimiento_inventario(ID)` | Operativo | `REF: wms.tipos_movimiento_inventario(ID)` | Llave foránea que referencia la entidad `wms.tipos_movimiento_inventario` manteniendo integridad referencial. |
| 04 | `cantidad_movimiento` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [cantidad_movimiento]>(0)` | Atributo `cantidad_movimiento` perteneciente a la entidad `wms.kardex_movimientos`. |
| 05 | `saldo_anterior` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `saldo_anterior` perteneciente a la entidad `wms.kardex_movimientos`. |
| 06 | `saldo_resultante` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `saldo_resultante` perteneciente a la entidad `wms.kardex_movimientos`. |
| 07 | `folio_documento_origen` | `NVARCHAR(50)` | `character varying(50)` | NO | `-` | Operativo | `-` | Folio documental único asignado para trazabilidad de documento origen. |
| 08 | `costo_unitario_movimiento` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `costo_unitario_movimiento` perteneciente a la entidad `wms.kardex_movimientos`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_kardex] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_wms_km_cant] CHECK ([cantidad_movimiento]>(0))`

---

### FICHA 120: `wms.alertas_caducidad_proxima`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sanitaria / Comercial — Sin datos personales directos
- **Propósito Funcional:** Alertas automáticas a 90, 60 y 30 días de vencer para venta flash.
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_lote` | `BIGINT` | `bigint` | NO | `FK → wms.lotes_fabricacion_sanitaria(ID)` | Operativo | `REF: wms.lotes_fabricacion_sanitaria(ID)` | Llave foránea que referencia la entidad `wms.lotes_fabricacion_sanitaria` manteniendo integridad referencial. |
| 03 | `dias_restantes_vida_util` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `dias_restantes_vida_util` perteneciente a la entidad `wms.alertas_caducidad_proxima`. |
| 04 | `nivel_urgencia` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [nivel_urgencia]=N'EXPIRADO' OR [nivel_urgencia]=N'CRITICA_30D' OR [nivel_urgencia]=N'MODERADA_60D' OR [nivel_urgencia]=N'PREVENTIVA_90D'; [nivel_urgencia]=N'EXPIRADO' OR [nivel_urgencia]=N'CRITICA_30D' OR [nivel_urgencia]=N'MODERADA_60D' OR [nivel_urgencia]=N'PREVENTIVA_90D'; [nivel_urgencia]=N'EXPIRADO' OR [nivel_urgencia]=N'CRITICA_30D' OR [nivel_urgencia]=N'MODERADA_60D' OR [nivel_urgencia]=N'PREVENTIVA_90D'; [nivel_urgencia]=N'EXPIRADO' OR [nivel_urgencia]=N'CRITICA_30D' OR [nivel_urgencia]=N'MODERADA_60D' OR [nivel_urgencia]=N'PREVENTIVA_90D'` | Atributo `nivel_urgencia` perteneciente a la entidad `wms.alertas_caducidad_proxima`. |
| 05 | `accion_comercial_sugerida` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `accion_comercial_sugerida` perteneciente a la entidad `wms.alertas_caducidad_proxima`. |
| 06 | `atendida` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `atendida` perteneciente a la entidad `wms.alertas_caducidad_proxima`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_alertas_caducidad] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_wms_acp_urg] CHECK ([nivel_urgencia]=N'EXPIRADO' OR [nivel_urgencia]=N'CRITICA_30D' OR [nivel_urgencia]=N'MODERADA_60D' OR [nivel_urgencia]=N'PREVENTIVA_90D')`

---

### FICHA 121: `wms.mermas_destruccion_sanitaria`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sanitaria COFEPRIS — Sin datos personales directos
- **Propósito Funcional:** Actas de destrucción de producto caducado con manifiesto ecológico.
- **Columnas:** `14` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `folio_acta_destruccion` | `NVARCHAR(35)` | `character varying(35)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de acta destruccion. |
| 03 | `ID_lote` | `BIGINT` | `bigint` | NO | `FK → wms.lotes_fabricacion_sanitaria(ID)` | Operativo | `REF: wms.lotes_fabricacion_sanitaria(ID)` | Llave foránea que referencia la entidad `wms.lotes_fabricacion_sanitaria` manteniendo integridad referencial. |
| 04 | `cantidad_unidades_destruidas` | `INT` | `integer CONSTRAINT mermas_destruccion_sanitari_cantidad_unidades_destruid_not_null` | NO | `-` | Operativo | `CHECK: [cantidad_unidades_destruidas]>=(1)` | Atributo `cantidad_unidades_destruidas` perteneciente a la entidad `wms.mermas_destruccion_sanitaria`. |
| 05 | `motivo_sanitario` | `NVARCHAR(200)` | `character varying(200)` | NO | `-` | Operativo | `-` | Atributo `motivo_sanitario` perteneciente a la entidad `wms.mermas_destruccion_sanitaria`. |
| 06 | `empresa_manifiesto_ecologico` | `NVARCHAR(120)` | `character varying(120) CONSTRAINT mermas_destruccion_sanitari_empresa_manifiesto_ecologi_not_null` | NO | `-` | Operativo | `-` | Atributo `empresa_manifiesto_ecologico` perteneciente a la entidad `wms.mermas_destruccion_sanitaria`. |
| 07 | `acta_circunstanciada_url` | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | Operativo | `-` | Atributo `acta_circunstanciada_url` perteneciente a la entidad `wms.mermas_destruccion_sanitaria`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_mermas_destruccion] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_wms_mds_folio] UNIQUE ([folio_acta_destruccion])`
- `CONSTRAINT [CK_wms_mds_cant] CHECK ([cantidad_unidades_destruidas]>=(1))`

---

### FICHA 122: `wms.transferencias_almacenes`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Traspaso de mercancía entre CEDIS Norte y CEDIS Centro.
- **Columnas:** `14` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `folio_transferencia` | `NVARCHAR(35)` | `character varying(35)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de transferencia. |
| 03 | `ID_almacen_origen` | `BIGINT` | `bigint` | NO | `FK → wms.almacenes_cedis(ID)` | Operativo | `REF: wms.almacenes_cedis(ID)` | Llave foránea que referencia la entidad `wms.almacenes_cedis` manteniendo integridad referencial. |
| 04 | `ID_almacen_destino` | `BIGINT` | `bigint` | NO | `FK → wms.almacenes_cedis(ID)` | Operativo | `REF: wms.almacenes_cedis(ID)` | Llave foránea que referencia la entidad `wms.almacenes_cedis` manteniendo integridad referencial. |
| 05 | `estado_transferencia` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [estado_transferencia]=N'DISCREPANCIA' OR [estado_transferencia]=N'RECIBIDA_COMPLETA' OR [estado_transferencia]=N'EN_TRANSITO' OR [estado_transferencia]=N'SOLICITADA'; [estado_transferencia]=N'DISCREPANCIA' OR [estado_transferencia]=N'RECIBIDA_COMPLETA' OR [estado_transferencia]=N'EN_TRANSITO' OR [estado_transferencia]=N'SOLICITADA'; [estado_transferencia]=N'DISCREPANCIA' OR [estado_transferencia]=N'RECIBIDA_COMPLETA' OR [estado_transferencia]=N'EN_TRANSITO' OR [estado_transferencia]=N'SOLICITADA'; [estado_transferencia]=N'DISCREPANCIA' OR [estado_transferencia]=N'RECIBIDA_COMPLETA' OR [estado_transferencia]=N'EN_TRANSITO' OR [estado_transferencia]=N'SOLICITADA'` | Atributo `estado_transferencia` perteneciente a la entidad `wms.transferencias_almacenes`. |
| 06 | `fecha_despacho` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Marca temporal correspondiente a despacho. |
| 07 | `fecha_arribo` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Marca temporal correspondiente a arribo. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_transferencias] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_wms_ta_folio] UNIQUE ([folio_transferencia])`
- `CONSTRAINT [CK_wms_ta_est] CHECK ([estado_transferencia]=N'DISCREPANCIA' OR [estado_transferencia]=N'RECIBIDA_COMPLETA' OR [estado_transferencia]=N'EN_TRANSITO' OR [estado_transferencia]=N'SOLICITADA')`

---

### FICHA 123: `wms.transferencias_detalles`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Desglose de lotes y piezas enviadas vs recibidas en traspaso.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_transferencia` | `BIGINT` | `bigint` | NO | `FK → wms.transferencias_almacenes(ID)` | Operativo | `REF: wms.transferencias_almacenes(ID)` | Llave foránea que referencia la entidad `wms.transferencias_almacenes` manteniendo integridad referencial. |
| 03 | `ID_lote` | `BIGINT` | `bigint` | NO | `FK → wms.lotes_fabricacion_sanitaria(ID)` | Operativo | `REF: wms.lotes_fabricacion_sanitaria(ID)` | Llave foránea que referencia la entidad `wms.lotes_fabricacion_sanitaria` manteniendo integridad referencial. |
| 04 | `cantidad_enviada` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [cantidad_enviada]>=(1)` | Atributo `cantidad_enviada` perteneciente a la entidad `wms.transferencias_detalles`. |
| 05 | `cantidad_recibida` | `INT` | `integer` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `cantidad_recibida` perteneciente a la entidad `wms.transferencias_detalles`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_transferencias_det] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_wms_td_cant] CHECK ([cantidad_enviada]>=(1))`

---

### FICHA 124: `wms.conteos_ciclicos_auditoria`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Auditoría FBD — Sin datos personales directos
- **Propósito Funcional:** Auditorías periódicas de inventario físico en almacén.
- **Columnas:** `12` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `folio_auditoria` | `NVARCHAR(35)` | `character varying(35)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de auditoria. |
| 03 | `ID_almacen` | `BIGINT` | `bigint` | NO | `FK → wms.almacenes_cedis(ID)` | Operativo | `REF: wms.almacenes_cedis(ID)` | Llave foránea que referencia la entidad `wms.almacenes_cedis` manteniendo integridad referencial. |
| 04 | `fecha_conteo` | `DATE` | `date` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a conteo. |
| 05 | `tipo_conteo` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [tipo_conteo]=N'PROXIMO_A_CADUCAR' OR [tipo_conteo]=N'ALTO_VALOR_SKU' OR [tipo_conteo]=N'ALEATORIO'; [tipo_conteo]=N'PROXIMO_A_CADUCAR' OR [tipo_conteo]=N'ALTO_VALOR_SKU' OR [tipo_conteo]=N'ALEATORIO'; [tipo_conteo]=N'PROXIMO_A_CADUCAR' OR [tipo_conteo]=N'ALTO_VALOR_SKU' OR [tipo_conteo]=N'ALEATORIO'` | Atributo `tipo_conteo` perteneciente a la entidad `wms.conteos_ciclicos_auditoria`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_conteos_auditoria] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_wms_cca_folio] UNIQUE ([folio_auditoria])`
- `CONSTRAINT [CK_wms_cca_tipo] CHECK ([tipo_conteo]=N'PROXIMO_A_CADUCAR' OR [tipo_conteo]=N'ALTO_VALOR_SKU' OR [tipo_conteo]=N'ALEATORIO')`

---

### FICHA 125: `wms.conteos_ciclicos_detalles`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Auditoría FBD — Sin datos personales directos
- **Propósito Funcional:** Discrepancias entre stock del sistema y conteo físico manual.
- **Columnas:** `14` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_conteo_ciclico` | `BIGINT` | `bigint` | NO | `FK → wms.conteos_ciclicos_auditoria(ID)` | Operativo | `REF: wms.conteos_ciclicos_auditoria(ID)` | Llave foránea que referencia la entidad `wms.conteos_ciclicos_auditoria` manteniendo integridad referencial. |
| 03 | `ID_inventario_stock` | `BIGINT` | `bigint` | NO | `FK → wms.inventario_lotes_ubicacion(ID)` | Operativo | `REF: wms.inventario_lotes_ubicacion(ID)` | Llave foránea que referencia la entidad `wms.inventario_lotes_ubicacion` manteniendo integridad referencial. |
| 04 | `stock_sistema_teorico` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `stock_sistema_teorico` perteneciente a la entidad `wms.conteos_ciclicos_detalles`. |
| 05 | `stock_conteo_fisico` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `stock_conteo_fisico` perteneciente a la entidad `wms.conteos_ciclicos_detalles`. |
| 06 | `diferencia_piezas` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `diferencia_piezas` perteneciente a la entidad `wms.conteos_ciclicos_detalles`. |
| 07 | `justificacion_ajuste` | `NVARCHAR(250)` | `character varying(250)` | SÍ | `-` | Operativo | `-` | Atributo `justificacion_ajuste` perteneciente a la entidad `wms.conteos_ciclicos_detalles`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_conteos_detalles] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 126: `wms.monitoreo_temperatura_humedad`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sanitaria IoT — Sin datos personales directos
- **Propósito Funcional:** Telemetría IoT en tiempo real para preservar cadena de frío de sueros.
- **Columnas:** `14` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_zona_almacen` | `BIGINT` | `bigint` | NO | `FK → wms.zonas_almacen(ID)` | Operativo | `REF: wms.zonas_almacen(ID)` | Llave foránea que referencia la entidad `wms.zonas_almacen` manteniendo integridad referencial. |
| 03 | `codigo_sensor_iot` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `-` | Código identificador único de negocio para sensor iot. |
| 04 | `temperatura_registrada_celsius` | `DECIMAL(4, 1)` | `numeric(4,1) CONSTRAINT monitoreo_temperatura_humed_temperatura_registrada_cel_not_null` | NO | `-` | Operativo | `-` | Lectura instantánea de temperatura (°C) registrada por el sensor IoT. |
| 05 | `humedad_relativa_porcentaje` | `DECIMAL(4, 1)` | `numeric(4,1) CONSTRAINT monitoreo_temperatura_humed_humedad_relativa_porcentaj_not_null` | NO | `-` | Operativo | `-` | Porcentaje de humedad relativa (%) capturado en la zona de almacén. |
| 06 | `alerta_fuera_de_rango` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `alerta_fuera_de_rango` perteneciente a la entidad `wms.monitoreo_temperatura_humedad`. |
| 07 | `fecha_hora_lectura` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a hora lectura. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_wms_monitoreo_iot] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 127: `envios.transportistas_paqueterias`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Catálogo (19)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Paqueterías integradas (DHL, FedEx, Estafeta, Flotilla Propia).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_transportista` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para transportista. |
| 03 | `nombre_comercial` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `nombre_comercial` perteneciente a la entidad `envios.transportistas_paqueterias`. |
| 04 | `api_endpoint_tracking` | `NVARCHAR(250)` | `character varying(250)` | NO | `-` | Operativo | `-` | Atributo `api_endpoint_tracking` perteneciente a la entidad `envios.transportistas_paqueterias`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_envios_transportistas] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_envios_tp_codigo] UNIQUE ([codigo_transportista])`

---

### FICHA 128: `envios.tipos_servicio_envio`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Catálogo (20)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Modalidades de entrega (Mismo Día, Día Siguiente, Estándar).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_servicio` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para servicio. |
| 03 | `nombre_servicio` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `nombre_servicio` perteneciente a la entidad `envios.tipos_servicio_envio`. |
| 04 | `tiempo_garantizado_horas` | `INT` | `integer` | NO | `-` | Operativo | `-` | Atributo `tiempo_garantizado_horas` perteneciente a la entidad `envios.tipos_servicio_envio`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_envios_tipos_servicio] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_envios_tse_codigo] UNIQUE ([codigo_servicio])`

---

### FICHA 129: `envios.tarifas_zonas_postales`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Comercial — Sin datos personales directos
- **Propósito Funcional:** Matriz de costos de envío según código postal y peso volumétrico.
- **Columnas:** `15` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_transportista` | `BIGINT` | `bigint` | NO | `FK → envios.transportistas_paqueterias(ID)` | Operativo | `REF: envios.transportistas_paqueterias(ID)` | Llave foránea que referencia la entidad `envios.transportistas_paqueterias` manteniendo integridad referencial. |
| 03 | `ID_servicio_envio` | `BIGINT` | `bigint` | NO | `FK → envios.tipos_servicio_envio(ID)` | Operativo | `REF: envios.tipos_servicio_envio(ID)` | Llave foránea que referencia la entidad `envios.tipos_servicio_envio` manteniendo integridad referencial. |
| 04 | `codigo_postal_origen_prefijo` | `VARCHAR(3)` | `character varying(3)` | NO | `-` | Operativo | `-` | Código identificador único de negocio para postal origen prefijo. |
| 05 | `codigo_postal_destino_prefijo` | `VARCHAR(3)` | `character varying(3)` | NO | `-` | Operativo | `-` | Código identificador único de negocio para postal destino prefijo. |
| 06 | `peso_limite_kg` | `DECIMAL(6, 2)` | `numeric(6,2)` | NO | `-` | Operativo | `-` | Atributo `peso_limite_kg` perteneciente a la entidad `envios.tarifas_zonas_postales`. |
| 07 | `costo_base_envio` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `costo_base_envio` perteneciente a la entidad `envios.tarifas_zonas_postales`. |
| 08 | `costo_kg_adicional` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `costo_kg_adicional` perteneciente a la entidad `envios.tarifas_zonas_postales`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_envios_tarifas] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 130: `envios.despachos_orden`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Maestra Transaccional
- **Clasificación LFPDPPP:** Dato Personal — Sin datos personales directos
- **Propósito Funcional:** Órdenes de despacho asignadas a transportista con fecha compromiso.
- **Columnas:** `16` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `folio_despacho` | `NVARCHAR(35)` | `character varying(35)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de despacho. |
| 03 | `ID_orden_split` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes_splits_almacen(ID)` | Operativo | `REF: ventas.ordenes_splits_almacen(ID)` | Llave foránea que referencia la entidad `ventas.ordenes_splits_almacen` manteniendo integridad referencial. |
| 04 | `ID_transportista` | `BIGINT` | `bigint` | NO | `FK → envios.transportistas_paqueterias(ID)` | Operativo | `REF: envios.transportistas_paqueterias(ID)` | Llave foránea que referencia la entidad `envios.transportistas_paqueterias` manteniendo integridad referencial. |
| 05 | `ID_servicio_envio` | `BIGINT` | `bigint` | NO | `FK → envios.tipos_servicio_envio(ID)` | Operativo | `REF: envios.tipos_servicio_envio(ID)` | Llave foránea que referencia la entidad `envios.tipos_servicio_envio` manteniendo integridad referencial. |
| 06 | `fecha_recoleccion_paqueteria` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Marca temporal correspondiente a recoleccion paqueteria. |
| 07 | `fecha_promesa_entrega` | `DATE` | `date` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a promesa entrega. |
| 08 | `fecha_entrega_real` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Marca temporal correspondiente a entrega real. |
| 09 | `estado_envio` | `NVARCHAR(25)` | `character varying(25)` | NO | `-` | Operativo | `CHECK: [estado_envio]=N'INCIDENCIA' OR [estado_envio]=N'ENTREGADO' OR [estado_envio]=N'EN_RUTA_LOCAL' OR [estado_envio]=N'EN_TRANSITO' OR [estado_envio]=N'RECOLECTADO' OR [estado_envio]=N'PREPARANDO_PAQUETE'; [estado_envio]=N'INCIDENCIA' OR [estado_envio]=N'ENTREGADO' OR [estado_envio]=N'EN_RUTA_LOCAL' OR [estado_envio]=N'EN_TRANSITO' OR [estado_envio]=N'RECOLECTADO' OR [estado_envio]=N'PREPARANDO_PAQUETE'; [estado_envio]=N'INCIDENCIA' OR [estado_envio]=N'ENTREGADO' OR [estado_envio]=N'EN_RUTA_LOCAL' OR [estado_envio]=N'EN_TRANSITO' OR [estado_envio]=N'RECOLECTADO' OR [estado_envio]=N'PREPARANDO_PAQUETE'; [estado_envio]=N'INCIDENCIA' OR [estado_envio]=N'ENTREGADO' OR [estado_envio]=N'EN_RUTA_LOCAL' OR [estado_envio]=N'EN_TRANSITO' OR [estado_envio]=N'RECOLECTADO' OR [estado_envio]=N'PREPARANDO_PAQUETE'; [estado_envio]=N'INCIDENCIA' OR [estado_envio]=N'ENTREGADO' OR [estado_envio]=N'EN_RUTA_LOCAL' OR [estado_envio]=N'EN_TRANSITO' OR [estado_envio]=N'RECOLECTADO' OR [estado_envio]=N'PREPARANDO_PAQUETE'; [estado_envio]=N'INCIDENCIA' OR [estado_envio]=N'ENTREGADO' OR [estado_envio]=N'EN_RUTA_LOCAL' OR [estado_envio]=N'EN_TRANSITO' OR [estado_envio]=N'RECOLECTADO' OR [estado_envio]=N'PREPARANDO_PAQUETE'` | Atributo `estado_envio` perteneciente a la entidad `envios.despachos_orden`. |
| 10 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 11 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 12 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 13 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 14 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 15 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 16 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_envios_despachos] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_envios_do_folio] UNIQUE ([folio_despacho])`
- `CONSTRAINT [CK_envios_do_est] CHECK ([estado_envio]=N'INCIDENCIA' OR [estado_envio]=N'ENTREGADO' OR [estado_envio]=N'EN_RUTA_LOCAL' OR [estado_envio]=N'EN_TRANSITO' OR [estado_envio]=N'RECOLECTADO' OR [estado_envio]=N'PREPARANDO_PAQUETE')`

---

### FICHA 131: `envios.paquetes_bultos`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Logística — Sin datos personales directos
- **Propósito Funcional:** Dimensiones, peso bruto y peso volumétrico calculado de cada caja.
- **Columnas:** `15` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_despacho` | `BIGINT` | `bigint` | NO | `FK → envios.despachos_orden(ID)` | Operativo | `REF: envios.despachos_orden(ID)` | Llave foránea que referencia la entidad `envios.despachos_orden` manteniendo integridad referencial. |
| 03 | `codigo_bulto` | `NVARCHAR(40)` | `character varying(40)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para bulto. |
| 04 | `peso_bruto_kg` | `DECIMAL(6, 2)` | `numeric(6,2)` | NO | `-` | Operativo | `-` | Atributo `peso_bruto_kg` perteneciente a la entidad `envios.paquetes_bultos`. |
| 05 | `alto_cm` | `DECIMAL(5, 1)` | `numeric(5,1)` | NO | `-` | Operativo | `-` | Atributo `alto_cm` perteneciente a la entidad `envios.paquetes_bultos`. |
| 06 | `ancho_cm` | `DECIMAL(5, 1)` | `numeric(5,1)` | NO | `-` | Operativo | `-` | Atributo `ancho_cm` perteneciente a la entidad `envios.paquetes_bultos`. |
| 07 | `largo_cm` | `DECIMAL(5, 1)` | `numeric(5,1)` | NO | `-` | Operativo | `-` | Atributo `largo_cm` perteneciente a la entidad `envios.paquetes_bultos`. |
| 08 | `peso_volumetrico_kg` | `NUMERIC(24, 9)` | `numeric(10,3)` | SÍ | `-` | Operativo | `-` | Atributo `peso_volumetrico_kg` perteneciente a la entidad `envios.paquetes_bultos`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_envios_paquetes] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_envios_pb_codigo] UNIQUE ([codigo_bulto])`

---

### FICHA 132: `envios.paquetes_contenido_lotes`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Trazabilidad Sanitaria — Sin datos personales directos
- **Propósito Funcional:** Registro de qué lote y SKU específico fue embalado en cada caja.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_paquete_bulto` | `BIGINT` | `bigint` | NO | `FK → envios.paquetes_bultos(ID)` | Operativo | `REF: envios.paquetes_bultos(ID)` | Llave foránea que referencia la entidad `envios.paquetes_bultos` manteniendo integridad referencial. |
| 03 | `ID_orden_detalle` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes_detalles(ID)` | Operativo | `REF: ventas.ordenes_detalles(ID)` | Llave foránea que referencia la entidad `ventas.ordenes_detalles` manteniendo integridad referencial. |
| 04 | `ID_lote` | `BIGINT` | `bigint` | NO | `FK → wms.lotes_fabricacion_sanitaria(ID)` | Operativo | `REF: wms.lotes_fabricacion_sanitaria(ID)` | Llave foránea que referencia la entidad `wms.lotes_fabricacion_sanitaria` manteniendo integridad referencial. |
| 05 | `cantidad_piezas_en_paquete` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [cantidad_piezas_en_paquete]>=(1)` | Atributo `cantidad_piezas_en_paquete` perteneciente a la entidad `envios.paquetes_contenido_lotes`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_envios_contenido_lotes] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_envios_pcl_cant] CHECK ([cantidad_piezas_en_paquete]>=(1))`

---

### FICHA 133: `envios.guias_rastreo`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Logística — Sin datos personales directos
- **Propósito Funcional:** Números de rastreo (tracking) y etiquetas generadas en PDF.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_paquete_bulto` | `BIGINT` | `bigint` | NO | `FK → envios.paquetes_bultos(ID)` | Operativo | `REF: envios.paquetes_bultos(ID)` | Llave foránea que referencia la entidad `envios.paquetes_bultos` manteniendo integridad referencial. |
| 03 | `numero_guia_tracking` | `NVARCHAR(80)` | `character varying(80)` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `numero_guia_tracking` perteneciente a la entidad `envios.guias_rastreo`. |
| 04 | `url_rastreo_directo` | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | Operativo | `-` | Atributo `url_rastreo_directo` perteneciente a la entidad `envios.guias_rastreo`. |
| 05 | `etiqueta_pdf_base64_url` | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | Operativo | `-` | Atributo `etiqueta_pdf_base64_url` perteneciente a la entidad `envios.guias_rastreo`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_envios_guias] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_envios_gr_guia] UNIQUE ([numero_guia_tracking])`

---

### FICHA 134: `envios.eventos_tracking_bitacora`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Bitácora
- **Clasificación LFPDPPP:** Logística — Sin datos personales directos
- **Propósito Funcional:** Webhooks de paqueterías reportando tránsitos y escalas.
- **Columnas:** `13` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_guia_rastreo` | `BIGINT` | `bigint` | NO | `FK → envios.guias_rastreo(ID)` | Operativo | `REF: envios.guias_rastreo(ID)` | Llave foránea que referencia la entidad `envios.guias_rastreo` manteniendo integridad referencial. |
| 03 | `codigo_estatus_paqueteria` | `NVARCHAR(40)` | `character varying(40)` | NO | `-` | Operativo | `-` | Código identificador único de negocio para estatus paqueteria. |
| 04 | `descripcion_evento` | `NVARCHAR(250)` | `character varying(250)` | NO | `-` | Operativo | `-` | Atributo `descripcion_evento` perteneciente a la entidad `envios.eventos_tracking_bitacora`. |
| 05 | `ubicacion_ciudad_evento` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `ubicacion_ciudad_evento` perteneciente a la entidad `envios.eventos_tracking_bitacora`. |
| 06 | `fecha_hora_evento` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `-` | Marca temporal correspondiente a hora evento. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_envios_eventos_tracking] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 135: `envios.intentos_entrega_fallidos`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Logística — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Intentos no concretados por domicilio cerrado o cliente ausente.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_despacho` | `BIGINT` | `bigint` | NO | `FK → envios.despachos_orden(ID)` | Operativo | `REF: envios.despachos_orden(ID)` | Llave foránea que referencia la entidad `envios.despachos_orden` manteniendo integridad referencial. |
| 03 | `numero_visita` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [numero_visita]>=(1) AND [numero_visita]<=(3); [numero_visita]>=(1) AND [numero_visita]<=(3)` | Atributo `numero_visita` perteneciente a la entidad `envios.intentos_entrega_fallidos`. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 motivo_no_entrega</span> | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `motivo_no_entrega` perteneciente a la entidad `envios.intentos_entrega_fallidos`. |
| 05 | `fecha_intento` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a intento. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_envios_intentos_fallidos] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_envios_ief_visita] CHECK ([numero_visita]>=(1) AND [numero_visita]<=(3))`

---

### FICHA 136: `envios.incidencias_logisticas`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Legal / Seguros — Sin datos personales directos
- **Propósito Funcional:** Reportes formales de paquetes dañados, derrames o extravíos.
- **Columnas:** `12` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_despacho` | `BIGINT` | `bigint` | NO | `FK → envios.despachos_orden(ID)` | Operativo | `REF: envios.despachos_orden(ID)` | Llave foránea que referencia la entidad `envios.despachos_orden` manteniendo integridad referencial. |
| 03 | `tipo_incidencia` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `CHECK: [tipo_incidencia]=N'DIRECCION_INEXISTENTE' OR [tipo_incidencia]=N'ROBO_EN_TRANSITO' OR [tipo_incidencia]=N'PAQUETE_DANADO_DERRAME' OR [tipo_incidencia]=N'EXTRAVIO_TOTAL'; [tipo_incidencia]=N'DIRECCION_INEXISTENTE' OR [tipo_incidencia]=N'ROBO_EN_TRANSITO' OR [tipo_incidencia]=N'PAQUETE_DANADO_DERRAME' OR [tipo_incidencia]=N'EXTRAVIO_TOTAL'; [tipo_incidencia]=N'DIRECCION_INEXISTENTE' OR [tipo_incidencia]=N'ROBO_EN_TRANSITO' OR [tipo_incidencia]=N'PAQUETE_DANADO_DERRAME' OR [tipo_incidencia]=N'EXTRAVIO_TOTAL'; [tipo_incidencia]=N'DIRECCION_INEXISTENTE' OR [tipo_incidencia]=N'ROBO_EN_TRANSITO' OR [tipo_incidencia]=N'PAQUETE_DANADO_DERRAME' OR [tipo_incidencia]=N'EXTRAVIO_TOTAL'` | Atributo `tipo_incidencia` perteneciente a la entidad `envios.incidencias_logisticas`. |
| 04 | `descripcion_hechos` | `NVARCHAR(500)` | `character varying(500)` | NO | `-` | Operativo | `-` | Atributo `descripcion_hechos` perteneciente a la entidad `envios.incidencias_logisticas`. |
| 05 | `indemnizacion_reclamada` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `indemnizacion_reclamada` perteneciente a la entidad `envios.incidencias_logisticas`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_envios_incidencias] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_envios_il_tipo] CHECK ([tipo_incidencia]=N'DIRECCION_INEXISTENTE' OR [tipo_incidencia]=N'ROBO_EN_TRANSITO' OR [tipo_incidencia]=N'PAQUETE_DANADO_DERRAME' OR [tipo_incidencia]=N'EXTRAVIO_TOTAL')`

---

### FICHA 137: `envios.seguros_mercancia`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Financiero — Sin datos personales directos
- **Propósito Funcional:** Pólizas de cobertura de carga contra siniestros en tránsito.
- **Columnas:** `13` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_despacho` | `BIGINT` | `bigint` | NO | `FK → envios.despachos_orden(ID) / UQ` | Operativo | `UNIQUE; REF: envios.despachos_orden(ID)` | Llave foránea que referencia la entidad `envios.despachos_orden` manteniendo integridad referencial. |
| 03 | `aseguradora` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `aseguradora` perteneciente a la entidad `envios.seguros_mercancia`. |
| 04 | `numero_poliza` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `numero_poliza` perteneciente a la entidad `envios.seguros_mercancia`. |
| 05 | `valor_asegurado` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `valor_asegurado` perteneciente a la entidad `envios.seguros_mercancia`. |
| 06 | `costo_prima` | `DECIMAL(12, 2)` | `numeric(12,2)` | NO | `-` | Operativo | `-` | Atributo `costo_prima` perteneciente a la entidad `envios.seguros_mercancia`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_envios_seguros] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_envios_sm_despacho] UNIQUE ([ID_despacho])`

---

### FICHA 138: `envios.puntos_recoleccion_pickup`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Lockers inteligentes y puntos de entrega para recolección física.
- **Columnas:** `14` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_transportista` | `BIGINT` | `bigint` | NO | `FK → envios.transportistas_paqueterias(ID)` | Operativo | `REF: envios.transportistas_paqueterias(ID)` | Llave foránea que referencia la entidad `envios.transportistas_paqueterias` manteniendo integridad referencial. |
| 03 | `ID_almacen_origen` | `BIGINT` | `bigint` | NO | `FK → wms.almacenes_cedis(ID)` | Operativo | `REF: wms.almacenes_cedis(ID)` | Llave foránea que referencia la entidad `wms.almacenes_cedis` manteniendo integridad referencial. |
| 04 | `codigo_locker` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para locker. |
| 05 | `nombre_establecimiento` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `nombre_establecimiento` perteneciente a la entidad `envios.puntos_recoleccion_pickup`. |
| 06 | `direccion_completa` | `NVARCHAR(200)` | `character varying(200)` | NO | `-` | Operativo | `-` | Atributo `direccion_completa` perteneciente a la entidad `envios.puntos_recoleccion_pickup`. |
| 07 | `horario_atencion` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `horario_atencion` perteneciente a la entidad `envios.puntos_recoleccion_pickup`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_envios_pickup] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_envios_prp_codigo] UNIQUE ([codigo_locker])`

---

### FICHA 139: `postventa.motivos_devolucion_rma`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Catálogo (21)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Motivos de retorno (Alergia cutánea, Tono incorrecto, Daño físico).
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_motivo` | `NVARCHAR(20)` | `character varying(20)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para motivo. |
| 03 | `descripcion_motivo` | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | Operativo | `-` | Atributo `descripcion_motivo` perteneciente a la entidad `postventa.motivos_devolucion_rma`. |
| 04 | `requiere_dictamen_medico` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Indicador booleano que determina si requiere dictamen medico. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_postventa_motivos_rma] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_postventa_mr_codigo] UNIQUE ([codigo_motivo])`

---

### FICHA 140: `postventa.solicitudes_rma`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Dato Personal / Sanitario — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span>
- **Propósito Funcional:** Devoluciones solicitadas por clientes con fotografías de evidencia.
- **Columnas:** `14` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `folio_rma` | `NVARCHAR(35)` | `character varying(35)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de rma. |
| 03 | `ID_orden` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes(ID)` | Operativo | `REF: ventas.ordenes(ID)` | Llave foránea que referencia la entidad `ventas.ordenes` manteniendo integridad referencial. |
| 04 | `ID_motivo_rma` | `BIGINT` | `bigint` | NO | `FK → postventa.motivos_devolucion_rma(ID)` | Operativo | `REF: postventa.motivos_devolucion_rma(ID)` | Llave foránea que referencia la entidad `postventa.motivos_devolucion_rma` manteniendo integridad referencial. |
| 05 | `estado_rma` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [estado_rma]=N'RECHAZADA_POR_HIGIENE' OR [estado_rma]=N'APROBADA_REEMBOLSAR' OR [estado_rma]=N'RECIBIDA_EN_QA' OR [estado_rma]=N'GUIA_RETORNO_EMITIDA' OR [estado_rma]=N'SOLICITADA'; [estado_rma]=N'RECHAZADA_POR_HIGIENE' OR [estado_rma]=N'APROBADA_REEMBOLSAR' OR [estado_rma]=N'RECIBIDA_EN_QA' OR [estado_rma]=N'GUIA_RETORNO_EMITIDA' OR [estado_rma]=N'SOLICITADA'; [estado_rma]=N'RECHAZADA_POR_HIGIENE' OR [estado_rma]=N'APROBADA_REEMBOLSAR' OR [estado_rma]=N'RECIBIDA_EN_QA' OR [estado_rma]=N'GUIA_RETORNO_EMITIDA' OR [estado_rma]=N'SOLICITADA'; [estado_rma]=N'RECHAZADA_POR_HIGIENE' OR [estado_rma]=N'APROBADA_REEMBOLSAR' OR [estado_rma]=N'RECIBIDA_EN_QA' OR [estado_rma]=N'GUIA_RETORNO_EMITIDA' OR [estado_rma]=N'SOLICITADA'; [estado_rma]=N'RECHAZADA_POR_HIGIENE' OR [estado_rma]=N'APROBADA_REEMBOLSAR' OR [estado_rma]=N'RECIBIDA_EN_QA' OR [estado_rma]=N'GUIA_RETORNO_EMITIDA' OR [estado_rma]=N'SOLICITADA'` | Atributo `estado_rma` perteneciente a la entidad `postventa.solicitudes_rma`. |
| 06 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 fotografia_evidencia_url</span> | `NVARCHAR(300)` | `character varying(300)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `fotografia_evidencia_url` perteneciente a la entidad `postventa.solicitudes_rma`. |
| 07 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 descripcion_caso_cliente</span> | `NVARCHAR(500)` | `character varying(500)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `descripcion_caso_cliente` perteneciente a la entidad `postventa.solicitudes_rma`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_postventa_solicitudes_rma] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_postventa_srma_folio] UNIQUE ([folio_rma])`
- `CONSTRAINT [CK_postventa_srma_est] CHECK ([estado_rma]=N'RECHAZADA_POR_HIGIENE' OR [estado_rma]=N'APROBADA_REEMBOLSAR' OR [estado_rma]=N'RECIBIDA_EN_QA' OR [estado_rma]=N'GUIA_RETORNO_EMITIDA' OR [estado_rma]=N'SOLICITADA')`

---

### FICHA 141: `postventa.rma_detalles`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** SKUs y piezas reclamadas en la solicitud de devolución.
- **Columnas:** `11` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_solicitud_rma` | `BIGINT` | `bigint` | NO | `FK → postventa.solicitudes_rma(ID)` | Operativo | `REF: postventa.solicitudes_rma(ID)` | Llave foránea que referencia la entidad `postventa.solicitudes_rma` manteniendo integridad referencial. |
| 03 | `ID_orden_detalle` | `BIGINT` | `bigint` | NO | `FK → ventas.ordenes_detalles(ID)` | Operativo | `REF: ventas.ordenes_detalles(ID)` | Llave foránea que referencia la entidad `ventas.ordenes_detalles` manteniendo integridad referencial. |
| 04 | `cantidad_devuelta` | `INT` | `integer` | NO | `-` | Operativo | `CHECK: [cantidad_devuelta]>=(1)` | Atributo `cantidad_devuelta` perteneciente a la entidad `postventa.rma_detalles`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_postventa_rma_detalles] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_postventa_rd_cant] CHECK ([cantidad_devuelta]>=(1))`

---

### FICHA 142: `postventa.inspeccion_sanitaria_retorno`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sanitaria Higiénica — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span>
- **Propósito Funcional:** Dictamen técnico de cuarentena (destrucción obligatoria por higiene).
- **Columnas:** `13` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_rma_detalle` | `BIGINT` | `bigint` | NO | `FK → postventa.rma_detalles(ID) / UQ` | Operativo | `UNIQUE; REF: postventa.rma_detalles(ID)` | Llave foránea que referencia la entidad `postventa.rma_detalles` manteniendo integridad referencial. |
| 03 | `sello_seguridad_fue_abierto` | `BIT` | `boolean CONSTRAINT inspeccion_sanitaria_retorn_sello_seguridad_fue_abiert_not_null` | NO | `-` | Operativo | `-` | Atributo `sello_seguridad_fue_abierto` perteneciente a la entidad `postventa.inspeccion_sanitaria_retorno`. |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 contenido_usado_porcentaje</span> | `DECIMAL(4, 1)` | `numeric(4,1) CONSTRAINT inspeccion_sanitaria_retorn_contenido_usado_porcentaje_not_null` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `contenido_usado_porcentaje` perteneciente a la entidad `postventa.inspeccion_sanitaria_retorno`. |
| 05 | `destino_sanitario_autorizado` | `NVARCHAR(30)` | `character varying(30) CONSTRAINT inspeccion_sanitaria_retorn_destino_sanitario_autoriza_not_null` | NO | `-` | Operativo | `CHECK: [destino_sanitario_autorizado]=N'REINGRESO_STOCK_SELLADO' OR [destino_sanitario_autorizado]=N'DONACION_REACONDICIONADA' OR [destino_sanitario_autorizado]=N'DESTRUCCION_INMEDIATA_RESIDUOS'; [destino_sanitario_autorizado]=N'REINGRESO_STOCK_SELLADO' OR [destino_sanitario_autorizado]=N'DONACION_REACONDICIONADA' OR [destino_sanitario_autorizado]=N'DESTRUCCION_INMEDIATA_RESIDUOS'; [destino_sanitario_autorizado]=N'REINGRESO_STOCK_SELLADO' OR [destino_sanitario_autorizado]=N'DONACION_REACONDICIONADA' OR [destino_sanitario_autorizado]=N'DESTRUCCION_INMEDIATA_RESIDUOS'` | Atributo `destino_sanitario_autorizado` perteneciente a la entidad `postventa.inspeccion_sanitaria_retorno`. |
| 06 | `dictamen_auditor` | `NVARCHAR(250)` | `character varying(250)` | NO | `-` | Operativo | `-` | Atributo `dictamen_auditor` perteneciente a la entidad `postventa.inspeccion_sanitaria_retorno`. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_postventa_inspeccion_retorno] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_postventa_isr_rmadetalle] UNIQUE ([ID_rma_detalle])`
- `CONSTRAINT [CK_postventa_isr_dest] CHECK ([destino_sanitario_autorizado]=N'REINGRESO_STOCK_SELLADO' OR [destino_sanitario_autorizado]=N'DONACION_REACONDICIONADA' OR [destino_sanitario_autorizado]=N'DESTRUCCION_INMEDIATA_RESIDUOS')`

---

### FICHA 143: `postventa.tickets_soporte`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Casos de atención al cliente y reclamaciones de servicio.
- **Columnas:** `14` | **Restricciones:** `5`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `folio_ticket` | `NVARCHAR(35)` | `character varying(35)` | NO | `UQ` | Operativo | `UNIQUE` | Folio documental único asignado para trazabilidad de ticket. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 asunto</span> | `NVARCHAR(120)` | `character varying(120)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `asunto` perteneciente a la entidad `postventa.tickets_soporte`. |
| 05 | `categoria_ticket` | `NVARCHAR(30)` | `character varying(30)` | NO | `-` | Operativo | `CHECK: [categoria_ticket]=N'PRODUCTO_DEFECTUOSO' OR [categoria_ticket]=N'FACTURACION_CFDI' OR [categoria_ticket]=N'ASESORIA_DERMATOLOGICA' OR [categoria_ticket]=N'ENVIO_DEMORADO'; [categoria_ticket]=N'PRODUCTO_DEFECTUOSO' OR [categoria_ticket]=N'FACTURACION_CFDI' OR [categoria_ticket]=N'ASESORIA_DERMATOLOGICA' OR [categoria_ticket]=N'ENVIO_DEMORADO'; [categoria_ticket]=N'PRODUCTO_DEFECTUOSO' OR [categoria_ticket]=N'FACTURACION_CFDI' OR [categoria_ticket]=N'ASESORIA_DERMATOLOGICA' OR [categoria_ticket]=N'ENVIO_DEMORADO'; [categoria_ticket]=N'PRODUCTO_DEFECTUOSO' OR [categoria_ticket]=N'FACTURACION_CFDI' OR [categoria_ticket]=N'ASESORIA_DERMATOLOGICA' OR [categoria_ticket]=N'ENVIO_DEMORADO'` | Atributo `categoria_ticket` perteneciente a la entidad `postventa.tickets_soporte`. |
| 06 | `prioridad` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [prioridad]=N'URGENTE' OR [prioridad]=N'ALTA' OR [prioridad]=N'MEDIA' OR [prioridad]=N'BAJA'; [prioridad]=N'URGENTE' OR [prioridad]=N'ALTA' OR [prioridad]=N'MEDIA' OR [prioridad]=N'BAJA'; [prioridad]=N'URGENTE' OR [prioridad]=N'ALTA' OR [prioridad]=N'MEDIA' OR [prioridad]=N'BAJA'; [prioridad]=N'URGENTE' OR [prioridad]=N'ALTA' OR [prioridad]=N'MEDIA' OR [prioridad]=N'BAJA'` | Atributo `prioridad` perteneciente a la entidad `postventa.tickets_soporte`. |
| 07 | `estado_ticket` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [estado_ticket]=N'CERRADO' OR [estado_ticket]=N'RESUELTO' OR [estado_ticket]=N'ESPERANDO_CLIENTE' OR [estado_ticket]=N'EN_PROCESO' OR [estado_ticket]=N'ABIERTO'; [estado_ticket]=N'CERRADO' OR [estado_ticket]=N'RESUELTO' OR [estado_ticket]=N'ESPERANDO_CLIENTE' OR [estado_ticket]=N'EN_PROCESO' OR [estado_ticket]=N'ABIERTO'; [estado_ticket]=N'CERRADO' OR [estado_ticket]=N'RESUELTO' OR [estado_ticket]=N'ESPERANDO_CLIENTE' OR [estado_ticket]=N'EN_PROCESO' OR [estado_ticket]=N'ABIERTO'; [estado_ticket]=N'CERRADO' OR [estado_ticket]=N'RESUELTO' OR [estado_ticket]=N'ESPERANDO_CLIENTE' OR [estado_ticket]=N'EN_PROCESO' OR [estado_ticket]=N'ABIERTO'; [estado_ticket]=N'CERRADO' OR [estado_ticket]=N'RESUELTO' OR [estado_ticket]=N'ESPERANDO_CLIENTE' OR [estado_ticket]=N'EN_PROCESO' OR [estado_ticket]=N'ABIERTO'` | Atributo `estado_ticket` perteneciente a la entidad `postventa.tickets_soporte`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_postventa_tickets] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_postventa_ts_folio] UNIQUE ([folio_ticket])`
- `CONSTRAINT [CK_postventa_ts_cat] CHECK ([categoria_ticket]=N'PRODUCTO_DEFECTUOSO' OR [categoria_ticket]=N'FACTURACION_CFDI' OR [categoria_ticket]=N'ASESORIA_DERMATOLOGICA' OR [categoria_ticket]=N'ENVIO_DEMORADO')`
- `CONSTRAINT [CK_postventa_ts_est] CHECK ([estado_ticket]=N'CERRADO' OR [estado_ticket]=N'RESUELTO' OR [estado_ticket]=N'ESPERANDO_CLIENTE' OR [estado_ticket]=N'EN_PROCESO' OR [estado_ticket]=N'ABIERTO')`
- `CONSTRAINT [CK_postventa_ts_prio] CHECK ([prioridad]=N'URGENTE' OR [prioridad]=N'ALTA' OR [prioridad]=N'MEDIA' OR [prioridad]=N'BAJA')`

---

### FICHA 144: `postventa.tickets_mensajes`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Conversación y seguimiento entre agente y cliente.
- **Columnas:** `12` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_ticket` | `BIGINT` | `bigint` | NO | `FK → postventa.tickets_soporte(ID)` | Operativo | `REF: postventa.tickets_soporte(ID)` | Llave foránea que referencia la entidad `postventa.tickets_soporte` manteniendo integridad referencial. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_usuario_emisor</span> | `BIGINT` | `bigint` | NO | `FK → seguridad.usuarios(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: seguridad.usuarios(ID)` | Llave foránea que referencia la entidad `seguridad.usuarios` manteniendo integridad referencial. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 mensaje_cuerpo</span> | `NVARCHAR(MAX)` | `text` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `mensaje_cuerpo` perteneciente a la entidad `postventa.tickets_mensajes`. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 adjunto_url</span> | `NVARCHAR(300)` | `character varying(300)` | SÍ | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `adjunto_url` perteneciente a la entidad `postventa.tickets_mensajes`. |
| 06 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 07 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 08 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 09 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 10 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 11 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 12 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_postventa_tickets_mensajes] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 145: `postventa.reportes_farmacovigilancia`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Sanitaria COFEPRIS — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Notificación formal de reacciones adversas dermatológicas severas.
- **Columnas:** `16` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 folio_cofepris_ram</span> | `NVARCHAR(45)` | `character varying(45)` | NO | `UQ` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `UNIQUE` | Folio documental único asignado para trazabilidad de cofepris ram. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_cliente</span> | `BIGINT` | `bigint` | NO | `FK → clientes.clientes(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: clientes.clientes(ID)` | Llave foránea que referencia la entidad `clientes.clientes` manteniendo integridad referencial. |
| 04 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 ID_producto</span> | `BIGINT` | `bigint` | NO | `FK → catalogo.productos_maestros(ID)` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `REF: catalogo.productos_maestros(ID)` | Llave foránea que referencia la entidad `catalogo.productos_maestros` manteniendo integridad referencial. |
| 05 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 ID_lote</span> | `BIGINT` | `bigint` | NO | `FK → wms.lotes_fabricacion_sanitaria(ID)` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `REF: wms.lotes_fabricacion_sanitaria(ID)` | Llave foránea que referencia la entidad `wms.lotes_fabricacion_sanitaria` manteniendo integridad referencial. |
| 06 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 sintomas_reaccion_adversa</span> | `NVARCHAR(MAX)` | `text` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Descripción clínica de síntomas dermatológicos adversos reportados (COFEPRIS). |
| 07 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 requirio_atencion_hospitalaria</span> | `BIT` | `boolean CONSTRAINT reportes_farmacovigilancia_requirio_atencion_hospitala_not_null` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Indicador de gravedad médica si el evento adverso requirió hospitalización. |
| 08 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 fecha_aparicion_sintomas</span> | `DATE` | `date` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Marca temporal correspondiente a aparicion sintomas. |
| 09 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 notificado_a_autoridad_sanitaria</span> | `BIT` | `boolean` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `DEFAULT 0` | Atributo `notificado_a_autoridad_sanitaria` perteneciente a la entidad `postventa.reportes_farmacovigilancia`. |
| 10 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 11 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 12 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 13 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 14 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 15 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 16 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_postventa_farmacovigilancia] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_postventa_rf_folio] UNIQUE ([folio_cofepris_ram])`

---

### FICHA 146: `auditoria.tipos_evento_sistema`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Catálogo (22)
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Catálogo de eventos auditables (Login, Soft Delete, Cambio Precios).
- **Columnas:** `11` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `codigo_evento` | `NVARCHAR(30)` | `character varying(30)` | NO | `UQ` | Operativo | `UNIQUE` | Código identificador único de negocio para evento. |
| 03 | `nombre_evento` | `NVARCHAR(80)` | `character varying(80)` | NO | `-` | Operativo | `-` | Atributo `nombre_evento` perteneciente a la entidad `auditoria.tipos_evento_sistema`. |
| 04 | `nivel_severidad` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [nivel_severidad]=N'CRITICO_SEGURIDAD' OR [nivel_severidad]=N'ADVERTENCIA' OR [nivel_severidad]=N'INFO'; [nivel_severidad]=N'CRITICO_SEGURIDAD' OR [nivel_severidad]=N'ADVERTENCIA' OR [nivel_severidad]=N'INFO'; [nivel_severidad]=N'CRITICO_SEGURIDAD' OR [nivel_severidad]=N'ADVERTENCIA' OR [nivel_severidad]=N'INFO'` | Atributo `nivel_severidad` perteneciente a la entidad `auditoria.tipos_evento_sistema`. |
| 05 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 06 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 07 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 08 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 09 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 10 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 11 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_auditoria_tipos_evento] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_auditoria_tes_codigo] UNIQUE ([codigo_evento])`
- `CONSTRAINT [CK_auditoria_tes_sev] CHECK ([nivel_severidad]=N'CRITICO_SEGURIDAD' OR [nivel_severidad]=N'ADVERTENCIA' OR [nivel_severidad]=N'INFO')`

---

### FICHA 147: `auditoria.bitacora_seguridad_global`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Bitácora Forense
- **Clasificación LFPDPPP:** Ciberseguridad Penal — <span style="background-color:#FEE2E2;color:#991B1B;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS SENSIBLES DE SALUD / SEGURIDAD</span> <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Trazabilidad con firma HMAC/SHA-256 (Arts. 211 bis 1–7 CPF).
- **Columnas:** `16` | **Restricciones:** `1`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `ID_tipo_evento` | `BIGINT` | `bigint` | NO | `FK → auditoria.tipos_evento_sistema(ID)` | Operativo | `REF: auditoria.tipos_evento_sistema(ID)` | Llave foránea que referencia la entidad `auditoria.tipos_evento_sistema` manteniendo integridad referencial. |
| 03 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_usuario</span> | `BIGINT` | `bigint` | SÍ | `FK → seguridad.usuarios(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: seguridad.usuarios(ID)` | Llave foránea que referencia la entidad `seguridad.usuarios` manteniendo integridad referencial. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 direccion_ip</span> | `NVARCHAR(45)` | `character varying(45)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Dirección IPv4/IPv6 de origen capturada durante la sesión o evento de seguridad. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 user_agent</span> | `NVARCHAR(350)` | `character varying(350)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Cadena identificadora de navegador, dispositivo y sistema operativo del usuario. |
| 06 | `modulo_origen` | `NVARCHAR(60)` | `character varying(60)` | NO | `-` | Operativo | `-` | Atributo `modulo_origen` perteneciente a la entidad `auditoria.bitacora_seguridad_global`. |
| 07 | `descripcion_evento` | `NVARCHAR(500)` | `character varying(500)` | NO | `-` | Operativo | `-` | Atributo `descripcion_evento` perteneciente a la entidad `auditoria.bitacora_seguridad_global`. |
| 08 | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">🔴 firma_integridad_hash</span> | `NVARCHAR(128)` | `character varying(128)` | NO | `-` | <span style="background-color:#FEE2E2;color:#991B1B;padding:1px 6px;border-radius:4px;font-weight:bold;">SENSIBLE</span> | `-` | Atributo `firma_integridad_hash` perteneciente a la entidad `auditoria.bitacora_seguridad_global`. |
| 09 | `fecha_evento` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Marca temporal correspondiente a evento. |
| 10 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 11 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 12 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 13 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 14 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 15 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 16 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_auditoria_seguridad] PRIMARY KEY CLUSTERED ([ID])`

---

### FICHA 148: `auditoria.bitacora_cambios_datos`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Bitácora DML
- **Clasificación LFPDPPP:** Forense / Integridad — Sin datos personales directos
- **Propósito Funcional:** Historial de valores anteriores y nuevos en formato JSON.
- **Columnas:** `14` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `nombre_tabla` | `NVARCHAR(100)` | `character varying(100)` | NO | `-` | Operativo | `-` | Atributo `nombre_tabla` perteneciente a la entidad `auditoria.bitacora_cambios_datos`. |
| 03 | `id_registro_afectado` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Atributo `id_registro_afectado` perteneciente a la entidad `auditoria.bitacora_cambios_datos`. |
| 04 | `tipo_operacion` | `NVARCHAR(15)` | `character varying(15)` | NO | `-` | Operativo | `CHECK: [tipo_operacion]=N'SOFT_DELETE' OR [tipo_operacion]=N'UPDATE' OR [tipo_operacion]=N'INSERT'; [tipo_operacion]=N'SOFT_DELETE' OR [tipo_operacion]=N'UPDATE' OR [tipo_operacion]=N'INSERT'; [tipo_operacion]=N'SOFT_DELETE' OR [tipo_operacion]=N'UPDATE' OR [tipo_operacion]=N'INSERT'` | Atributo `tipo_operacion` perteneciente a la entidad `auditoria.bitacora_cambios_datos`. |
| 05 | `valores_anteriores_json` | `NVARCHAR(MAX)` | `text` | SÍ | `-` | Operativo | `-` | Atributo `valores_anteriores_json` perteneciente a la entidad `auditoria.bitacora_cambios_datos`. |
| 06 | `valores_nuevos_json` | `NVARCHAR(MAX)` | `text` | NO | `-` | Operativo | `-` | Atributo `valores_nuevos_json` perteneciente a la entidad `auditoria.bitacora_cambios_datos`. |
| 07 | `motivo_cambio` | `NVARCHAR(250)` | `character varying(250)` | SÍ | `-` | Operativo | `-` | Atributo `motivo_cambio` perteneciente a la entidad `auditoria.bitacora_cambios_datos`. |
| 08 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 09 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 10 | `creado_por` | `BIGINT` | `bigint` | NO | `FK → seguridad.usuarios(ID)` | Operativo | `REF: seguridad.usuarios(ID)` | Identificador del usuario u operador que originó el registro. |
| 11 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 12 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 13 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 14 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_auditoria_cambios] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_auditoria_bcd_tipo] CHECK ([tipo_operacion]=N'SOFT_DELETE' OR [tipo_operacion]=N'UPDATE' OR [tipo_operacion]=N'INSERT')`

---

### FICHA 149: `sistema.parametros_configuracion`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Maestra
- **Clasificación LFPDPPP:** Sin Datos Personales — Sin datos personales directos
- **Propósito Funcional:** Parámetros del sistema modificables en caliente.
- **Columnas:** `13` | **Restricciones:** `3`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | `clave_parametro` | `NVARCHAR(60)` | `character varying(60)` | NO | `UQ` | Operativo | `UNIQUE` | Atributo `clave_parametro` perteneciente a la entidad `sistema.parametros_configuracion`. |
| 03 | `valor_parametro` | `NVARCHAR(500)` | `character varying(500)` | NO | `-` | Operativo | `-` | Atributo `valor_parametro` perteneciente a la entidad `sistema.parametros_configuracion`. |
| 04 | `tipo_dato` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [tipo_dato]=N'JSON' OR [tipo_dato]=N'BOOLEAN' OR [tipo_dato]=N'DECIMAL' OR [tipo_dato]=N'INTEGER' OR [tipo_dato]=N'STRING'; [tipo_dato]=N'JSON' OR [tipo_dato]=N'BOOLEAN' OR [tipo_dato]=N'DECIMAL' OR [tipo_dato]=N'INTEGER' OR [tipo_dato]=N'STRING'; [tipo_dato]=N'JSON' OR [tipo_dato]=N'BOOLEAN' OR [tipo_dato]=N'DECIMAL' OR [tipo_dato]=N'INTEGER' OR [tipo_dato]=N'STRING'; [tipo_dato]=N'JSON' OR [tipo_dato]=N'BOOLEAN' OR [tipo_dato]=N'DECIMAL' OR [tipo_dato]=N'INTEGER' OR [tipo_dato]=N'STRING'; [tipo_dato]=N'JSON' OR [tipo_dato]=N'BOOLEAN' OR [tipo_dato]=N'DECIMAL' OR [tipo_dato]=N'INTEGER' OR [tipo_dato]=N'STRING'` | Atributo `tipo_dato` perteneciente a la entidad `sistema.parametros_configuracion`. |
| 05 | `descripcion` | `NVARCHAR(250)` | `character varying(250)` | NO | `-` | Operativo | `-` | Atributo `descripcion` perteneciente a la entidad `sistema.parametros_configuracion`. |
| 06 | `es_modificable_en_caliente` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Indicador booleano que determina si es modificable en caliente. |
| 07 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 08 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 09 | `creado_por` | `BIGINT` | `bigint` | NO | `FK → seguridad.usuarios(ID)` | Operativo | `REF: seguridad.usuarios(ID)` | Identificador del usuario u operador que originó el registro. |
| 10 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 11 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 12 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 13 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_sistema_parametros] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [UQ_sistema_pc_clave] UNIQUE ([clave_parametro])`
- `CONSTRAINT [CK_sistema_pc_tipo] CHECK ([tipo_dato]=N'JSON' OR [tipo_dato]=N'BOOLEAN' OR [tipo_dato]=N'DECIMAL' OR [tipo_dato]=N'INTEGER' OR [tipo_dato]=N'STRING')`

---

### FICHA 150: `sistema.notificaciones_push_email`
- **Autor Responsable:** Integrante 3 (Tablas 101–150)
- **Módulo:** Submódulo 3: Compras, WMS, Cadena de Frío, Envíos, Postventa RMA y Auditoría Forense | **Categoría:** Transaccional
- **Clasificación LFPDPPP:** Dato Personal — <span style="background-color:#F3E8FF;color:#6B21A8;padding:2px 6px;border-radius:4px;font-weight:bold;">CONTIENE DATOS PERSONALES PRIVADOS</span>
- **Propósito Funcional:** Cola de mensajería transaccional enviada a usuarios.
- **Columnas:** `15` | **Restricciones:** `2`

| # | Columna | Tipo SQL Server | Tipo PostgreSQL | Nulo | Clave / FK | Clasificación Privacidad | Restricciones | Descripción Semántica |
| :---: | :--- | :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| 01 | `ID` | `BIGINT` | `bigint` | NO | `PK (IDENTITY)` | Operativo | `-` | Identificador único autoincremental (llave primaria surrogate) del registro. |
| 02 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 ID_usuario_destinatario</span> | `BIGINT` | `bigint` | NO | `FK → seguridad.usuarios(ID)` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `REF: seguridad.usuarios(ID)` | Llave foránea que referencia la entidad `seguridad.usuarios` manteniendo integridad referencial. |
| 03 | `tipo_canal` | `NVARCHAR(20)` | `character varying(20)` | NO | `-` | Operativo | `CHECK: [tipo_canal]=N'WHATSAPP' OR [tipo_canal]=N'SMS' OR [tipo_canal]=N'PUSH_APP' OR [tipo_canal]=N'EMAIL'; [tipo_canal]=N'WHATSAPP' OR [tipo_canal]=N'SMS' OR [tipo_canal]=N'PUSH_APP' OR [tipo_canal]=N'EMAIL'; [tipo_canal]=N'WHATSAPP' OR [tipo_canal]=N'SMS' OR [tipo_canal]=N'PUSH_APP' OR [tipo_canal]=N'EMAIL'; [tipo_canal]=N'WHATSAPP' OR [tipo_canal]=N'SMS' OR [tipo_canal]=N'PUSH_APP' OR [tipo_canal]=N'EMAIL'` | Atributo `tipo_canal` perteneciente a la entidad `sistema.notificaciones_push_email`. |
| 04 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 titulo_asunto</span> | `NVARCHAR(150)` | `character varying(150)` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `titulo_asunto` perteneciente a la entidad `sistema.notificaciones_push_email`. |
| 05 | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">🟣 cuerpo_mensaje</span> | `NVARCHAR(MAX)` | `text` | NO | `-` | <span style="background-color:#F3E8FF;color:#6B21A8;padding:1px 6px;border-radius:4px;font-weight:bold;">PRIVADO</span> | `-` | Atributo `cuerpo_mensaje` perteneciente a la entidad `sistema.notificaciones_push_email`. |
| 06 | `enviada` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 0` | Atributo `enviada` perteneciente a la entidad `sistema.notificaciones_push_email`. |
| 07 | `fecha_envio` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Marca temporal correspondiente a envio. |
| 08 | `error_envio` | `NVARCHAR(300)` | `character varying(300)` | SÍ | `-` | Operativo | `-` | Atributo `error_envio` perteneciente a la entidad `sistema.notificaciones_push_email`. |
| 09 | `activo` | `BIT` | `boolean` | NO | `-` | Operativo | `DEFAULT 1` | Bandera booleana de vigencia lógica (1/TRUE = Activo, 0/FALSE = Baja lógica / Soft Delete). |
| 10 | `fecha_creacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | NO | `-` | Operativo | `DEFAULT sysdatetime` | Fecha y hora exacta de alta inicial del registro en UTC/sistema. |
| 11 | `creado_por` | `BIGINT` | `bigint` | NO | `-` | Operativo | `-` | Identificador del usuario u operador que originó el registro. |
| 12 | `fecha_modificacion` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora de la última actualización realizada sobre el registro. |
| 13 | `modificado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que efectuó la última modificación. |
| 14 | `fecha_baja` | `DATETIME2(3)` | `timestamp(3) without time zone` | SÍ | `-` | Operativo | `-` | Fecha y hora en que se aplicó la baja lógica (Soft Delete); NULL si continúa vigente. |
| 15 | `eliminado_por` | `BIGINT` | `bigint` | SÍ | `-` | Operativo | `-` | Identificador del usuario u operador que ejecutó el borrado lógico. |

**Restricciones declaradas (`PK / FK / UQ / CHECK`):**
- `CONSTRAINT [PK_sistema_notificaciones] PRIMARY KEY CLUSTERED ([ID])`
- `CONSTRAINT [CK_sistema_npe_canal] CHECK ([tipo_canal]=N'WHATSAPP' OR [tipo_canal]=N'SMS' OR [tipo_canal]=N'PUSH_APP' OR [tipo_canal]=N'EMAIL')`

---