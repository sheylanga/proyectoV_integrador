using System.Text.Json;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Helpers;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Controllers;

public sealed class CatalogoController : Controller
{
    private const string CartSessionKey = "DermaCart";
    private readonly DermaEcomDbContext _db;

    public CatalogoController(DermaEcomDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q = null)
    {
        string? qClean = string.IsNullOrWhiteSpace(q) ? null : q.Trim();

        // Consulta LINQ de catálogo dermatológico
        var query =
            from vs in _db.VariantesSku
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            join m in _db.Marcas on pm.IdMarca equals m.Id
            join sub in _db.Subcategorias on pm.IdSubcategoria equals sub.Id into subJoin
            from sub in subJoin.DefaultIfEmpty()
            join cat in _db.Categorias on sub.IdCategoria equals cat.Id into catJoin
            from cat in catJoin.DefaultIfEmpty()
            join cs in _db.CertificacionesSanitarias on pm.IdCertificacionSanitaria equals cs.Id into csJoin
            from cs in csJoin.DefaultIfEmpty()
            where vs.Activo && pm.Activo
            select new ProductoCardVm
            {
                IdVarianteSku = vs.Id,
                IdProducto = pm.Id,
                SkuCodigo = vs.SkuCodigo,
                NombreComercial = pm.NombreComercial,
                DescripcionCorta = pm.DescripcionCorta,
                NombrePresentacion = vs.NombrePresentacion,
                ContenidoNetoGramosMl = vs.ContenidoNetoGramosMl,
                UnidadMedida = vs.UnidadMedida,
                PrecioBaseMenudeo = vs.PrecioBaseMenudeo,
                NombreMarca = m.NombreMarca,
                NombreCategoria = cat != null ? cat.NombreCategoria : "Dermatología",
                Certificacion = cs != null ? cs.CodigoCertificacion : "COFEPRIS-OK",
                FactorProteccionSolarFps = pm.FactorProteccionSolarFps,
                EsSensibleTemperatura = pm.EsSensibleTemperatura,
                RequierePrescripcionMedica = pm.RequierePrescripcionMedica
            };

        if (qClean is not null)
        {
            query = query.Where(p =>
                p.NombreComercial.Contains(qClean) ||
                p.NombreMarca.Contains(qClean) ||
                p.SkuCodigo.Contains(qClean));
        }

        var productos = await query.OrderBy(p => p.IdVarianteSku).Take(40).ToListAsync();

        // Aplicar Ventas Flash activas en tiempo real
        DateTime now = DateTime.Now;
        var flashActivas = await _db.VentasFlashHorarias
            .Where(f => f.Activo && f.FechaHoraInicio <= now && f.FechaHoraFin >= now && f.StockVendidoFlash < f.StockDestinadoFlash)
            .ToListAsync();
        var flashPorSku = flashActivas
            .GroupBy(f => f.IdVarianteSku)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.PrecioOfertaFlash).First());

        foreach (var p in productos)
        {
            if (flashPorSku.TryGetValue(p.IdVarianteSku, out var f))
            {
                p.PrecioOfertaFlash = f.PrecioOfertaFlash;
                p.FlashFin = f.FechaHoraFin;
            }
        }

        var carrito = ObtenerCarrito();
        decimal subtotalCarrito = carrito.Sum(c => c.Subtotal);

        var gwpActivas = await (
            from g in _db.RegalosPorCompraGwp
            join vs in _db.VariantesSku on g.IdVarianteSkuRegalo equals vs.Id
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            where g.Activo && g.FechaInicio <= now && g.FechaFin >= now && g.RegalosEntregados < g.StockMaximoRegalos
            orderby g.MontoMinimoRequerido descending
            select new GwpPromoVm
            {
                Id = g.Id,
                CodigoPromocionGwp = g.CodigoPromocionGwp,
                NombrePromocion = g.NombrePromocion,
                MontoMinimoRequerido = g.MontoMinimoRequerido,
                IdVarianteSkuRegalo = g.IdVarianteSkuRegalo,
                ProductoRegalo = pm.NombreComercial,
                SkuRegalo = vs.SkuCodigo
            }
        ).ToListAsync();

        var cartSkuIds = carrito.Select(c => c.IdVarianteSku).Distinct().ToList();
        bool tieneRx = cartSkuIds.Count > 0 && await (
            from vs in _db.VariantesSku
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            where cartSkuIds.Contains(vs.Id) && pm.RequierePrescripcionMedica
            select vs.Id
        ).AnyAsync();

        var vm = new CatalogoIndexVm
        {
            Busqueda = qClean,
            Productos = productos,
            Carrito = carrito,
            CarritoTieneProductosRx = tieneRx,
            RegaloAplicable = gwpActivas.FirstOrDefault(g => subtotalCarrito >= g.MontoMinimoRequerido),
            ProximoRegalo = gwpActivas.OrderBy(g => g.MontoMinimoRequerido).FirstOrDefault(g => subtotalCarrito < g.MontoMinimoRequerido),
            MetodosPago = await _db.MetodosPago
                .Where(mp => mp.Activo)
                .OrderBy(mp => mp.Id)
                .Select(mp => new SelectOptionVm { Id = mp.Id, Texto = mp.NombreMetodo })
                .ToListAsync()
        };

        long? cid = User.GetClienteId();
        if (cid.HasValue)
        {
            vm.Direcciones = await _db.Direcciones
                .Where(d => d.IdCliente == cid.Value && d.Activo)
                .OrderByDescending(d => d.EsPredeterminadaEnvio)
                .ThenBy(d => d.Id)
                .Select(d => new SelectOptionVm
                {
                    Id = d.Id,
                    Texto = $"{d.AliasDireccion} — {d.Calle} {d.NumeroExterior}, CP {d.CodigoPostal}"
                })
                .ToListAsync();

            // Recomendaciones basadas en Perfil Cutáneo + LINQ
            var perfil = await (
                from pc in _db.PerfilCutaneo
                join tp in _db.TiposPiel on pc.IdTipoPiel equals tp.Id
                where pc.IdCliente == cid.Value && pc.Activo
                select new
                {
                    tp.CodigoPiel,
                    tp.Nombre,
                    tp.DescripcionClinica,
                    pc.SensibilidadSolar,
                    pc.NivelOleosidad,
                    pc.PorosDilatados,
                    pc.PropensionAcne,
                    pc.ManchasHiperpigmentacion,
                    pc.LineasExpresion
                }
            ).FirstOrDefaultAsync();

            if (perfil is not null)
            {
                vm.PerfilCliente = new PerfilCutaneoResumenVm
                {
                    NombreTipoPiel = perfil.Nombre,
                    CodigoPiel = perfil.CodigoPiel,
                    DescripcionClinica = perfil.DescripcionClinica,
                    SensibilidadSolar = perfil.SensibilidadSolar,
                    NivelOleosidad = perfil.NivelOleosidad,
                    PorosDilatados = perfil.PorosDilatados,
                    PropensionAcne = perfil.PropensionAcne,
                    ManchasHiperpigmentacion = perfil.ManchasHiperpigmentacion,
                    LineasExpresion = perfil.LineasExpresion
                };

                var productosConAlergenoAlto = await (
                    from fi in _db.FormulaIngredientes
                    join ai in _db.AlergenosIngrediente on fi.IdIngrediente equals ai.Id
                    where ai.Activo && (ai.ClasificacionRiesgo == "ALTO" || ai.ClasificacionRiesgo == "MUY_SEVERO")
                    select fi.IdProducto
                ).Distinct().ToListAsync();

                var setAlergenos = productosConAlergenoAlto.ToHashSet();
                bool esSensible = perfil.CodigoPiel == "SENSIBLE_REAC" || perfil.SensibilidadSolar is "ALTA" or "EXTREMA";

                var catalogoBase = await (
                    from vs in _db.VariantesSku
                    join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                    join m in _db.Marcas on pm.IdMarca equals m.Id
                    join sub in _db.Subcategorias on pm.IdSubcategoria equals sub.Id into subJoin
                    from sub in subJoin.DefaultIfEmpty()
                    join cat in _db.Categorias on sub.IdCategoria equals cat.Id into catJoin
                    from cat in catJoin.DefaultIfEmpty()
                    where vs.Activo && pm.Activo
                    orderby vs.Id
                    select new ProductoCardVm
                    {
                        IdVarianteSku = vs.Id,
                        IdProducto = pm.Id,
                        SkuCodigo = vs.SkuCodigo,
                        NombreComercial = pm.NombreComercial,
                        DescripcionCorta = pm.DescripcionCorta,
                        NombrePresentacion = vs.NombrePresentacion,
                        ContenidoNetoGramosMl = vs.ContenidoNetoGramosMl,
                        UnidadMedida = vs.UnidadMedida,
                        PrecioBaseMenudeo = vs.PrecioBaseMenudeo,
                        NombreMarca = m.NombreMarca,
                        NombreCategoria = cat != null ? cat.NombreCategoria : "Dermatología",
                        Certificacion = "COFEPRIS-OK",
                        FactorProteccionSolarFps = pm.FactorProteccionSolarFps,
                        EsSensibleTemperatura = pm.EsSensibleTemperatura,
                        RequierePrescripcionMedica = pm.RequierePrescripcionMedica
                    }
                ).ToListAsync();

                var scored = new List<(int Score, ProductoCardVm Item)>();
                foreach (var item in catalogoBase)
                {
                    bool tieneAlergeno = setAlergenos.Contains(item.IdProducto);
                    if (esSensible && tieneAlergeno)
                        continue;

                    string nom = item.NombreComercial.ToLowerInvariant();
                    string cat = item.NombreCategoria.ToLowerInvariant();
                    int score = 0;
                    var razones = new List<string>();

                    if ((perfil.SensibilidadSolar is "ALTA" or "EXTREMA" || esSensible) &&
                        (item.FactorProteccionSolarFps >= 30 || nom.Contains("solar") || cat.Contains("fotoprotección")))
                    {
                        score += 5;
                        razones.Add($"Fotoprotección ideal para sensibilidad solar {perfil.SensibilidadSolar}");
                    }
                    if ((perfil.CodigoPiel is "GRASA_SEBORR" or "MIXTA_ZONAT" || perfil.NivelOleosidad is "GRASA_TOTAL" or "ZONA_T" || perfil.PropensionAcne || perfil.PorosDilatados) &&
                        (nom.Contains("niacinamida") || nom.Contains("salic") || nom.Contains("gel") || cat.Contains("acné") || cat.Contains("limpiador")))
                    {
                        score += 4;
                        razones.Add("Ayuda a controlar sebo, poros dilatados y brotes");
                    }
                    if ((perfil.CodigoPiel == "SECA_ALIPICA" || perfil.NivelOleosidad == "SECA") &&
                        (nom.Contains("ceramida") || nom.Contains("hialurónico") || nom.Contains("hidrata") || nom.Contains("micelar") || cat.Contains("hidratant")))
                    {
                        score += 4;
                        razones.Add("Restaura hidratación y barrera lipídica para piel seca");
                    }
                    if (perfil.ManchasHiperpigmentacion &&
                        (nom.Contains("vitamina c") || nom.Contains("azelaic") || nom.Contains("despigment") || item.FactorProteccionSolarFps >= 50 || cat.Contains("despigment")))
                    {
                        score += 4;
                        razones.Add("Enfocado en manchas e hiperpigmentación");
                    }
                    if ((perfil.LineasExpresion || perfil.CodigoPiel == "MADURA_FOTO") &&
                        (nom.Contains("retinol") || nom.Contains("hialurónico") || nom.Contains("vitamina c") || cat.Contains("anti-edad") || cat.Contains("ojos")))
                    {
                        score += 3;
                        razones.Add("Favorece firmeza y líneas de expresión");
                    }
                    if (!tieneAlergeno && esSensible)
                    {
                        score += 1;
                        if (razones.Count == 0) razones.Add("Fórmula suave libre de alérgenos de alto riesgo");
                    }
                    if (score == 0 && (perfil.CodigoPiel == "EUDERMICA" || perfil.NivelOleosidad == "EQUILIBRADA") &&
                        (cat.Contains("sueros") || cat.Contains("hidratant") || cat.Contains("limpiador")))
                    {
                        score = 2;
                        razones.Add("Mantenimiento equilibrado para piel normal");
                    }

                    if (score > 0)
                    {
                        item.RazonRecomendacion = string.Join(" · ", razones.Distinct());
                        scored.Add((score, item));
                    }
                }

                vm.Recomendados = scored
                    .OrderByDescending(x => x.Score)
                    .ThenBy(x => x.Item.IdVarianteSku)
                    .Take(6)
                    .Select(x => x.Item)
                    .ToList();
            }
        }

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarAlCarrito(long idVarianteSku, int cantidad = 1)
    {
        if (cantidad < 1) cantidad = 1;

        var prod = await (
            from vs in _db.VariantesSku
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            where vs.Id == idVarianteSku && vs.Activo && pm.Activo
            select new
            {
                vs.Id,
                pm.NombreComercial,
                vs.NombrePresentacion,
                vs.PrecioBaseMenudeo
            }
        ).FirstOrDefaultAsync();

        if (prod is null)
        {
            TempData["MensajeErr"] = "Producto no encontrado.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        var flash = await _db.VentasFlashHorarias
            .Where(f => f.Activo && f.IdVarianteSku == prod.Id && f.FechaHoraInicio <= now && f.FechaHoraFin >= now && f.StockVendidoFlash < f.StockDestinadoFlash)
            .OrderBy(f => f.PrecioOfertaFlash)
            .FirstOrDefaultAsync();
        decimal precioFinal = flash?.PrecioOfertaFlash ?? prod.PrecioBaseMenudeo;

        var cart = ObtenerCarrito();
        var existing = cart.FirstOrDefault(c => c.IdVarianteSku == idVarianteSku);
        if (existing is not null)
        {
            existing.Cantidad += cantidad;
            existing.PrecioUnitario = precioFinal;
        }
        else
            cart.Add(new CartItemVm
            {
                IdVarianteSku = prod.Id,
                NombreComercial = prod.NombreComercial,
                NombrePresentacion = prod.NombrePresentacion,
                PrecioUnitario = precioFinal,
                Cantidad = cantidad
            });

        GuardarCarrito(cart);

        // Reserva temporal de stock (ventas.reservas_temporales_stock) si hay sesión de cliente
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid.HasValue && cid.HasValue)
        {
            var carritoDb = await _db.Carritos.FirstOrDefaultAsync(c => c.Activo && c.IdCliente == cid.Value && !c.ConvertidoAOrden);
            if (carritoDb is null)
            {
                carritoDb = new Carritos
                {
                    IdCliente = cid.Value,
                    TokenSesionCarrito = HttpContext.Session.Id,
                    FechaUltimaActividad = now,
                    ConvertidoAOrden = false,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                };
                _db.Carritos.Add(carritoDb);
                await _db.SaveChangesAsync();
            }
            else
            {
                carritoDb.FechaUltimaActividad = now;
            }

            var reserva = await _db.ReservasTemporalesStock
                .FirstOrDefaultAsync(r => r.Activo && !r.Liberada && r.IdCarrito == carritoDb.Id && r.IdVarianteSku == prod.Id);
            if (reserva is null)
            {
                _db.ReservasTemporalesStock.Add(new ReservasTemporalesStock
                {
                    IdCarrito = carritoDb.Id,
                    IdVarianteSku = prod.Id,
                    CantidadReservada = cantidad,
                    FechaReserva = now,
                    FechaExpiracionReserva = now.AddMinutes(20),
                    Liberada = false,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }
            else
            {
                reserva.CantidadReservada += cantidad;
                reserva.FechaExpiracionReserva = now.AddMinutes(20);
                reserva.FechaModificacion = now;
                reserva.ModificadoPor = uid.Value;
            }

            // Sincronizar ventas.items_carrito y ventas.carritos_abandonados_seguimiento
            var itemDb = await _db.ItemsCarrito
                .FirstOrDefaultAsync(i => i.Activo && i.IdCarrito == carritoDb.Id && i.IdVarianteSku == prod.Id);
            if (itemDb is null)
            {
                _db.ItemsCarrito.Add(new ItemsCarrito
                {
                    IdCarrito = carritoDb.Id,
                    IdVarianteSku = prod.Id,
                    Cantidad = cantidad,
                    PrecioUnitarioCapturado = precioFinal,
                    FechaAgregado = now,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }
            else
            {
                itemDb.Cantidad += cantidad;
                itemDb.PrecioUnitarioCapturado = precioFinal;
                itemDb.FechaModificacion = now;
                itemDb.ModificadoPor = uid.Value;
            }

            decimal totalCarritoActual = cart.Sum(c => c.Subtotal);
            var segCarrito = await _db.CarritosAbandonadosSeguimiento
                .FirstOrDefaultAsync(s => s.Activo && s.IdCarrito == carritoDb.Id);
            if (segCarrito is null)
            {
                _db.CarritosAbandonadosSeguimiento.Add(new CarritosAbandonadosSeguimiento
                {
                    IdCarrito = carritoDb.Id,
                    CorreoRecordatorioEnviado = false,
                    Recuperado = false,
                    MontoEstimadoRecuperable = totalCarritoActual,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }
            else
            {
                segCarrito.MontoEstimadoRecuperable = totalCarritoActual;
                segCarrito.FechaModificacion = now;
                segCarrito.ModificadoPor = uid.Value;
            }

            await _db.SaveChangesAsync();
        }

        TempData["MensajeOk"] = $"Agregado al carrito: {prod.NombreComercial}" + (flash is not null ? $" (Oferta Flash ${precioFinal:N2})" : "");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuitarDelCarrito(long idVarianteSku)
    {
        var cart = ObtenerCarrito().Where(c => c.IdVarianteSku != idVarianteSku).ToList();
        GuardarCarrito(cart);

        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid.HasValue && cid.HasValue)
        {
            var reservas = await (
                from r in _db.ReservasTemporalesStock
                join c in _db.Carritos on r.IdCarrito equals c.Id
                where c.IdCliente == cid.Value && r.IdVarianteSku == idVarianteSku && r.Activo && !r.Liberada
                select r
            ).ToListAsync();

            foreach (var r in reservas)
            {
                r.Liberada = true;
                r.FechaModificacion = DateTime.Now;
                r.ModificadoPor = uid.Value;
            }

            var itemsDb = await (
                from ic in _db.ItemsCarrito
                join c in _db.Carritos on ic.IdCarrito equals c.Id
                where c.IdCliente == cid.Value && !c.ConvertidoAOrden && ic.IdVarianteSku == idVarianteSku && ic.Activo
                select ic
            ).ToListAsync();
            foreach (var ic in itemsDb)
            {
                ic.Activo = false;
                ic.FechaBaja = DateTime.Now;
                ic.EliminadoPor = uid.Value;
                ic.FechaModificacion = DateTime.Now;
                ic.ModificadoPor = uid.Value;
            }

            if (reservas.Count > 0 || itemsDb.Count > 0) await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(long idVarianteSku)
    {
        var prod = await (
            from vs in _db.VariantesSku
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            join m in _db.Marcas on pm.IdMarca equals m.Id
            join lab in _db.LaboratoriosFabricantes on pm.IdLaboratorio equals lab.Id
            join ta in _db.TiposAplicacion on pm.IdTipoAplicacion equals ta.Id
            where vs.Id == idVarianteSku && vs.Activo && pm.Activo
            select new
            {
                vs.Id,
                IdProducto = pm.Id,
                vs.SkuCodigo,
                pm.NombreComercial,
                vs.NombrePresentacion,
                pm.DescripcionDetallada,
                pm.ModoEmpleo,
                vs.PrecioBaseMenudeo,
                Marca = m.NombreMarca,
                Lab = lab.RazonSocial,
                lab.LicenciaSanitaria,
                lab.CertificacionGmpVigente,
                TipoAplicacion = ta.Nombre
            }
        ).FirstOrDefaultAsync();

        if (prod is null)
        {
            TempData["MensajeErr"] = "Producto no encontrado.";
            return RedirectToAction(nameof(Index));
        }

        var cofepris = await _db.RegistrosSanitariosCofepris
            .Where(r => r.Activo && r.IdProducto == prod.IdProducto)
            .OrderByDescending(r => r.FechaVencimiento)
            .FirstOrDefaultAsync();

        var vm = new ProductoDetalleVm
        {
            IdVarianteSku = prod.Id,
            IdProducto = prod.IdProducto,
            SkuCodigo = prod.SkuCodigo,
            NombreComercial = prod.NombreComercial,
            NombrePresentacion = prod.NombrePresentacion,
            DescripcionDetallada = prod.DescripcionDetallada,
            ModoEmpleo = prod.ModoEmpleo,
            PrecioBaseMenudeo = prod.PrecioBaseMenudeo,
            Marca = prod.Marca,
            Laboratorio = prod.Lab,
            LicenciaLaboratorio = prod.LicenciaSanitaria,
            LaboratorioGmp = prod.CertificacionGmpVigente,
            TipoAplicacion = prod.TipoAplicacion,
            NumeroRegistroCofepris = cofepris?.NumeroRegistroSanitario,
            EstatusCofepris = cofepris?.EstatusRegulatorio,
            VigenciaCofepris = cofepris?.FechaVencimiento,
            Ingredientes = await (
                from pi in _db.FormulaIngredientes
                join ing in _db.IngredientesInci on pi.IdIngrediente equals ing.Id
                where pi.Activo && ing.Activo && pi.IdProducto == prod.IdProducto
                select new IngredienteDetalleVm
                {
                    NombreInci = ing.NombreInci,
                    NombreComun = ing.NombreComun,
                    FuncionPrincipal = ing.FuncionPrincipal,
                    IndiceComedogenico = ing.IndiceComedogenico,
                    EsAlergenoFrecuente = ing.EsAlergenoFrecuente
                }
            ).ToListAsync(),
            Advertencias = await _db.AdvertenciasContraindicaciones
                .Where(a => a.Activo && a.IdProducto == prod.IdProducto)
                .Select(a => new AdvertenciaVm
                {
                    TipoAdvertencia = a.TipoAdvertencia,
                    TextoAdvertencia = a.TextoAdvertencia,
                    MedidaEnCasoIngestion = a.MedidaEnCasoIngestion
                }).ToListAsync(),
            Tonos = await (
                from tv in _db.TonosVariante
                join sub in _db.SubtonosMaquillaje on tv.IdSubtono equals sub.Id
                join ac in _db.AcabadosMaquillaje on tv.IdAcabado equals ac.Id
                where tv.Activo && tv.IdVarianteSku == prod.Id
                select new TonoVarianteVm
                {
                    CodigoTonoColor = tv.CodigoTonoColor,
                    NombreTono = tv.NombreTono,
                    ColorHexadecimal = tv.ColorHexadecimal,
                    Subtono = sub.NombreSubtono,
                    Acabado = ac.NombreAcabado
                }
            ).ToListAsync(),
            Multimedia = await _db.MultimediaVariantes
                .Where(mm => mm.Activo && mm.IdVarianteSku == prod.Id)
                .OrderBy(mm => mm.NumeroOrden)
                .Select(mm => new MultimediaVm
                {
                    TipoArchivo = mm.TipoArchivo,
                    UrlRecurso = mm.UrlRecurso,
                    TextoAlternativo = mm.TextoAlternativoAccesibilidad,
                    EsImagenPrincipal = mm.EsImagenPrincipal
                }).ToListAsync(),
            HistorialPrecios = await _db.HistorialPreciosBase
                .Where(h => h.Activo && h.IdVarianteSku == prod.Id)
                .OrderByDescending(h => h.Id)
                .Take(10)
                .Select(h => new HistorialPrecioVm
                {
                    PrecioAnterior = h.PrecioAnterior,
                    PrecioNuevo = h.PrecioNuevo,
                    MotivoCambio = h.MotivoCambio,
                    FechaCreacion = h.FechaCreacion
                }).ToListAsync(),
            Relacionados = await (
                from pr in _db.ProductosRelacionados
                join pmDest in _db.ProductosMaestros on pr.IdProductoDestino equals pmDest.Id
                join vsDest in _db.VariantesSku on pmDest.Id equals vsDest.IdProducto
                where pr.Activo && vsDest.Activo && pr.IdProductoOrigen == prod.IdProducto
                select new ProductoRelacionadoVm
                {
                    IdVarianteDestino = vsDest.Id,
                    NombreProducto = pmDest.NombreComercial,
                    TipoRelacion = pr.TipoRelacion,
                    Precio = vsDest.PrecioBaseMenudeo
                }
            ).Take(6).ToListAsync(),
            Kits = await (
                from ki in _db.KitsItems
                join ks in _db.KitsSets on ki.IdKit equals ks.Id
                where ki.Activo && ks.Activo && ki.IdVarianteSku == prod.Id
                select new KitResumenVm
                {
                    Id = ks.Id,
                    CodigoKit = ks.CodigoKit,
                    NombreKit = ks.NombreKit,
                    Descripcion = ks.Descripcion,
                    DescuentoPorcentualKit = ks.DescuentoPorcentualKit
                }
            ).Distinct().ToListAsync()
        };

        return View(vm);
    }

    private List<CartItemVm> ObtenerCarrito()
    {
        string? raw = HttpContext.Session.GetString(CartSessionKey);
        if (string.IsNullOrWhiteSpace(raw)) return new List<CartItemVm>();
        return JsonSerializer.Deserialize<List<CartItemVm>>(raw) ?? new List<CartItemVm>();
    }

    private void GuardarCarrito(List<CartItemVm> cart)
        => HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
}
