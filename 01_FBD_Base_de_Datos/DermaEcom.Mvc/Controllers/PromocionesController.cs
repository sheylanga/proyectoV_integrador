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
public sealed class PromocionesController : Controller
{
    private readonly DermaEcomDbContext _db;
    private readonly AuditService _audit;

    public PromocionesController(DermaEcomDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    // =========================================================================
    // PANEL ADMIN: Cupones, Ventas Flash, Giftcards, GWP, Suscripciones,
    // Afiliados/Influencers, Notificaciones Push y Reservas Temporales
    // =========================================================================
    [HttpGet]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Index(string seccion = "cupones", int pagina = 1, int tamanio = 10)
    {
        tamanio = tamanio is 10 or 15 or 25 or 50 ? tamanio : 10;
        string sec = (seccion ?? "cupones").Trim().ToLowerInvariant();
        if (sec is not ("cupones" or "flash" or "giftcards" or "gwp" or "planes" or "afiliados" or "notificaciones" or "reservas"))
            sec = "cupones";

        var vm = new PromocionesAdminVm
        {
            SeccionActiva = sec
        };

        int totalRegistros = 0;

        switch (sec)
        {
            case "cupones":
            {
                var q =
                    from c in _db.Cupones
                    join td in _db.TiposDescuento on c.IdTipoDescuento equals td.Id
                    orderby c.Activo descending, c.Id descending
                    select new CuponVm
                    {
                        Id = c.Id,
                        CodigoCupon = c.CodigoCupon,
                        TipoDescuento = td.Nombre,
                        ValorDescuento = c.ValorDescuento,
                        MontoMinimoCompra = c.MontoMinimoCompra,
                        UsosActuales = c.UsosActuales,
                        LimiteUsosTotales = c.LimiteUsosTotales,
                        FechaExpiracion = c.FechaExpiracion,
                        Activo = c.Activo
                    };
                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Cupones = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.Campanias = await _db.Campanias.Where(c => c.Activo).OrderBy(c => c.Id)
                    .Select(c => new SelectOptionVm { Id = c.Id, Texto = $"{c.CodigoCampania} — {c.NombreCampania}" }).ToListAsync();
                vm.TiposDescuento = await _db.TiposDescuento.Where(t => t.Activo).OrderBy(t => t.Id)
                    .Select(t => new SelectOptionVm { Id = t.Id, Texto = $"{t.CodigoDescuento} — {t.Nombre}" }).ToListAsync();
                vm.CategoriasSelect = await _db.Categorias.Where(cat => cat.Activo).OrderBy(cat => cat.NombreCategoria)
                    .Select(cat => new SelectOptionVm { Id = cat.Id, Texto = cat.NombreCategoria }).ToListAsync();
                vm.ExclusionesCupon = await (
                    from ce in _db.CuponesCategoriasExcluidas
                    join cup in _db.Cupones on ce.IdCupon equals cup.Id
                    join cat in _db.Categorias on ce.IdCategoria equals cat.Id
                    join re in _db.ReglasElegibilidadCupon.Where(r => r.Activo) on cup.Id equals re.IdCupon into reJoin
                    from re in reJoin.DefaultIfEmpty()
                    where ce.Activo
                    orderby ce.Id descending
                    select new CuponExclusionVm
                    {
                        Id = ce.Id,
                        CodigoCupon = cup.CodigoCupon,
                        CategoriaExcluida = cat.NombreCategoria,
                        SoloPrimeraCompra = re != null && re.SoloPrimeraCompra,
                        ExcluyeKitsPromocionales = re != null && re.ExcluyeKitsPromocionales
                    }
                ).Take(25).ToListAsync();
                break;
            }

            case "flash":
            {
                var q =
                    from vf in _db.VentasFlashHorarias
                    join vs in _db.VariantesSku on vf.IdVarianteSku equals vs.Id
                    join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                    orderby vf.Activo descending, vf.Id descending
                    select new VentaFlashVm
                    {
                        Id = vf.Id,
                        IdVarianteSku = vf.IdVarianteSku,
                        Producto = pm.NombreComercial,
                        SkuCodigo = vs.SkuCodigo,
                        PrecioOriginal = vs.PrecioBaseMenudeo,
                        PrecioOfertaFlash = vf.PrecioOfertaFlash,
                        StockDestinadoFlash = vf.StockDestinadoFlash,
                        StockVendidoFlash = vf.StockVendidoFlash,
                        FechaHoraInicio = vf.FechaHoraInicio,
                        FechaHoraFin = vf.FechaHoraFin,
                        Activo = vf.Activo
                    };
                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.VentasFlash = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.Variantes = await GetVariantesSelectAsync();
                break;
            }

            case "giftcards":
            {
                var q =
                    from g in _db.TarjetasRegaloGiftcards
                    join c in _db.Clientes on g.IdClienteComprador equals c.Id
                    orderby g.Id descending
                    select new GiftcardVm
                    {
                        Id = g.Id,
                        CodigoReferencia = g.CodigoGiftcardHash,
                        MontoInicial = g.MontoInicial,
                        SaldoActual = g.SaldoActual,
                        FechaVencimiento = g.FechaVencimiento,
                        Comprador = c.Nombres + " " + c.PrimerApellido,
                        Activo = g.Activo
                    };
                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Giftcards = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.Clientes = await _db.Clientes.Where(c => c.Activo).OrderBy(c => c.Nombres)
                    .Select(c => new SelectOptionVm { Id = c.Id, Texto = $"{c.Nombres} {c.PrimerApellido} (ID: {c.Id})" }).Take(80).ToListAsync();
                break;
            }

            case "gwp":
            {
                var q =
                    from g in _db.RegalosPorCompraGwp
                    join vs in _db.VariantesSku on g.IdVarianteSkuRegalo equals vs.Id
                    join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                    orderby g.Activo descending, g.Id descending
                    select new GwpPromoVm
                    {
                        Id = g.Id,
                        CodigoPromocionGwp = g.CodigoPromocionGwp,
                        NombrePromocion = g.NombrePromocion,
                        MontoMinimoRequerido = g.MontoMinimoRequerido,
                        IdVarianteSkuRegalo = g.IdVarianteSkuRegalo,
                        ProductoRegalo = pm.NombreComercial,
                        SkuRegalo = vs.SkuCodigo,
                        StockMaximoRegalos = g.StockMaximoRegalos,
                        RegalosEntregados = g.RegalosEntregados,
                        FechaInicio = g.FechaInicio,
                        FechaFin = g.FechaFin,
                        Activo = g.Activo
                    };
                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.RegalosGwp = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.Variantes = await GetVariantesSelectAsync();
                break;
            }

            case "planes":
            {
                var q = _db.PlanesSuscripcion
                    .OrderByDescending(p => p.Activo)
                    .ThenBy(p => p.Id)
                    .Select(p => new PlanSuscripcionVm
                    {
                        Id = p.Id,
                        CodigoPlan = p.CodigoPlan,
                        NombrePlan = p.NombrePlan,
                        Descripcion = p.Descripcion,
                        PrecioRecurrenteBase = p.PrecioRecurrenteBase,
                        DescuentoPorcentualFidelidad = p.DescuentoPorcentualFidelidad,
                        Activo = p.Activo
                    });
                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.PlanesSuscripcion = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.CalendarioSuscripciones = await (
                    from ce in _db.SuscripcionesCalendarioEntregas
                    join sc in _db.SuscripcionesCliente on ce.IdSuscripcionCliente equals sc.Id
                    where ce.Activo
                    orderby ce.FechaProgramadaDespacho
                    select new SuscripcionEntregaVm
                    {
                        Id = ce.Id,
                        FolioSuscripcion = sc.FolioSuscripcion,
                        NumeroCicloPeriodo = ce.NumeroCicloPeriodo,
                        FechaProgramadaDespacho = ce.FechaProgramadaDespacho,
                        EstadoDespacho = ce.EstadoDespacho
                    }
                ).Take(20).ToListAsync();
                vm.BitacoraSuscripciones = await (
                    from sb in _db.SuscripcionesBitacoraEstados
                    join sc in _db.SuscripcionesCliente on sb.IdSuscripcionCliente equals sc.Id
                    where sb.Activo
                    orderby sb.Id descending
                    select new SuscripcionBitacoraVm
                    {
                        Id = sb.Id,
                        FolioSuscripcion = sc.FolioSuscripcion,
                        EstadoAnterior = sb.EstadoAnterior,
                        EstadoNuevo = sb.EstadoNuevo,
                        MotivoCambio = sb.MotivoCambio,
                        FechaCambio = sb.FechaCambio
                    }
                ).Take(20).ToListAsync();
                break;
            }

            case "afiliados":
            {
                var q =
                    from a in _db.AfiliadosInfluencers
                    join u in _db.Usuarios on a.IdUsuario equals u.Id
                    join ca in _db.ComisionesAfiliados.Where(x => x.Activo) on a.Id equals ca.IdAfiliado into caJoin
                    from ca in caJoin.DefaultIfEmpty()
                    group ca by new { a.Id, a.CodigoAfiliado, u.Email, a.NombreCanalRedSocial, a.PorcentajeComision, a.Activo } into g
                    orderby g.Key.Id descending
                    select new AfiliadoVm
                    {
                        Id = g.Key.Id,
                        CodigoAfiliado = g.Key.CodigoAfiliado,
                        EmailUsuario = g.Key.Email,
                        NombreCanalRedSocial = g.Key.NombreCanalRedSocial,
                        PorcentajeComision = g.Key.PorcentajeComision,
                        VentasAtribuidas = g.Count(x => x != null),
                        TotalComisiones = g.Sum(x => x != null ? x.MontoComision : 0m),
                        Activo = g.Key.Activo
                    };
                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Afiliados = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.Usuarios = await GetUsuariosSelectAsync();
                break;
            }

            case "notificaciones":
            {
                var q =
                    from n in _db.NotificacionesPushEmail
                    join u in _db.Usuarios on n.IdUsuarioDestinatario equals u.Id
                    where n.Activo
                    orderby n.Id descending
                    select new NotificacionVm
                    {
                        Id = n.Id,
                        Destinatario = u.Email,
                        TipoCanal = n.TipoCanal,
                        TituloAsunto = n.TituloAsunto,
                        CuerpoMensaje = n.CuerpoMensaje,
                        Enviada = n.Enviada,
                        FechaEnvio = n.FechaEnvio
                    };
                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Notificaciones = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.Usuarios = await GetUsuariosSelectAsync();
                break;
            }

            case "reservas":
            {
                var q =
                    from r in _db.ReservasTemporalesStock
                    join c in _db.Carritos on r.IdCarrito equals c.Id
                    join cl in _db.Clientes on c.IdCliente equals cl.Id
                    join vs in _db.VariantesSku on r.IdVarianteSku equals vs.Id
                    join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                    where r.Activo
                    orderby r.Id descending
                    select new ReservaStockVm
                    {
                        Id = r.Id,
                        IdCarrito = r.IdCarrito,
                        Cliente = cl.Nombres + " " + cl.PrimerApellido,
                        Producto = pm.NombreComercial,
                        SkuCodigo = vs.SkuCodigo,
                        CantidadReservada = r.CantidadReservada,
                        FechaReserva = r.FechaReserva,
                        FechaExpiracionReserva = r.FechaExpiracionReserva,
                        Liberada = r.Liberada
                    };
                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.ReservasTemporales = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                var carritosConItems = await (
                    from c in _db.Carritos
                    join cl in _db.Clientes on c.IdCliente equals cl.Id
                    join u in _db.Usuarios on cl.IdUsuario equals u.Id
                    join ic in _db.ItemsCarrito.Where(x => x.Activo) on c.Id equals ic.IdCarrito
                    join seg in _db.CarritosAbandonadosSeguimiento.Where(x => x.Activo) on c.Id equals seg.IdCarrito into segJoin
                    from seg in segJoin.DefaultIfEmpty()
                    where c.Activo && !c.ConvertidoAOrden
                    group new { c, cl, u, ic, seg } by new
                    {
                        c.Id,
                        Cliente = cl.Nombres + " " + cl.PrimerApellido,
                        u.Email,
                        c.FechaUltimaActividad,
                        RecordatorioEnviado = seg != null && seg.CorreoRecordatorioEnviado,
                        Recuperado = seg != null && seg.Recuperado
                    } into g
                    orderby g.Key.FechaUltimaActividad descending
                    select new CarritoAbandonadoVm
                    {
                        IdCarrito = g.Key.Id,
                        Cliente = g.Key.Cliente,
                        EmailCliente = g.Key.Email,
                        TotalItems = g.Sum(x => x.ic.Cantidad),
                        MontoEstimado = g.Sum(x => x.ic.Cantidad * x.ic.PrecioUnitarioCapturado),
                        FechaUltimaActividad = g.Key.FechaUltimaActividad,
                        RecordatorioEnviado = g.Key.RecordatorioEnviado,
                        Recuperado = g.Key.Recuperado
                    }
                ).Take(20).ToListAsync();
                vm.CarritosAbandonados = carritosConItems;
                break;
            }
        }

        vm.Paginacion = new PaginacionVm
        {
            PaginaActual = pagina,
            TamanioPagina = tamanio,
            TotalRegistros = totalRegistros,
            ActionName = nameof(Index),
            ParamPagina = "pagina",
            ParamTamanio = "tamanio",
            ExtraRouteValues = new Dictionary<string, string> { ["seccion"] = sec }
        };

        return View(vm);
    }

    private static int ClampPagina(int pagina, int totalRegistros, int tamanio)
    {
        int totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanio));
        return Math.Clamp(pagina, 1, totalPaginas);
    }

    private Task<List<SelectOptionVm>> GetVariantesSelectAsync()
        => (from vs in _db.VariantesSku
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            where vs.Activo
            orderby pm.NombreComercial
            select new SelectOptionVm { Id = vs.Id, Texto = $"{vs.SkuCodigo} — {pm.NombreComercial} (${vs.PrecioBaseMenudeo:N2})" })
            .Take(80).ToListAsync();

    private Task<List<SelectOptionVm>> GetUsuariosSelectAsync()
        => _db.Usuarios.Where(u => u.Activo).OrderBy(u => u.Email)
            .Select(u => new SelectOptionVm { Id = u.Id, Texto = u.Email })
            .Take(80).ToListAsync();

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearCupon(long idCampania, string codigoCupon, long idTipoDescuento, decimal valorDescuento, decimal montoMinimoCompra, int limiteUsosTotales, DateTime fechaExpiracion)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string code = (codigoCupon ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code) || valorDescuento <= 0)
        {
            TempData["MensajeErr"] = "Ingresa código de cupón y valor de descuento válidos.";
            return RedirectToAction(nameof(Index));
        }

        if (await _db.Cupones.AnyAsync(c => c.CodigoCupon == code))
        {
            TempData["MensajeErr"] = $"El cupón '{code}' ya existe.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        var cupon = new Cupones
        {
            IdCampania = idCampania,
            CodigoCupon = code,
            IdTipoDescuento = idTipoDescuento,
            ValorDescuento = valorDescuento,
            MontoMinimoCompra = Math.Max(0, montoMinimoCompra),
            LimiteUsosTotales = Math.Max(1, limiteUsosTotales),
            UsosActuales = 0,
            LimiteUsosPorCliente = 5,
            FechaExpiracion = fechaExpiracion < now ? now.AddDays(30) : fechaExpiracion,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };

        _db.Cupones.Add(cupon);
        await _db.SaveChangesAsync();
        await _audit.RegistrarCambioDatosAsync("promos.cupones", cupon.Id, "INSERT", "{}", $"{{\"codigo\":\"{code}\"}}", "Alta de cupón promocional", uid.Value);

        TempData["MensajeOk"] = $"Cupón '{code}' creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarReglaCupon(long idCupon, long? idCategoriaExcluida, bool soloPrimeraCompra, bool excluyeKitsPromocionales)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var cupon = await _db.Cupones.FirstOrDefaultAsync(c => c.Id == idCupon && c.Activo);
        if (cupon is null)
        {
            TempData["MensajeErr"] = "Cupón no encontrado.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        bool esNuevaRegla = false;
        var regla = await _db.ReglasElegibilidadCupon.FirstOrDefaultAsync(r => r.IdCupon == cupon.Id && r.Activo);
        if (regla is null)
        {
            esNuevaRegla = true;
            regla = new ReglasElegibilidadCupon
            {
                IdCupon = cupon.Id,
                SoloPrimeraCompra = soloPrimeraCompra,
                ExcluyeKitsPromocionales = excluyeKitsPromocionales,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.ReglasElegibilidadCupon.Add(regla);
        }
        else
        {
            regla.SoloPrimeraCompra = soloPrimeraCompra;
            regla.ExcluyeKitsPromocionales = excluyeKitsPromocionales;
            regla.FechaModificacion = now;
            regla.ModificadoPor = uid.Value;
        }

        if (idCategoriaExcluida.HasValue && idCategoriaExcluida.Value > 0)
        {
            bool yaExiste = await _db.CuponesCategoriasExcluidas
                .AnyAsync(ce => ce.Activo && ce.IdCupon == cupon.Id && ce.IdCategoria == idCategoriaExcluida.Value);
            if (!yaExiste)
            {
                _db.CuponesCategoriasExcluidas.Add(new CuponesCategoriasExcluidas
                {
                    IdCupon = cupon.Id,
                    IdCategoria = idCategoriaExcluida.Value,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }
        }

        await _db.SaveChangesAsync();

        // Evitar que el DEFAULT ((1)) de SQL Server sobrescriba ExcluyeKitsPromocionales = false en el INSERT
        if (esNuevaRegla && !excluyeKitsPromocionales)
        {
            regla.ExcluyeKitsPromocionales = false;
            _db.Entry(regla).Property(r => r.ExcluyeKitsPromocionales).IsModified = true;
            await _db.SaveChangesAsync();
        }
        TempData["MensajeOk"] = $"Reglas de elegibilidad actualizadas para cupón '{cupon.CodigoCupon}'.";
        return RedirectToAction(nameof(Index), new { seccion = "cupones" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnviarRecordatorioCarrito(long idCarrito)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var carritoInfo = await (
            from c in _db.Carritos
            join cl in _db.Clientes on c.IdCliente equals cl.Id
            where c.Id == idCarrito && c.Activo
            select new { Carrito = c, IdUsuario = cl.IdUsuario, Nombre = cl.Nombres }
        ).FirstOrDefaultAsync();

        if (carritoInfo is null)
        {
            TempData["MensajeErr"] = "Carrito no encontrado.";
            return RedirectToAction(nameof(Index), new { seccion = "reservas" });
        }

        DateTime now = DateTime.Now;
        decimal monto = await _db.ItemsCarrito
            .Where(ic => ic.Activo && ic.IdCarrito == idCarrito)
            .SumAsync(ic => ic.Cantidad * ic.PrecioUnitarioCapturado);

        var seg = await _db.CarritosAbandonadosSeguimiento.FirstOrDefaultAsync(s => s.Activo && s.IdCarrito == idCarrito);
        if (seg is null)
        {
            _db.CarritosAbandonadosSeguimiento.Add(new CarritosAbandonadosSeguimiento
            {
                IdCarrito = idCarrito,
                CorreoRecordatorioEnviado = true,
                FechaEnvioRecordatorio = now,
                Recuperado = false,
                MontoEstimadoRecuperable = monto,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });
        }
        else
        {
            seg.CorreoRecordatorioEnviado = true;
            seg.FechaEnvioRecordatorio = now;
            seg.MontoEstimadoRecuperable = monto;
            seg.FechaModificacion = now;
            seg.ModificadoPor = uid.Value;
        }

        _db.NotificacionesPushEmail.Add(new NotificacionesPushEmail
        {
            IdUsuarioDestinatario = carritoInfo.IdUsuario,
            TipoCanal = "EMAIL",
            TituloAsunto = "Tu carrito dermatológico te espera en DermaCare",
            CuerpoMensaje = $"Hola {carritoInfo.Nombre}, dejaste artículos por ${monto:N2} en tu carrito. Finaliza tu pedido antes de que venza tu reserva.",
            Enviada = true,
            FechaEnvio = now,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });

        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = $"Recordatorio de carrito abandonado enviado a {carritoInfo.Nombre} (${monto:N2}).";
        return RedirectToAction(nameof(Index), new { seccion = "reservas" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearVentaFlash(long idVarianteSku, decimal precioOfertaFlash, int stockDestinadoFlash, DateTime fechaHoraInicio, DateTime fechaHoraFin)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (precioOfertaFlash <= 0 || stockDestinadoFlash < 1 || fechaHoraFin <= fechaHoraInicio)
        {
            TempData["MensajeErr"] = "Verifica precio oferta, stock y rango de fechas de la venta flash.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        var flash = new VentasFlashHorarias
        {
            IdVarianteSku = idVarianteSku,
            PrecioOfertaFlash = precioOfertaFlash,
            StockDestinadoFlash = stockDestinadoFlash,
            StockVendidoFlash = 0,
            FechaHoraInicio = fechaHoraInicio,
            FechaHoraFin = fechaHoraFin,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };

        _db.VentasFlashHorarias.Add(flash);
        await _db.SaveChangesAsync();
        await _audit.RegistrarCambioDatosAsync("promos.ventas_flash_horarias", flash.Id, "INSERT", "{}", $"{{\"sku_id\":{idVarianteSku},\"precio\":{precioOfertaFlash}}}", "Alta de venta flash horaria", uid.Value);

        TempData["MensajeOk"] = $"Venta flash programada correctamente (${precioOfertaFlash:N2}).";
        return RedirectToAction(nameof(Index), new { seccion = "flash" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearGiftcard(string codigoGiftcard, decimal montoInicial, long idClienteComprador, DateOnly fechaVencimiento)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string code = (codigoGiftcard ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code) || montoInicial <= 0)
        {
            TempData["MensajeErr"] = "Ingresa un código y monto inicial válido para la tarjeta de regalo.";
            return RedirectToAction(nameof(Index));
        }

        if (await _db.TarjetasRegaloGiftcards.AnyAsync(g => g.CodigoGiftcardHash == code))
        {
            TempData["MensajeErr"] = $"Ya existe una giftcard con el código '{code}'.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        var gc = new TarjetasRegaloGiftcards
        {
            CodigoGiftcardHash = code,
            MontoInicial = montoInicial,
            SaldoActual = montoInicial,
            FechaVencimiento = fechaVencimiento < DateOnly.FromDateTime(DateTime.Today) ? DateOnly.FromDateTime(DateTime.Today.AddMonths(12)) : fechaVencimiento,
            IdClienteComprador = idClienteComprador,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };

        _db.TarjetasRegaloGiftcards.Add(gc);
        await _db.SaveChangesAsync();
        await _audit.RegistrarCambioDatosAsync("pagos.tarjetas_regalo_giftcards", gc.Id, "INSERT", "{}", $"{{\"codigo\":\"{code}\",\"monto\":{montoInicial}}}", "Emisión de tarjeta de regalo", uid.Value);

        TempData["MensajeOk"] = $"Giftcard '{code}' emitida con saldo de ${montoInicial:N2}.";
        return RedirectToAction(nameof(Index), new { seccion = "giftcards" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearGwp(string codigoPromocionGwp, string nombrePromocion, decimal montoMinimoRequerido, long idVarianteSkuRegalo, int stockMaximoRegalos)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string code = (codigoPromocionGwp ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(nombrePromocion) || montoMinimoRequerido <= 0)
        {
            TempData["MensajeErr"] = "Completa código, nombre y monto mínimo para el regalo por compra.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        var gwp = new RegalosPorCompraGwp
        {
            CodigoPromocionGwp = code,
            NombrePromocion = nombrePromocion.Trim(),
            MontoMinimoRequerido = montoMinimoRequerido,
            IdVarianteSkuRegalo = idVarianteSkuRegalo,
            FechaInicio = now.AddMinutes(-5),
            FechaFin = now.AddMonths(3),
            StockMaximoRegalos = Math.Max(1, stockMaximoRegalos),
            RegalosEntregados = 0,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };

        _db.RegalosPorCompraGwp.Add(gwp);
        await _db.SaveChangesAsync();
        await _audit.RegistrarCambioDatosAsync("ventas.regalos_por_compra_gwp", gwp.Id, "INSERT", "{}", $"{{\"codigo\":\"{code}\"}}", "Alta de regalo por compra (GWP)", uid.Value);

        TempData["MensajeOk"] = $"Promoción GWP '{nombrePromocion}' registrada.";
        return RedirectToAction(nameof(Index), new { seccion = "gwp" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearPlanSuscripcion(string codigoPlan, string nombrePlan, string descripcion, decimal precioRecurrenteBase, decimal descuentoPorcentualFidelidad)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string code = (codigoPlan ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(nombrePlan) || precioRecurrenteBase <= 0)
        {
            TempData["MensajeErr"] = "Completa código, nombre y precio base del plan.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        var plan = new PlanesSuscripcion
        {
            CodigoPlan = code,
            NombrePlan = nombrePlan.Trim(),
            Descripcion = string.IsNullOrWhiteSpace(descripcion) ? nombrePlan.Trim() : descripcion.Trim(),
            PrecioRecurrenteBase = precioRecurrenteBase,
            DescuentoPorcentualFidelidad = Math.Clamp(descuentoPorcentualFidelidad, 0, 50),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };

        _db.PlanesSuscripcion.Add(plan);
        await _db.SaveChangesAsync();
        await _audit.RegistrarCambioDatosAsync("ventas.planes_suscripcion", plan.Id, "INSERT", "{}", $"{{\"codigo\":\"{code}\"}}", "Alta de plan de suscripción", uid.Value);

        TempData["MensajeOk"] = $"Plan de suscripción '{nombrePlan}' creado.";
        return RedirectToAction(nameof(Index), new { seccion = "planes" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearAfiliado(string codigoAfiliado, long idUsuario, string nombreCanalRedSocial, decimal porcentajeComision, string clabeInterbancaria)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string code = (codigoAfiliado ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(nombreCanalRedSocial) || porcentajeComision <= 0)
        {
            TempData["MensajeErr"] = "Completa código de afiliado, canal y porcentaje de comisión.";
            return RedirectToAction(nameof(Index));
        }

        string clabe = (clabeInterbancaria ?? "012180000000000001").Trim();
        if (clabe.Length > 18) clabe = clabe[..18];

        DateTime now = DateTime.Now;
        var af = new AfiliadosInfluencers
        {
            CodigoAfiliado = code,
            IdUsuario = idUsuario,
            NombreCanalRedSocial = nombreCanalRedSocial.Trim(),
            PorcentajeComision = Math.Clamp(porcentajeComision, 1, 40),
            ClabeInterbancaria = clabe,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };

        _db.AfiliadosInfluencers.Add(af);
        await _db.SaveChangesAsync();
        await _audit.RegistrarCambioDatosAsync("ventas.afiliados_influencers", af.Id, "INSERT", "{}", $"{{\"codigo\":\"{code}\"}}", "Alta de afiliado/influencer", uid.Value);

        TempData["MensajeOk"] = $"Afiliado '{code}' ({porcentajeComision:N1}%) registrado.";
        return RedirectToAction(nameof(Index), new { seccion = "afiliados" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnviarNotificacion(long idUsuarioDestinatario, string tipoCanal, string tituloAsunto, string cuerpoMensaje)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(tituloAsunto) || string.IsNullOrWhiteSpace(cuerpoMensaje))
        {
            TempData["MensajeErr"] = "Escribe título y mensaje para la notificación.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        string canal = string.IsNullOrWhiteSpace(tipoCanal) ? "PUSH" : tipoCanal.Trim().ToUpperInvariant();

        if (idUsuarioDestinatario == 0)
        {
            var userIds = await _db.Usuarios.Where(u => u.Activo).Select(u => u.Id).Take(100).ToListAsync();
            foreach (long targetId in userIds)
            {
                _db.NotificacionesPushEmail.Add(new NotificacionesPushEmail
                {
                    IdUsuarioDestinatario = targetId,
                    TipoCanal = canal,
                    TituloAsunto = tituloAsunto.Trim(),
                    CuerpoMensaje = cuerpoMensaje.Trim(),
                    Enviada = true,
                    FechaEnvio = now,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }
            await _db.SaveChangesAsync();
            TempData["MensajeOk"] = $"Notificación {canal} enviada a {userIds.Count} usuarios activos.";
        }
        else
        {
            _db.NotificacionesPushEmail.Add(new NotificacionesPushEmail
            {
                IdUsuarioDestinatario = idUsuarioDestinatario,
                TipoCanal = canal,
                TituloAsunto = tituloAsunto.Trim(),
                CuerpoMensaje = cuerpoMensaje.Trim(),
                Enviada = true,
                FechaEnvio = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });
            await _db.SaveChangesAsync();
            TempData["MensajeOk"] = $"Notificación {canal} enviada al usuario ID={idUsuarioDestinatario}.";
        }

        return RedirectToAction(nameof(Index), new { seccion = "notificaciones" });
    }

    // =========================================================================
    // PANEL CLIENTE: Lista de deseos, Notificaciones, Suscripciones, Cupones, Giftcards y GWP
    // =========================================================================
    [HttpGet]
    public async Task<IActionResult> MisBeneficios()
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null) return Unauthorized();

        DateTime now = DateTime.Now;
        var vm = new MisBeneficiosVm
        {
            Notificaciones = await _db.NotificacionesPushEmail
                .Where(n => n.Activo && n.IdUsuarioDestinatario == uid.Value)
                .OrderByDescending(n => n.Id)
                .Take(20)
                .Select(n => new NotificacionVm
                {
                    Id = n.Id,
                    Destinatario = User.Identity!.Name ?? "",
                    TipoCanal = n.TipoCanal,
                    TituloAsunto = n.TituloAsunto,
                    CuerpoMensaje = n.CuerpoMensaje,
                    Enviada = n.Enviada,
                    FechaEnvio = n.FechaEnvio
                }).ToListAsync(),

            PlanesDisponibles = await _db.PlanesSuscripcion
                .Where(p => p.Activo)
                .OrderBy(p => p.PrecioRecurrenteBase)
                .Select(p => new PlanSuscripcionVm
                {
                    Id = p.Id,
                    CodigoPlan = p.CodigoPlan,
                    NombrePlan = p.NombrePlan,
                    Descripcion = p.Descripcion,
                    PrecioRecurrenteBase = p.PrecioRecurrenteBase,
                    DescuentoPorcentualFidelidad = p.DescuentoPorcentualFidelidad,
                    Activo = p.Activo
                }).ToListAsync(),

            Frecuencias = await _db.FrecuenciasSuscripcion
                .Where(f => f.Activo)
                .OrderBy(f => f.IntervaloDias)
                .Select(f => new SelectOptionVm { Id = f.Id, Texto = $"{f.Nombre} (cada {f.IntervaloDias} días)" })
                .ToListAsync(),

            CuponesVigentes = await (
                from c in _db.Cupones
                join td in _db.TiposDescuento on c.IdTipoDescuento equals td.Id
                where c.Activo && c.FechaExpiracion > now && c.UsosActuales < c.LimiteUsosTotales
                orderby c.ValorDescuento descending
                select new CuponVm
                {
                    Id = c.Id,
                    CodigoCupon = c.CodigoCupon,
                    TipoDescuento = td.Nombre,
                    ValorDescuento = c.ValorDescuento,
                    MontoMinimoCompra = c.MontoMinimoCompra,
                    FechaExpiracion = c.FechaExpiracion,
                    Activo = c.Activo
                }
            ).Take(10).ToListAsync(),

            RegalosVigentes = await (
                from g in _db.RegalosPorCompraGwp
                join vs in _db.VariantesSku on g.IdVarianteSkuRegalo equals vs.Id
                join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                where g.Activo && g.FechaInicio <= now && g.FechaFin >= now && g.RegalosEntregados < g.StockMaximoRegalos
                orderby g.MontoMinimoRequerido
                select new GwpPromoVm
                {
                    Id = g.Id,
                    CodigoPromocionGwp = g.CodigoPromocionGwp,
                    NombrePromocion = g.NombrePromocion,
                    MontoMinimoRequerido = g.MontoMinimoRequerido,
                    ProductoRegalo = pm.NombreComercial,
                    SkuRegalo = vs.SkuCodigo
                }
            ).ToListAsync()
        };

        if (cid.HasValue)
        {
            var deseosRaw = await _db.ListasDeseos
                .Where(l => l.Activo && l.IdCliente == cid.Value)
                .OrderByDescending(l => l.Id)
                .ToListAsync();

            vm.ListaDeseos = deseosRaw.Select(l => new ListaDeseoItemVm
            {
                Id = l.Id,
                IdVarianteSku = long.TryParse(l.TokenCompartir, out long skuId) ? skuId : null,
                NombreLista = l.NombreLista,
                EsPublica = l.EsPublica,
                FechaCreacion = l.FechaCreacion
            }).ToList();

            vm.MisSuscripciones = await (
                from s in _db.SuscripcionesCliente
                join p in _db.PlanesSuscripcion on s.IdPlanSuscripcion equals p.Id
                join f in _db.FrecuenciasSuscripcion on s.IdFrecuenciaSuscripcion equals f.Id
                where s.Activo && s.IdCliente == cid.Value
                orderby s.Id descending
                select new SuscripcionClienteVm
                {
                    Id = s.Id,
                    FolioSuscripcion = s.FolioSuscripcion,
                    NombrePlan = p.NombrePlan,
                    Frecuencia = f.Nombre,
                    PrecioRecurrenteBase = p.PrecioRecurrenteBase,
                    FechaInicio = s.FechaInicio,
                    ProximaFechaCobro = s.ProximaFechaCobro,
                    EstadoSuscripcion = s.EstadoSuscripcion
                }
            ).ToListAsync();

            var subIds = vm.MisSuscripciones.Select(s => s.Id).ToList();
            if (subIds.Count > 0)
            {
                vm.CalendarioEntregas = await (
                    from ce in _db.SuscripcionesCalendarioEntregas
                    join sc in _db.SuscripcionesCliente on ce.IdSuscripcionCliente equals sc.Id
                    where ce.Activo && subIds.Contains(ce.IdSuscripcionCliente)
                    orderby ce.FechaProgramadaDespacho
                    select new SuscripcionEntregaVm
                    {
                        Id = ce.Id,
                        FolioSuscripcion = sc.FolioSuscripcion,
                        NumeroCicloPeriodo = ce.NumeroCicloPeriodo,
                        FechaProgramadaDespacho = ce.FechaProgramadaDespacho,
                        EstadoDespacho = ce.EstadoDespacho
                    }
                ).ToListAsync();

                vm.ItemsSuscripcion = await (
                    from si in _db.SuscripcionesItems
                    join sc in _db.SuscripcionesCliente on si.IdSuscripcionCliente equals sc.Id
                    join vs in _db.VariantesSku on si.IdVarianteSku equals vs.Id
                    join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                    where si.Activo && subIds.Contains(si.IdSuscripcionCliente)
                    select new SuscripcionItemVm
                    {
                        FolioSuscripcion = sc.FolioSuscripcion,
                        Producto = pm.NombreComercial,
                        SkuCodigo = vs.SkuCodigo,
                        Cantidad = si.Cantidad,
                        PrecioCongelado = si.PrecioCongeladoSuscripcion
                    }
                ).ToListAsync();
            }

            vm.MisGiftcards = await _db.TarjetasRegaloGiftcards
                .Where(g => g.Activo && g.IdClienteComprador == cid.Value)
                .OrderByDescending(g => g.Id)
                .Select(g => new GiftcardVm
                {
                    Id = g.Id,
                    CodigoReferencia = g.CodigoGiftcardHash,
                    MontoInicial = g.MontoInicial,
                    SaldoActual = g.SaldoActual,
                    FechaVencimiento = g.FechaVencimiento,
                    Activo = g.Activo
                }).ToListAsync();

            var wallet = await _db.BilleteraElectronica
                .FirstOrDefaultAsync(b => b.Activo && b.IdCliente == cid.Value);
            if (wallet is not null)
            {
                vm.SaldoBilletera = wallet.SaldoDisponible;
                vm.SaldoBloqueadoBilletera = wallet.SaldoBloqueadoRetenido;
                vm.MovimientosBilletera = await _db.MovimientosBilletera
                    .Where(m => m.Activo && m.IdBilletera == wallet.Id)
                    .OrderByDescending(m => m.Id)
                    .Take(10)
                    .Select(m => new MovimientoBilleteraVm
                    {
                        Id = m.Id,
                        TipoMovimiento = m.TipoMovimiento,
                        Monto = m.Monto,
                        SaldoPosterior = m.SaldoPosterior,
                        DescripcionMotivo = m.DescripcionMotivo,
                        FechaCreacion = m.FechaCreacion
                    }).ToListAsync();
            }
        }

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarListaDeseos(long idVarianteSku)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null)
        {
            TempData["MensajeErr"] = "Inicia sesión como cliente para guardar productos en tu Lista de Deseos.";
            return RedirectToAction("Index", "Catalogo");
        }

        var prod = await (
            from vs in _db.VariantesSku
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            where vs.Id == idVarianteSku && vs.Activo
            select new { vs.Id, vs.SkuCodigo, pm.NombreComercial }
        ).FirstOrDefaultAsync();

        if (prod is null)
        {
            TempData["MensajeErr"] = "Producto no encontrado.";
            return RedirectToAction("Index", "Catalogo");
        }

        string tokenSku = prod.Id.ToString();
        bool yaExiste = await _db.ListasDeseos.AnyAsync(l => l.Activo && l.IdCliente == cid.Value && l.TokenCompartir == tokenSku);
        if (yaExiste)
        {
            TempData["MensajeOk"] = $"'{prod.NombreComercial}' ya está en tu Lista de Deseos.";
            return RedirectToAction("Index", "Catalogo");
        }

        string titulo = $"{prod.NombreComercial} ({prod.SkuCodigo})";
        if (titulo.Length > 80) titulo = titulo[..80];

        _db.ListasDeseos.Add(new ListasDeseos
        {
            IdCliente = cid.Value,
            NombreLista = titulo,
            EsPublica = false,
            TokenCompartir = tokenSku,
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Guardado en tu Lista de Deseos: {prod.NombreComercial}.";
        return RedirectToAction("Index", "Catalogo");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuitarListaDeseos(long idLista)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null) return Unauthorized();

        var item = await _db.ListasDeseos.FirstOrDefaultAsync(l => l.Id == idLista && l.IdCliente == cid.Value && l.Activo);
        if (item is not null)
        {
            DateTime now = DateTime.Now;
            item.Activo = false;
            item.FechaBaja = now;
            item.EliminadoPor = uid.Value;
            item.FechaModificacion = now;
            item.ModificadoPor = uid.Value;
            await _db.SaveChangesAsync();
            TempData["MensajeOk"] = "Producto retirado de tu Lista de Deseos.";
        }

        return RedirectToAction(nameof(MisBeneficios));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SuscribirsePlan(long idPlanSuscripcion, long idFrecuenciaSuscripcion)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null)
        {
            TempData["MensajeErr"] = "Solo cuentas de cliente pueden activar suscripciones.";
            return RedirectToAction(nameof(MisBeneficios));
        }

        var plan = await _db.PlanesSuscripcion.FirstOrDefaultAsync(p => p.Id == idPlanSuscripcion && p.Activo);
        var freq = await _db.FrecuenciasSuscripcion.FirstOrDefaultAsync(f => f.Id == idFrecuenciaSuscripcion && f.Activo);
        if (plan is null || freq is null)
        {
            TempData["MensajeErr"] = "Plan o frecuencia no disponible.";
            return RedirectToAction(nameof(MisBeneficios));
        }

        DateTime now = DateTime.Now;
        long? dirId = await _db.Direcciones
            .Where(d => d.IdCliente == cid.Value && d.Activo)
            .OrderByDescending(d => d.EsPredeterminadaEnvio)
            .Select(d => (long?)d.Id)
            .FirstOrDefaultAsync();

        if (!dirId.HasValue)
        {
            var d = new Direcciones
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
            _db.Direcciones.Add(d);
            await _db.SaveChangesAsync();
            dirId = d.Id;
        }

        long? metodoTokId = await _db.MetodosPagoTokenizados
            .Where(m => m.IdCliente == cid.Value && m.Activo)
            .Select(m => (long?)m.Id)
            .FirstOrDefaultAsync();

        if (!metodoTokId.HasValue)
        {
            var m = new MetodosPagoTokenizados
            {
                IdCliente = cid.Value,
                PasarelaEmisor = "STRIPE",
                TokenTarjetaPasarela = $"tok_sub_{Guid.NewGuid():N}"[..24],
                MarcaTarjeta = "VISA",
                UltimosCuatroDigitos = "4242",
                MesExpiracion = 12,
                AnioExpiracion = DateTime.Today.Year + 2,
                TitularTarjetaHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes($"CLIENTE-{cid.Value}"))),
                EsPredeterminada = true,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.MetodosPagoTokenizados.Add(m);
            await _db.SaveChangesAsync();
            metodoTokId = m.Id;
        }

        string folio = $"SUB-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        var subNueva = new SuscripcionesCliente
        {
            FolioSuscripcion = folio,
            IdCliente = cid.Value,
            IdPlanSuscripcion = plan.Id,
            IdFrecuenciaSuscripcion = freq.Id,
            IdDireccionEntrega = dirId.Value,
            IdMetodoTokenizado = metodoTokId.Value,
            FechaInicio = DateOnly.FromDateTime(DateTime.Today),
            ProximaFechaCobro = DateOnly.FromDateTime(DateTime.Today.AddDays(freq.IntervaloDias)),
            EstadoSuscripcion = "ACTIVA",
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };
        _db.SuscripcionesCliente.Add(subNueva);
        await _db.SaveChangesAsync();

        var skuPrincipal = await _db.VariantesSku.Where(v => v.Activo).OrderBy(v => v.Id).FirstOrDefaultAsync();
        if (skuPrincipal is not null)
        {
            _db.SuscripcionesItems.Add(new SuscripcionesItems
            {
                IdSuscripcionCliente = subNueva.Id,
                IdVarianteSku = skuPrincipal.Id,
                Cantidad = 1,
                PrecioCongeladoSuscripcion = Math.Round(plan.PrecioRecurrenteBase * (1m - (plan.DescuentoPorcentualFidelidad / 100m)), 2),
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });
        }

        for (int ciclo = 1; ciclo <= 3; ciclo++)
        {
            _db.SuscripcionesCalendarioEntregas.Add(new SuscripcionesCalendarioEntregas
            {
                IdSuscripcionCliente = subNueva.Id,
                FechaProgramadaDespacho = DateOnly.FromDateTime(DateTime.Today.AddDays(freq.IntervaloDias * ciclo)),
                NumeroCicloPeriodo = ciclo,
                EstadoDespacho = "PROGRAMADO",
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });
        }

        _db.SuscripcionesBitacoraEstados.Add(new SuscripcionesBitacoraEstados
        {
            IdSuscripcionCliente = subNueva.Id,
            EstadoAnterior = "NUEVA",
            EstadoNuevo = "ACTIVA",
            MotivoCambio = $"Alta inicial en plan '{plan.NombrePlan}'",
            FechaCambio = now,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });

        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = $"Suscripción {folio} activada al plan '{plan.NombrePlan}' con 3 ciclos programados.";
        return RedirectToAction(nameof(MisBeneficios));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstadoSuscripcion(long idSuscripcion, string estado)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null) return Unauthorized();

        string target = (estado ?? string.Empty).Trim().ToUpperInvariant();
        if (target is not ("ACTIVA" or "PAUSADA" or "CANCELADA"))
            return RedirectToAction(nameof(MisBeneficios));

        var sub = await _db.SuscripcionesCliente.FirstOrDefaultAsync(s => s.Id == idSuscripcion && s.IdCliente == cid.Value && s.Activo);
        if (sub is not null)
        {
            string anterior = sub.EstadoSuscripcion;
            DateTime now = DateTime.Now;
            sub.EstadoSuscripcion = target;
            sub.FechaModificacion = now;
            sub.ModificadoPor = uid.Value;

            _db.SuscripcionesBitacoraEstados.Add(new SuscripcionesBitacoraEstados
            {
                IdSuscripcionCliente = sub.Id,
                EstadoAnterior = anterior,
                EstadoNuevo = target,
                MotivoCambio = "Actualización solicitada por el cliente en portal",
                FechaCambio = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            await _db.SaveChangesAsync();
            TempData["MensajeOk"] = $"Suscripción {sub.FolioSuscripcion} actualizada de '{anterior}' a '{target}'.";
        }

        return RedirectToAction(nameof(MisBeneficios));
    }
}
