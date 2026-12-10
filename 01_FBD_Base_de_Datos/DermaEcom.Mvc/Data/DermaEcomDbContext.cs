using System;
using System.Collections.Generic;
using DermaEcom.Mvc.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Data;

public partial class DermaEcomDbContext : DbContext
{
    public DermaEcomDbContext(DbContextOptions<DermaEcomDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Roles> Roles { get; set; }
    public virtual DbSet<Permisos> Permisos { get; set; }
    public virtual DbSet<RolesPermisos> RolesPermisos { get; set; }
    public virtual DbSet<Usuarios> Usuarios { get; set; }
    public virtual DbSet<UsuariosRoles> UsuariosRoles { get; set; }
    public virtual DbSet<SesionesActivas> SesionesActivas { get; set; }
    public virtual DbSet<HistorialPasswords> HistorialPasswords { get; set; }
    public virtual DbSet<IntentosLogin> IntentosLogin { get; set; }
    public virtual DbSet<TokensRecuperacion> TokensRecuperacion { get; set; }
    public virtual DbSet<DispositivosConfianza> DispositivosConfianza { get; set; }
    public virtual DbSet<TiposPiel> TiposPiel { get; set; }
    public virtual DbSet<CondicionesDermatologicas> CondicionesDermatologicas { get; set; }
    public virtual DbSet<Clientes> Clientes { get; set; }
    public virtual DbSet<Direcciones> Direcciones { get; set; }
    public virtual DbSet<PerfilCutaneo> PerfilCutaneo { get; set; }
    public virtual DbSet<ClienteCondiciones> ClienteCondiciones { get; set; }
    public virtual DbSet<CuestionariosDiagnostico> CuestionariosDiagnostico { get; set; }
    public virtual DbSet<PreguntasDiagnostico> PreguntasDiagnostico { get; set; }
    public virtual DbSet<OpcionesPregunta> OpcionesPregunta { get; set; }
    public virtual DbSet<EvaluacionesDiagnostico> EvaluacionesDiagnostico { get; set; }
    public virtual DbSet<RespuestasEvaluacion> RespuestasEvaluacion { get; set; }
    public virtual DbSet<ConsentimientosPrivacidad> ConsentimientosPrivacidad { get; set; }
    public virtual DbSet<SolicitudesArco> SolicitudesArco { get; set; }
    public virtual DbSet<PreferenciasComunicacion> PreferenciasComunicacion { get; set; }
    public virtual DbSet<MetodosPagoTokenizados> MetodosPagoTokenizados { get; set; }
    public virtual DbSet<Marcas> Marcas { get; set; }
    public virtual DbSet<LaboratoriosFabricantes> LaboratoriosFabricantes { get; set; }
    public virtual DbSet<Categorias> Categorias { get; set; }
    public virtual DbSet<Subcategorias> Subcategorias { get; set; }
    public virtual DbSet<TiposAplicacion> TiposAplicacion { get; set; }
    public virtual DbSet<CertificacionesSanitarias> CertificacionesSanitarias { get; set; }
    public virtual DbSet<ProductosMaestros> ProductosMaestros { get; set; }
    public virtual DbSet<SubtonosMaquillaje> SubtonosMaquillaje { get; set; }
    public virtual DbSet<AcabadosMaquillaje> AcabadosMaquillaje { get; set; }
    public virtual DbSet<VariantesSku> VariantesSku { get; set; }
    public virtual DbSet<TonosVariante> TonosVariante { get; set; }
    public virtual DbSet<IngredientesInci> IngredientesInci { get; set; }
    public virtual DbSet<AlergenosIngrediente> AlergenosIngrediente { get; set; }
    public virtual DbSet<FormulaIngredientes> FormulaIngredientes { get; set; }
    public virtual DbSet<RegistrosSanitariosCofepris> RegistrosSanitariosCofepris { get; set; }
    public virtual DbSet<AdvertenciasContraindicaciones> AdvertenciasContraindicaciones { get; set; }
    public virtual DbSet<MultimediaVariantes> MultimediaVariantes { get; set; }
    public virtual DbSet<KitsSets> KitsSets { get; set; }
    public virtual DbSet<KitsItems> KitsItems { get; set; }
    public virtual DbSet<ProductosRelacionados> ProductosRelacionados { get; set; }
    public virtual DbSet<HistorialPreciosBase> HistorialPreciosBase { get; set; }
    public virtual DbSet<RutinasBelleza> RutinasBelleza { get; set; }
    public virtual DbSet<RutinasPasos> RutinasPasos { get; set; }
    public virtual DbSet<RutinasProductos> RutinasProductos { get; set; }
    public virtual DbSet<ListasDeseos> ListasDeseos { get; set; }
    public virtual DbSet<TiposDescuento> TiposDescuento { get; set; }
    public virtual DbSet<EstadosOrden> EstadosOrden { get; set; }
    public virtual DbSet<MotivosCancelacionOrden> MotivosCancelacionOrden { get; set; }
    public virtual DbSet<Carritos> Carritos { get; set; }
    public virtual DbSet<ItemsCarrito> ItemsCarrito { get; set; }
    public virtual DbSet<CarritosAbandonadosSeguimiento> CarritosAbandonadosSeguimiento { get; set; }
    public virtual DbSet<PlanesSuscripcion> PlanesSuscripcion { get; set; }
    public virtual DbSet<FrecuenciasSuscripcion> FrecuenciasSuscripcion { get; set; }
    public virtual DbSet<SuscripcionesCliente> SuscripcionesCliente { get; set; }
    public virtual DbSet<SuscripcionesItems> SuscripcionesItems { get; set; }
    public virtual DbSet<SuscripcionesCalendarioEntregas> SuscripcionesCalendarioEntregas { get; set; }
    public virtual DbSet<SuscripcionesBitacoraEstados> SuscripcionesBitacoraEstados { get; set; }
    public virtual DbSet<RegalosPorCompraGwp> RegalosPorCompraGwp { get; set; }
    public virtual DbSet<Ordenes> Ordenes { get; set; }
    public virtual DbSet<OrdenesDetalles> OrdenesDetalles { get; set; }
    public virtual DbSet<OrdenesHistorialEstados> OrdenesHistorialEstados { get; set; }
    public virtual DbSet<OrdenesSplitsAlmacen> OrdenesSplitsAlmacen { get; set; }
    public virtual DbSet<OrdenesImpuestos> OrdenesImpuestos { get; set; }
    public virtual DbSet<OrdenesDescuentos> OrdenesDescuentos { get; set; }
    public virtual DbSet<OrdenesNotasInstrucciones> OrdenesNotasInstrucciones { get; set; }
    public virtual DbSet<ReservasTemporalesStock> ReservasTemporalesStock { get; set; }
    public virtual DbSet<AfiliadosInfluencers> AfiliadosInfluencers { get; set; }
    public virtual DbSet<ComisionesAfiliados> ComisionesAfiliados { get; set; }
    public virtual DbSet<ProveedoresPasarela> ProveedoresPasarela { get; set; }
    public virtual DbSet<MetodosPago> MetodosPago { get; set; }
    public virtual DbSet<Transacciones> Transacciones { get; set; }
    public virtual DbSet<IntentosCobro> IntentosCobro { get; set; }
    public virtual DbSet<SplitMultipagos> SplitMultipagos { get; set; }
    public virtual DbSet<BilleteraElectronica> BilleteraElectronica { get; set; }
    public virtual DbSet<MovimientosBilletera> MovimientosBilletera { get; set; }
    public virtual DbSet<TarjetasRegaloGiftcards> TarjetasRegaloGiftcards { get; set; }
    public virtual DbSet<RedencionesGiftcards> RedencionesGiftcards { get; set; }
    public virtual DbSet<ReglasAntifraude> ReglasAntifraude { get; set; }
    public virtual DbSet<EvaluacionesAntifraude> EvaluacionesAntifraude { get; set; }
    public virtual DbSet<ContracargosChargebacks> ContracargosChargebacks { get; set; }
    public virtual DbSet<ReembolsosTransaccion> ReembolsosTransaccion { get; set; }
    public virtual DbSet<RegimenesSat> RegimenesSat { get; set; }
    public virtual DbSet<UsosCfdi> UsosCfdi { get; set; }
    public virtual DbSet<DatosFiscalesCliente> DatosFiscalesCliente { get; set; }
    public virtual DbSet<FacturasCfdi> FacturasCfdi { get; set; }
    public virtual DbSet<FacturasPartidas> FacturasPartidas { get; set; }
    public virtual DbSet<ComplementosPago> ComplementosPago { get; set; }
    public virtual DbSet<NotasCredito> NotasCredito { get; set; }
    public virtual DbSet<CancelacionesCfdi> CancelacionesCfdi { get; set; }
    public virtual DbSet<Campanias> Campanias { get; set; }
    public virtual DbSet<Cupones> Cupones { get; set; }
    public virtual DbSet<ReglasElegibilidadCupon> ReglasElegibilidadCupon { get; set; }
    public virtual DbSet<CuponesCategoriasExcluidas> CuponesCategoriasExcluidas { get; set; }
    public virtual DbSet<RedencionesCupones> RedencionesCupones { get; set; }
    public virtual DbSet<VentasFlashHorarias> VentasFlashHorarias { get; set; }
    public virtual DbSet<EstadosOrdenCompra> EstadosOrdenCompra { get; set; }
    public virtual DbSet<Proveedores> Proveedores { get; set; }
    public virtual DbSet<ContactosProveedor> ContactosProveedor { get; set; }
    public virtual DbSet<ProveedorSlas> ProveedorSlas { get; set; }
    public virtual DbSet<ProveedorProductos> ProveedorProductos { get; set; }
    public virtual DbSet<Requisiciones> Requisiciones { get; set; }
    public virtual DbSet<RequisicionesDetalles> RequisicionesDetalles { get; set; }
    public virtual DbSet<OrdenesCompra> OrdenesCompra { get; set; }
    public virtual DbSet<OrdenesCompraDetalles> OrdenesCompraDetalles { get; set; }
    public virtual DbSet<RecepcionesMercancia> RecepcionesMercancia { get; set; }
    public virtual DbSet<RecepcionesDetalles> RecepcionesDetalles { get; set; }
    public virtual DbSet<InspeccionesSanitariasQa> InspeccionesSanitariasQa { get; set; }
    public virtual DbSet<AlmacenesCedis> AlmacenesCedis { get; set; }
    public virtual DbSet<ZonasAlmacen> ZonasAlmacen { get; set; }
    public virtual DbSet<PasillosUbicaciones> PasillosUbicaciones { get; set; }
    public virtual DbSet<TiposMovimientoInventario> TiposMovimientoInventario { get; set; }
    public virtual DbSet<LotesFabricacionSanitaria> LotesFabricacionSanitaria { get; set; }
    public virtual DbSet<InventarioLotesUbicacion> InventarioLotesUbicacion { get; set; }
    public virtual DbSet<KardexMovimientos> KardexMovimientos { get; set; }
    public virtual DbSet<AlertasCaducidadProxima> AlertasCaducidadProxima { get; set; }
    public virtual DbSet<MermasDestruccionSanitaria> MermasDestruccionSanitaria { get; set; }
    public virtual DbSet<TransferenciasAlmacenes> TransferenciasAlmacenes { get; set; }
    public virtual DbSet<TransferenciasDetalles> TransferenciasDetalles { get; set; }
    public virtual DbSet<ConteosCiclicosAuditoria> ConteosCiclicosAuditoria { get; set; }
    public virtual DbSet<ConteosCiclicosDetalles> ConteosCiclicosDetalles { get; set; }
    public virtual DbSet<MonitoreoTemperaturaHumedad> MonitoreoTemperaturaHumedad { get; set; }
    public virtual DbSet<TransportistasPaqueterias> TransportistasPaqueterias { get; set; }
    public virtual DbSet<TiposServicioEnvio> TiposServicioEnvio { get; set; }
    public virtual DbSet<TarifasZonasPostales> TarifasZonasPostales { get; set; }
    public virtual DbSet<DespachosOrden> DespachosOrden { get; set; }
    public virtual DbSet<PaquetesBultos> PaquetesBultos { get; set; }
    public virtual DbSet<PaquetesContenidoLotes> PaquetesContenidoLotes { get; set; }
    public virtual DbSet<GuiasRastreo> GuiasRastreo { get; set; }
    public virtual DbSet<EventosTrackingBitacora> EventosTrackingBitacora { get; set; }
    public virtual DbSet<IntentosEntregaFallidos> IntentosEntregaFallidos { get; set; }
    public virtual DbSet<IncidenciasLogisticas> IncidenciasLogisticas { get; set; }
    public virtual DbSet<SegurosMercancia> SegurosMercancia { get; set; }
    public virtual DbSet<PuntosRecoleccionPickup> PuntosRecoleccionPickup { get; set; }
    public virtual DbSet<MotivosDevolucionRma> MotivosDevolucionRma { get; set; }
    public virtual DbSet<SolicitudesRma> SolicitudesRma { get; set; }
    public virtual DbSet<RmaDetalles> RmaDetalles { get; set; }
    public virtual DbSet<InspeccionSanitariaRetorno> InspeccionSanitariaRetorno { get; set; }
    public virtual DbSet<TicketsSoporte> TicketsSoporte { get; set; }
    public virtual DbSet<TicketsMensajes> TicketsMensajes { get; set; }
    public virtual DbSet<ReportesFarmacovigilancia> ReportesFarmacovigilancia { get; set; }
    public virtual DbSet<TiposEventoSistema> TiposEventoSistema { get; set; }
    public virtual DbSet<BitacoraSeguridadGlobal> BitacoraSeguridadGlobal { get; set; }
    public virtual DbSet<BitacoraCambiosDatos> BitacoraCambiosDatos { get; set; }
    public virtual DbSet<ParametrosConfiguracion> ParametrosConfiguracion { get; set; }
    public virtual DbSet<NotificacionesPushEmail> NotificacionesPushEmail { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Roles>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_seguridad_roles");
            entity.HasIndex(e => e.CodigoRol, "UQ_seguridad_roles_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<Permisos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_seguridad_permisos");
            entity.HasIndex(e => e.ClavePermiso, "UQ_seguridad_permisos_clave").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<RolesPermisos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_seguridad_roles_permisos");
            entity.HasIndex(e => new { e.IdRol, e.IdPermiso }, "UQ_seguridad_roles_permisos").IsUnique();
            entity.Property(e => e.Permitir).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.RolesPermisosLista).HasForeignKey(d => d.IdRol).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_seguridad_rp_rol");
            entity.HasOne(d => d.IdPermisoNavigation).WithMany(p => p.RolesPermisosLista).HasForeignKey(d => d.IdPermiso).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_seguridad_rp_permiso");
        });

        modelBuilder.Entity<Usuarios>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_seguridad_usuarios");
            entity.HasIndex(e => e.Email, "UQ_seguridad_usuarios_email").IsUnique();
            entity.HasIndex(e => e.UuidUsuario, "UQ_seguridad_usuarios_uuid").IsUnique();
            entity.HasIndex(e => new { e.Activo, e.Email }, "IX_seguridad_usuarios_activo_email");
            entity.Property(e => e.UuidUsuario).HasDefaultValueSql("NEWID()");
            entity.Property(e => e.EmailVerificado).HasDefaultValueSql("0");
            entity.Property(e => e.CuentaBloqueada).HasDefaultValueSql("0");
            entity.Property(e => e.IntentosFallidosConsecutivos).HasDefaultValueSql("0");
            entity.Property(e => e.MfaHabilitado).HasDefaultValueSql("0");
            entity.Property(e => e.UltimoCambioPassword).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<UsuariosRoles>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_seguridad_usuarios_roles");
            entity.HasIndex(e => new { e.IdUsuario, e.IdRol }, "UQ_seguridad_usuarios_roles").IsUnique();
            entity.HasIndex(e => new { e.IdUsuario, e.IdRol }, "IX_seguridad_usuarios_roles_ur");
            entity.Property(e => e.FechaAsignacion).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.UsuariosRolesLista).HasForeignKey(d => d.IdUsuario).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_seguridad_ur_usuario");
            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.UsuariosRolesLista).HasForeignKey(d => d.IdRol).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_seguridad_ur_rol");
        });

        modelBuilder.Entity<SesionesActivas>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_seguridad_sesiones_activas");
            entity.HasIndex(e => e.TokenSesionHash, "UQ_seguridad_sa_token").IsUnique();
            entity.HasIndex(e => new { e.IdUsuario, e.Revocada, e.FechaExpiracion }, "IX_seguridad_sesiones_usuario_rev");
            entity.Property(e => e.FechaInicio).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Revocada).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.SesionesActivasLista).HasForeignKey(d => d.IdUsuario).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_seguridad_sa_usuario");
        });

        modelBuilder.Entity<HistorialPasswords>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_seguridad_historial_passwords");
            entity.Property(e => e.AlgoritmoHashing).HasDefaultValueSql("N'Argon2id'");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.HistorialPasswordsLista).HasForeignKey(d => d.IdUsuario).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_seguridad_hp_usuario");
        });

        modelBuilder.Entity<IntentosLogin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_seguridad_intentos_login");
            entity.HasIndex(e => new { e.DireccionIp, e.FechaCreacion }, "IX_seguridad_intentos_login_ip");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.IntentosLoginLista).HasForeignKey(d => d.IdUsuario).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_seguridad_il_usuario");
        });

        modelBuilder.Entity<TokensRecuperacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_seguridad_tokens_recuperacion");
            entity.HasIndex(e => e.TokenHash, "UQ_seguridad_tr_token").IsUnique();
            entity.Property(e => e.Utilizado).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.TokensRecuperacionLista).HasForeignKey(d => d.IdUsuario).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_seguridad_tr_usuario");
        });

        modelBuilder.Entity<DispositivosConfianza>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_seguridad_dispositivos_confianza");
            entity.HasIndex(e => new { e.IdUsuario, e.FingerprintDispositivo }, "UQ_seguridad_dc_fingerprint").IsUnique();
            entity.Property(e => e.EsConfiable).HasDefaultValueSql("1");
            entity.Property(e => e.UltimoAcceso).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.DispositivosConfianzaLista).HasForeignKey(d => d.IdUsuario).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_seguridad_dc_usuario");
        });

        modelBuilder.Entity<TiposPiel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_tipos_piel");
            entity.HasIndex(e => e.CodigoPiel, "UQ_clientes_tp_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<CondicionesDermatologicas>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_condiciones_dermatologicas");
            entity.HasIndex(e => e.CodigoCondicion, "UQ_clientes_cd_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<Clientes>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_clientes");
            entity.HasIndex(e => e.IdUsuario, "UQ_clientes_cli_usuario").IsUnique();
            entity.HasIndex(e => new { e.IdUsuario, e.Activo }, "IX_clientes_clientes_usuario_act");
            entity.Property(e => e.AceptaTerminos).HasDefaultValueSql("1");
            entity.Property(e => e.FechaAceptacionTerminos).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.ClientesLista).HasForeignKey(d => d.IdUsuario).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_cli_usuario");
        });

        modelBuilder.Entity<Direcciones>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_direcciones");
            entity.Property(e => e.Pais).HasDefaultValueSql("N'México'");
            entity.Property(e => e.EsPredeterminadaEnvio).HasDefaultValueSql("0");
            entity.Property(e => e.EsPredeterminadaFacturacion).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.DireccionesLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_dir_cliente");
        });

        modelBuilder.Entity<PerfilCutaneo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_perfil_cutaneo");
            entity.HasIndex(e => e.IdCliente, "UQ_clientes_pc_cliente").IsUnique();
            entity.Property(e => e.PorosDilatados).HasDefaultValueSql("0");
            entity.Property(e => e.PropensionAcne).HasDefaultValueSql("0");
            entity.Property(e => e.ManchasHiperpigmentacion).HasDefaultValueSql("0");
            entity.Property(e => e.LineasExpresion).HasDefaultValueSql("0");
            entity.Property(e => e.ConsentimientoDatosSensibles).HasDefaultValueSql("1");
            entity.Property(e => e.FechaDeclaracion).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.PerfilCutaneoLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_pc_cliente");
            entity.HasOne(d => d.IdTipoPielNavigation).WithMany(p => p.PerfilCutaneoLista).HasForeignKey(d => d.IdTipoPiel).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_pc_tipo_piel");
        });

        modelBuilder.Entity<ClienteCondiciones>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_cliente_condiciones");
            entity.HasIndex(e => new { e.IdCliente, e.IdCondicionDermatologica }, "UQ_clientes_cc_cliente_condicion").IsUnique();
            entity.HasIndex(e => new { e.IdCliente, e.IdCondicionDermatologica }, "IX_clientes_condiciones_cli");
            entity.Property(e => e.DiagnosticadaPorMedico).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.ClienteCondicionesLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_cc_cliente");
            entity.HasOne(d => d.IdCondicionDermatologicaNavigation).WithMany(p => p.ClienteCondicionesLista).HasForeignKey(d => d.IdCondicionDermatologica).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_cc_condicion");
        });

        modelBuilder.Entity<CuestionariosDiagnostico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_cuestionarios_diagnostico");
            entity.HasIndex(e => e.CodigoCuestionario, "UQ_clientes_cdiag_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<PreguntasDiagnostico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_preguntas_diagnostico");
            entity.HasIndex(e => new { e.IdCuestionario, e.NumeroOrden }, "UQ_clientes_pd_orden").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdCuestionarioNavigation).WithMany(p => p.PreguntasDiagnosticoLista).HasForeignKey(d => d.IdCuestionario).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_pd_cuestionario");
        });

        modelBuilder.Entity<OpcionesPregunta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_opciones_pregunta");
            entity.HasIndex(e => new { e.IdPregunta, e.ClaveOpcion }, "UQ_clientes_op_pregunta_clave").IsUnique();
            entity.Property(e => e.PesoClinicoPuntos).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdPreguntaNavigation).WithMany(p => p.OpcionesPreguntaLista).HasForeignKey(d => d.IdPregunta).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_op_pregunta");
        });

        modelBuilder.Entity<EvaluacionesDiagnostico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_evaluaciones_diagnostico");
            entity.Property(e => e.FechaRealizacion).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.EvaluacionesDiagnosticoLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_ed_cliente");
            entity.HasOne(d => d.IdCuestionarioNavigation).WithMany(p => p.EvaluacionesDiagnosticoLista).HasForeignKey(d => d.IdCuestionario).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_ed_cuestionario");
        });

        modelBuilder.Entity<RespuestasEvaluacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_respuestas_evaluacion");
            entity.HasIndex(e => new { e.IdEvaluacion, e.IdPregunta, e.IdOpcionSeleccionada }, "UQ_clientes_re_eval_preg").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdEvaluacionNavigation).WithMany(p => p.RespuestasEvaluacionLista).HasForeignKey(d => d.IdEvaluacion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_re_evaluacion");
            entity.HasOne(d => d.IdPreguntaNavigation).WithMany(p => p.RespuestasEvaluacionLista).HasForeignKey(d => d.IdPregunta).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_re_pregunta");
            entity.HasOne(d => d.IdOpcionSeleccionadaNavigation).WithMany(p => p.RespuestasEvaluacionLista).HasForeignKey(d => d.IdOpcionSeleccionada).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_re_opcion");
        });

        modelBuilder.Entity<ConsentimientosPrivacidad>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_consentimientos_privacidad");
            entity.Property(e => e.AceptaFinalidadesPrimarias).HasDefaultValueSql("1");
            entity.Property(e => e.AceptaFinalidadesSecundariasMarketing).HasDefaultValueSql("0");
            entity.Property(e => e.AceptaTratamientoDatosSaludSensibles).HasDefaultValueSql("1");
            entity.Property(e => e.FechaConsentimiento).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.ConsentimientosPrivacidadLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_cp_cliente");
        });

        modelBuilder.Entity<SolicitudesArco>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_solicitudes_arco");
            entity.HasIndex(e => e.FolioSolicitud, "UQ_clientes_arco_folio").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.SolicitudesArcoLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_arco_cliente");
        });

        modelBuilder.Entity<PreferenciasComunicacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_preferencias_comunicacion");
            entity.HasIndex(e => e.IdCliente, "UQ_clientes_pcom_cliente").IsUnique();
            entity.Property(e => e.CanalEmail).HasDefaultValueSql("1");
            entity.Property(e => e.CanalSms).HasDefaultValueSql("0");
            entity.Property(e => e.CanalWhatsapp).HasDefaultValueSql("0");
            entity.Property(e => e.NotificacionesOfertas).HasDefaultValueSql("1");
            entity.Property(e => e.AlertasReabastecimientoRutina).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.PreferenciasComunicacionLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_pcom_cliente");
        });

        modelBuilder.Entity<MetodosPagoTokenizados>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_clientes_metodos_pago_tokenizados");
            entity.HasIndex(e => e.TokenTarjetaPasarela, "UQ_clientes_mpt_token").IsUnique();
            entity.Property(e => e.EsPredeterminada).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.MetodosPagoTokenizadosLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_clientes_mpt_cliente");
        });

        modelBuilder.Entity<Marcas>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_marcas");
            entity.HasIndex(e => e.CodigoMarca, "UQ_catalogo_marcas_codigo").IsUnique();
            entity.Property(e => e.EsDermocosmetica).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<LaboratoriosFabricantes>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_laboratorios_fabricantes");
            entity.HasIndex(e => e.ClaveLaboratorio, "UQ_catalogo_lab_clave").IsUnique();
            entity.Property(e => e.CertificacionGmpVigente).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<Categorias>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_categorias");
            entity.HasIndex(e => e.CodigoCategoria, "UQ_catalogo_cat_codigo").IsUnique();
            entity.Property(e => e.NivelArbol).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdCategoriaPadreNavigation).WithMany(p => p.CategoriasCategoriaPadre).HasForeignKey(d => d.IdCategoriaPadre).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_cat_padre");
        });

        modelBuilder.Entity<Subcategorias>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_subcategorias");
            entity.HasIndex(e => e.CodigoSubcategoria, "UQ_catalogo_subcat_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.SubcategoriasLista).HasForeignKey(d => d.IdCategoria).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_subcat_categoria");
        });

        modelBuilder.Entity<TiposAplicacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_tipos_aplicacion");
            entity.HasIndex(e => e.CodigoAplicacion, "UQ_catalogo_ta_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<CertificacionesSanitarias>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_certificaciones_sanitarias");
            entity.HasIndex(e => e.CodigoCertificacion, "UQ_catalogo_cert_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<ProductosMaestros>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_productos_maestros");
            entity.HasIndex(e => e.CodigoProducto, "UQ_catalogo_pm_codigo").IsUnique();
            entity.HasIndex(e => new { e.IdMarca, e.IdSubcategoria, e.IdLaboratorio }, "IX_catalogo_productos_marca_sub");
            entity.Property(e => e.RequierePrescripcionMedica).HasDefaultValueSql("0");
            entity.Property(e => e.EsSensibleTemperatura).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdMarcaNavigation).WithMany(p => p.ProductosMaestrosLista).HasForeignKey(d => d.IdMarca).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_pm_marca");
            entity.HasOne(d => d.IdSubcategoriaNavigation).WithMany(p => p.ProductosMaestrosLista).HasForeignKey(d => d.IdSubcategoria).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_pm_subcat");
            entity.HasOne(d => d.IdLaboratorioNavigation).WithMany(p => p.ProductosMaestrosLista).HasForeignKey(d => d.IdLaboratorio).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_pm_lab");
            entity.HasOne(d => d.IdTipoAplicacionNavigation).WithMany(p => p.ProductosMaestrosLista).HasForeignKey(d => d.IdTipoAplicacion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_pm_aplicacion");
            entity.HasOne(d => d.IdCertificacionSanitariaNavigation).WithMany(p => p.ProductosMaestrosLista).HasForeignKey(d => d.IdCertificacionSanitaria).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_pm_certificacion");
        });

        modelBuilder.Entity<SubtonosMaquillaje>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_subtonos_maquillaje");
            entity.HasIndex(e => e.CodigoSubtono, "UQ_catalogo_subt_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<AcabadosMaquillaje>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_acabados_maquillaje");
            entity.HasIndex(e => e.CodigoAcabado, "UQ_catalogo_acab_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<VariantesSku>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_variantes_sku");
            entity.HasIndex(e => e.SkuCodigo, "UQ_catalogo_vsku_codigo").IsUnique();
            entity.HasIndex(e => e.CodigoBarrasEan13, "UQ_catalogo_vsku_ean").IsUnique();
            entity.HasIndex(e => new { e.IdProducto, e.Activo }, "IX_catalogo_variantes_prod_act");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.VariantesSkuLista).HasForeignKey(d => d.IdProducto).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_vsku_producto");
        });

        modelBuilder.Entity<TonosVariante>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_tonos_variante");
            entity.HasIndex(e => e.IdVarianteSku, "UQ_catalogo_tv_sku").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.TonosVarianteLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_tv_sku");
            entity.HasOne(d => d.IdSubtonoNavigation).WithMany(p => p.TonosVarianteLista).HasForeignKey(d => d.IdSubtono).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_tv_subtono");
            entity.HasOne(d => d.IdAcabadoNavigation).WithMany(p => p.TonosVarianteLista).HasForeignKey(d => d.IdAcabado).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_tv_acabado");
        });

        modelBuilder.Entity<IngredientesInci>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_ingredientes_inci");
            entity.HasIndex(e => e.NombreInci, "UQ_catalogo_inci_nombre").IsUnique();
            entity.Property(e => e.EsComedogenico).HasDefaultValueSql("0");
            entity.Property(e => e.EsAlergenoFrecuente).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<AlergenosIngrediente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_alergenos_ingrediente");
            entity.HasIndex(e => new { e.IdIngrediente, e.ClasificacionRiesgo }, "IX_catalogo_alergenos_ing_riesgo");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdIngredienteNavigation).WithMany(p => p.AlergenosIngredienteLista).HasForeignKey(d => d.IdIngrediente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_ai_ingrediente");
        });

        modelBuilder.Entity<FormulaIngredientes>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_formula_ingredientes");
            entity.HasIndex(e => new { e.IdProducto, e.IdIngrediente }, "UQ_catalogo_fi_producto_ingrediente").IsUnique();
            entity.HasIndex(e => new { e.IdProducto, e.IdIngrediente }, "IX_catalogo_formula_prod_ing");
            entity.Property(e => e.EsPrincipioActivo).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.FormulaIngredientesLista).HasForeignKey(d => d.IdProducto).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_fi_producto");
            entity.HasOne(d => d.IdIngredienteNavigation).WithMany(p => p.FormulaIngredientesLista).HasForeignKey(d => d.IdIngrediente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_fi_ingrediente");
        });

        modelBuilder.Entity<RegistrosSanitariosCofepris>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_registros_sanitarios_cofepris");
            entity.HasIndex(e => e.NumeroRegistroSanitario, "UQ_catalogo_cof_numero").IsUnique();
            entity.HasIndex(e => e.IdProducto, "UQ_catalogo_cof_producto").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.RegistrosSanitariosCofeprisLista).HasForeignKey(d => d.IdProducto).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_cof_producto");
        });

        modelBuilder.Entity<AdvertenciasContraindicaciones>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_advertencias_contraindicaciones");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.AdvertenciasContraindicacionesLista).HasForeignKey(d => d.IdProducto).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_adv_producto");
        });

        modelBuilder.Entity<MultimediaVariantes>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_multimedia_variantes");
            entity.HasIndex(e => new { e.IdVarianteSku, e.NumeroOrden }, "UQ_catalogo_mv_sku_orden").IsUnique();
            entity.Property(e => e.EsImagenPrincipal).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.MultimediaVariantesLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_mv_sku");
        });

        modelBuilder.Entity<KitsSets>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_kits_sets");
            entity.HasIndex(e => e.CodigoKit, "UQ_catalogo_kit_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<KitsItems>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_kits_items");
            entity.HasIndex(e => new { e.IdKit, e.IdVarianteSku }, "UQ_catalogo_ki_kit_sku").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdKitNavigation).WithMany(p => p.KitsItemsLista).HasForeignKey(d => d.IdKit).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_ki_kit");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.KitsItemsLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_ki_sku");
        });

        modelBuilder.Entity<ProductosRelacionados>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_productos_relacionados");
            entity.HasIndex(e => new { e.IdProductoOrigen, e.IdProductoDestino }, "UQ_catalogo_pr_origen_destino").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdProductoOrigenNavigation).WithMany(p => p.ProductosRelacionadosProductoOrigen).HasForeignKey(d => d.IdProductoOrigen).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_pr_origen");
            entity.HasOne(d => d.IdProductoDestinoNavigation).WithMany(p => p.ProductosRelacionadosProductoDestino).HasForeignKey(d => d.IdProductoDestino).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_pr_destino");
        });

        modelBuilder.Entity<HistorialPreciosBase>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_catalogo_historial_precios_base");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.HistorialPreciosBaseLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_catalogo_hp_sku");
        });

        modelBuilder.Entity<RutinasBelleza>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_comunidad_rutinas_belleza");
            entity.Property(e => e.EsPublica).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.RutinasBellezaLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_comunidad_rb_cliente");
        });

        modelBuilder.Entity<RutinasPasos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_comunidad_rutinas_pasos");
            entity.HasIndex(e => new { e.IdRutina, e.NumeroPaso }, "UQ_comunidad_rp_rutina_paso").IsUnique();
            entity.Property(e => e.TiempoEsperaSegundos).HasDefaultValueSql("60");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdRutinaNavigation).WithMany(p => p.RutinasPasosLista).HasForeignKey(d => d.IdRutina).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_comunidad_rp_rutina");
        });

        modelBuilder.Entity<RutinasProductos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_comunidad_rutinas_productos");
            entity.HasIndex(e => new { e.IdRutinaPaso, e.IdVarianteSku }, "UQ_comunidad_rprod_paso_sku").IsUnique();
            entity.Property(e => e.EsProductoPrincipal).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdRutinaPasoNavigation).WithMany(p => p.RutinasProductosLista).HasForeignKey(d => d.IdRutinaPaso).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_comunidad_rprod_paso");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.RutinasProductosLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_comunidad_rprod_sku");
        });

        modelBuilder.Entity<ListasDeseos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_comunidad_listas_deseos");
            entity.Property(e => e.EsPublica).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.ListasDeseosLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_comunidad_ld_cliente");
        });

        modelBuilder.Entity<TiposDescuento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_tipos_descuento");
            entity.HasIndex(e => e.CodigoDescuento, "UQ_ventas_td_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<EstadosOrden>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_estados_orden");
            entity.HasIndex(e => e.CodigoEstado, "UQ_ventas_eo_codigo").IsUnique();
            entity.Property(e => e.EsTerminal).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<MotivosCancelacionOrden>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_motivos_cancelacion_orden");
            entity.HasIndex(e => e.CodigoMotivo, "UQ_ventas_mc_codigo").IsUnique();
            entity.Property(e => e.EsAtribuibleCliente).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<Carritos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_carritos");
            entity.HasIndex(e => e.TokenSesionCarrito, "UQ_ventas_carr_token").IsUnique();
            entity.Property(e => e.FechaUltimaActividad).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.ConvertidoAOrden).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.CarritosLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_carr_cliente");
        });

        modelBuilder.Entity<ItemsCarrito>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_items_carrito");
            entity.HasIndex(e => new { e.IdCarrito, e.IdVarianteSku }, "UQ_ventas_ic_carrito_sku").IsUnique();
            entity.Property(e => e.FechaAgregado).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdCarritoNavigation).WithMany(p => p.ItemsCarritoLista).HasForeignKey(d => d.IdCarrito).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_ic_carrito");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.ItemsCarritoLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_ic_sku");
        });

        modelBuilder.Entity<CarritosAbandonadosSeguimiento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_carritos_abandonados");
            entity.HasIndex(e => e.IdCarrito, "UQ_ventas_cas_carrito").IsUnique();
            entity.Property(e => e.CorreoRecordatorioEnviado).HasDefaultValueSql("0");
            entity.Property(e => e.Recuperado).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdCarritoNavigation).WithMany(p => p.CarritosAbandonadosSeguimientoLista).HasForeignKey(d => d.IdCarrito).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_cas_carrito");
        });

        modelBuilder.Entity<PlanesSuscripcion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_planes_suscripcion");
            entity.HasIndex(e => e.CodigoPlan, "UQ_ventas_ps_codigo").IsUnique();
            entity.Property(e => e.DescuentoPorcentualFidelidad).HasDefaultValueSql("10.00");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<FrecuenciasSuscripcion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_frecuencias_suscripcion");
            entity.HasIndex(e => e.CodigoFrecuencia, "UQ_ventas_fs_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<SuscripcionesCliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_suscripciones_cliente");
            entity.HasIndex(e => e.FolioSuscripcion, "UQ_ventas_sc_folio").IsUnique();
            entity.HasIndex(e => new { e.IdCliente, e.EstadoSuscripcion }, "IX_ventas_suscrip_cliente_est");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.SuscripcionesClienteLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_sc_cliente");
            entity.HasOne(d => d.IdPlanSuscripcionNavigation).WithMany(p => p.SuscripcionesClienteLista).HasForeignKey(d => d.IdPlanSuscripcion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_sc_plan");
            entity.HasOne(d => d.IdFrecuenciaSuscripcionNavigation).WithMany(p => p.SuscripcionesClienteLista).HasForeignKey(d => d.IdFrecuenciaSuscripcion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_sc_frecuencia");
            entity.HasOne(d => d.IdDireccionEntregaNavigation).WithMany(p => p.SuscripcionesClienteLista).HasForeignKey(d => d.IdDireccionEntrega).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_sc_direccion");
            entity.HasOne(d => d.IdMetodoTokenizadoNavigation).WithMany(p => p.SuscripcionesClienteLista).HasForeignKey(d => d.IdMetodoTokenizado).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_sc_metodo");
        });

        modelBuilder.Entity<SuscripcionesItems>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_suscripciones_items");
            entity.HasIndex(e => new { e.IdSuscripcionCliente, e.IdVarianteSku }, "UQ_ventas_si_susc_sku").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdSuscripcionClienteNavigation).WithMany(p => p.SuscripcionesItemsLista).HasForeignKey(d => d.IdSuscripcionCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_si_suscripcion");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.SuscripcionesItemsLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_si_sku");
        });

        modelBuilder.Entity<SuscripcionesCalendarioEntregas>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_suscripciones_cal");
            entity.HasIndex(e => new { e.IdSuscripcionCliente, e.NumeroCicloPeriodo }, "UQ_ventas_sce_susc_ciclo").IsUnique();
            entity.HasIndex(e => new { e.IdSuscripcionCliente, e.EstadoDespacho }, "IX_ventas_suscrip_cal_susc_est");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdSuscripcionClienteNavigation).WithMany(p => p.SuscripcionesCalendarioEntregasLista).HasForeignKey(d => d.IdSuscripcionCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_sce_suscripcion");
        });

        modelBuilder.Entity<SuscripcionesBitacoraEstados>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_suscripciones_bitacora");
            entity.Property(e => e.FechaCambio).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdSuscripcionClienteNavigation).WithMany(p => p.SuscripcionesBitacoraEstadosLista).HasForeignKey(d => d.IdSuscripcionCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_sbe_suscripcion");
        });

        modelBuilder.Entity<RegalosPorCompraGwp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_regalos_gwp");
            entity.HasIndex(e => e.CodigoPromocionGwp, "UQ_ventas_gwp_codigo").IsUnique();
            entity.Property(e => e.RegalosEntregados).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdVarianteSkuRegaloNavigation).WithMany(p => p.RegalosPorCompraGwpLista).HasForeignKey(d => d.IdVarianteSkuRegalo).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_gwp_sku");
        });

        modelBuilder.Entity<Ordenes>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_ordenes");
            entity.HasIndex(e => e.FolioOrden, "UQ_ventas_ord_folio").IsUnique();
            entity.HasIndex(e => new { e.IdCliente, e.FechaOrden }, "IX_ventas_ordenes_cliente_fecha");
            entity.HasIndex(e => new { e.IdEstadoOrden, e.Activo }, "IX_ventas_ordenes_estado_activo");
            entity.Property(e => e.FechaOrden).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.TotalDescuentos).HasDefaultValueSql("0.00");
            entity.Property(e => e.CostoEnvio).HasDefaultValueSql("0.00");
            entity.Property(e => e.Moneda).HasDefaultValueSql("'MXN'");
            entity.Property(e => e.RequiereFactura).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.OrdenesLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_ord_cliente");
            entity.HasOne(d => d.IdEstadoOrdenNavigation).WithMany(p => p.OrdenesLista).HasForeignKey(d => d.IdEstadoOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_ord_estado");
            entity.HasOne(d => d.IdDireccionEnvioNavigation).WithMany(p => p.OrdenesDireccionEnvio).HasForeignKey(d => d.IdDireccionEnvio).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_ord_direnvio");
            entity.HasOne(d => d.IdDireccionFacturacionNavigation).WithMany(p => p.OrdenesDireccionFacturacion).HasForeignKey(d => d.IdDireccionFacturacion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_ord_dirfact");
            entity.HasOne(d => d.IdMotivoCancelacionNavigation).WithMany(p => p.OrdenesLista).HasForeignKey(d => d.IdMotivoCancelacion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_ord_motivo_cancel");
        });

        modelBuilder.Entity<OrdenesDetalles>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_ordenes_detalles");
            entity.HasIndex(e => new { e.IdOrden, e.NumeroPartida }, "UQ_ventas_od_partida").IsUnique();
            entity.HasIndex(e => new { e.IdOrden, e.IdVarianteSku }, "IX_ventas_ordenes_det_orden_sku");
            entity.Property(e => e.MontoDescuentoAplicado).HasDefaultValueSql("0.00");
            entity.Property(e => e.TasaIvaPorcentual).HasDefaultValueSql("16.00");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.OrdenesDetallesLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_od_orden");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.OrdenesDetallesLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_od_sku");
        });

        modelBuilder.Entity<OrdenesHistorialEstados>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_ordenes_historial");
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.OrdenesHistorialEstadosLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_ohe_orden");
            entity.HasOne(d => d.IdEstadoOrdenNavigation).WithMany(p => p.OrdenesHistorialEstadosLista).HasForeignKey(d => d.IdEstadoOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_ohe_estado");
        });

        modelBuilder.Entity<OrdenesSplitsAlmacen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_ordenes_splits");
            entity.HasIndex(e => e.SubFolioSplit, "UQ_ventas_osa_subfolio").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.OrdenesSplitsAlmacenLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_osa_orden");
        });

        modelBuilder.Entity<OrdenesImpuestos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_ordenes_impuestos");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.OrdenesImpuestosLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_oi_orden");
        });

        modelBuilder.Entity<OrdenesDescuentos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_ordenes_descuentos");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.OrdenesDescuentosLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_odesc_orden");
            entity.HasOne(d => d.IdTipoDescuentoNavigation).WithMany(p => p.OrdenesDescuentosLista).HasForeignKey(d => d.IdTipoDescuento).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_odesc_tipo");
        });

        modelBuilder.Entity<OrdenesNotasInstrucciones>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_ordenes_notas");
            entity.HasIndex(e => e.IdOrden, "UQ_ventas_oni_orden").IsUnique();
            entity.Property(e => e.EsParaRegalo).HasDefaultValueSql("0");
            entity.Property(e => e.EmpaqueEspecialEcologico).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.OrdenesNotasInstruccionesLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_oni_orden");
        });

        modelBuilder.Entity<ReservasTemporalesStock>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_reservas_stock");
            entity.Property(e => e.FechaReserva).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Liberada).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdCarritoNavigation).WithMany(p => p.ReservasTemporalesStockLista).HasForeignKey(d => d.IdCarrito).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_rts_carrito");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.ReservasTemporalesStockLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_rts_sku");
        });

        modelBuilder.Entity<AfiliadosInfluencers>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_afiliados");
            entity.HasIndex(e => e.CodigoAfiliado, "UQ_ventas_ai_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.AfiliadosInfluencersLista).HasForeignKey(d => d.IdUsuario).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_ai_usuario");
        });

        modelBuilder.Entity<ComisionesAfiliados>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ventas_comisiones");
            entity.HasIndex(e => e.IdOrden, "UQ_ventas_ca_orden").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdAfiliadoNavigation).WithMany(p => p.ComisionesAfiliadosLista).HasForeignKey(d => d.IdAfiliado).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_ca_afiliado");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.ComisionesAfiliadosLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_ventas_ca_orden");
        });

        modelBuilder.Entity<ProveedoresPasarela>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_proveedores_pasarela");
            entity.HasIndex(e => e.CodigoPasarela, "UQ_pagos_pp_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<MetodosPago>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_metodos_pago");
            entity.HasIndex(e => e.CodigoMetodo, "UQ_pagos_mp_codigo").IsUnique();
            entity.Property(e => e.ComisionPorcentualFija).HasDefaultValueSql("2.90");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<Transacciones>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_transacciones");
            entity.HasIndex(e => e.FolioTransaccion, "UQ_pagos_tx_folio").IsUnique();
            entity.HasIndex(e => new { e.IdOrden, e.EstadoPago }, "IX_pagos_tx_orden_estado");
            entity.Property(e => e.Moneda).HasDefaultValueSql("'MXN'");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.TransaccionesLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_tx_orden");
            entity.HasOne(d => d.IdProveedorPasarelaNavigation).WithMany(p => p.TransaccionesLista).HasForeignKey(d => d.IdProveedorPasarela).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_tx_pasarela");
            entity.HasOne(d => d.IdMetodoPagoNavigation).WithMany(p => p.TransaccionesLista).HasForeignKey(d => d.IdMetodoPago).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_tx_metodo");
        });

        modelBuilder.Entity<IntentosCobro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_intentos_cobro");
            entity.Property(e => e.FechaIntento).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdTransaccionNavigation).WithMany(p => p.IntentosCobroLista).HasForeignKey(d => d.IdTransaccion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_ic_transaccion");
        });

        modelBuilder.Entity<SplitMultipagos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_split_multipagos");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.SplitMultipagosLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_smp_orden");
            entity.HasOne(d => d.IdMetodoPagoNavigation).WithMany(p => p.SplitMultipagosLista).HasForeignKey(d => d.IdMetodoPago).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_smp_metodo");
        });

        modelBuilder.Entity<BilleteraElectronica>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_billetera");
            entity.HasIndex(e => e.IdCliente, "UQ_pagos_be_cliente").IsUnique();
            entity.Property(e => e.SaldoDisponible).HasDefaultValueSql("0.00");
            entity.Property(e => e.SaldoBloqueadoRetenido).HasDefaultValueSql("0.00");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.BilleteraElectronicaLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_be_cliente");
        });

        modelBuilder.Entity<MovimientosBilletera>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_movimientos_billetera");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdBilleteraNavigation).WithMany(p => p.MovimientosBilleteraLista).HasForeignKey(d => d.IdBilletera).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_mb_billetera");
        });

        modelBuilder.Entity<TarjetasRegaloGiftcards>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_giftcards");
            entity.HasIndex(e => e.CodigoGiftcardHash, "UQ_pagos_gc_hash").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteCompradorNavigation).WithMany(p => p.TarjetasRegaloGiftcardsLista).HasForeignKey(d => d.IdClienteComprador).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_gc_comprador");
        });

        modelBuilder.Entity<RedencionesGiftcards>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_redenciones_giftcard");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdGiftcardNavigation).WithMany(p => p.RedencionesGiftcardsLista).HasForeignKey(d => d.IdGiftcard).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_rg_giftcard");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.RedencionesGiftcardsLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_rg_orden");
        });

        modelBuilder.Entity<ReglasAntifraude>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_reglas_antifraude");
            entity.HasIndex(e => e.CodigoRegla, "UQ_pagos_ra_codigo").IsUnique();
            entity.Property(e => e.BloqueoAutomatico).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<EvaluacionesAntifraude>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_evaluaciones_fraude");
            entity.HasIndex(e => e.IdOrden, "UQ_pagos_ea_orden").IsUnique();
            entity.HasIndex(e => new { e.IdOrden, e.NivelRiesgo, e.ScoreRiesgoTotal }, "IX_pagos_antifraude_orden_riesgo");
            entity.Property(e => e.DispositivoSospechoso).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.EvaluacionesAntifraudeLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_ea_orden");
            entity.HasOne(d => d.IdReglaAntifraudeNavigation).WithMany(p => p.EvaluacionesAntifraudeLista).HasForeignKey(d => d.IdReglaAntifraude).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_ea_regla");
        });

        modelBuilder.Entity<ContracargosChargebacks>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_contracargos");
            entity.HasIndex(e => e.FolioDisputaPasarela, "UQ_pagos_cc_disputa").IsUnique();
            entity.Property(e => e.FechaNotificacion).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdTransaccionNavigation).WithMany(p => p.ContracargosChargebacksLista).HasForeignKey(d => d.IdTransaccion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_cc_transaccion");
        });

        modelBuilder.Entity<ReembolsosTransaccion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_pagos_reembolsos");
            entity.HasIndex(e => e.FolioReembolsoPasarela, "UQ_pagos_reemb_folio").IsUnique();
            entity.Property(e => e.FechaReembolso).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdTransaccionNavigation).WithMany(p => p.ReembolsosTransaccionLista).HasForeignKey(d => d.IdTransaccion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_pagos_reemb_transaccion");
        });

        modelBuilder.Entity<RegimenesSat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_fiscal_regimenes_sat");
            entity.HasIndex(e => e.ClaveRegimenSat, "UQ_fiscal_rs_clave").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<UsosCfdi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_fiscal_usos_cfdi");
            entity.HasIndex(e => e.ClaveUsoCfdi, "UQ_fiscal_uc_clave").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<DatosFiscalesCliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_fiscal_datos_fiscales");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.DatosFiscalesClienteLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_fiscal_dfc_cliente");
            entity.HasOne(d => d.IdRegimenSatNavigation).WithMany(p => p.DatosFiscalesClienteLista).HasForeignKey(d => d.IdRegimenSat).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_fiscal_dfc_regimen");
            entity.HasOne(d => d.IdUsoCfdiPredeterminadoNavigation).WithMany(p => p.DatosFiscalesClienteLista).HasForeignKey(d => d.IdUsoCfdiPredeterminado).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_fiscal_dfc_uso");
        });

        modelBuilder.Entity<FacturasCfdi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_fiscal_facturas");
            entity.HasIndex(e => e.UuidSatFiscal, "UQ_fiscal_fcfdi_uuid").IsUnique();
            entity.HasIndex(e => new { e.IdOrden, e.EstadoCfdi }, "IX_fiscal_facturas_orden_estado");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.FacturasCfdiLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_fiscal_fcfdi_orden");
            entity.HasOne(d => d.IdDatoFiscalNavigation).WithMany(p => p.FacturasCfdiLista).HasForeignKey(d => d.IdDatoFiscal).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_fiscal_fcfdi_df");
        });

        modelBuilder.Entity<FacturasPartidas>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_fiscal_facturas_partidas");
            entity.Property(e => e.ObjetoImpuesto).HasDefaultValueSql("'02'");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.FacturasPartidasLista).HasForeignKey(d => d.IdFactura).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_fiscal_fp_factura");
        });

        modelBuilder.Entity<ComplementosPago>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_fiscal_complementos_pago");
            entity.HasIndex(e => e.UuidSatComplemento, "UQ_fiscal_cp_uuid").IsUnique();
            entity.Property(e => e.NumeroParcialidad).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.ComplementosPagoLista).HasForeignKey(d => d.IdFactura).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_fiscal_cp_factura");
            entity.HasOne(d => d.IdTransaccionNavigation).WithMany(p => p.ComplementosPagoLista).HasForeignKey(d => d.IdTransaccion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_fiscal_cp_transaccion");
        });

        modelBuilder.Entity<NotasCredito>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_fiscal_notas_credito");
            entity.HasIndex(e => e.UuidSatNotaCredito, "UQ_fiscal_nc_uuid").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.NotasCreditoLista).HasForeignKey(d => d.IdFactura).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_fiscal_nc_factura");
        });

        modelBuilder.Entity<CancelacionesCfdi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_fiscal_cancelaciones");
            entity.Property(e => e.FechaSolicitudCancelacion).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.CancelacionesCfdiLista).HasForeignKey(d => d.IdFactura).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_fiscal_ccfdi_factura");
        });

        modelBuilder.Entity<Campanias>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_promos_campanias");
            entity.HasIndex(e => e.CodigoCampania, "UQ_promos_camp_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<Cupones>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_promos_cupones");
            entity.HasIndex(e => e.CodigoCupon, "UQ_promos_cup_codigo").IsUnique();
            entity.HasIndex(e => new { e.IdCampania, e.Activo }, "IX_promos_cupones_camp_activo");
            entity.Property(e => e.MontoMinimoCompra).HasDefaultValueSql("0.00");
            entity.Property(e => e.UsosActuales).HasDefaultValueSql("0");
            entity.Property(e => e.LimiteUsosPorCliente).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdCampaniaNavigation).WithMany(p => p.CuponesLista).HasForeignKey(d => d.IdCampania).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_promos_cup_campania");
            entity.HasOne(d => d.IdTipoDescuentoNavigation).WithMany(p => p.CuponesLista).HasForeignKey(d => d.IdTipoDescuento).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_promos_cup_tipo");
        });

        modelBuilder.Entity<ReglasElegibilidadCupon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_promos_reglas_cupon");
            entity.HasIndex(e => e.IdCupon, "UQ_promos_rec_cupon").IsUnique();
            entity.Property(e => e.SoloPrimeraCompra).HasDefaultValueSql("0");
            entity.Property(e => e.ExcluyeKitsPromocionales).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdCuponNavigation).WithMany(p => p.ReglasElegibilidadCuponLista).HasForeignKey(d => d.IdCupon).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_promos_rec_cupon");
        });

        modelBuilder.Entity<CuponesCategoriasExcluidas>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_promos_cupones_exclusiones");
            entity.HasIndex(e => new { e.IdCupon, e.IdCategoria }, "UQ_promos_cce_cupon_cat").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdCuponNavigation).WithMany(p => p.CuponesCategoriasExcluidasLista).HasForeignKey(d => d.IdCupon).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_promos_cce_cupon");
            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.CuponesCategoriasExcluidasLista).HasForeignKey(d => d.IdCategoria).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_promos_cce_categoria");
        });

        modelBuilder.Entity<RedencionesCupones>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_promos_redenciones_cupones");
            entity.HasIndex(e => new { e.IdCupon, e.IdOrden }, "IX_promos_redenciones_cup_ord");
            entity.Property(e => e.FechaAplicacion).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdCuponNavigation).WithMany(p => p.RedencionesCuponesLista).HasForeignKey(d => d.IdCupon).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_promos_rcup_cupon");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.RedencionesCuponesLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_promos_rcup_cliente");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.RedencionesCuponesLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_promos_rcup_orden");
        });

        modelBuilder.Entity<VentasFlashHorarias>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_promos_ventas_flash");
            entity.Property(e => e.StockVendidoFlash).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.VentasFlashHorariasLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_promos_vfh_sku");
        });

        modelBuilder.Entity<EstadosOrdenCompra>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_compras_estados_oc");
            entity.HasIndex(e => e.CodigoEstado, "UQ_compras_eoc_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<Proveedores>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_compras_proveedores");
            entity.HasIndex(e => e.CodigoProveedor, "UQ_compras_prov_codigo").IsUnique();
            entity.HasIndex(e => e.RfcProveedor, "UQ_compras_prov_rfc").IsUnique();
            entity.Property(e => e.DiasCreditoPago).HasDefaultValueSql("30");
            entity.Property(e => e.CalificacionCalidadSanitaria).HasDefaultValueSql("5.00");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<ContactosProveedor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_compras_contactos_prov");
            entity.Property(e => e.EsContactoPrincipal).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.ContactosProveedorLista).HasForeignKey(d => d.IdProveedor).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_cp_proveedor");
        });

        modelBuilder.Entity<ProveedorSlas>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_compras_slas");
            entity.Property(e => e.PorcentajeToleranciaMermas).HasDefaultValueSql("0.50");
            entity.Property(e => e.PenalizacionPorDiaRetrasoPorc).HasDefaultValueSql("1.00");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.ProveedorSlasLista).HasForeignKey(d => d.IdProveedor).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_sla_proveedor");
        });

        modelBuilder.Entity<ProveedorProductos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_compras_proveedor_sku");
            entity.HasIndex(e => new { e.IdProveedor, e.IdVarianteSku }, "UQ_compras_pp_prov_sku").IsUnique();
            entity.Property(e => e.LoteMinimoCompra).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.ProveedorProductosLista).HasForeignKey(d => d.IdProveedor).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_pp_proveedor");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.ProveedorProductosLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_pp_sku");
        });

        modelBuilder.Entity<Requisiciones>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_compras_requisiciones");
            entity.HasIndex(e => e.FolioRequisicion, "UQ_compras_req_folio").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<RequisicionesDetalles>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_compras_requisiciones_det");
            entity.HasIndex(e => new { e.IdRequisicion, e.IdVarianteSku }, "UQ_compras_rd_req_sku").IsUnique();
            entity.Property(e => e.CantidadAprobada).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdRequisicionNavigation).WithMany(p => p.RequisicionesDetallesLista).HasForeignKey(d => d.IdRequisicion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_rd_requisicion");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.RequisicionesDetallesLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_rd_sku");
        });

        modelBuilder.Entity<OrdenesCompra>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_compras_ordenes_compra");
            entity.HasIndex(e => e.FolioOrdenCompra, "UQ_compras_oc_folio").IsUnique();
            entity.HasIndex(e => new { e.IdProveedor, e.FechaEmision }, "IX_compras_oc_prov_fecha");
            entity.Property(e => e.FechaEmision).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.OrdenesCompraLista).HasForeignKey(d => d.IdProveedor).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_oc_proveedor");
            entity.HasOne(d => d.IdEstadoOcNavigation).WithMany(p => p.OrdenesCompraLista).HasForeignKey(d => d.IdEstadoOc).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_oc_estado");
        });

        modelBuilder.Entity<OrdenesCompraDetalles>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_compras_oc_detalles");
            entity.HasIndex(e => new { e.IdOrdenCompra, e.IdVarianteSku }, "UQ_compras_ocd_oc_sku").IsUnique();
            entity.Property(e => e.CantidadRecibida).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenCompraNavigation).WithMany(p => p.OrdenesCompraDetallesLista).HasForeignKey(d => d.IdOrdenCompra).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_ocd_oc");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.OrdenesCompraDetallesLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_ocd_sku");
        });

        modelBuilder.Entity<RecepcionesMercancia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_compras_recepciones");
            entity.HasIndex(e => e.FolioRecepcion, "UQ_compras_rm_folio").IsUnique();
            entity.HasIndex(e => new { e.IdOrdenCompra, e.FechaIngresoMuelle }, "IX_compras_recep_oc_fecha");
            entity.Property(e => e.FechaIngresoMuelle).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenCompraNavigation).WithMany(p => p.RecepcionesMercanciaLista).HasForeignKey(d => d.IdOrdenCompra).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_rm_oc");
        });

        modelBuilder.Entity<RecepcionesDetalles>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_compras_recepciones_det");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdRecepcionNavigation).WithMany(p => p.RecepcionesDetallesLista).HasForeignKey(d => d.IdRecepcion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_recd_recepcion");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.RecepcionesDetallesLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_recd_sku");
        });

        modelBuilder.Entity<InspeccionesSanitariasQa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_compras_inspecciones_qa");
            entity.HasIndex(e => new { e.IdRecepcionDetalle, e.DictamenQa }, "IX_compras_qa_detalle_dictamen");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdRecepcionDetalleNavigation).WithMany(p => p.InspeccionesSanitariasQaLista).HasForeignKey(d => d.IdRecepcionDetalle).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_compras_qa_recdetalle");
        });

        modelBuilder.Entity<AlmacenesCedis>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_almacenes");
            entity.HasIndex(e => e.CodigoAlmacen, "UQ_wms_cedis_codigo").IsUnique();
            entity.Property(e => e.CuentaConCadenaFrio).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<ZonasAlmacen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_zonas");
            entity.HasIndex(e => new { e.IdAlmacen, e.CodigoZona }, "UQ_wms_za_almacen_zona").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdAlmacenNavigation).WithMany(p => p.ZonasAlmacenLista).HasForeignKey(d => d.IdAlmacen).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_za_almacen");
        });

        modelBuilder.Entity<PasillosUbicaciones>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_ubicaciones");
            entity.HasIndex(e => e.CodigoUbicacion, "UQ_wms_pu_codigo").IsUnique();
            entity.Property(e => e.EsBloqueadaAuditoria).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdZonaAlmacenNavigation).WithMany(p => p.PasillosUbicacionesLista).HasForeignKey(d => d.IdZonaAlmacen).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_pu_zona");
        });

        modelBuilder.Entity<TiposMovimientoInventario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_tipos_movimiento");
            entity.HasIndex(e => e.CodigoMovimiento, "UQ_wms_tmi_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<LotesFabricacionSanitaria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_lotes");
            entity.HasIndex(e => new { e.IdVarianteSku, e.NumeroLoteFabricante }, "UQ_wms_lfs_sku_lote").IsUnique();
            entity.HasIndex(e => new { e.IdVarianteSku, e.FechaCaducidad }, "IX_wms_lotes_sku_caducidad");
            entity.Property(e => e.CuarentenaSanitaria).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdVarianteSkuNavigation).WithMany(p => p.LotesFabricacionSanitariaLista).HasForeignKey(d => d.IdVarianteSku).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_lfs_sku");
        });

        modelBuilder.Entity<InventarioLotesUbicacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_inventario_stock");
            entity.HasIndex(e => new { e.IdLote, e.IdUbicacion }, "UQ_wms_ilu_lote_ubic").IsUnique();
            entity.HasIndex(e => new { e.IdLote, e.IdUbicacion }, "IX_wms_inv_lote_ubicacion");
            entity.Property(e => e.StockApartadoPedidos).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.InventarioLotesUbicacionLista).HasForeignKey(d => d.IdLote).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_ilu_lote");
            entity.HasOne(d => d.IdUbicacionNavigation).WithMany(p => p.InventarioLotesUbicacionLista).HasForeignKey(d => d.IdUbicacion).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_ilu_ubicacion");
        });

        modelBuilder.Entity<KardexMovimientos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_kardex");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdInventarioStockNavigation).WithMany(p => p.KardexMovimientosLista).HasForeignKey(d => d.IdInventarioStock).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_km_stock");
            entity.HasOne(d => d.IdTipoMovimientoNavigation).WithMany(p => p.KardexMovimientosLista).HasForeignKey(d => d.IdTipoMovimiento).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_km_tipo");
        });

        modelBuilder.Entity<AlertasCaducidadProxima>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_alertas_caducidad");
            entity.HasIndex(e => new { e.IdLote, e.Atendida, e.DiasRestantesVidaUtil }, "IX_wms_alertas_lote_atendida");
            entity.Property(e => e.Atendida).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.AlertasCaducidadProximaLista).HasForeignKey(d => d.IdLote).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_acp_lote");
        });

        modelBuilder.Entity<MermasDestruccionSanitaria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_mermas_destruccion");
            entity.HasIndex(e => e.FolioActaDestruccion, "UQ_wms_mds_folio").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.MermasDestruccionSanitariaLista).HasForeignKey(d => d.IdLote).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_mds_lote");
        });

        modelBuilder.Entity<TransferenciasAlmacenes>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_transferencias");
            entity.HasIndex(e => e.FolioTransferencia, "UQ_wms_ta_folio").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdAlmacenOrigenNavigation).WithMany(p => p.TransferenciasAlmacenesAlmacenOrigen).HasForeignKey(d => d.IdAlmacenOrigen).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_ta_origen");
            entity.HasOne(d => d.IdAlmacenDestinoNavigation).WithMany(p => p.TransferenciasAlmacenesAlmacenDestino).HasForeignKey(d => d.IdAlmacenDestino).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_ta_destino");
        });

        modelBuilder.Entity<TransferenciasDetalles>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_transferencias_det");
            entity.Property(e => e.CantidadRecibida).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdTransferenciaNavigation).WithMany(p => p.TransferenciasDetallesLista).HasForeignKey(d => d.IdTransferencia).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_td_transf");
            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.TransferenciasDetallesLista).HasForeignKey(d => d.IdLote).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_td_lote");
        });

        modelBuilder.Entity<ConteosCiclicosAuditoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_conteos_auditoria");
            entity.HasIndex(e => e.FolioAuditoria, "UQ_wms_cca_folio").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdAlmacenNavigation).WithMany(p => p.ConteosCiclicosAuditoriaLista).HasForeignKey(d => d.IdAlmacen).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_cca_almacen");
        });

        modelBuilder.Entity<ConteosCiclicosDetalles>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_conteos_detalles");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdConteoCiclicoNavigation).WithMany(p => p.ConteosCiclicosDetallesLista).HasForeignKey(d => d.IdConteoCiclico).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_ccd_conteo");
            entity.HasOne(d => d.IdInventarioStockNavigation).WithMany(p => p.ConteosCiclicosDetallesLista).HasForeignKey(d => d.IdInventarioStock).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_ccd_stock");
        });

        modelBuilder.Entity<MonitoreoTemperaturaHumedad>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_wms_monitoreo_iot");
            entity.HasIndex(e => new { e.IdZonaAlmacen, e.AlertaFueraDeRango, e.FechaHoraLectura }, "IX_wms_telemetria_zona_fecha");
            entity.Property(e => e.AlertaFueraDeRango).HasDefaultValueSql("0");
            entity.Property(e => e.FechaHoraLectura).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdZonaAlmacenNavigation).WithMany(p => p.MonitoreoTemperaturaHumedadLista).HasForeignKey(d => d.IdZonaAlmacen).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_wms_mth_zona");
        });

        modelBuilder.Entity<TransportistasPaqueterias>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_envios_transportistas");
            entity.HasIndex(e => e.CodigoTransportista, "UQ_envios_tp_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<TiposServicioEnvio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_envios_tipos_servicio");
            entity.HasIndex(e => e.CodigoServicio, "UQ_envios_tse_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<TarifasZonasPostales>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_envios_tarifas");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdTransportistaNavigation).WithMany(p => p.TarifasZonasPostalesLista).HasForeignKey(d => d.IdTransportista).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_tzp_transp");
            entity.HasOne(d => d.IdServicioEnvioNavigation).WithMany(p => p.TarifasZonasPostalesLista).HasForeignKey(d => d.IdServicioEnvio).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_tzp_servicio");
        });

        modelBuilder.Entity<DespachosOrden>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_envios_despachos");
            entity.HasIndex(e => e.FolioDespacho, "UQ_envios_do_folio").IsUnique();
            entity.HasIndex(e => new { e.IdOrdenSplit, e.EstadoEnvio }, "IX_envios_despachos_split_est");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenSplitNavigation).WithMany(p => p.DespachosOrdenLista).HasForeignKey(d => d.IdOrdenSplit).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_do_split");
            entity.HasOne(d => d.IdTransportistaNavigation).WithMany(p => p.DespachosOrdenLista).HasForeignKey(d => d.IdTransportista).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_do_transp");
            entity.HasOne(d => d.IdServicioEnvioNavigation).WithMany(p => p.DespachosOrdenLista).HasForeignKey(d => d.IdServicioEnvio).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_do_servicio");
        });

        modelBuilder.Entity<PaquetesBultos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_envios_paquetes");
            entity.HasIndex(e => e.CodigoBulto, "UQ_envios_pb_codigo").IsUnique();
            entity.Property(e => e.PesoVolumetricoKg).HasComputedColumnSql("(alto_cm * ancho_cm * largo_cm / 5000.0)", stored: true);
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdDespachoNavigation).WithMany(p => p.PaquetesBultosLista).HasForeignKey(d => d.IdDespacho).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_pb_despacho");
        });

        modelBuilder.Entity<PaquetesContenidoLotes>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_envios_contenido_lotes");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdPaqueteBultoNavigation).WithMany(p => p.PaquetesContenidoLotesLista).HasForeignKey(d => d.IdPaqueteBulto).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_pcl_paquete");
            entity.HasOne(d => d.IdOrdenDetalleNavigation).WithMany(p => p.PaquetesContenidoLotesLista).HasForeignKey(d => d.IdOrdenDetalle).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_pcl_ordendet");
            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.PaquetesContenidoLotesLista).HasForeignKey(d => d.IdLote).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_pcl_lote");
        });

        modelBuilder.Entity<GuiasRastreo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_envios_guias");
            entity.HasIndex(e => e.NumeroGuiaTracking, "UQ_envios_gr_guia").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdPaqueteBultoNavigation).WithMany(p => p.GuiasRastreoLista).HasForeignKey(d => d.IdPaqueteBulto).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_gr_paquete");
        });

        modelBuilder.Entity<EventosTrackingBitacora>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_envios_eventos_tracking");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdGuiaRastreoNavigation).WithMany(p => p.EventosTrackingBitacoraLista).HasForeignKey(d => d.IdGuiaRastreo).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_etb_guia");
        });

        modelBuilder.Entity<IntentosEntregaFallidos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_envios_intentos_fallidos");
            entity.Property(e => e.FechaIntento).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdDespachoNavigation).WithMany(p => p.IntentosEntregaFallidosLista).HasForeignKey(d => d.IdDespacho).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_ief_despacho");
        });

        modelBuilder.Entity<IncidenciasLogisticas>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_envios_incidencias");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdDespachoNavigation).WithMany(p => p.IncidenciasLogisticasLista).HasForeignKey(d => d.IdDespacho).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_il_despacho");
        });

        modelBuilder.Entity<SegurosMercancia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_envios_seguros");
            entity.HasIndex(e => e.IdDespacho, "UQ_envios_sm_despacho").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdDespachoNavigation).WithMany(p => p.SegurosMercanciaLista).HasForeignKey(d => d.IdDespacho).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_sm_despacho");
        });

        modelBuilder.Entity<PuntosRecoleccionPickup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_envios_pickup");
            entity.HasIndex(e => e.CodigoLocker, "UQ_envios_prp_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdTransportistaNavigation).WithMany(p => p.PuntosRecoleccionPickupLista).HasForeignKey(d => d.IdTransportista).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_prp_transp");
            entity.HasOne(d => d.IdAlmacenOrigenNavigation).WithMany(p => p.PuntosRecoleccionPickupLista).HasForeignKey(d => d.IdAlmacenOrigen).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_envios_prp_almacen");
        });

        modelBuilder.Entity<MotivosDevolucionRma>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_postventa_motivos_rma");
            entity.HasIndex(e => e.CodigoMotivo, "UQ_postventa_mr_codigo").IsUnique();
            entity.Property(e => e.RequiereDictamenMedico).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<SolicitudesRma>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_postventa_solicitudes_rma");
            entity.HasIndex(e => e.FolioRma, "UQ_postventa_srma_folio").IsUnique();
            entity.HasIndex(e => new { e.IdOrden, e.IdMotivoRma, e.EstadoRma }, "IX_postventa_rma_orden_motivo");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdOrdenNavigation).WithMany(p => p.SolicitudesRmaLista).HasForeignKey(d => d.IdOrden).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_postventa_srma_orden");
            entity.HasOne(d => d.IdMotivoRmaNavigation).WithMany(p => p.SolicitudesRmaLista).HasForeignKey(d => d.IdMotivoRma).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_postventa_srma_motivo");
        });

        modelBuilder.Entity<RmaDetalles>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_postventa_rma_detalles");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdSolicitudRmaNavigation).WithMany(p => p.RmaDetallesLista).HasForeignKey(d => d.IdSolicitudRma).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_postventa_rd_rma");
            entity.HasOne(d => d.IdOrdenDetalleNavigation).WithMany(p => p.RmaDetallesLista).HasForeignKey(d => d.IdOrdenDetalle).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_postventa_rd_ordendet");
        });

        modelBuilder.Entity<InspeccionSanitariaRetorno>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_postventa_inspeccion_retorno");
            entity.HasIndex(e => e.IdRmaDetalle, "UQ_postventa_isr_rmadetalle").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdRmaDetalleNavigation).WithMany(p => p.InspeccionSanitariaRetornoLista).HasForeignKey(d => d.IdRmaDetalle).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_postventa_isr_rmadetalle");
        });

        modelBuilder.Entity<TicketsSoporte>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_postventa_tickets");
            entity.HasIndex(e => e.FolioTicket, "UQ_postventa_ts_folio").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.TicketsSoporteLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_postventa_ts_cliente");
        });

        modelBuilder.Entity<TicketsMensajes>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_postventa_tickets_mensajes");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdTicketNavigation).WithMany(p => p.TicketsMensajesLista).HasForeignKey(d => d.IdTicket).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_postventa_tm_ticket");
            entity.HasOne(d => d.IdUsuarioEmisorNavigation).WithMany(p => p.TicketsMensajesLista).HasForeignKey(d => d.IdUsuarioEmisor).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_postventa_tm_usuario");
        });

        modelBuilder.Entity<ReportesFarmacovigilancia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_postventa_farmacovigilancia");
            entity.HasIndex(e => e.FolioCofeprisRam, "UQ_postventa_rf_folio").IsUnique();
            entity.Property(e => e.NotificadoAAutoridadSanitaria).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.ReportesFarmacovigilanciaLista).HasForeignKey(d => d.IdCliente).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_postventa_rf_cliente");
            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.ReportesFarmacovigilanciaLista).HasForeignKey(d => d.IdProducto).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_postventa_rf_producto");
            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.ReportesFarmacovigilanciaLista).HasForeignKey(d => d.IdLote).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_postventa_rf_lote");
        });

        modelBuilder.Entity<TiposEventoSistema>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_auditoria_tipos_evento");
            entity.HasIndex(e => e.CodigoEvento, "UQ_auditoria_tes_codigo").IsUnique();
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<BitacoraSeguridadGlobal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_auditoria_seguridad");
            entity.Property(e => e.FechaEvento).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdTipoEventoNavigation).WithMany(p => p.BitacoraSeguridadGlobalLista).HasForeignKey(d => d.IdTipoEvento).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_auditoria_bsg_tipo");
            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.BitacoraSeguridadGlobalLista).HasForeignKey(d => d.IdUsuario).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_auditoria_bsg_usuario");
        });

        modelBuilder.Entity<BitacoraCambiosDatos>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_auditoria_cambios");
            entity.HasIndex(e => new { e.TipoOperacion, e.FechaCreacion }, "IX_auditoria_cambios_tipo_fecha");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.CreadoPorNavigation).WithMany(p => p.BitacoraCambiosDatosLista).HasForeignKey(d => d.CreadoPor).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_auditoria_bcd_usuario");
        });

        modelBuilder.Entity<ParametrosConfiguracion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_sistema_parametros");
            entity.HasIndex(e => e.ClaveParametro, "UQ_sistema_pc_clave").IsUnique();
            entity.Property(e => e.EsModificableEnCaliente).HasDefaultValueSql("1");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.CreadoPorNavigation).WithMany(p => p.ParametrosConfiguracionLista).HasForeignKey(d => d.CreadoPor).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_sistema_pc_usuario");
        });

        modelBuilder.Entity<NotificacionesPushEmail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_sistema_notificaciones");
            entity.Property(e => e.Enviada).HasDefaultValueSql("0");
            entity.Property(e => e.Activo).HasDefaultValueSql("1");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(d => d.IdUsuarioDestinatarioNavigation).WithMany(p => p.NotificacionesPushEmailLista).HasForeignKey(d => d.IdUsuarioDestinatario).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("FK_sistema_npe_usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
