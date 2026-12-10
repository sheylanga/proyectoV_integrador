using System.ComponentModel.DataAnnotations;

namespace DermaEcom.Mvc.Models.ViewModels;

public sealed class LoginVm
{
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

public sealed class RegisterVm
{
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(8, ErrorMessage = "Mínimo 8 caracteres.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string Nombres { get; set; } = "";

    [Required(ErrorMessage = "El primer apellido es obligatorio.")]
    public string PrimerApellido { get; set; } = "";

    public string? SegundoApellido { get; set; }
    public string? TelefonoMovil { get; set; }

    [StringLength(13)]
    public string? Rfc { get; set; }

    public bool AceptaTerminos { get; set; }
    public bool AceptaOfertasMarketing { get; set; }
}

public sealed class ProductoCardVm
{
    public long IdVarianteSku { get; set; }
    public long IdProducto { get; set; }
    public string SkuCodigo { get; set; } = "";
    public string NombreComercial { get; set; } = "";
    public string DescripcionCorta { get; set; } = "";
    public string NombrePresentacion { get; set; } = "";
    public decimal ContenidoNetoGramosMl { get; set; }
    public string UnidadMedida { get; set; } = "";
    public decimal PrecioBaseMenudeo { get; set; }
    public string NombreMarca { get; set; } = "";
    public string NombreCategoria { get; set; } = "";
    public string Certificacion { get; set; } = "";
    public int? FactorProteccionSolarFps { get; set; }
    public bool EsSensibleTemperatura { get; set; }
    public bool RequierePrescripcionMedica { get; set; }
    public string? RazonRecomendacion { get; set; }
    public decimal? PrecioOfertaFlash { get; set; }
    public DateTime? FlashFin { get; set; }
}

public sealed class CartItemVm
{
    public long IdVarianteSku { get; set; }
    public string NombreComercial { get; set; } = "";
    public string NombrePresentacion { get; set; } = "";
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal => PrecioUnitario * Cantidad;
}

public sealed class SelectOptionVm
{
    public long Id { get; set; }
    public string Texto { get; set; } = "";
}

public sealed class CheckoutVm
{
    public long? IdDireccionEnvio { get; set; }
    public long IdMetodoPago { get; set; } = 1;
    public bool RequiereFactura { get; set; }
    public string TokenPasarela { get; set; } = "tok_derma_visa_4242";
    public string? NuevaCalle { get; set; }
    public string? NuevaNumeroExterior { get; set; }
    public string? NuevaColonia { get; set; }
    public string? NuevaCodigoPostal { get; set; }
    public string? NuevaMunicipio { get; set; }
    public string? NuevaEstado { get; set; }
    public string? CodigoCupon { get; set; }
    public string? CodigoGiftcard { get; set; }
    public string? CodigoAfiliado { get; set; }
    public bool EsParaRegalo { get; set; }
    public string? MensajeTarjetaRegalo { get; set; }
    public string? InstruccionesEntregaRepartidor { get; set; }
    public bool EmpaqueEspecialEcologico { get; set; }
    public bool AceptaTerminosCheckout { get; set; }
    public bool AceptaOfertasCheckout { get; set; }
    public string? FolioRecetaMedica { get; set; }
    public string? DestinatarioProductoControlado { get; set; }
}

public sealed class PerfilCutaneoResumenVm
{
    public string NombreTipoPiel { get; set; } = "";
    public string CodigoPiel { get; set; } = "";
    public string DescripcionClinica { get; set; } = "";
    public string SensibilidadSolar { get; set; } = "";
    public string NivelOleosidad { get; set; } = "";
    public bool PorosDilatados { get; set; }
    public bool PropensionAcne { get; set; }
    public bool ManchasHiperpigmentacion { get; set; }
    public bool LineasExpresion { get; set; }
    public List<string> Condiciones { get; set; } = new();
}

public sealed class CatalogoIndexVm
{
    public string? Busqueda { get; set; }
    public List<ProductoCardVm> Productos { get; set; } = new();
    public PerfilCutaneoResumenVm? PerfilCliente { get; set; }
    public List<ProductoCardVm> Recomendados { get; set; } = new();
    public List<CartItemVm> Carrito { get; set; } = new();
    public decimal SubtotalCarrito => Carrito.Sum(x => x.Subtotal);
    public decimal IvaCarrito => Math.Round(SubtotalCarrito * 0.16m, 2);
    public decimal TotalCarrito => SubtotalCarrito + IvaCarrito;
    public List<SelectOptionVm> Direcciones { get; set; } = new();
    public List<SelectOptionVm> MetodosPago { get; set; } = new();
    public CheckoutVm Checkout { get; set; } = new();
    public bool CarritoTieneProductosRx { get; set; }
    public GwpPromoVm? RegaloAplicable { get; set; }
    public GwpPromoVm? ProximoRegalo { get; set; }
}

public sealed class GuardarPerfilCutaneoVm
{
    [Required]
    public long IdTipoPiel { get; set; }

    [Required]
    public string SensibilidadSolar { get; set; } = "MODERADA";

    [Required]
    public string NivelOleosidad { get; set; } = "EQUILIBRADA";

    public bool PorosDilatados { get; set; }
    public bool PropensionAcne { get; set; }
    public bool ManchasHiperpigmentacion { get; set; }
    public bool LineasExpresion { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Debe aceptar el consentimiento LFPDPPP Art. 9.")]
    public bool AceptaDatosSaludLfpdp { get; set; }
}

public sealed class CrearArcoVm
{
    [Required]
    public string TipoDerecho { get; set; } = "ACCESO";

