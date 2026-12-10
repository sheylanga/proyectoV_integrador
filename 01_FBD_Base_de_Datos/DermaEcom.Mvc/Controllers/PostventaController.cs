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
public sealed class PostventaController : Controller
{
    private readonly DermaEcomDbContext _db;
    private readonly AuditService _audit;

    public PostventaController(DermaEcomDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,AUDITOR_COFEPRIS,DERMOCONSULTOR")]
    public async Task<IActionResult> Index(string seccion = "tickets", int pagina = 1, int tamanio = 10)
    {
        tamanio = tamanio is 10 or 15 or 25 or 50 ? tamanio : 10;
        string sec = (seccion ?? "tickets").Trim().ToLowerInvariant();
        if (sec is not ("tickets" or "rma" or "farmacovigilancia"))
            sec = "tickets";

        var vm = new PostventaIndexVm { SeccionActiva = sec };
        int totalRegistros = 0;

        switch (sec)
        {
            case "tickets":
            {
                var q =
                    from t in _db.TicketsSoporte
                    join c in _db.Clientes on t.IdCliente equals c.Id
                    where t.Activo
                    orderby t.Id descending
                    select new TicketResumenVm
                    {
                        Id = t.Id,
                        FolioTicket = t.FolioTicket,
                        Cliente = c.Nombres + " " + c.PrimerApellido,
                        Asunto = t.Asunto,
                        CategoriaTicket = t.CategoriaTicket,
                        Prioridad = t.Prioridad,
                        EstadoTicket = t.EstadoTicket,
                        TotalMensajes = _db.TicketsMensajes.Count(m => m.Activo && m.IdTicket == t.Id),
                        UltimoMensaje = _db.TicketsMensajes
                            .Where(m => m.Activo && m.IdTicket == t.Id)
                            .OrderByDescending(m => m.Id)
                            .Select(m => m.MensajeCuerpo)
                            .FirstOrDefault(),
                        FechaCreacion = t.FechaCreacion
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Tickets = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                vm.TicketsSelect = vm.Tickets
                    .Select(t => new SelectOptionVm { Id = t.Id, Texto = $"{t.FolioTicket} — {t.Asunto} ({t.EstadoTicket})" })
                    .ToList();
                vm.ClientesSelect = await GetClientesSelectAsync();
                break;
            }

            case "rma":
            {
                var q =
                    from rd in _db.RmaDetalles
                    join s in _db.SolicitudesRma on rd.IdSolicitudRma equals s.Id
                    join od in _db.OrdenesDetalles on rd.IdOrdenDetalle equals od.Id
                    join o in _db.Ordenes on od.IdOrden equals o.Id
                    join vs in _db.VariantesSku on od.IdVarianteSku equals vs.Id
                    join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                    join ins in _db.InspeccionSanitariaRetorno.Where(x => x.Activo) on rd.Id equals ins.IdRmaDetalle into insJoin
                    from ins in insJoin.DefaultIfEmpty()
                    where rd.Activo && s.Activo
                    orderby rd.Id descending
                    select new RmaInspeccionVm
                    {
                        IdRmaDetalle = rd.Id,
                        FolioRma = s.FolioRma,
                        FolioOrden = o.FolioOrden,
                        Producto = pm.NombreComercial,
                        SkuCodigo = vs.SkuCodigo,
                        CantidadDevuelta = rd.CantidadDevuelta,
                        SelloAbierto = ins != null ? (bool?)ins.SelloSeguridadFueAbierto : null,
                        PorcentajeUsado = ins != null ? (decimal?)ins.ContenidoUsadoPorcentaje : null,
                        DestinoSanitario = ins != null ? ins.DestinoSanitarioAutorizado : null,
                        DictamenAuditor = ins != null ? ins.DictamenAuditor : null
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.RmaInspecciones = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                vm.SolicitudesRmaSelect = await _db.SolicitudesRma.Where(s => s.Activo).OrderByDescending(s => s.Id)
                    .Select(s => new SelectOptionVm { Id = s.Id, Texto = $"{s.FolioRma} ({s.EstadoRma})" })
                    .Take(60).ToListAsync();

                vm.OrdenesDetallesSelect = await (
                    from od in _db.OrdenesDetalles
                    join o in _db.Ordenes on od.IdOrden equals o.Id
                    join vs in _db.VariantesSku on od.IdVarianteSku equals vs.Id
                    where od.Activo && o.Activo
                    orderby od.Id descending
                    select new SelectOptionVm { Id = od.Id, Texto = $"{o.FolioOrden} · {vs.SkuCodigo} (x{od.CantidadComprada})" }
                ).Take(60).ToListAsync();

                vm.RmaDetallesSelect = await (
                    from rd in _db.RmaDetalles
                    join s in _db.SolicitudesRma on rd.IdSolicitudRma equals s.Id
                    join od in _db.OrdenesDetalles on rd.IdOrdenDetalle equals od.Id
                    join vs in _db.VariantesSku on od.IdVarianteSku equals vs.Id
                    where rd.Activo
                    orderby rd.Id descending
                    select new SelectOptionVm { Id = rd.Id, Texto = $"{s.FolioRma} · {vs.SkuCodigo} (x{rd.CantidadDevuelta})" }
                ).Take(60).ToListAsync();
                break;
            }

            case "farmacovigilancia":
            {
                var q =
                    from rf in _db.ReportesFarmacovigilancia
                    join c in _db.Clientes on rf.IdCliente equals c.Id
                    join pm in _db.ProductosMaestros on rf.IdProducto equals pm.Id
                    join l in _db.LotesFabricacionSanitaria on rf.IdLote equals l.Id
                    where rf.Activo
                    orderby rf.Id descending
                    select new FarmacovigilanciaVm
                    {
                        Id = rf.Id,
                        FolioCofeprisRam = rf.FolioCofeprisRam,
                        Cliente = c.Nombres + " " + c.PrimerApellido,
                        Producto = pm.NombreComercial,
                        NumeroLote = l.NumeroLoteFabricante,
                        SintomasReaccionAdversa = rf.SintomasReaccionAdversa,
                        RequirioAtencionHospitalaria = rf.RequirioAtencionHospitalaria,
                        FechaAparicionSintomas = rf.FechaAparicionSintomas,
                        NotificadoAAutoridadSanitaria = rf.NotificadoAAutoridadSanitaria
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.ReportesRam = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                vm.ClientesSelect = await GetClientesSelectAsync();
                vm.ProductosSelect = await GetProductosSelectAsync();
                vm.LotesSelect = await GetLotesSelectAsync();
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

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,AUDITOR_COFEPRIS,DERMOCONSULTOR")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearTicketAdmin(long idCliente, string asunto, string categoriaTicket, string prioridad, string mensajeInicial)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(asunto) || string.IsNullOrWhiteSpace(mensajeInicial))
        {
            TempData["MensajeErr"] = "Completa asunto y mensaje inicial del ticket.";
            return RedirectToAction(nameof(Index), new { seccion = "tickets" });
        }

        await CrearTicketInternalAsync(idCliente, uid.Value, asunto, categoriaTicket, prioridad, mensajeInicial);
        TempData["MensajeOk"] = "Ticket de soporte creado.";
        return RedirectToAction(nameof(Index), new { seccion = "tickets" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,AUDITOR_COFEPRIS,DERMOCONSULTOR")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResponderTicketAdmin(long idTicket, string mensajeCuerpo, string estadoTicket)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var ticket = await _db.TicketsSoporte.FirstOrDefaultAsync(t => t.Id == idTicket && t.Activo);
        if (ticket is null || string.IsNullOrWhiteSpace(mensajeCuerpo))
        {
            TempData["MensajeErr"] = "Ticket o mensaje inválido.";
            return RedirectToAction(nameof(Index), new { seccion = "tickets" });
        }

        DateTime now = DateTime.Now;
        ticket.EstadoTicket = string.IsNullOrWhiteSpace(estadoTicket) ? "EN_PROCESO" : estadoTicket.Trim().ToUpperInvariant();
        ticket.FechaModificacion = now;
        ticket.ModificadoPor = uid.Value;

        _db.TicketsMensajes.Add(new TicketsMensajes
        {
            IdTicket = ticket.Id,
            IdUsuarioEmisor = uid.Value,
            MensajeCuerpo = mensajeCuerpo.Trim(),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });

        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = $"Respuesta registrada en {ticket.FolioTicket} ({ticket.EstadoTicket}).";
        return RedirectToAction(nameof(Index), new { seccion = "tickets" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,AUDITOR_COFEPRIS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarRmaDetalle(long idSolicitudRma, long idOrdenDetalle, int cantidadDevuelta)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        _db.RmaDetalles.Add(new RmaDetalles
        {
            IdSolicitudRma = idSolicitudRma,
            IdOrdenDetalle = idOrdenDetalle,
            CantidadDevuelta = Math.Max(1, cantidadDevuelta),
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = "Detalle de producto vinculado a la solicitud RMA.";
        return RedirectToAction(nameof(Index), new { seccion = "rma" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,AUDITOR_COFEPRIS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarInspeccionRetorno(long idRmaDetalle, bool selloSeguridadFueAbierto, decimal contenidoUsadoPorcentaje, string destinoSanitarioAutorizado, string dictamenAuditor)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(dictamenAuditor))
        {
            TempData["MensajeErr"] = "Escribe el dictamen del auditor sanitario.";
            return RedirectToAction(nameof(Index), new { seccion = "rma" });
        }

        DateTime now = DateTime.Now;
        var insp = new InspeccionSanitariaRetorno
        {
            IdRmaDetalle = idRmaDetalle,
            SelloSeguridadFueAbierto = selloSeguridadFueAbierto,
            ContenidoUsadoPorcentaje = Math.Clamp(contenidoUsadoPorcentaje, 0m, 100m),
            DestinoSanitarioAutorizado = string.IsNullOrWhiteSpace(destinoSanitarioAutorizado) ? "CUARENTENA_QA" : destinoSanitarioAutorizado.Trim().ToUpperInvariant(),
            DictamenAuditor = dictamenAuditor.Trim(),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };
        _db.InspeccionSanitariaRetorno.Add(insp);
        await _db.SaveChangesAsync();

        await _audit.RegistrarCambioDatosAsync("postventa.inspeccion_sanitaria_retorno", insp.Id, "INSERT", "{}", $"{{\"destino\":\"{insp.DestinoSanitarioAutorizado}\"}}", "Dictamen sanitario de retorno RMA", uid.Value);
        TempData["MensajeOk"] = $"Inspección de retorno registrada ({insp.DestinoSanitarioAutorizado}).";
        return RedirectToAction(nameof(Index), new { seccion = "rma" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,AUDITOR_COFEPRIS,DERMOCONSULTOR")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarReporteRamAdmin(long idCliente, long idProducto, long idLote, string sintomasReaccionAdversa, DateOnly fechaAparicionSintomas, bool requirioAtencionHospitalaria, bool notificadoAAutoridadSanitaria)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(sintomasReaccionAdversa))
        {
            TempData["MensajeErr"] = "Describe los síntomas de la reacción adversa.";
            return RedirectToAction(nameof(Index), new { seccion = "farmacovigilancia" });
        }

        string folio = await CrearReporteRamInternalAsync(idCliente, uid.Value, idProducto, idLote, sintomasReaccionAdversa, fechaAparicionSintomas, requirioAtencionHospitalaria, notificadoAAutoridadSanitaria);
        TempData["MensajeOk"] = $"Reporte de farmacovigilancia {folio} registrado.";
        return RedirectToAction(nameof(Index), new { seccion = "farmacovigilancia" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,AUDITOR_COFEPRIS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NotificarCofepris(long idReporte)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var rep = await _db.ReportesFarmacovigilancia.FirstOrDefaultAsync(r => r.Id == idReporte && r.Activo);
        if (rep is not null)
        {
            rep.NotificadoAAutoridadSanitaria = true;
            rep.FechaModificacion = DateTime.Now;
            rep.ModificadoPor = uid.Value;
            await _db.SaveChangesAsync();
            await _audit.RegistrarEventoSeguridadAsync(2, uid.Value, HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1", Request.Headers.UserAgent.ToString(), "COFEPRIS_RAM_NOTIF", $"Reporte {rep.FolioCofeprisRam} notificado a autoridad sanitaria.");
            TempData["MensajeOk"] = $"Reporte {rep.FolioCofeprisRam} marcado como notificado a COFEPRIS.";
        }

        return RedirectToAction(nameof(Index), new { seccion = "farmacovigilancia" });
    }

    // =========================================================================
    // PORTAL DEL CLIENTE: Mis Tickets y Reportes de Farmacovigilancia
    // =========================================================================
    [HttpGet]
    public async Task<IActionResult> MiSoporte()
    {
        long? cid = User.GetClienteId();
        var vm = new MiSoporteVm
        {
            ProductosSelect = await GetProductosSelectAsync(),
            LotesSelect = await GetLotesSelectAsync()
        };

        if (cid.HasValue)
        {
            var tickets = await _db.TicketsSoporte
                .Where(t => t.Activo && t.IdCliente == cid.Value)
                .OrderByDescending(t => t.Id)
                .Take(20)
                .ToListAsync();

            var ticketIds = tickets.Select(t => t.Id).ToList();
            var mensajes = await (
                from m in _db.TicketsMensajes
                join u in _db.Usuarios on m.IdUsuarioEmisor equals u.Id
                where m.Activo && ticketIds.Contains(m.IdTicket)
                orderby m.Id
                select new { m.IdTicket, Emisor = u.Email, m.MensajeCuerpo, m.FechaCreacion }
            ).ToListAsync();

            vm.MisTickets = tickets.Select(t => new TicketResumenVm
            {
                Id = t.Id,
                FolioTicket = t.FolioTicket,
                Asunto = t.Asunto,
                CategoriaTicket = t.CategoriaTicket,
                Prioridad = t.Prioridad,
                EstadoTicket = t.EstadoTicket,
                FechaCreacion = t.FechaCreacion,
                Mensajes = mensajes.Where(m => m.IdTicket == t.Id)
                    .Select(m => new TicketMensajeVm { Emisor = m.Emisor, MensajeCuerpo = m.MensajeCuerpo, FechaCreacion = m.FechaCreacion })
                    .ToList()
            }).ToList();

            vm.MisReportesRam = await (
                from rf in _db.ReportesFarmacovigilancia
                join pm in _db.ProductosMaestros on rf.IdProducto equals pm.Id
                join l in _db.LotesFabricacionSanitaria on rf.IdLote equals l.Id
                where rf.Activo && rf.IdCliente == cid.Value
                orderby rf.Id descending
                select new FarmacovigilanciaVm
                {
                    Id = rf.Id,
                    FolioCofeprisRam = rf.FolioCofeprisRam,
                    Producto = pm.NombreComercial,
                    NumeroLote = l.NumeroLoteFabricante,
                    SintomasReaccionAdversa = rf.SintomasReaccionAdversa,
                    RequirioAtencionHospitalaria = rf.RequirioAtencionHospitalaria,
                    FechaAparicionSintomas = rf.FechaAparicionSintomas,
                    NotificadoAAutoridadSanitaria = rf.NotificadoAAutoridadSanitaria
                }
            ).Take(20).ToListAsync();
        }

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearTicketCliente(string asunto, string categoriaTicket, string prioridad, string mensajeInicial)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null)
        {
            TempData["MensajeErr"] = "Inicia sesión con cuenta de cliente para abrir un ticket.";
            return RedirectToAction(nameof(MiSoporte));
        }

        if (string.IsNullOrWhiteSpace(asunto) || string.IsNullOrWhiteSpace(mensajeInicial))
        {
            TempData["MensajeErr"] = "Completa asunto y descripción de tu consulta.";
            return RedirectToAction(nameof(MiSoporte));
        }

        string folio = await CrearTicketInternalAsync(cid.Value, uid.Value, asunto, categoriaTicket, prioridad, mensajeInicial);
        TempData["MensajeOk"] = $"Ticket {folio} abierto. Nuestro equipo te responderá pronto.";
        return RedirectToAction(nameof(MiSoporte));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResponderTicketCliente(long idTicket, string mensajeCuerpo)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null) return Unauthorized();

        var ticket = await _db.TicketsSoporte.FirstOrDefaultAsync(t => t.Id == idTicket && t.IdCliente == cid.Value && t.Activo);
        if (ticket is not null && !string.IsNullOrWhiteSpace(mensajeCuerpo))
        {
            DateTime now = DateTime.Now;
            _db.TicketsMensajes.Add(new TicketsMensajes
            {
                IdTicket = ticket.Id,
                IdUsuarioEmisor = uid.Value,
                MensajeCuerpo = mensajeCuerpo.Trim(),
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });
            ticket.FechaModificacion = now;
            ticket.ModificadoPor = uid.Value;
            await _db.SaveChangesAsync();
            TempData["MensajeOk"] = $"Mensaje enviado en {ticket.FolioTicket}.";
        }

        return RedirectToAction(nameof(MiSoporte));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearReporteRamCliente(long idProducto, long idLote, string sintomasReaccionAdversa, DateOnly fechaAparicionSintomas, bool requirioAtencionHospitalaria)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null)
        {
            TempData["MensajeErr"] = "Inicia sesión con cuenta de cliente para reportar una reacción adversa.";
            return RedirectToAction(nameof(MiSoporte));
        }

        if (string.IsNullOrWhiteSpace(sintomasReaccionAdversa))
        {
            TempData["MensajeErr"] = "Describe los síntomas presentados.";
            return RedirectToAction(nameof(MiSoporte));
        }

        string folio = await CrearReporteRamInternalAsync(cid.Value, uid.Value, idProducto, idLote, sintomasReaccionAdversa, fechaAparicionSintomas, requirioAtencionHospitalaria, false);
        TempData["MensajeOk"] = $"Reporte sanitario {folio} enviado a Farmacovigilancia.";
        return RedirectToAction(nameof(MiSoporte));
    }

    private async Task<string> CrearTicketInternalAsync(long idCliente, long uid, string asunto, string categoria, string prioridad, string mensajeInicial)
    {
        DateTime now = DateTime.Now;
        string folio = $"TCK-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        var ticket = new TicketsSoporte
        {
            FolioTicket = folio,
            IdCliente = idCliente,
            Asunto = asunto.Trim(),
            CategoriaTicket = string.IsNullOrWhiteSpace(categoria) ? "CONSULTA" : categoria.Trim().ToUpperInvariant(),
            Prioridad = string.IsNullOrWhiteSpace(prioridad) ? "MEDIA" : prioridad.Trim().ToUpperInvariant(),
            EstadoTicket = "ABIERTO",
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid
        };
        _db.TicketsSoporte.Add(ticket);
        await _db.SaveChangesAsync();

        _db.TicketsMensajes.Add(new TicketsMensajes
        {
            IdTicket = ticket.Id,
            IdUsuarioEmisor = uid,
            MensajeCuerpo = mensajeInicial.Trim(),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid
        });
        await _db.SaveChangesAsync();
        return folio;
    }

    private async Task<string> CrearReporteRamInternalAsync(long idCliente, long uid, long idProducto, long idLote, string sintomas, DateOnly fechaAparicion, bool hospital, bool notificado)
    {
        DateTime now = DateTime.Now;
        string folio = $"RAM-COF-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        _db.ReportesFarmacovigilancia.Add(new ReportesFarmacovigilancia
        {
            FolioCofeprisRam = folio,
            IdCliente = idCliente,
            IdProducto = idProducto,
            IdLote = idLote,
            SintomasReaccionAdversa = sintomas.Trim(),
            RequirioAtencionHospitalaria = hospital,
            FechaAparicionSintomas = fechaAparicion > DateOnly.FromDateTime(DateTime.Today) ? DateOnly.FromDateTime(DateTime.Today) : fechaAparicion,
            NotificadoAAutoridadSanitaria = notificado,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid
        });
        await _db.SaveChangesAsync();
        return folio;
    }

    private static int ClampPagina(int pagina, int totalRegistros, int tamanio)
    {
        int totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanio));
        return Math.Clamp(pagina, 1, totalPaginas);
    }

    private Task<List<SelectOptionVm>> GetClientesSelectAsync()
        => _db.Clientes.Where(c => c.Activo).OrderBy(c => c.Nombres)
            .Select(c => new SelectOptionVm { Id = c.Id, Texto = $"{c.Nombres} {c.PrimerApellido} (ID: {c.Id})" })
            .Take(80).ToListAsync();

    private Task<List<SelectOptionVm>> GetProductosSelectAsync()
        => _db.ProductosMaestros.Where(p => p.Activo).OrderBy(p => p.NombreComercial)
            .Select(p => new SelectOptionVm { Id = p.Id, Texto = $"{p.CodigoProducto} — {p.NombreComercial}" })
            .Take(80).ToListAsync();

    private Task<List<SelectOptionVm>> GetLotesSelectAsync()
        => (from l in _db.LotesFabricacionSanitaria
            join vs in _db.VariantesSku on l.IdVarianteSku equals vs.Id
            where l.Activo
            orderby l.Id descending
            select new SelectOptionVm { Id = l.Id, Texto = $"{l.NumeroLoteFabricante} ({vs.SkuCodigo})" })
            .Take(80).ToListAsync();
}
