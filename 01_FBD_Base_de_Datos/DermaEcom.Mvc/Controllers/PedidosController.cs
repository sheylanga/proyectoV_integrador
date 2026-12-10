using System.Text.Json;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Helpers;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Models.ViewModels;
using DermaEcom.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Controllers;

[Authorize]
public sealed class PedidosController : Controller
{
    private const string CartSessionKey = "DermaCart";
    private readonly DermaEcomDbContext _db;
    private readonly AuditService _audit;

    public PedidosController(DermaEcomDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    // Vista administrativa (ADMIN y FACTURACION) con paginación real en servidor (Skip/Take)
    [HttpGet]
    [Authorize(Roles = "ADMIN,FACTURACION")]
    public async Task<IActionResult> Index(int pagina = 1, int tamanio = 10)
    {
        tamanio = tamanio is 10 or 15 or 25 or 50 ? tamanio : 10;
        int totalRegistros = await _db.Ordenes.Where(o => o.Activo).CountAsync();
        int totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanio));
        pagina = Math.Clamp(pagina, 1, totalPaginas);

        var ordenes = await (
            from o in _db.Ordenes
            join c in _db.Clientes on o.IdCliente equals c.Id
            join eo in _db.EstadosOrden on o.IdEstadoOrden equals eo.Id
            join f in _db.FacturasCfdi.Where(x => x.Activo) on o.Id equals f.IdOrden into fJoin
            from f in fJoin.DefaultIfEmpty()
            join df in _db.DatosFiscalesCliente on f.IdDatoFiscal equals df.Id into dfJoin
            from df in dfJoin.DefaultIfEmpty()
            where o.Activo
            orderby o.Id descending
            select new PedidoResumenVm
            {
                IdOrden = o.Id,
                FolioOrden = o.FolioOrden,
                NombreCliente = c.Nombres + " " + c.PrimerApellido,
                FechaOrden = o.FechaOrden,
                SubtotalBruto = o.SubtotalBruto,
                TotalImpuestosIva = o.TotalImpuestosIva,
                CostoEnvio = o.CostoEnvio,
                TotalNeto = o.TotalNeto,
                CodigoEstado = eo.CodigoEstado,
                NombreEstado = eo.NombreEstado,
                UuidSatFiscal = f != null ? f.UuidSatFiscal : null,
                SerieFactura = f != null ? f.SerieFactura : null,
                FolioFactura = f != null ? f.FolioFactura : null,
                EstadoCfdi = f != null ? f.EstadoCfdi : null,
                FechaTimbrado = f != null ? f.FechaTimbrado : null,
                RfcReceptor = df != null ? df.RfcEmisor : null,
                RazonSocialReceptor = df != null ? df.RazonSocial : null,
                IdFactura = f != null ? (long?)f.Id : null
            }
        ).Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

        var vm = new OrdenesAdminIndexVm
        {
            Ordenes = ordenes,
            Paginacion = new PaginacionVm
            {
                PaginaActual = pagina,
                TamanioPagina = tamanio,
                TotalRegistros = totalRegistros,
                ActionName = nameof(Index),
                ParamPagina = "pagina",
                ParamTamanio = "tamanio"
            },
            RegimenesSat = await _db.RegimenesSat.Where(r => r.Activo).OrderBy(r => r.ClaveRegimenSat)
                .Select(r => new SelectOptionVm { Id = r.Id, Texto = $"{r.ClaveRegimenSat} — {r.Descripcion}" }).ToListAsync(),
            UsosCfdi = await _db.UsosCfdi.Where(u => u.Activo).OrderBy(u => u.ClaveUsoCfdi)
                .Select(u => new SelectOptionVm { Id = u.Id, Texto = $"{u.ClaveUsoCfdi} — {u.Descripcion}" }).ToListAsync(),
            MotivosCancelacion = await _db.MotivosCancelacionOrden.Where(m => m.Activo).OrderBy(m => m.Id)
                .Select(m => new SelectOptionVm { Id = m.Id, Texto = $"{m.CodigoMotivo} — {m.DescripcionMotivo}" }).ToListAsync(),
            FacturasSelect = await _db.FacturasCfdi.Where(f => f.Activo).OrderByDescending(f => f.Id)
                .Select(f => new SelectOptionVm { Id = f.Id, Texto = $"{f.SerieFactura}-{f.FolioFactura} (${f.MontoTotalFacturado:N2}) [{f.EstadoCfdi}]" }).Take(50).ToListAsync(),
            TransaccionesSelect = await _db.Transacciones.Where(t => t.Activo).OrderByDescending(t => t.Id)
                .Select(t => new SelectOptionVm { Id = t.Id, Texto = $"{t.FolioTransaccion} (${t.MontoTransaccion:N2})" }).Take(50).ToListAsync(),
            CancelacionesCfdi = await (
                from c in _db.CancelacionesCfdi
                join f in _db.FacturasCfdi on c.IdFactura equals f.Id
                where c.Activo
                orderby c.Id descending
                select new FacturaCancelacionVm
                {
                    Id = c.Id,
                    SerieFolioFactura = f.SerieFactura + "-" + f.FolioFactura,
                    MotivoCancelacionSat = c.MotivoCancelacionSat,
                    UuidSustitucion = c.UuidSustitucion,
                    FechaSolicitudCancelacion = c.FechaSolicitudCancelacion
                }
            ).Take(20).ToListAsync(),
            NotasCredito = await (
                from n in _db.NotasCredito
                join f in _db.FacturasCfdi on n.IdFactura equals f.Id
                where n.Activo
                orderby n.Id descending
                select new NotaCreditoVm
                {
                    Id = n.Id,
                    SerieFolioFactura = f.SerieFactura + "-" + f.FolioFactura,
                    UuidSatNotaCredito = n.UuidSatNotaCredito,
                    MotivoDevolucionSat = n.MotivoDevolucionSat,
                    TotalAcreditado = n.TotalAcreditado,
                    FechaCreacion = n.FechaCreacion
                }
            ).Take(20).ToListAsync(),
            ComplementosPago = await (
                from cp in _db.ComplementosPago
                join f in _db.FacturasCfdi on cp.IdFactura equals f.Id
                where cp.Activo
                orderby cp.Id descending
                select new ComplementoPagoVm
                {
                    Id = cp.Id,
                    SerieFolioFactura = f.SerieFactura + "-" + f.FolioFactura,
                    UuidSatComplemento = cp.UuidSatComplemento,
                    NumeroParcialidad = cp.NumeroParcialidad,
                    SaldoAnterior = cp.SaldoAnterior,
                    MontoPagado = cp.MontoPagado,
                    SaldoInsoluto = cp.SaldoInsoluto,
                    FechaCreacion = cp.FechaCreacion
                }
            ).Take(20).ToListAsync(),
            HistorialEstadosReciente = await (
                from h in _db.OrdenesHistorialEstados
                join o in _db.Ordenes on h.IdOrden equals o.Id
                join eo in _db.EstadosOrden on h.IdEstadoOrden equals eo.Id
                where h.Activo
                orderby h.Id descending
                select new HistorialEstadoOrdenVm
                {
                    Id = h.Id,
                    FolioOrden = o.FolioOrden,
                    EstadoOrden = eo.NombreEstado,
                    ComentarioOperativo = h.ComentarioOperativo,
                    FechaRegistro = h.FechaRegistro
                }
            ).Take(20).ToListAsync()
        };