    [Required(ErrorMessage = "Describe el motivo de tu solicitud ARCO.")]
    [StringLength(500)]
    public string MotivoSolicitud { get; set; } = "";
}

public sealed class ArcoItemVm
{
    public long Id { get; set; }
    public string FolioSolicitud { get; set; } = "";
    public string TipoDerecho { get; set; } = "";
    public string MotivoSolicitud { get; set; } = "";
    public string EstadoTramite { get; set; } = "";
    public DateOnly FechaLimiteRespuesta { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public sealed class DireccionItemVm
{
    public long Id { get; set; }
    public string AliasDireccion { get; set; } = "";
    public string Calle { get; set; } = "";
    public string NumeroExterior { get; set; } = "";
    public string? NumeroInterior { get; set; }
    public string Colonia { get; set; } = "";
    public string CodigoPostal { get; set; } = "";
    public string MunicipioAlcaldia { get; set; } = "";
    public string Estado { get; set; } = "";
    public string? Referencias { get; set; }
    public bool EsPredeterminadaEnvio { get; set; }
}

public sealed class CrearDireccionVm
{
    [Required, StringLength(50)] public string AliasDireccion { get; set; } = "Casa";
    [Required, StringLength(120)] public string Calle { get; set; } = "";
    [Required, StringLength(20)] public string NumeroExterior { get; set; } = "";
    [StringLength(20)] public string? NumeroInterior { get; set; }
    [Required, StringLength(100)] public string Colonia { get; set; } = "";
    [Required, StringLength(10)] public string CodigoPostal { get; set; } = "";
    [Required, StringLength(100)] public string MunicipioAlcaldia { get; set; } = "";
    [Required, StringLength(80)] public string Estado { get; set; } = "";
    [StringLength(255)] public string? Referencias { get; set; }
    public bool EsPredeterminadaEnvio { get; set; } = true;
}

public sealed class PreguntaOpcionVm
{
    public long Id { get; set; }
    public string ClaveOpcion { get; set; } = "";
    public string TextoOpcion { get; set; } = "";
    public int PesoClinicoPuntos { get; set; }
}

public sealed class PreguntaDiagnosticoVm
{
    public long Id { get; set; }
    public int NumeroOrden { get; set; }
    public string EnunciadoPregunta { get; set; } = "";
    public List<PreguntaOpcionVm> Opciones { get; set; } = new();
}

public sealed class EvaluacionResumenVm
{
    public long Id { get; set; }
    public string TituloCuestionario { get; set; } = "";
    public DateTime FechaRealizacion { get; set; }
    public int PuntajeTotal { get; set; }
    public string DiagnosticoSugerido { get; set; } = "";
    public string? ObservacionesDermoconsultor { get; set; }
}

public sealed class PreferenciasComunicacionVm
{
    public bool CanalEmail { get; set; } = true;
    public bool CanalSms { get; set; }
    public bool CanalWhatsapp { get; set; } = true;
    public bool NotificacionesOfertas { get; set; } = true;
    public bool AlertasReabastecimientoRutina { get; set; } = true;
}

public sealed class PerfilIndexVm
{
    public string NombreCliente { get; set; } = "";
    public PerfilCutaneoResumenVm? PerfilActual { get; set; }
    public GuardarPerfilCutaneoVm FormPerfil { get; set; } = new();
    public CrearArcoVm FormArco { get; set; } = new();
    public CrearDireccionVm FormDireccion { get; set; } = new();
    public List<SelectOptionVm> TiposPiel { get; set; } = new();
    public List<ArcoItemVm> SolicitudesArco { get; set; } = new();
    public List<DireccionItemVm> Direcciones { get; set; } = new();

    public long? IdCuestionarioActivo { get; set; }
    public string? TituloCuestionario { get; set; }
    public List<PreguntaDiagnosticoVm> PreguntasCuestionario { get; set; } = new();
    public List<EvaluacionResumenVm> Evaluaciones { get; set; } = new();
    public PreferenciasComunicacionVm Preferencias { get; set; } = new();
}

public sealed class PedidoResumenVm
{
    public long IdOrden { get; set; }
    public string FolioOrden { get; set; } = "";
    public string NombreCliente { get; set; } = "";
    public DateTime FechaOrden { get; set; }
    public decimal SubtotalBruto { get; set; }
    public decimal TotalImpuestosIva { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal TotalNeto { get; set; }
    public string CodigoEstado { get; set; } = "";
    public string NombreEstado { get; set; } = "";
    public Guid? UuidSatFiscal { get; set; }
    public string? SerieFactura { get; set; }
    public string? FolioFactura { get; set; }
    public string? EstadoCfdi { get; set; }
    public DateTime? FechaTimbrado { get; set; }
    public string? RfcReceptor { get; set; }
    public string? RazonSocialReceptor { get; set; }
    public string? SelloDigitalCfdi { get; set; }
    public string? CadenaOriginalTimbre { get; set; }
    public long? IdFactura { get; set; }
}

public sealed class TimbrarCfdiVm
{
    [Required]
    public long IdOrden { get; set; }

    [Required, StringLength(13)]
    public string Rfc { get; set; } = "";

    [Required, StringLength(150)]
    public string RazonSocial { get; set; } = "";

    [Required, StringLength(10)]
    public string CodigoPostal { get; set; } = "";

    [Required]
    public long IdRegimenSat { get; set; }

    [Required]
    public long IdUsoCfdi { get; set; }
}

public sealed class CancelarOrdenVm
{
    [Required]
    public long IdOrden { get; set; }

    [Required]
    public long IdMotivoCancelacion { get; set; }
}

public sealed class MisPedidosIndexVm
{
    public List<PedidoResumenVm> Pedidos { get; set; } = new();
    public List<SelectOptionVm> RegimenesSat { get; set; } = new();
    public List<SelectOptionVm> UsosCfdi { get; set; } = new();
    public TimbrarCfdiVm FormCfdi { get; set; } = new();
}

public sealed class PaginacionVm
{
    public int PaginaActual { get; set; } = 1;
    public int TamanioPagina { get; set; } = 10;
    public int TotalRegistros { get; set; }
    public int TotalPaginas => Math.Max(1, (int)Math.Ceiling(TotalRegistros / (double)Math.Max(1, TamanioPagina)));
    public int RegistroInicio => TotalRegistros == 0 ? 0 : ((PaginaActual - 1) * TamanioPagina) + 1;
    public int RegistroFin => Math.Min(TotalRegistros, PaginaActual * TamanioPagina);
    public string ActionName { get; set; } = "Index";
    public string ParamPagina { get; set; } = "pagina";
    public string ParamTamanio { get; set; } = "tamanio";
    public Dictionary<string, string> ExtraRouteValues { get; set; } = new();
}

public sealed class OrdenesAdminIndexVm
{
    public List<PedidoResumenVm> Ordenes { get; set; } = new();
    public PaginacionVm Paginacion { get; set; } = new();
    public List<SelectOptionVm> RegimenesSat { get; set; } = new();
    public List<SelectOptionVm> UsosCfdi { get; set; } = new();
    public List<SelectOptionVm> MotivosCancelacion { get; set; } = new();
    public TimbrarCfdiVm FormCfdi { get; set; } = new();
    public CancelarOrdenVm FormCancelar { get; set; } = new();
    public List<FacturaCancelacionVm> CancelacionesCfdi { get; set; } = new();
    public List<NotaCreditoVm> NotasCredito { get; set; } = new();
    public List<ComplementoPagoVm> ComplementosPago { get; set; } = new();
    public List<HistorialEstadoOrdenVm> HistorialEstadosReciente { get; set; } = new();
    public List<SelectOptionVm> FacturasSelect { get; set; } = new();
    public List<SelectOptionVm> TransaccionesSelect { get; set; } = new();
}

public sealed class LoteFefoVm
{
    public long InventarioId { get; set; }
    public long LoteId { get; set; }
    public string NumeroLoteFabricante { get; set; } = "";
    public DateOnly FechaFabricacion { get; set; }
    public DateOnly FechaCaducidad { get; set; }
    public bool CuarentenaSanitaria { get; set; }
    public string Producto { get; set; } = "";
    public string SkuCodigo { get; set; } = "";
    public string NombreAlmacen { get; set; } = "";
    public string CodigoZona { get; set; } = "";
    public string CodigoUbicacion { get; set; } = "";
    public int StockDisponible { get; set; }
    public int StockApartadoPedidos { get; set; }
}

public sealed class CrearLoteVm
{
    [Required] public long VarianteSkuId { get; set; }
    [Required] public long UbicacionId { get; set; }
    [Required, StringLength(60)] public string NumeroLoteFabricante { get; set; } = "";
    [Required] public DateOnly FechaFabricacion { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddMonths(-1));
    [Required] public DateOnly FechaCaducidad { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddMonths(12));
    [Range(1, 100000)] public int StockInicial { get; set; } = 25;
    public string? CertificadoUrl { get; set; }
}

public sealed class MovimientoKardexVm
{
    [Required] public long InventarioStockId { get; set; }
    [Required] public long TipoMovimientoId { get; set; }
    [Range(1, 100000)] public int Cantidad { get; set; } = 1;
    public string? FolioDocumento { get; set; }
}

public sealed class RmaResumenVm
{
    public long Id { get; set; }
    public string FolioRma { get; set; } = "";
    public string FolioOrden { get; set; } = "";
    public string CodigoMotivo { get; set; } = "";
    public string EstadoRma { get; set; } = "";
    public string DescripcionCasoCliente { get; set; } = "";
    public DateTime FechaCreacion { get; set; }
}

public sealed class CrearRmaVm
{
    [Required] public long OrdenId { get; set; }
    [Required] public long MotivoRmaId { get; set; }
    [Required, StringLength(500)] public string DescripcionCaso { get; set; } = "";
}

public sealed class PaqueteriaVm
{
    public long Id { get; set; }
    public string CodigoTransportista { get; set; } = "";
    public string NombreComercial { get; set; } = "";
    public string ApiEndpointTracking { get; set; } = "";
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public sealed class CrearPaqueteriaVm
{
    [Required, StringLength(20)] public string CodigoTransportista { get; set; } = "";
    [Required, StringLength(60)] public string NombreComercial { get; set; } = "";
    [Required, StringLength(250)] public string ApiEndpointTracking { get; set; } = "";
}

public sealed class WmsIndexVm
{
    public List<LoteFefoVm> LotesFefo { get; set; } = new();
    public PaginacionVm PaginacionLotes { get; set; } = new();
    public List<RmaResumenVm> SolicitudesRma { get; set; } = new();
    public PaginacionVm PaginacionRma { get; set; } = new();
    public List<PaqueteriaVm> Paqueterias { get; set; } = new();
    public PaginacionVm PaginacionPaqueterias { get; set; } = new();
    public List<SelectOptionVm> Variantes { get; set; } = new();
    public List<SelectOptionVm> Ubicaciones { get; set; } = new();
    public List<SelectOptionVm> TiposMovimiento { get; set; } = new();
    public List<SelectOptionVm> MotivosRma { get; set; } = new();
    public CrearLoteVm FormLote { get; set; } = new();
    public MovimientoKardexVm FormKardex { get; set; } = new();
    public CrearRmaVm FormRma { get; set; } = new();
    public CrearPaqueteriaVm FormPaqueteria { get; set; } = new();
}

public sealed class SoftDeleteVm
{
    [Required] public string Tabla { get; set; } = "catalogo.productos_maestros";
    [Range(1, long.MaxValue)] public long RegistroId { get; set; }
    [Required, StringLength(250)] public string MotivoCambio { get; set; } = "";
}

public sealed class CrearAdminVm
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Correo inválido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(8, ErrorMessage = "Mínimo 8 caracteres.")]
    public string Password { get; set; } = "";

    [StringLength(20)]
    public string? TelefonoMovil { get; set; }
}

public sealed class UsuarioEstadoVm
{
    public long Id { get; set; }
    public string Email { get; set; } = "";
    public string CodigoRol { get; set; } = "";
    public bool CuentaBloqueada { get; set; }
    public int IntentosFallidos { get; set; }
}

public sealed class BitacoraSeguridadVm
{
    public long Id { get; set; }
    public string CodigoEvento { get; set; } = "";
    public string NivelSeveridad { get; set; } = "";
    public long? IdUsuario { get; set; }
    public string DireccionIp { get; set; } = "";
    public string ModuloOrigen { get; set; } = "";
    public string DescripcionEvento { get; set; } = "";
    public string FirmaIntegridadHash { get; set; } = "";
    public DateTime FechaEvento { get; set; }
}

public sealed class BitacoraCambioVm
{
    public long Id { get; set; }
    public string NombreTabla { get; set; } = "";
    public long IdRegistroAfectado { get; set; }
    public string TipoOperacion { get; set; } = "";
    public string? MotivoCambio { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public sealed class IntentoLoginVm
{
    public long Id { get; set; }
    public string EmailIngresado { get; set; } = "";
    public string DireccionIp { get; set; } = "";
    public string Resultado { get; set; } = "";
    public string? MensajeDetalle { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public sealed class ConsultaAvanzadaResultVm
{
    public int Numero { get; set; }
    public string Titulo { get; set; } = "";
    public string Modulos { get; set; } = "";
    public string ExpresionAlgebraica { get; set; } = "";
    public string TipoGrafica { get; set; } = "bar";
    public string UnidadMetrica { get; set; } = "Registros";
    public long ElapsedMs { get; set; }
    public List<string> Labels { get; set; } = new();
    public List<decimal> Valores { get; set; } = new();
    public List<string> Columnas { get; set; } = new();
    public List<List<string>> Filas { get; set; } = new();
}

public sealed class DbEngineStatusVm
{
    public string EngineCode { get; set; } = "";
    public string Nombre { get; set; } = "";
    public bool Ok { get; set; }
    public long LatencyMs { get; set; }
    public int TableCount { get; set; }
    public string ResumenConexion { get; set; } = "";
    public string? Error { get; set; }
}

public sealed class HotSwapPanelVm
{
    public string MotorActivoCode { get; set; } = "SqlServer";
    public string MotorActivoNombre { get; set; } = "SQL Server";
    public DbEngineStatusVm SqlServer { get; set; } = new();
    public DbEngineStatusVm PostgreSql { get; set; } = new();
}

public sealed class AuditoriaIndexVm
{
    public List<UsuarioEstadoVm> UsuariosEstado { get; set; } = new();
    public List<BitacoraSeguridadVm> BitacoraSeguridad { get; set; } = new();
    public List<BitacoraCambioVm> BitacoraCambios { get; set; } = new();
    public List<IntentoLoginVm> IntentosLogin { get; set; } = new();
    public List<SelectOptionVm> RegistrosSoftDeleteIniciales { get; set; } = new();
    public HotSwapPanelVm HotSwap { get; set; } = new();
    public SoftDeleteVm FormSoftDelete { get; set; } = new();
    public ConsultaAvanzadaResultVm? ConsultaActiva { get; set; }
    public bool MostrarTablero { get; set; }
    public List<ConsultaAvanzadaResultVm> TableroGraficas { get; set; } = new();
    public List<ParametroConfigVm> ParametrosConfig { get; set; } = new();
    public List<DispositivoConfianzaVm> DispositivosConfianza { get; set; } = new();
}

public sealed class CuponVm
{
    public long Id { get; set; }
    public string CodigoCupon { get; set; } = "";
    public string TipoDescuento { get; set; } = "";
    public decimal ValorDescuento { get; set; }
    public decimal MontoMinimoCompra { get; set; }
    public int UsosActuales { get; set; }
    public int LimiteUsosTotales { get; set; }
    public DateTime FechaExpiracion { get; set; }
    public bool Activo { get; set; }
}

public sealed class VentaFlashVm
{
    public long Id { get; set; }
    public long IdVarianteSku { get; set; }
    public string Producto { get; set; } = "";
    public string SkuCodigo { get; set; } = "";
    public decimal PrecioOriginal { get; set; }
    public decimal PrecioOfertaFlash { get; set; }
    public int StockDestinadoFlash { get; set; }
    public int StockVendidoFlash { get; set; }
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
    public bool Activo { get; set; }
}

public sealed class GiftcardVm
{
    public long Id { get; set; }
    public string CodigoReferencia { get; set; } = "";
    public decimal MontoInicial { get; set; }
    public decimal SaldoActual { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public string Comprador { get; set; } = "";
    public bool Activo { get; set; }
}

public sealed class GwpPromoVm
{
    public long Id { get; set; }
    public string CodigoPromocionGwp { get; set; } = "";
    public string NombrePromocion { get; set; } = "";
    public decimal MontoMinimoRequerido { get; set; }
    public long IdVarianteSkuRegalo { get; set; }
    public string ProductoRegalo { get; set; } = "";
    public string SkuRegalo { get; set; } = "";
    public int StockMaximoRegalos { get; set; }
    public int RegalosEntregados { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public bool Activo { get; set; }
}

public sealed class PlanSuscripcionVm
{
    public long Id { get; set; }
    public string CodigoPlan { get; set; } = "";
    public string NombrePlan { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public decimal PrecioRecurrenteBase { get; set; }
    public decimal DescuentoPorcentualFidelidad { get; set; }
    public bool Activo { get; set; }
}

public sealed class SuscripcionClienteVm
{
    public long Id { get; set; }
    public string FolioSuscripcion { get; set; } = "";
    public string NombrePlan { get; set; } = "";
    public string Frecuencia { get; set; } = "";
    public decimal PrecioRecurrenteBase { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly ProximaFechaCobro { get; set; }
    public string EstadoSuscripcion { get; set; } = "";
}

public sealed class AfiliadoVm
{
    public long Id { get; set; }
    public string CodigoAfiliado { get; set; } = "";
    public string EmailUsuario { get; set; } = "";
    public string NombreCanalRedSocial { get; set; } = "";
    public decimal PorcentajeComision { get; set; }
    public decimal TotalComisiones { get; set; }
    public int VentasAtribuidas { get; set; }
    public bool Activo { get; set; }
}

public sealed class NotificacionVm
{
    public long Id { get; set; }
    public string Destinatario { get; set; } = "";
    public string TipoCanal { get; set; } = "";
    public string TituloAsunto { get; set; } = "";
    public string CuerpoMensaje { get; set; } = "";
    public bool Enviada { get; set; }
    public DateTime? FechaEnvio { get; set; }
}

public sealed class ReservaStockVm
{
    public long Id { get; set; }
    public long IdCarrito { get; set; }
    public string Cliente { get; set; } = "";
    public string Producto { get; set; } = "";
    public string SkuCodigo { get; set; } = "";
    public int CantidadReservada { get; set; }
    public DateTime FechaReserva { get; set; }
    public DateTime FechaExpiracionReserva { get; set; }
    public bool Liberada { get; set; }
}

public sealed class ListaDeseoItemVm
{
    public long Id { get; set; }
    public long? IdVarianteSku { get; set; }
    public string NombreLista { get; set; } = "";
    public bool EsPublica { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public sealed class PromocionesAdminVm
{
    public string SeccionActiva { get; set; } = "cupones";
    public PaginacionVm Paginacion { get; set; } = new();

    public List<CuponVm> Cupones { get; set; } = new();
    public List<VentaFlashVm> VentasFlash { get; set; } = new();
    public List<GiftcardVm> Giftcards { get; set; } = new();
    public List<GwpPromoVm> RegalosGwp { get; set; } = new();
    public List<PlanSuscripcionVm> PlanesSuscripcion { get; set; } = new();
    public List<AfiliadoVm> Afiliados { get; set; } = new();
    public List<NotificacionVm> Notificaciones { get; set; } = new();
    public List<ReservaStockVm> ReservasTemporales { get; set; } = new();

    public List<SelectOptionVm> Campanias { get; set; } = new();
    public List<SelectOptionVm> TiposDescuento { get; set; } = new();
    public List<SelectOptionVm> Variantes { get; set; } = new();
    public List<SelectOptionVm> Clientes { get; set; } = new();
    public List<SelectOptionVm> Usuarios { get; set; } = new();
    public List<SelectOptionVm> CategoriasSelect { get; set; } = new();
    public List<SelectOptionVm> SuscripcionesSelect { get; set; } = new();
    public List<CuponExclusionVm> ExclusionesCupon { get; set; } = new();
    public List<CarritoAbandonadoVm> CarritosAbandonados { get; set; } = new();
    public List<SuscripcionEntregaVm> CalendarioSuscripciones { get; set; } = new();
    public List<SuscripcionBitacoraVm> BitacoraSuscripciones { get; set; } = new();
}

public sealed class MisBeneficiosVm
{
    public List<ListaDeseoItemVm> ListaDeseos { get; set; } = new();
    public List<NotificacionVm> Notificaciones { get; set; } = new();
    public List<PlanSuscripcionVm> PlanesDisponibles { get; set; } = new();
    public List<SuscripcionClienteVm> MisSuscripciones { get; set; } = new();
    public List<SelectOptionVm> Frecuencias { get; set; } = new();
    public List<CuponVm> CuponesVigentes { get; set; } = new();
    public List<GiftcardVm> MisGiftcards { get; set; } = new();
    public List<GwpPromoVm> RegalosVigentes { get; set; } = new();
    public decimal SaldoBilletera { get; set; }
    public decimal SaldoBloqueadoBilletera { get; set; }
    public List<MovimientoBilleteraVm> MovimientosBilletera { get; set; } = new();
    public List<SuscripcionEntregaVm> CalendarioEntregas { get; set; } = new();
    public List<SuscripcionItemVm> ItemsSuscripcion { get; set; } = new();
}

public sealed class BilleteraResumenVm
{
    public long Id { get; set; }
    public long IdCliente { get; set; }
    public string Cliente { get; set; } = "";
    public decimal SaldoDisponible { get; set; }
    public decimal SaldoBloqueadoRetenido { get; set; }
    public DateTime? UltimoMovimiento { get; set; }
}

public sealed class MovimientoBilleteraVm
{
    public long Id { get; set; }
    public string TipoMovimiento { get; set; } = "";
    public decimal Monto { get; set; }
    public decimal SaldoPosterior { get; set; }
    public string DescripcionMotivo { get; set; } = "";
    public DateTime FechaCreacion { get; set; }
}

public sealed class RedencionGiftcardVm
{
    public long Id { get; set; }
    public string CodigoGiftcard { get; set; } = "";
    public string FolioOrden { get; set; } = "";
    public decimal MontoRedimido { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public sealed class EvaluacionAntifraudeVm
{
    public long Id { get; set; }
    public string FolioOrden { get; set; } = "";
    public string CodigoRegla { get; set; } = "";
    public int ScoreRiesgoTotal { get; set; }
    public string NivelRiesgo { get; set; } = "";
    public string IpOrigen { get; set; } = "";
    public int? DistanciaGeograficaKm { get; set; }
    public bool DispositivoSospechoso { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public sealed class ReglaAntifraudeVm
{
    public long Id { get; set; }
    public string CodigoRegla { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public int PuntajeRiesgoAsignado { get; set; }
    public bool BloqueoAutomatico { get; set; }
}

public sealed class ReembolsoDisputaVm
{
    public string Tipo { get; set; } = "";
    public string Folio { get; set; } = "";
    public string FolioTransaccion { get; set; } = "";
    public decimal Monto { get; set; }
    public string Motivo { get; set; } = "";
    public string Estatus { get; set; } = "";
    public DateTime Fecha { get; set; }
}

public sealed class IntentoCobroVm
{
    public long Id { get; set; }
    public string FolioTransaccion { get; set; } = "";
    public int NumeroIntento { get; set; }
    public int CodigoRespuestaHttp { get; set; }
    public string? MensajeErrorBanco { get; set; }
    public DateTime FechaIntento { get; set; }
}

public sealed class PasarelaVm
{
    public long Id { get; set; }
    public string CodigoPasarela { get; set; } = "";
    public string NombreComercial { get; set; } = "";
    public string UrlWebhook { get; set; } = "";
}

public sealed class SplitMultipagoVm
{
    public long Id { get; set; }
    public string FolioOrden { get; set; } = "";
    public string MetodoPago { get; set; } = "";
    public decimal MontoAsignado { get; set; }
    public string ReferenciaComprobante { get; set; } = "";
}

public sealed class PagosIndexVm
{
    public string SeccionActiva { get; set; } = "billeteras";
    public PaginacionVm Paginacion { get; set; } = new();

    public List<BilleteraResumenVm> Billeteras { get; set; } = new();
    public List<RedencionGiftcardVm> RedencionesGiftcards { get; set; } = new();
    public List<EvaluacionAntifraudeVm> EvaluacionesAntifraude { get; set; } = new();
    public List<ReglaAntifraudeVm> ReglasAntifraude { get; set; } = new();
    public List<ReembolsoDisputaVm> ReembolsosDisputas { get; set; } = new();
    public List<IntentoCobroVm> IntentosCobro { get; set; } = new();
    public List<PasarelaVm> Pasarelas { get; set; } = new();
    public List<SplitMultipagoVm> SplitsMultipago { get; set; } = new();

    public List<SelectOptionVm> ClientesSelect { get; set; } = new();
    public List<SelectOptionVm> OrdenesSelect { get; set; } = new();
    public List<SelectOptionVm> ReglasSelect { get; set; } = new();
    public List<SelectOptionVm> TransaccionesSelect { get; set; } = new();
    public List<SelectOptionVm> MetodosPagoSelect { get; set; } = new();
}

public sealed class ProveedorResumenVm
{
    public long Id { get; set; }
    public string CodigoProveedor { get; set; } = "";
    public string NombreComercial { get; set; } = "";
    public string RazonSocial { get; set; } = "";
    public string RfcProveedor { get; set; } = "";
    public string PaisOrigen { get; set; } = "";
    public int DiasCreditoPago { get; set; }
    public decimal CalificacionCalidadSanitaria { get; set; }
    public string? ContactoPrincipal { get; set; }
    public string? EmailContacto { get; set; }
    public int? SlaDiasEntrega { get; set; }
    public decimal? SlaToleranciaMermas { get; set; }
}

public sealed class ProveedorProductoVm
{
    public long Id { get; set; }
    public string Proveedor { get; set; } = "";
    public string SkuCodigo { get; set; } = "";
    public string Producto { get; set; } = "";
    public string CodigoArticuloProveedor { get; set; } = "";
    public decimal CostoNegociadoUnitario { get; set; }
    public int LoteMinimoCompra { get; set; }
}

public sealed class RequisicionResumenVm
{
    public long Id { get; set; }
    public string FolioRequisicion { get; set; } = "";
    public string DepartamentoSolicitante { get; set; } = "";
    public string Prioridad { get; set; } = "";
    public string MotivoSolicitud { get; set; } = "";
    public DateOnly FechaLimiteRequerida { get; set; }
    public string Producto { get; set; } = "";
    public string SkuCodigo { get; set; } = "";
    public int CantidadRequerida { get; set; }
    public int CantidadAprobada { get; set; }
}

public sealed class OrdenCompraResumenVm
{
    public long Id { get; set; }
    public string FolioOrdenCompra { get; set; } = "";
    public string Proveedor { get; set; } = "";
    public string CodigoEstado { get; set; } = "";
    public string NombreEstado { get; set; } = "";
    public DateTime FechaEmision { get; set; }
    public DateOnly FechaEntregaEsperada { get; set; }
    public decimal TotalOrdenCompra { get; set; }
    public int TotalPedido { get; set; }
    public int TotalRecibido { get; set; }
}

public sealed class RecepcionQaResumenVm
{
    public long IdRecepcion { get; set; }
    public long IdRecepcionDetalle { get; set; }
    public string FolioRecepcion { get; set; } = "";
    public string FolioOrdenCompra { get; set; } = "";
    public string NumeroRemisionProveedor { get; set; } = "";
    public DateTime FechaIngresoMuelle { get; set; }
    public string Producto { get; set; } = "";
    public string SkuCodigo { get; set; } = "";
    public int Bultos { get; set; }
    public int UnidadesInspeccionadas { get; set; }
    public decimal? TemperaturaLlegadaCelsius { get; set; }
    public string? CodigoLoteLaboratorio { get; set; }
    public DateOnly? FechaCaducidadImpresa { get; set; }
    public string? DictamenQa { get; set; }
}

public sealed class ComprasIndexVm
{
    public string SeccionActiva { get; set; } = "proveedores";
    public PaginacionVm Paginacion { get; set; } = new();

    public List<ProveedorResumenVm> Proveedores { get; set; } = new();
    public List<ProveedorProductoVm> CatalogoProveedor { get; set; } = new();
    public List<RequisicionResumenVm> Requisiciones { get; set; } = new();
    public List<OrdenCompraResumenVm> OrdenesCompra { get; set; } = new();
    public List<RecepcionQaResumenVm> RecepcionesQa { get; set; } = new();

    public List<SelectOptionVm> ProveedoresSelect { get; set; } = new();
    public List<SelectOptionVm> VariantesSelect { get; set; } = new();
    public List<SelectOptionVm> OrdenesCompraSelect { get; set; } = new();
    public List<SelectOptionVm> RecepcionesDetalleSelect { get; set; } = new();
}

public sealed class DespachoResumenVm
{
    public long IdDespacho { get; set; }
    public long? IdPaqueteBulto { get; set; }
    public string FolioDespacho { get; set; } = "";
    public string FolioOrden { get; set; } = "";
    public string Transportista { get; set; } = "";
    public string ServicioEnvio { get; set; } = "";
    public string? CodigoBulto { get; set; }
    public decimal? PesoBrutoKg { get; set; }
    public string? NumeroGuiaTracking { get; set; }
    public string? PolizaSeguro { get; set; }
    public DateOnly FechaPromesaEntrega { get; set; }
    public string EstadoEnvio { get; set; } = "";
}

public sealed class TrackingEventoVm
{
    public long Id { get; set; }
    public string NumeroGuiaTracking { get; set; } = "";
    public string FolioDespacho { get; set; } = "";
    public string CodigoEstatusPaqueteria { get; set; } = "";
    public string DescripcionEvento { get; set; } = "";
    public string UbicacionCiudadEvento { get; set; } = "";
    public DateTime FechaHoraEvento { get; set; }
}

public sealed class IncidenciaLogisticaVm
{
    public string Categoria { get; set; } = "";
    public string FolioDespacho { get; set; } = "";
    public string Titulo { get; set; } = "";
    public string Detalle { get; set; } = "";
    public decimal? Indemnizacion { get; set; }
    public DateTime Fecha { get; set; }
}

public sealed class TarifaPostalVm
{
    public long Id { get; set; }
    public string Transportista { get; set; } = "";
    public string Servicio { get; set; } = "";
    public string CpOrigenPrefijo { get; set; } = "";
    public string CpDestinoPrefijo { get; set; } = "";
    public decimal PesoLimiteKg { get; set; }
    public decimal CostoBaseEnvio { get; set; }
    public decimal CostoKgAdicional { get; set; }
}

public sealed class PuntoPickupVm
{
    public string CodigoLocker { get; set; } = "";
    public string NombreEstablecimiento { get; set; } = "";
    public string Transportista { get; set; } = "";
    public string DireccionCompleta { get; set; } = "";
    public string HorarioAtencion { get; set; } = "";
}

public sealed class EnviosIndexVm
{
    public string SeccionActiva { get; set; } = "despachos";
    public PaginacionVm Paginacion { get; set; } = new();

    public List<DespachoResumenVm> Despachos { get; set; } = new();
    public List<TrackingEventoVm> EventosTracking { get; set; } = new();
    public List<IncidenciaLogisticaVm> Incidencias { get; set; } = new();
    public List<TarifaPostalVm> Tarifas { get; set; } = new();
    public List<PuntoPickupVm> PuntosPickup { get; set; } = new();

    public List<SelectOptionVm> OrdenesSelect { get; set; } = new();
    public List<SelectOptionVm> TransportistasSelect { get; set; } = new();
    public List<SelectOptionVm> ServiciosSelect { get; set; } = new();
    public List<SelectOptionVm> BultosSelect { get; set; } = new();
    public List<SelectOptionVm> OrdenesDetallesSelect { get; set; } = new();
    public List<SelectOptionVm> LotesSelect { get; set; } = new();
    public List<SelectOptionVm> GuiasSelect { get; set; } = new();
    public List<SelectOptionVm> DespachosSelect { get; set; } = new();
    public List<SelectOptionVm> AlmacenesSelect { get; set; } = new();
    public List<SelectOptionVm> SplitsSelect { get; set; } = new();
    public List<OrdenSplitResumenVm> SplitsOrdenes { get; set; } = new();
}

public sealed class RastreoClienteVm
{
    public long IdOrden { get; set; }
    public string FolioOrden { get; set; } = "";
    public string EstadoOrden { get; set; } = "";
    public string? FolioDespacho { get; set; }
    public string? Transportista { get; set; }
    public string? ServicioEnvio { get; set; }
    public string? NumeroGuiaTracking { get; set; }
    public string? UrlRastreoDirecto { get; set; }
    public DateOnly? FechaPromesaEntrega { get; set; }
    public List<TrackingEventoVm> Eventos { get; set; } = new();
}

public sealed class TicketMensajeVm
{
    public string Emisor { get; set; } = "";
    public string MensajeCuerpo { get; set; } = "";
    public DateTime FechaCreacion { get; set; }
}

public sealed class TicketResumenVm
{
    public long Id { get; set; }
    public string FolioTicket { get; set; } = "";
    public string Cliente { get; set; } = "";
    public string Asunto { get; set; } = "";
    public string CategoriaTicket { get; set; } = "";
    public string Prioridad { get; set; } = "";
    public string EstadoTicket { get; set; } = "";
    public int TotalMensajes { get; set; }
    public string? UltimoMensaje { get; set; }
    public DateTime FechaCreacion { get; set; }
    public List<TicketMensajeVm> Mensajes { get; set; } = new();
}

public sealed class RmaInspeccionVm
{
    public long IdRmaDetalle { get; set; }
    public string FolioRma { get; set; } = "";
    public string FolioOrden { get; set; } = "";
    public string Producto { get; set; } = "";
    public string SkuCodigo { get; set; } = "";
    public int CantidadDevuelta { get; set; }
    public bool? SelloAbierto { get; set; }
    public decimal? PorcentajeUsado { get; set; }
    public string? DestinoSanitario { get; set; }
    public string? DictamenAuditor { get; set; }
}

public sealed class FarmacovigilanciaVm
{
    public long Id { get; set; }
    public string FolioCofeprisRam { get; set; } = "";
    public string Cliente { get; set; } = "";
    public string Producto { get; set; } = "";
    public string NumeroLote { get; set; } = "";
    public string SintomasReaccionAdversa { get; set; } = "";
    public bool RequirioAtencionHospitalaria { get; set; }
    public DateOnly FechaAparicionSintomas { get; set; }
    public bool NotificadoAAutoridadSanitaria { get; set; }
}

public sealed class PostventaIndexVm
{
    public string SeccionActiva { get; set; } = "tickets";
    public PaginacionVm Paginacion { get; set; } = new();

    public List<TicketResumenVm> Tickets { get; set; } = new();
    public List<RmaInspeccionVm> RmaInspecciones { get; set; } = new();
    public List<FarmacovigilanciaVm> ReportesRam { get; set; } = new();

    public List<SelectOptionVm> TicketsSelect { get; set; } = new();
    public List<SelectOptionVm> ClientesSelect { get; set; } = new();
    public List<SelectOptionVm> SolicitudesRmaSelect { get; set; } = new();
    public List<SelectOptionVm> OrdenesDetallesSelect { get; set; } = new();
    public List<SelectOptionVm> RmaDetallesSelect { get; set; } = new();
    public List<SelectOptionVm> ProductosSelect { get; set; } = new();
    public List<SelectOptionVm> LotesSelect { get; set; } = new();
}

public sealed class MiSoporteVm
{
    public List<TicketResumenVm> MisTickets { get; set; } = new();
    public List<FarmacovigilanciaVm> MisReportesRam { get; set; } = new();
    public List<SelectOptionVm> ProductosSelect { get; set; } = new();
    public List<SelectOptionVm> LotesSelect { get; set; } = new();
}

public sealed class IngredienteDetalleVm
{
    public string NombreInci { get; set; } = "";
    public string NombreComun { get; set; } = "";
    public string FuncionPrincipal { get; set; } = "";
    public int IndiceComedogenico { get; set; }
    public bool EsAlergenoFrecuente { get; set; }
}

public sealed class AdvertenciaVm
{
    public string TipoAdvertencia { get; set; } = "";
    public string TextoAdvertencia { get; set; } = "";
    public string MedidaEnCasoIngestion { get; set; } = "";
}

public sealed class TonoVarianteVm
{
    public string CodigoTonoColor { get; set; } = "";
    public string NombreTono { get; set; } = "";
    public string ColorHexadecimal { get; set; } = "#cccccc";
    public string Subtono { get; set; } = "";
    public string Acabado { get; set; } = "";
}

public sealed class MultimediaVm
{
    public string TipoArchivo { get; set; } = "";
    public string UrlRecurso { get; set; } = "";
    public string TextoAlternativo { get; set; } = "";
    public bool EsImagenPrincipal { get; set; }
}

public sealed class HistorialPrecioVm
{
    public string SkuCodigo { get; set; } = "";
    public string Producto { get; set; } = "";
    public decimal PrecioAnterior { get; set; }
    public decimal PrecioNuevo { get; set; }
    public string MotivoCambio { get; set; } = "";
    public DateTime FechaCreacion { get; set; }
}

public sealed class RegistroCofeprisVm
{
    public string Producto { get; set; } = "";
    public string NumeroRegistroSanitario { get; set; } = "";
    public string FolioIngresoTramite { get; set; } = "";
    public DateOnly FechaEmision { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public string EstatusRegulatorio { get; set; } = "";
}

public sealed class KitResumenVm
{
    public long Id { get; set; }
    public string CodigoKit { get; set; } = "";
    public string NombreKit { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public decimal DescuentoPorcentualKit { get; set; }
    public List<string> ItemsTexto { get; set; } = new();
}

public sealed class ProductoRelacionadoVm
{
    public long IdVarianteDestino { get; set; }
    public string NombreProducto { get; set; } = "";
    public string TipoRelacion { get; set; } = "";
    public decimal Precio { get; set; }
}

public sealed class ProductoDetalleVm
{
    public long IdVarianteSku { get; set; }
    public long IdProducto { get; set; }
    public string SkuCodigo { get; set; } = "";
    public string NombreComercial { get; set; } = "";
    public string NombrePresentacion { get; set; } = "";
    public string DescripcionDetallada { get; set; } = "";
    public string ModoEmpleo { get; set; } = "";
    public decimal PrecioBaseMenudeo { get; set; }
    public string Marca { get; set; } = "";
    public string Laboratorio { get; set; } = "";
    public string LicenciaLaboratorio { get; set; } = "";
    public bool LaboratorioGmp { get; set; }
    public string TipoAplicacion { get; set; } = "";
    public string? NumeroRegistroCofepris { get; set; }
    public string? EstatusCofepris { get; set; }
    public DateOnly? VigenciaCofepris { get; set; }
    public List<IngredienteDetalleVm> Ingredientes { get; set; } = new();
    public List<AdvertenciaVm> Advertencias { get; set; } = new();
    public List<TonoVarianteVm> Tonos { get; set; } = new();
    public List<MultimediaVm> Multimedia { get; set; } = new();
    public List<HistorialPrecioVm> HistorialPrecios { get; set; } = new();
    public List<ProductoRelacionadoVm> Relacionados { get; set; } = new();
    public List<KitResumenVm> Kits { get; set; } = new();
}

public sealed class RutinaPasoVm
{
    public long IdPaso { get; set; }
    public int NumeroPaso { get; set; }
    public string NombreFase { get; set; } = "";
    public string? InstruccionesAplicacion { get; set; }
    public int TiempoEsperaSegundos { get; set; }
    public List<string> ProductosPaso { get; set; } = new();
    public List<long> VariantesPasoIds { get; set; } = new();
}

public sealed class RutinaResumenVm
{
    public long Id { get; set; }
    public string NombreRutina { get; set; } = "";
    public string MomentoDia { get; set; } = "";
    public string Cliente { get; set; } = "";
    public bool EsPublica { get; set; }
    public List<RutinaPasoVm> Pasos { get; set; } = new();
}

public sealed class ClinicoIndexVm
{
    public string SeccionActiva { get; set; } = "clinico";
    public PaginacionVm Paginacion { get; set; } = new();

    public List<RegistroCofeprisVm> RegistrosCofepris { get; set; } = new();
    public List<IngredienteDetalleVm> Ingredientes { get; set; } = new();
    public List<TonoVarianteVm> Tonos { get; set; } = new();
    public List<KitResumenVm> Kits { get; set; } = new();
    public List<HistorialPrecioVm> HistorialPrecios { get; set; } = new();
    public List<RutinaResumenVm> Rutinas { get; set; } = new();

    public List<SelectOptionVm> ProductosSelect { get; set; } = new();
    public List<SelectOptionVm> VariantesSelect { get; set; } = new();
    public List<SelectOptionVm> SubtonosSelect { get; set; } = new();
    public List<SelectOptionVm> AcabadosSelect { get; set; } = new();
    public List<SelectOptionVm> KitsSelect { get; set; } = new();
}

public sealed class MisRutinasVm
{
    public List<RutinaResumenVm> MisRutinas { get; set; } = new();
    public List<RutinaResumenVm> RutinasComunidad { get; set; } = new();
    public List<SelectOptionVm> VariantesSelect { get; set; } = new();
    public List<SelectOptionVm> MisPasosSelect { get; set; } = new();
}

public sealed class AlertaCaducidadVm
{
    public long Id { get; set; }
    public string NumeroLote { get; set; } = "";
    public string Producto { get; set; } = "";
    public DateOnly FechaCaducidad { get; set; }
    public int DiasRestantesVidaUtil { get; set; }
    public string NivelUrgencia { get; set; } = "";
    public string AccionComercialSugerida { get; set; } = "";
    public bool Atendida { get; set; }
}

public sealed class LecturaTempHumedadVm
{
    public long Id { get; set; }
    public string Almacen { get; set; } = "";
    public string Zona { get; set; } = "";
    public string CodigoSensorIot { get; set; } = "";
    public decimal Temperatura { get; set; }
    public decimal Humedad { get; set; }
    public bool AlertaFueraDeRango { get; set; }
    public DateTime FechaHoraLectura { get; set; }
}

public sealed class ConteoCiclicoResumenVm
{
    public long Id { get; set; }
    public string FolioAuditoria { get; set; } = "";
    public string Almacen { get; set; } = "";
    public DateOnly FechaConteo { get; set; }
    public string TipoConteo { get; set; } = "";
    public string Lote { get; set; } = "";
    public int StockTeorico { get; set; }
    public int StockFisico { get; set; }
    public int Diferencia { get; set; }
}

public sealed class MermaResumenVm
{
    public long Id { get; set; }
    public string FolioActaDestruccion { get; set; } = "";
    public string NumeroLote { get; set; } = "";
    public string Producto { get; set; } = "";
    public int UnidadesDestruidas { get; set; }
    public string MotivoSanitario { get; set; } = "";
    public string EmpresaManifiesto { get; set; } = "";
    public DateTime FechaCreacion { get; set; }
}

public sealed class TransferenciaResumenVm
{
    public long Id { get; set; }
    public string FolioTransferencia { get; set; } = "";
    public string AlmacenOrigen { get; set; } = "";
    public string AlmacenDestino { get; set; } = "";
    public string NumeroLote { get; set; } = "";
    public int CantidadEnviada { get; set; }
    public string EstadoTransferencia { get; set; } = "";
}

public sealed class ControlSanitarioIndexVm
{
    public string SeccionActiva { get; set; } = "caducidades";
    public PaginacionVm Paginacion { get; set; } = new();

    public List<AlertaCaducidadVm> AlertasCaducidad { get; set; } = new();
    public List<LecturaTempHumedadVm> LecturasTemp { get; set; } = new();
    public List<ConteoCiclicoResumenVm> ConteosCiclicos { get; set; } = new();
    public List<MermaResumenVm> Mermas { get; set; } = new();
    public List<TransferenciaResumenVm> Transferencias { get; set; } = new();

    public List<SelectOptionVm> LotesSelect { get; set; } = new();
    public List<SelectOptionVm> ZonasSelect { get; set; } = new();
    public List<SelectOptionVm> AlmacenesSelect { get; set; } = new();
    public List<SelectOptionVm> InventarioSelect { get; set; } = new();
}

// ============================================================================
// OPCIÓN 7 (19 TABLAS FALTANTES), RECETAS DIGITALES HTML Y SURTIDO PARCIAL
// ============================================================================

public sealed class FacturaCancelacionVm
{
    public long Id { get; set; }
    public string SerieFolioFactura { get; set; } = "";
    public string MotivoCancelacionSat { get; set; } = "";
    public Guid? UuidSustitucion { get; set; }
    public DateTime FechaSolicitudCancelacion { get; set; }
}

public sealed class NotaCreditoVm
{
    public long Id { get; set; }
    public string SerieFolioFactura { get; set; } = "";
    public Guid UuidSatNotaCredito { get; set; }
    public string MotivoDevolucionSat { get; set; } = "";
    public decimal TotalAcreditado { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public sealed class ComplementoPagoVm
{
    public long Id { get; set; }
    public string SerieFolioFactura { get; set; } = "";
    public Guid UuidSatComplemento { get; set; }
    public int NumeroParcialidad { get; set; }
    public decimal SaldoAnterior { get; set; }
    public decimal MontoPagado { get; set; }
    public decimal SaldoInsoluto { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public sealed class HistorialEstadoOrdenVm
{
    public long Id { get; set; }
    public string FolioOrden { get; set; } = "";
    public string EstadoOrden { get; set; } = "";
    public string ComentarioOperativo { get; set; } = "";
    public DateTime FechaRegistro { get; set; }
}

public sealed class ParametroConfigVm
{
    public long Id { get; set; }
    public string ClaveParametro { get; set; } = "";
    public string ValorParametro { get; set; } = "";
    public string TipoDato { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public bool EsModificableEnCaliente { get; set; }
}

public sealed class DispositivoConfianzaVm
{
    public long Id { get; set; }
    public string EmailUsuario { get; set; } = "";
    public string NombreDispositivo { get; set; } = "";
    public string SistemaOperativo { get; set; } = "";
    public string Navegador { get; set; } = "";
    public bool EsConfiable { get; set; }
    public DateTime UltimoAcceso { get; set; }
}

public sealed class RestablecerPasswordVm
{
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "El código de recuperación es obligatorio.")]
    public string Token { get; set; } = "";

    [Required(ErrorMessage = "La nueva contraseña es obligatoria.")]
    [MinLength(8, ErrorMessage = "Mínimo 8 caracteres.")]
    [DataType(DataType.Password)]
    public string NuevaPassword { get; set; } = "";
}

public sealed class CuponExclusionVm
{
    public long Id { get; set; }
    public string CodigoCupon { get; set; } = "";
    public string CategoriaExcluida { get; set; } = "";
    public bool SoloPrimeraCompra { get; set; }
    public bool ExcluyeKitsPromocionales { get; set; }
}

public sealed class CarritoAbandonadoVm
{
    public long IdCarrito { get; set; }
    public string Cliente { get; set; } = "";
    public string EmailCliente { get; set; } = "";
    public int TotalItems { get; set; }
    public decimal MontoEstimado { get; set; }
    public DateTime FechaUltimaActividad { get; set; }
    public bool RecordatorioEnviado { get; set; }
    public bool Recuperado { get; set; }
}

public sealed class SuscripcionEntregaVm
{
    public long Id { get; set; }
    public string FolioSuscripcion { get; set; } = "";
    public int NumeroCicloPeriodo { get; set; }
    public DateOnly FechaProgramadaDespacho { get; set; }
    public string EstadoDespacho { get; set; } = "";
}

public sealed class SuscripcionBitacoraVm
{
    public long Id { get; set; }
    public string FolioSuscripcion { get; set; } = "";
    public string EstadoAnterior { get; set; } = "";
    public string EstadoNuevo { get; set; } = "";
    public string MotivoCambio { get; set; } = "";
    public DateTime FechaCambio { get; set; }
}

public sealed class SuscripcionItemVm
{
    public string FolioSuscripcion { get; set; } = "";
    public string Producto { get; set; } = "";
    public string SkuCodigo { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal PrecioCongelado { get; set; }
}

public sealed class OrdenSplitResumenVm
{
    public long Id { get; set; }
    public string FolioOrden { get; set; } = "";
    public string SubFolioSplit { get; set; } = "";
    public string EstadoSplit { get; set; } = "";
    public string? NotaInstruccion { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public sealed class RecetaProductoItemVm
{
    public long IdProducto { get; set; }
    public string SkuCodigo { get; set; } = "";
    public string NombreComercial { get; set; } = "";
    public string Presentacion { get; set; } = "";
    public int Cantidad { get; set; }
    public string ModoEmpleo { get; set; } = "";
    public string PrincipiosActivos { get; set; } = "";
}

public sealed class RecetaOrdenResumenVm
{
    public long IdOrden { get; set; }
    public string FolioOrden { get; set; } = "";
    public DateTime FechaOrden { get; set; }
    public string PacienteNombre { get; set; } = "";
    public string EstadoOrden { get; set; } = "";
    public string? TipoPiel { get; set; }
    public string? IndicacionesMedicas { get; set; }
    public string EstadoSurtido { get; set; } = "COMPLETO";
    public List<RecetaProductoItemVm> ProductosRx { get; set; } = new();
}

public sealed class RecetasIndexVm
{
    public List<RecetaOrdenResumenVm> Recetas { get; set; } = new();
    public PaginacionVm Paginacion { get; set; } = new();
}

public sealed class RecetaImpresionVm
{
    public long IdOrden { get; set; }
    public string FolioOrden { get; set; } = "";
    public DateTime FechaEmision { get; set; }
    public string PacienteNombre { get; set; } = "";
    public string? RfcPaciente { get; set; }
    public string TipoPiel { get; set; } = "No declarado";
    public string SensibilidadSolar { get; set; } = "MODERADA";
    public string NivelOleosidad { get; set; } = "EQUILIBRADA";
    public string EstadoOrden { get; set; } = "";
    public string EstadoSurtido { get; set; } = "";
    public string? IndicacionesMedicas { get; set; }
    public bool EmpaqueEcologico { get; set; }
    public string CodigoVerificacion { get; set; } = "";
    public List<RecetaProductoItemVm> ProductosRx { get; set; } = new();
    public List<OrdenSplitResumenVm> SplitsDespacho { get; set; } = new();
}