        return View(vm);
    }

    // Vista exclusiva de CLIENTE: únicamente sus pedidos y sus facturas CFDI
    [HttpGet]
    [Authorize(Roles = "CLIENTE")]
    public async Task<IActionResult> MisPedidos()
    {
        long? cid = User.GetClienteId();
        var pedidos = new List<PedidoResumenVm>();

        if (cid.HasValue)
        {
            pedidos = await (
                from o in _db.Ordenes
                join eo in _db.EstadosOrden on o.IdEstadoOrden equals eo.Id
                join f in _db.FacturasCfdi.Where(x => x.Activo) on o.Id equals f.IdOrden into fJoin
                from f in fJoin.DefaultIfEmpty()
                join df in _db.DatosFiscalesCliente on f.IdDatoFiscal equals df.Id into dfJoin
                from df in dfJoin.DefaultIfEmpty()
                where o.Activo && o.IdCliente == cid.Value
                orderby o.Id descending
                select new PedidoResumenVm
                {
                    IdOrden = o.Id,
                    FolioOrden = o.FolioOrden,
                    NombreCliente = User.Identity!.Name ?? "",
                    FechaOrden = o.FechaOrden,
                    SubtotalBruto = o.SubtotalBruto,
                    TotalImpuestosIva = o.TotalImpuestosIva,
                    CostoEnvio = o.CostoEnvio,
                    TotalNeto = o.TotalNeto,
                    CodigoEstado = eo.CodigoEstado,
                    NombreEstado = eo.NombreEstado,
                    UuidSatFiscal = f != null ? f.UuidSatFiscal : null,
                    SerieFactura = f != null ? f.SerieFactura : null,
                    FolioFactura = f != null ? f.FolioFactura : null,
                    EstadoCfdi = f != null ? f.EstadoCfdi : null,
                    FechaTimbrado = f != null ? f.FechaTimbrado : null,
                    RfcReceptor = df != null ? df.RfcEmisor : null,
                    RazonSocialReceptor = df != null ? df.RazonSocial : null,
                    SelloDigitalCfdi = f != null ? f.SelloDigitalCfdi : null,
                    CadenaOriginalTimbre = f != null ? f.CadenaOriginalTimbre : null
                }
            ).Take(35).ToListAsync();
        }

        var vm = new MisPedidosIndexVm
        {
            Pedidos = pedidos,
            RegimenesSat = await _db.RegimenesSat.Where(r => r.Activo).OrderBy(r => r.ClaveRegimenSat)
                .Select(r => new SelectOptionVm { Id = r.Id, Texto = $"{r.ClaveRegimenSat} — {r.Descripcion}" }).ToListAsync(),
            UsosCfdi = await _db.UsosCfdi.Where(u => u.Activo).OrderBy(u => u.ClaveUsoCfdi)
                .Select(u => new SelectOptionVm { Id = u.Id, Texto = $"{u.ClaveUsoCfdi} — {u.Descripcion}" }).ToListAsync()
        };

        return View(vm);
    }

    [HttpPost]
    [Authorize(Roles = "CLIENTE,ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarPedido(CheckoutVm checkout)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null)
        {
            TempData["MensajeErr"] = "Para confirmar un pedido inicia sesión con cuenta de cliente.";
            return RedirectToAction("Index", "Catalogo");
        }

        string? rawCart = HttpContext.Session.GetString(CartSessionKey);
        var cart = string.IsNullOrWhiteSpace(rawCart)
            ? new List<CartItemVm>()
            : (JsonSerializer.Deserialize<List<CartItemVm>>(rawCart) ?? new List<CartItemVm>());

        if (cart.Count == 0)
        {
            TempData["MensajeErr"] = "Tu carrito está vacío.";
            return RedirectToAction("Index", "Catalogo");
        }

        if (!checkout.AceptaTerminosCheckout)
        {
            TempData["MensajeErr"] = "Debes aceptar los Términos y Condiciones, Aviso de Privacidad y Política RMA para confirmar tu pedido.";
            return RedirectToAction("Index", "Catalogo");
        }

        var cartSkuCheck = cart.Select(c => c.IdVarianteSku).Distinct().ToList();
        bool hayProductosRx = await (
            from vs in _db.VariantesSku
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            where cartSkuCheck.Contains(vs.Id) && pm.RequierePrescripcionMedica
            select vs.Id
        ).AnyAsync();

        if (hayProductosRx && string.IsNullOrWhiteSpace(checkout.FolioRecetaMedica))
        {
            TempData["MensajeErr"] = "Tu carrito incluye productos controlados (Rx). Captura el folio de receta médica para continuar.";
            return RedirectToAction("Index", "Catalogo");
        }

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            DateTime now = DateTime.Now;
            long? dirId = checkout.IdDireccionEnvio;

            if (!string.IsNullOrWhiteSpace(checkout.NuevaCalle) && !string.IsNullOrWhiteSpace(checkout.NuevaCodigoPostal))
            {
                var nuevaDir = new Direcciones
                {
                    IdCliente = cid.Value,
                    AliasDireccion = "Envío Checkout",
                    Calle = checkout.NuevaCalle.Trim(),
                    NumeroExterior = string.IsNullOrWhiteSpace(checkout.NuevaNumeroExterior) ? "S/N" : checkout.NuevaNumeroExterior.Trim(),
                    Colonia = string.IsNullOrWhiteSpace(checkout.NuevaColonia) ? "Centro" : checkout.NuevaColonia.Trim(),
                    CodigoPostal = checkout.NuevaCodigoPostal.Trim(),
                    MunicipioAlcaldia = string.IsNullOrWhiteSpace(checkout.NuevaMunicipio) ? "Ciudad" : checkout.NuevaMunicipio.Trim(),
                    Estado = string.IsNullOrWhiteSpace(checkout.NuevaEstado) ? "México" : checkout.NuevaEstado.Trim(),
                    Pais = "México",
                    EsPredeterminadaEnvio = false,
                    EsPredeterminadaFacturacion = false,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                };
                _db.Direcciones.Add(nuevaDir);
                await _db.SaveChangesAsync();
                dirId = nuevaDir.Id;
            }

            if (dirId is null || dirId <= 0)
            {
                dirId = await _db.Direcciones
                    .Where(d => d.IdCliente == cid.Value && d.Activo)
                    .OrderByDescending(d => d.EsPredeterminadaEnvio)
                    .Select(d => (long?)d.Id)
                    .FirstOrDefaultAsync();
            }

            if (dirId is null)
            {
                var nuevaDir = new Direcciones
                {
                    IdCliente = cid.Value,
                    AliasDireccion = "Principal",
                    Calle = "Av. Tecnológico",
                    NumeroExterior = "100",
                    Colonia = "Centro",
                    CodigoPostal = "25700",
                    MunicipioAlcaldia = "Monclova",
                    Estado = "Coahuila",
                    Pais = "México",
                    EsPredeterminadaEnvio = true,
                    EsPredeterminadaFacturacion = true,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                };
                _db.Direcciones.Add(nuevaDir);
                await _db.SaveChangesAsync();
                dirId = nuevaDir.Id;
            }

            var skuIds = cart.Select(c => c.IdVarianteSku).Distinct().ToList();
            var skusDb = await _db.VariantesSku
                .Where(v => skuIds.Contains(v.Id) && v.Activo)
                .ToDictionaryAsync(v => v.Id);

            var flashActivas = await _db.VentasFlashHorarias
                .Where(f => f.Activo && skuIds.Contains(f.IdVarianteSku) && f.FechaHoraInicio <= now && f.FechaHoraFin >= now && f.StockVendidoFlash < f.StockDestinadoFlash)
                .ToListAsync();
            var flashPorSku = flashActivas
                .GroupBy(f => f.IdVarianteSku)
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.PrecioOfertaFlash).First());

            decimal subtotal = 0m;
            var detalles = new List<OrdenesDetalles>();
            int partida = 1;

            foreach (var item in cart)
            {
                if (!skusDb.TryGetValue(item.IdVarianteSku, out var sku))
                    throw new InvalidOperationException($"Variante SKU {item.IdVarianteSku} no disponible.");

                decimal precioUnit = sku.PrecioBaseMenudeo;
                decimal descUnit = 0m;
                if (flashPorSku.TryGetValue(sku.Id, out var flash))
                {
                    precioUnit = flash.PrecioOfertaFlash;
                    descUnit = Math.Max(0m, sku.PrecioBaseMenudeo - flash.PrecioOfertaFlash);
                    flash.StockVendidoFlash += item.Cantidad;
                    flash.FechaModificacion = now;
                    flash.ModificadoPor = uid.Value;
                }

                decimal subLinea = Math.Round(precioUnit * item.Cantidad, 2);
                decimal ivaLinea = Math.Round(subLinea * 0.16m, 2);
                subtotal += subLinea;

                detalles.Add(new OrdenesDetalles
                {
                    IdVarianteSku = sku.Id,
                    NumeroPartida = partida++,
                    CantidadComprada = item.Cantidad,
                    PrecioUnitarioVenta = precioUnit,
                    CostoUnitarioHistorico = sku.CostoEstandarCompra,
                    MontoDescuentoAplicado = Math.Round(descUnit * item.Cantidad, 2),
                    SubtotalLinea = subLinea,
                    TasaIvaPorcentual = 16.00m,
                    MontoIvaLinea = ivaLinea,
                    TotalLinea = subLinea + ivaLinea,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }

            decimal totalDescuentos = 0m;
            var notasPromo = new List<string>();

            // Cupón de descuento (promos.cupones + promos.redenciones_cupones)
            Cupones? cuponAplicado = null;
            decimal montoCupon = 0m;
            if (!string.IsNullOrWhiteSpace(checkout.CodigoCupon))
            {
                string codCupon = checkout.CodigoCupon.Trim().ToUpperInvariant();
                var cuponInfo = await (
                    from c in _db.Cupones
                    join td in _db.TiposDescuento on c.IdTipoDescuento equals td.Id
                    where c.Activo && c.CodigoCupon == codCupon
                    select new { Cupon = c, td.CodigoDescuento }
                ).FirstOrDefaultAsync();

                if (cuponInfo is null || cuponInfo.Cupon.FechaExpiracion < now || cuponInfo.Cupon.UsosActuales >= cuponInfo.Cupon.LimiteUsosTotales)
                    throw new InvalidOperationException($"El cupón '{codCupon}' no existe, expiró o alcanzó su límite de usos.");
                if (subtotal < cuponInfo.Cupon.MontoMinimoCompra)
                    throw new InvalidOperationException($"El cupón '{codCupon}' requiere compra mínima de ${cuponInfo.Cupon.MontoMinimoCompra:N2}.");

                // Validar reglas de elegibilidad (promos.reglas_elegibilidad_cupon + cupones_categorias_excluidas)
                var regla = await _db.ReglasElegibilidadCupon
                    .FirstOrDefaultAsync(r => r.Activo && r.IdCupon == cuponInfo.Cupon.Id);
                if (regla is not null)
                {
                    if (regla.SoloPrimeraCompra && await _db.Ordenes.AnyAsync(o => o.Activo && o.IdCliente == cid.Value))
                        throw new InvalidOperationException($"El cupón '{codCupon}' es exclusivo para primera compra.");

                    if (regla.ExcluyeKitsPromocionales)
                    {
                        bool hayKits = await _db.KitsItems.AnyAsync(ki => ki.Activo && skuIds.Contains(ki.IdVarianteSku));
                        if (hayKits)
                            throw new InvalidOperationException($"El cupón '{codCupon}' excluye artículos pertenecientes a kits promocionales.");
                    }
                }

                var catsExcluidas = await _db.CuponesCategoriasExcluidas
                    .Where(ce => ce.Activo && ce.IdCupon == cuponInfo.Cupon.Id)
                    .Select(ce => ce.IdCategoria)
                    .ToListAsync();
                if (catsExcluidas.Count > 0)
                {
                    bool tieneExcluida = await (
                        from vs in _db.VariantesSku
                        join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                        join sub in _db.Subcategorias on pm.IdSubcategoria equals sub.Id
                        where skuIds.Contains(vs.Id) && catsExcluidas.Contains(sub.IdCategoria)
                        select vs.Id
                    ).AnyAsync();
                    if (tieneExcluida)
                        throw new InvalidOperationException($"El cupón '{codCupon}' no aplica para una de las categorías en tu carrito.");
                }

                cuponAplicado = cuponInfo.Cupon;
                bool esPorcentaje = cuponInfo.CodigoDescuento.Contains("PORC", StringComparison.OrdinalIgnoreCase)
                                    || cuponInfo.CodigoDescuento.Contains('%');
                montoCupon = esPorcentaje
                    ? Math.Round(subtotal * (cuponAplicado.ValorDescuento / 100m), 2)
                    : Math.Min(subtotal, cuponAplicado.ValorDescuento);

                totalDescuentos += montoCupon;
                cuponAplicado.UsosActuales += 1;
                cuponAplicado.FechaModificacion = now;
                cuponAplicado.ModificadoPor = uid.Value;
                notasPromo.Add($"Cupón {codCupon} (-${montoCupon:N2})");
            }

            // Tarjeta de regalo (pagos.tarjetas_regalo_giftcards)
            TarjetasRegaloGiftcards? giftcardAplicada = null;
            decimal montoGiftcard = 0m;
            if (!string.IsNullOrWhiteSpace(checkout.CodigoGiftcard))
            {
                string codGc = checkout.CodigoGiftcard.Trim().ToUpperInvariant();
                var hoy = DateOnly.FromDateTime(DateTime.Today);
                giftcardAplicada = await _db.TarjetasRegaloGiftcards
                    .FirstOrDefaultAsync(g => g.Activo && g.CodigoGiftcardHash == codGc && g.SaldoActual > 0 && g.FechaVencimiento >= hoy);

                if (giftcardAplicada is null)
                    throw new InvalidOperationException($"La tarjeta de regalo '{codGc}' no es válida, está vencida o no tiene saldo.");
            }

            decimal baseGravable = Math.Max(0m, subtotal - totalDescuentos);
            decimal ivaTotal = Math.Round(baseGravable * 0.16m, 2);
            decimal envio = subtotal >= 1200m ? 0m : 120m;
            decimal totalAntesGc = baseGravable + ivaTotal + envio;

            if (giftcardAplicada is not null)
            {
                montoGiftcard = Math.Min(totalAntesGc, giftcardAplicada.SaldoActual);
                giftcardAplicada.SaldoActual -= montoGiftcard;
                giftcardAplicada.FechaModificacion = now;
                giftcardAplicada.ModificadoPor = uid.Value;
                totalDescuentos += montoGiftcard;
                notasPromo.Add($"Giftcard (-${montoGiftcard:N2})");
            }

            decimal totalNeto = Math.Max(0m, totalAntesGc - montoGiftcard);
            string folioOrden = $"ORD-{now:yyyyMMdd}-{Random.Shared.Next(10000, 99999)}";

            var orden = new Ordenes
            {
                FolioOrden = folioOrden,
                IdCliente = cid.Value,
                IdEstadoOrden = 2, // PAGADA
                IdDireccionEnvio = dirId.Value,
                IdDireccionFacturacion = dirId.Value,
                FechaOrden = now,
                SubtotalBruto = subtotal,
                TotalDescuentos = totalDescuentos,
                TotalImpuestosIva = ivaTotal,
                CostoEnvio = envio,
                TotalNeto = totalNeto,
                Moneda = "MXN",
                RequiereFactura = checkout.RequiereFactura,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.Ordenes.Add(orden);
            await _db.SaveChangesAsync();

            foreach (var d in detalles)
            {
                d.IdOrden = orden.Id;
                _db.OrdenesDetalles.Add(d);
            }

            if (cuponAplicado is not null)
            {
                _db.RedencionesCupones.Add(new RedencionesCupones
                {
                    IdCupon = cuponAplicado.Id,
                    IdCliente = cid.Value,
                    IdOrden = orden.Id,
                    MontoAhorrado = montoCupon,
                    FechaAplicacion = now,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });

                _db.OrdenesDescuentos.Add(new OrdenesDescuentos
                {
                    IdOrden = orden.Id,
                    IdTipoDescuento = cuponAplicado.IdTipoDescuento,
                    CodigoPromocionAplicado = cuponAplicado.CodigoCupon,
                    MontoDescontado = montoCupon,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }

            // Registrar impuestos e historial de estado y notas de la orden
            _db.OrdenesImpuestos.Add(new OrdenesImpuestos
            {
                IdOrden = orden.Id,
                TipoImpuesto = "002_IVA",
                TasaOCuota = 0.1600m,
                BaseGravable = baseGravable,
                ImporteImpuesto = ivaTotal,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            string comentarioConfirmacion = "Pedido confirmado y pago aprobado desde Checkout MVC";
            if (hayProductosRx)
            {
                string destRx = string.Equals(checkout.DestinatarioProductoControlado, "TERCERO", StringComparison.OrdinalIgnoreCase)
                    ? "Tercero"
                    : "Titular";
                comentarioConfirmacion += $" | Venta Rx ({destRx}): Receta {checkout.FolioRecetaMedica?.Trim()}";
            }

            _db.OrdenesHistorialEstados.Add(new OrdenesHistorialEstados
            {
                IdOrden = orden.Id,
                IdEstadoOrden = 2,
                ComentarioOperativo = comentarioConfirmacion,
                FechaRegistro = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            if (checkout.AceptaOfertasCheckout)
            {
                var prefCliente = await _db.PreferenciasComunicacion
                    .FirstOrDefaultAsync(p => p.Activo && p.IdCliente == cid.Value);
                if (prefCliente is not null)
                {
                    prefCliente.NotificacionesOfertas = true;
                    prefCliente.FechaModificacion = now;
                    prefCliente.ModificadoPor = uid.Value;
                }
            }

            if (checkout.EsParaRegalo
                || checkout.EmpaqueEspecialEcologico
                || !string.IsNullOrWhiteSpace(checkout.MensajeTarjetaRegalo)
                || !string.IsNullOrWhiteSpace(checkout.InstruccionesEntregaRepartidor))
            {
                _db.OrdenesNotasInstrucciones.Add(new OrdenesNotasInstrucciones
                {
                    IdOrden = orden.Id,
                    EsParaRegalo = checkout.EsParaRegalo,
                    MensajeTarjetaRegalo = string.IsNullOrWhiteSpace(checkout.MensajeTarjetaRegalo) ? null : checkout.MensajeTarjetaRegalo.Trim(),
                    InstruccionesEntregaRepartidor = string.IsNullOrWhiteSpace(checkout.InstruccionesEntregaRepartidor) ? null : checkout.InstruccionesEntregaRepartidor.Trim(),
                    EmpaqueEspecialEcologico = checkout.EmpaqueEspecialEcologico,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }

            // Afiliado / Influencer (ventas.afiliados_influencers + ventas.comisiones_afiliados)
            if (!string.IsNullOrWhiteSpace(checkout.CodigoAfiliado))
            {
                string codAf = checkout.CodigoAfiliado.Trim().ToUpperInvariant();
                var afiliado = await _db.AfiliadosInfluencers.FirstOrDefaultAsync(a => a.Activo && a.CodigoAfiliado == codAf);
                if (afiliado is not null)
                {
                    decimal comision = Math.Round(baseGravable * (afiliado.PorcentajeComision / 100m), 2);
                    _db.ComisionesAfiliados.Add(new ComisionesAfiliados
                    {
                        IdAfiliado = afiliado.Id,
                        IdOrden = orden.Id,
                        MontoBaseCalculo = baseGravable,
                        MontoComision = comision,
                        EstadoPago = "PENDIENTE",
                        Activo = true,
                        FechaCreacion = now,
                        CreadoPor = uid.Value
                    });
                    notasPromo.Add($"Afiliado {codAf}");
                }
            }

            // Regalo por compra GWP (ventas.regalos_por_compra_gwp)
            var gwp = await _db.RegalosPorCompraGwp
                .Where(g => g.Activo && g.FechaInicio <= now && g.FechaFin >= now && g.MontoMinimoRequerido <= subtotal && g.RegalosEntregados < g.StockMaximoRegalos)
                .OrderByDescending(g => g.MontoMinimoRequerido)
                .FirstOrDefaultAsync();
            if (gwp is not null)
            {
                gwp.RegalosEntregados += 1;
                gwp.FechaModificacion = now;
                gwp.ModificadoPor = uid.Value;
                notasPromo.Add($"Regalo GWP: {gwp.NombrePromocion}");
            }

            // Liberar reservas temporales de stock y cerrar carrito activo
            var carritosActivos = await _db.Carritos
                .Where(c => c.Activo && c.IdCliente == cid.Value && !c.ConvertidoAOrden)
                .ToListAsync();
            foreach (var cDb in carritosActivos)
            {
                cDb.ConvertidoAOrden = true;
                cDb.FechaModificacion = now;
                cDb.ModificadoPor = uid.Value;
            }
            var carritoIds = carritosActivos.Select(c => c.Id).ToList();
            if (carritoIds.Count > 0)
            {
                var seguimientos = await _db.CarritosAbandonadosSeguimiento
                    .Where(s => s.Activo && carritoIds.Contains(s.IdCarrito) && !s.Recuperado)
                    .ToListAsync();
                foreach (var s in seguimientos)
                {
                    s.Recuperado = true;
                    s.FechaModificacion = now;
                    s.ModificadoPor = uid.Value;
                }
            }
            var reservasActivas = await (
                from r in _db.ReservasTemporalesStock
                join c in _db.Carritos on r.IdCarrito equals c.Id
                where c.IdCliente == cid.Value && r.Activo && !r.Liberada
                select r
            ).ToListAsync();
            foreach (var r in reservasActivas)
            {
                r.Liberada = true;
                r.FechaModificacion = now;
                r.ModificadoPor = uid.Value;
            }

            string tokExterno = string.IsNullOrWhiteSpace(checkout.TokenPasarela)
                ? $"tok_stripe_{Guid.NewGuid():N}"[..24]
                : checkout.TokenPasarela.Trim();

            long metodoPagoId = checkout.IdMetodoPago > 0 ? checkout.IdMetodoPago : 1;
            var txEntity = new Transacciones
            {
                FolioTransaccion = $"TX-{now:yyyyMMdd}-{Random.Shared.Next(10000, 99999)}",
                IdOrden = orden.Id,
                IdProveedorPasarela = 1,
                IdMetodoPago = metodoPagoId,
                IdTransaccionExternaPasarela = tokExterno,
                MontoTransaccion = totalNeto,
                Moneda = "MXN",
                EstadoPago = "APROBADA",
                CodigoAutorizacionBancaria = $"AUTH{Random.Shared.Next(100000, 999999)}",
                FechaPagoEfectuado = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.Transacciones.Add(txEntity);
            await _db.SaveChangesAsync();

            if (giftcardAplicada is not null && montoGiftcard > 0)
            {
                _db.RedencionesGiftcards.Add(new RedencionesGiftcards
                {
                    IdGiftcard = giftcardAplicada.Id,
                    IdOrden = orden.Id,
                    MontoRedimido = montoGiftcard,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }

            _db.SplitMultipagos.Add(new SplitMultipagos
            {
                IdOrden = orden.Id,
                IdMetodoPago = metodoPagoId,
                MontoAsignado = totalNeto,
                ReferenciaComprobante = txEntity.FolioTransaccion,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            _db.IntentosCobro.Add(new IntentosCobro
            {
                IdTransaccion = txEntity.Id,
                NumeroIntento = 1,
                CodigoRespuestaHttp = 200,
                PayloadSolicitudSanitizado = $"{{\"orden\":\"{folioOrden}\",\"monto\":{totalNeto:0.00}}}",
                PayloadRespuestaPasarela = $"{{\"estado\":\"APROBADA\",\"auth\":\"{txEntity.CodigoAutorizacionBancaria}\"}}",
                FechaIntento = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            _db.EvaluacionesAntifraude.Add(new EvaluacionesAntifraude
            {
                IdOrden = orden.Id,
                ScoreRiesgoTotal = totalNeto > 5000m ? 25 : 10,
                NivelRiesgo = "BAJO",
                IpOrigen = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1",
                DistanciaGeograficaKm = 0,
                DispositivoSospechoso = false,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            HttpContext.Session.Remove(CartSessionKey);
            string extraPromo = notasPromo.Count > 0 ? $" [{string.Join(" · ", notasPromo)}]" : "";
            await _audit.RegistrarEventoSeguridadAsync(1, uid.Value, HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1", Request.Headers.UserAgent.ToString(), "VENTAS_MVC", $"Orden {folioOrden} confirmada y pagada ({totalNeto:C}){extraPromo}.");
            TempData["MensajeOk"] = $"Orden {folioOrden} pagada exitosamente (Total: ${totalNeto:N2}){extraPromo}. Tiempo estimado de entrega: 2 a 7 días hábiles.";

            return User.IsInRole("CLIENTE")
                ? RedirectToAction(nameof(MisPedidos))
                : RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error al procesar el pedido: {ex.Message}";
            return RedirectToAction("Index", "Catalogo");
        }
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,FACTURACION,CLIENTE")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TimbrarCfdi(TimbrarCfdiVm form, string? origen = null)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null) return Unauthorized();

        string redirectAction = origen == "MisPedidos" || User.IsInRole("CLIENTE")
            ? nameof(MisPedidos)
            : nameof(Index);

        if (!ModelState.IsValid)
        {
            TempData["MensajeErr"] = "Completa todos los datos fiscales requeridos para timbrar el CFDI.";
            return RedirectToAction(redirectAction);
        }

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var orden = await _db.Ordenes.FirstOrDefaultAsync(o => o.Id == form.IdOrden && o.Activo);
            if (orden is null)
            {
                TempData["MensajeErr"] = "Orden no encontrada.";
                return RedirectToAction(redirectAction);
            }

            if (User.IsInRole("CLIENTE") && (!cid.HasValue || orden.IdCliente != cid.Value))
            {
                TempData["MensajeErr"] = "Solo puedes facturar tus propios pedidos.";
                return RedirectToAction(redirectAction);
            }

            bool yaFacturada = await _db.FacturasCfdi.AnyAsync(f => f.IdOrden == orden.Id && f.Activo);
            if (yaFacturada)
            {
                TempData["MensajeErr"] = "Este pedido ya cuenta con una factura CFDI timbrada.";
                return RedirectToAction(redirectAction);
            }

            DateTime now = DateTime.Now;
            var datoFiscal = new DatosFiscalesCliente
            {
                IdCliente = orden.IdCliente,
                RfcEmisor = form.Rfc.Trim().ToUpperInvariant(),
                RazonSocial = form.RazonSocial.Trim(),
                CodigoPostalFiscal = form.CodigoPostal.Trim(),
                IdRegimenSat = form.IdRegimenSat,
                IdUsoCfdiPredeterminado = form.IdUsoCfdi,
                CorreoEnvioCfdi = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "facturacion@dermacare.mx",
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.DatosFiscalesCliente.Add(datoFiscal);
            await _db.SaveChangesAsync();

            Guid uuidSat = Guid.NewGuid();
            string folioFact = $"{Random.Shared.Next(100000, 999999)}";
            var factura = new FacturasCfdi
            {
                IdOrden = orden.Id,
                IdDatoFiscal = datoFiscal.Id,
                SerieFactura = "A",
                FolioFactura = folioFact,
                UuidSatFiscal = uuidSat,
                SelloDigitalCfdi = $"CSD_EMISOR_{Convert.ToBase64String(uuidSat.ToByteArray())}",
                SelloSat = $"SAT_TIMBRE_{Guid.NewGuid():N}",
                CadenaOriginalTimbre = $"||1.1|{uuidSat}|{now:s}|00001000000509846663||",
                NumeroCertificadoSat = "00001000000509846663",
                FechaTimbrado = now,
                MontoTotalFacturado = orden.TotalNeto,
                EstadoCfdi = "TIMBRADA_VIGENTE",
                XmlComprobanteUrl = $"/cfdi/A-{folioFact}-{uuidSat}.xml",
                PdfRepresentacionUrl = $"/cfdi/A-{folioFact}-{uuidSat}.pdf",
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.FacturasCfdi.Add(factura);
            await _db.SaveChangesAsync();

            var detallesOrden = await _db.OrdenesDetalles
                .Where(d => d.Activo && d.IdOrden == orden.Id)
                .OrderBy(d => d.NumeroPartida)
                .ToListAsync();
            foreach (var det in detallesOrden)
            {
                _db.FacturasPartidas.Add(new FacturasPartidas
                {
                    IdFactura = factura.Id,
                    ClaveProductoServicioSat = "53131600",
                    ClaveUnidadSat = "H87",
                    Cantidad = det.CantidadComprada,
                    ValorUnitario = det.PrecioUnitarioVenta,
                    ImporteNeto = det.SubtotalLinea,
                    ObjetoImpuesto = "02",
                    Activo = true
                });
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            TempData["MensajeOk"] = $"CFDI 4.0 A-{folioFact} timbrado ante el SAT (UUID: {uuidSat}).";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error al timbrar CFDI: {ex.Message}";
        }

        return RedirectToAction(redirectAction);
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,FACTURACION")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelarOrden(CancelarOrdenVm form)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var orden = await _db.Ordenes.FirstOrDefaultAsync(o => o.Id == form.IdOrden && o.Activo);
        if (orden is null)
        {
            TempData["MensajeErr"] = "Orden no encontrada.";
            return RedirectToAction(nameof(Index));
        }

        DateTime nowCancel = DateTime.Now;
        orden.IdEstadoOrden = 6; // CANCELADA
        orden.IdMotivoCancelacion = form.IdMotivoCancelacion;
        orden.FechaModificacion = nowCancel;
        orden.ModificadoPor = uid.Value;
        _db.OrdenesHistorialEstados.Add(new OrdenesHistorialEstados
        {
            IdOrden = orden.Id,
            IdEstadoOrden = 6,
            ComentarioOperativo = $"Cancelación comercial (Motivo ID={form.IdMotivoCancelacion})",
            FechaRegistro = nowCancel,
            Activo = true,
            FechaCreacion = nowCancel,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        await _audit.RegistrarCambioDatosAsync(
            "ventas.ordenes",
            orden.Id,
            "UPDATE",
            "{\"estado\":\"ACTIVA\"}",
            $"{{\"estado\":\"CANCELADA\",\"motivo_id\":{form.IdMotivoCancelacion}}}",
            "Cancelación comercial de orden",
            uid.Value);

        TempData["MensajeOk"] = $"Orden {orden.FolioOrden} cancelada correctamente sin borrado físico.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,FACTURACION")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstadoOrden(long idOrden, string nuevoCodigoEstado)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string targetCode = (nuevoCodigoEstado ?? string.Empty).Trim().ToUpperInvariant();
        if (targetCode is not ("PREPARANDO" or "EN_TRANSITO" or "ENTREGADA"))
        {
            TempData["MensajeErr"] = "Transición de estado no válida.";
            return RedirectToAction(nameof(Index));
        }

        var orden = await _db.Ordenes.FirstOrDefaultAsync(o => o.Id == idOrden && o.Activo);
        if (orden is null)
        {
            TempData["MensajeErr"] = "Orden no encontrada.";
            return RedirectToAction(nameof(Index));
        }

        var estadoActual = await _db.EstadosOrden.FirstOrDefaultAsync(e => e.Id == orden.IdEstadoOrden);
        string codigoActual = estadoActual?.CodigoEstado ?? string.Empty;

        if (codigoActual is "CANCELADA" or "DEVUELTA" or "ENTREGADA")
        {
            TempData["MensajeErr"] = $"La orden {orden.FolioOrden} se encuentra en estado terminal ({codigoActual}).";
            return RedirectToAction(nameof(Index));
        }

        bool transicionValida = targetCode switch
        {
            "PREPARANDO" => codigoActual is "PEND_PAGO" or "PAGADA",
            "EN_TRANSITO" => codigoActual is "PEND_PAGO" or "PAGADA" or "PREPARANDO",
            "ENTREGADA" => codigoActual is "EN_TRANSITO",
            _ => false
        };

        if (!transicionValida)
        {
            TempData["MensajeErr"] = $"No se puede pasar de '{codigoActual}' a '{targetCode}'. Marca primero la orden como enviada.";
            return RedirectToAction(nameof(Index));
        }

        var estadoDestino = await _db.EstadosOrden.FirstOrDefaultAsync(e => e.Activo && e.CodigoEstado == targetCode);
        if (estadoDestino is null)
        {
            TempData["MensajeErr"] = $"No se encontró el catálogo de estado '{targetCode}'.";
            return RedirectToAction(nameof(Index));
        }

        DateTime nowEstado = DateTime.Now;
        orden.IdEstadoOrden = estadoDestino.Id;
        orden.FechaModificacion = nowEstado;
        orden.ModificadoPor = uid.Value;
        _db.OrdenesHistorialEstados.Add(new OrdenesHistorialEstados
        {
            IdOrden = orden.Id,
            IdEstadoOrden = estadoDestino.Id,
            ComentarioOperativo = $"Actualización administrativa a {estadoDestino.NombreEstado}",
            FechaRegistro = nowEstado,
            Activo = true,
            FechaCreacion = nowEstado,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        await _audit.RegistrarCambioDatosAsync(
            "ventas.ordenes",
            orden.Id,
            "UPDATE",
            $"{{\"estado\":\"{codigoActual}\"}}",
            $"{{\"estado\":\"{estadoDestino.CodigoEstado}\"}}",
            $"Actualización logística a {estadoDestino.NombreEstado} (simulación administrativa)",
            uid.Value);

        TempData["MensajeOk"] = $"Orden {orden.FolioOrden} actualizada a '{estadoDestino.NombreEstado}' ({estadoDestino.CodigoEstado}).";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "CLIENTE")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarEntregaCliente(long idOrden)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null) return Unauthorized();

        var orden = await _db.Ordenes.FirstOrDefaultAsync(o => o.Id == idOrden && o.Activo && o.IdCliente == cid.Value);
        if (orden is null)
        {
            TempData["MensajeErr"] = "Pedido no encontrado en tu cuenta.";
            return RedirectToAction(nameof(MisPedidos));
        }

        var estadoActual = await _db.EstadosOrden.FirstOrDefaultAsync(e => e.Id == orden.IdEstadoOrden);
        if (estadoActual?.CodigoEstado != "EN_TRANSITO")
        {
            TempData["MensajeErr"] = "Solo puedes confirmar la recepción cuando tu pedido ya fue marcado como enviado.";
            return RedirectToAction(nameof(MisPedidos));
        }

        var estadoEntregada = await _db.EstadosOrden.FirstOrDefaultAsync(e => e.Activo && e.CodigoEstado == "ENTREGADA");
        if (estadoEntregada is null)
        {
            TempData["MensajeErr"] = "Estado ENTREGADA no disponible en catálogo.";
            return RedirectToAction(nameof(MisPedidos));
        }

        DateTime nowEnt = DateTime.Now;
        orden.IdEstadoOrden = estadoEntregada.Id;
        orden.FechaModificacion = nowEnt;
        orden.ModificadoPor = uid.Value;
        _db.OrdenesHistorialEstados.Add(new OrdenesHistorialEstados
        {
            IdOrden = orden.Id,
            IdEstadoOrden = estadoEntregada.Id,
            ComentarioOperativo = "Confirmación de entrega por el cliente",
            FechaRegistro = nowEnt,
            Activo = true,
            FechaCreacion = nowEnt,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        await _audit.RegistrarCambioDatosAsync(
            "ventas.ordenes",
            orden.Id,
            "UPDATE",
            "{\"estado\":\"EN_TRANSITO\"}",
            "{\"estado\":\"ENTREGADA\",\"confirmado_por\":\"CLIENTE\"}",
            "Confirmación de recepción del paquete por el cliente",
            uid.Value);

        TempData["MensajeOk"] = $"¡Recepción confirmada! El pedido {orden.FolioOrden} quedó marcado como Entregado.";
        return RedirectToAction(nameof(MisPedidos));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,FACTURACION")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelarCfdiSat(long idFactura, string motivoCancelacionSat, Guid? uuidSustitucion)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var factura = await _db.FacturasCfdi.FirstOrDefaultAsync(f => f.Id == idFactura && f.Activo);
        if (factura is null)
        {
            TempData["MensajeErr"] = "Factura CFDI no encontrada.";
            return RedirectToAction(nameof(Index));
        }

        string motivo = string.IsNullOrWhiteSpace(motivoCancelacionSat) ? "02" : motivoCancelacionSat.Trim();
        DateTime now = DateTime.Now;
        factura.EstadoCfdi = "CANCELADA_SAT";
        factura.FechaModificacion = now;
        factura.ModificadoPor = uid.Value;

        _db.CancelacionesCfdi.Add(new CancelacionesCfdi
        {
            IdFactura = factura.Id,
            MotivoCancelacionSat = motivo.Length > 4 ? motivo[..4] : motivo,
            UuidSustitucion = uuidSustitucion,
            AcuseCancelacionSat = $"<AcuseSat Cancelacion=\"201\" Uuid=\"{factura.UuidSatFiscal}\" Fecha=\"{now:s}\" />",
            FechaSolicitudCancelacion = now,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });

        await _db.SaveChangesAsync();
        await _audit.RegistrarCambioDatosAsync("fiscal.cancelaciones_cfdi", factura.Id, "INSERT", null, $"{{\"motivo\":\"{motivo}\"}}", "Cancelación de CFDI ante SAT", uid.Value);

        TempData["MensajeOk"] = $"CFDI {factura.SerieFactura}-{factura.FolioFactura} cancelado (Motivo SAT {motivo}).";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,FACTURACION")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EmitirNotaCredito(long idFactura, string motivoDevolucionSat, decimal subtotalAcreditado)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var factura = await _db.FacturasCfdi.FirstOrDefaultAsync(f => f.Id == idFactura && f.Activo);
        if (factura is null || subtotalAcreditado <= 0)
        {
            TempData["MensajeErr"] = "Selecciona factura válida e importe mayor a cero.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        decimal iva = Math.Round(subtotalAcreditado * 0.16m, 2);
        decimal total = subtotalAcreditado + iva;
        string motivo = string.IsNullOrWhiteSpace(motivoDevolucionSat) ? "01" : motivoDevolucionSat.Trim();

        var nc = new NotasCredito
        {
            IdFactura = factura.Id,
            UuidSatNotaCredito = Guid.NewGuid(),
            MotivoDevolucionSat = motivo.Length > 3 ? motivo[..3] : motivo,
            SubtotalAcreditado = subtotalAcreditado,
            IvaAcreditado = iva,
            TotalAcreditado = total,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };
        _db.NotasCredito.Add(nc);
        await _db.SaveChangesAsync();

        await _audit.RegistrarCambioDatosAsync("fiscal.notas_credito", nc.Id, "INSERT", null, $"{{\"total\":{total:0.00}}}", "Emisión de Nota de Crédito CFDI Egreso", uid.Value);
        TempData["MensajeOk"] = $"Nota de Crédito emitida sobre {factura.SerieFactura}-{factura.FolioFactura} por ${total:N2}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,FACTURACION")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarComplementoPago(long idFactura, long idTransaccion, int numeroParcialidad, decimal saldoAnterior, decimal montoPagado)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (montoPagado <= 0 || saldoAnterior <= 0)
        {
            TempData["MensajeErr"] = "Ingresa saldo anterior y monto pagado válidos.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        decimal saldoInsoluto = Math.Max(0m, saldoAnterior - montoPagado);
        var cp = new ComplementosPago
        {
            IdFactura = idFactura,
            IdTransaccion = idTransaccion,
            UuidSatComplemento = Guid.NewGuid(),
            NumeroParcialidad = Math.Max(1, numeroParcialidad),
            SaldoAnterior = saldoAnterior,
            MontoPagado = montoPagado,
            SaldoInsoluto = saldoInsoluto,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };
        _db.ComplementosPago.Add(cp);
        await _db.SaveChangesAsync();

        await _audit.RegistrarCambioDatosAsync("fiscal.complementos_pago", cp.Id, "INSERT", null, $"{{\"parcialidad\":{cp.NumeroParcialidad},\"pagado\":{montoPagado:0.00}}}", "Registro de Complemento de Pago REP 2.0", uid.Value);
        TempData["MensajeOk"] = $"Complemento REP 2.0 (Parcialidad #{cp.NumeroParcialidad}) registrado. Saldo insoluto: ${saldoInsoluto:N2}.";
        return RedirectToAction(nameof(Index));
    }
}
