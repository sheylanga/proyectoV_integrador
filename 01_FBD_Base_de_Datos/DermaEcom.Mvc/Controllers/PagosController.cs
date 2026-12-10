using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Helpers;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Models.ViewModels;
using DermaEcom.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Controllers;

[Authorize(Roles = "ADMIN,FACTURACION")]
public sealed class PagosController : Controller
{
    private readonly DermaEcomDbContext _db;
    private readonly AuditService _audit;

    public PagosController(DermaEcomDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string seccion = "billeteras", int pagina = 1, int tamanio = 10)
    {
        tamanio = tamanio is 10 or 15 or 25 or 50 ? tamanio : 10;
        string sec = (seccion ?? "billeteras").Trim().ToLowerInvariant();
        if (sec is not ("billeteras" or "antifraude" or "reembolsos" or "pasarelas"))
            sec = "billeteras";

        var vm = new PagosIndexVm { SeccionActiva = sec };
        int totalRegistros = 0;

        switch (sec)
        {
            case "billeteras":
            {
                var q =
                    from b in _db.BilleteraElectronica
                    join c in _db.Clientes on b.IdCliente equals c.Id
                    where b.Activo
                    orderby b.SaldoDisponible descending, b.Id descending
                    select new BilleteraResumenVm
                    {
                        Id = b.Id,
                        IdCliente = b.IdCliente,
                        Cliente = c.Nombres + " " + c.PrimerApellido,
                        SaldoDisponible = b.SaldoDisponible,
                        SaldoBloqueadoRetenido = b.SaldoBloqueadoRetenido,
                        UltimoMovimiento = _db.MovimientosBilletera
                            .Where(m => m.Activo && m.IdBilletera == b.Id)
                            .OrderByDescending(m => m.Id)
                            .Select(m => (DateTime?)m.FechaCreacion)
                            .FirstOrDefault()
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Billeteras = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                vm.RedencionesGiftcards = await (
                    from rg in _db.RedencionesGiftcards
                    join gc in _db.TarjetasRegaloGiftcards on rg.IdGiftcard equals gc.Id
                    join o in _db.Ordenes on rg.IdOrden equals o.Id
                    where rg.Activo
                    orderby rg.Id descending
                    select new RedencionGiftcardVm
                    {
                        Id = rg.Id,
                        CodigoGiftcard = gc.CodigoGiftcardHash,
                        FolioOrden = o.FolioOrden,
                        MontoRedimido = rg.MontoRedimido,
                        FechaCreacion = rg.FechaCreacion
                    }
                ).Take(15).ToListAsync();

                vm.ClientesSelect = await _db.Clientes.Where(c => c.Activo).OrderBy(c => c.Nombres)
                    .Select(c => new SelectOptionVm { Id = c.Id, Texto = $"{c.Nombres} {c.PrimerApellido} (ID: {c.Id})" })
                    .Take(80).ToListAsync();
                break;
            }

            case "antifraude":
            {
                var q =
                    from ev in _db.EvaluacionesAntifraude
                    join o in _db.Ordenes on ev.IdOrden equals o.Id
                    join r in _db.ReglasAntifraude on ev.IdReglaAntifraude equals r.Id into rJoin
                    from r in rJoin.DefaultIfEmpty()
                    where ev.Activo
                    orderby ev.Id descending
                    select new EvaluacionAntifraudeVm
                    {
                        Id = ev.Id,
                        FolioOrden = o.FolioOrden,
                        CodigoRegla = r != null ? r.CodigoRegla : "MOTOR_AUTO",
                        ScoreRiesgoTotal = ev.ScoreRiesgoTotal,
                        NivelRiesgo = ev.NivelRiesgo,
                        IpOrigen = ev.IpOrigen,
                        DistanciaGeograficaKm = ev.DistanciaGeograficaKm,
                        DispositivoSospechoso = ev.DispositivoSospechoso,
                        FechaCreacion = ev.FechaCreacion
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.EvaluacionesAntifraude = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                vm.ReglasAntifraude = await _db.ReglasAntifraude.Where(r => r.Activo).OrderByDescending(r => r.PuntajeRiesgoAsignado)
                    .Select(r => new ReglaAntifraudeVm
                    {
                        Id = r.Id,
                        CodigoRegla = r.CodigoRegla,
                        Descripcion = r.Descripcion,
                        PuntajeRiesgoAsignado = r.PuntajeRiesgoAsignado,
                        BloqueoAutomatico = r.BloqueoAutomatico
                    }).ToListAsync();

                vm.OrdenesSelect = await _db.Ordenes.Where(o => o.Activo).OrderByDescending(o => o.Id)
                    .Select(o => new SelectOptionVm { Id = o.Id, Texto = $"{o.FolioOrden} (${o.TotalNeto:N2})" })
                    .Take(60).ToListAsync();
                vm.ReglasSelect = vm.ReglasAntifraude
                    .Select(r => new SelectOptionVm { Id = r.Id, Texto = $"{r.CodigoRegla} ({r.PuntajeRiesgoAsignado} pts)" })
                    .ToList();
                break;
            }

            case "reembolsos":
            {
                var reems = await (
                    from rb in _db.ReembolsosTransaccion
                    join tx in _db.Transacciones on rb.IdTransaccion equals tx.Id
                    where rb.Activo
                    orderby rb.Id descending
                    select new ReembolsoDisputaVm
                    {
                        Tipo = "REEMBOLSO",
                        Folio = rb.FolioReembolsoPasarela,
                        FolioTransaccion = tx.FolioTransaccion,
                        Monto = rb.MontoReembolsado,
                        Motivo = rb.MotivoReembolso,
                        Estatus = "PROCESADO",
                        Fecha = rb.FechaReembolso
                    }
                ).Take(100).ToListAsync();

                var disps = await (
                    from cc in _db.ContracargosChargebacks
                    join tx in _db.Transacciones on cc.IdTransaccion equals tx.Id
                    where cc.Activo
                    orderby cc.Id descending
                    select new ReembolsoDisputaVm
                    {
                        Tipo = "CONTRACARGO",
                        Folio = cc.FolioDisputaPasarela,
                        FolioTransaccion = tx.FolioTransaccion,
                        Monto = cc.MontoDisputado,
                        Motivo = cc.MotivoDisputa,
                        Estatus = cc.EstatusDisputa,
                        Fecha = cc.FechaNotificacion
                    }
                ).Take(100).ToListAsync();

                var all = reems.Concat(disps).OrderByDescending(x => x.Fecha).ToList();
                totalRegistros = all.Count;
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.ReembolsosDisputas = all.Skip((pagina - 1) * tamanio).Take(tamanio).ToList();

                vm.TransaccionesSelect = await _db.Transacciones.Where(t => t.Activo).OrderByDescending(t => t.Id)
                    .Select(t => new SelectOptionVm { Id = t.Id, Texto = $"{t.FolioTransaccion} — ${t.MontoTransaccion:N2} ({t.EstadoPago})" })
                    .Take(60).ToListAsync();
                break;
            }

            case "pasarelas":
            {
                var q =
                    from ic in _db.IntentosCobro
                    join tx in _db.Transacciones on ic.IdTransaccion equals tx.Id
                    where ic.Activo
                    orderby ic.Id descending
                    select new IntentoCobroVm
                    {
                        Id = ic.Id,
                        FolioTransaccion = tx.FolioTransaccion,
                        NumeroIntento = ic.NumeroIntento,
                        CodigoRespuestaHttp = ic.CodigoRespuestaHttp,
                        MensajeErrorBanco = ic.MensajeErrorBanco,
                        FechaIntento = ic.FechaIntento
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.IntentosCobro = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                vm.Pasarelas = await _db.ProveedoresPasarela.Where(p => p.Activo).OrderBy(p => p.Id)
                    .Select(p => new PasarelaVm
                    {
                        Id = p.Id,
                        CodigoPasarela = p.CodigoPasarela,
                        NombreComercial = p.NombreComercial,
                        UrlWebhook = p.UrlWebhook
                    }).ToListAsync();

                vm.SplitsMultipago = await (
                    from sm in _db.SplitMultipagos
                    join o in _db.Ordenes on sm.IdOrden equals o.Id
                    join mp in _db.MetodosPago on sm.IdMetodoPago equals mp.Id
                    where sm.Activo
                    orderby sm.Id descending
                    select new SplitMultipagoVm
                    {
                        Id = sm.Id,
                        FolioOrden = o.FolioOrden,
                        MetodoPago = mp.NombreMetodo,
                        MontoAsignado = sm.MontoAsignado,
                        ReferenciaComprobante = sm.ReferenciaComprobante
                    }
                ).Take(15).ToListAsync();

                vm.OrdenesSelect = await _db.Ordenes.Where(o => o.Activo).OrderByDescending(o => o.Id)
                    .Select(o => new SelectOptionVm { Id = o.Id, Texto = $"{o.FolioOrden} (${o.TotalNeto:N2})" })
                    .Take(60).ToListAsync();
                vm.MetodosPagoSelect = await _db.MetodosPago.Where(m => m.Activo).OrderBy(m => m.Id)
                    .Select(m => new SelectOptionVm { Id = m.Id, Texto = m.NombreMetodo })
                    .ToListAsync();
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
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MovimientoBilletera(long idCliente, string tipoMovimiento, decimal monto, string descripcionMotivo)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (monto <= 0 || string.IsNullOrWhiteSpace(descripcionMotivo))
        {
            TempData["MensajeErr"] = "Ingresa monto positivo y motivo del movimiento.";
            return RedirectToAction(nameof(Index), new { seccion = "billeteras" });
        }

        string tipo = (tipoMovimiento ?? "ABONO").Trim().ToUpperInvariant();
        if (tipo.Length > 20) tipo = tipo[..20];

        DateTime now = DateTime.Now;
        var wallet = await _db.BilleteraElectronica.FirstOrDefaultAsync(b => b.Activo && b.IdCliente == idCliente);
        if (wallet is null)
        {
            wallet = new BilleteraElectronica
            {
                IdCliente = idCliente,
                SaldoDisponible = 0m,
                SaldoBloqueadoRetenido = 0m,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.BilleteraElectronica.Add(wallet);
            await _db.SaveChangesAsync();
        }

        decimal saldoAnt = wallet.SaldoDisponible;
        decimal delta = tipo.StartsWith("CARGO") || tipo.StartsWith("RETIRO") ? -monto : monto;
        if (saldoAnt + delta < 0)
        {
            TempData["MensajeErr"] = $"Saldo insuficiente en billetera (disponible: ${saldoAnt:N2}).";
            return RedirectToAction(nameof(Index), new { seccion = "billeteras" });
        }

        wallet.SaldoDisponible = saldoAnt + delta;
        wallet.FechaModificacion = now;
        wallet.ModificadoPor = uid.Value;

        _db.MovimientosBilletera.Add(new MovimientosBilletera
        {
            IdBilletera = wallet.Id,
            TipoMovimiento = tipo,
            Monto = monto,
            SaldoAnterior = saldoAnt,
            SaldoPosterior = wallet.SaldoDisponible,
            DescripcionMotivo = descripcionMotivo.Trim(),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });

        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = $"Movimiento {tipo} aplicado. Nuevo saldo: ${wallet.SaldoDisponible:N2}.";
        return RedirectToAction(nameof(Index), new { seccion = "billeteras" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearReglaAntifraude(string codigoRegla, string descripcion, int puntajeRiesgoAsignado, bool bloqueoAutomatico)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string code = (codigoRegla ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(descripcion))
        {
            TempData["MensajeErr"] = "Completa código y descripción de la regla.";
            return RedirectToAction(nameof(Index), new { seccion = "antifraude" });
        }

        _db.ReglasAntifraude.Add(new ReglasAntifraude
        {
            CodigoRegla = code,
            Descripcion = descripcion.Trim(),
            PuntajeRiesgoAsignado = Math.Clamp(puntajeRiesgoAsignado, 1, 100),
            BloqueoAutomatico = bloqueoAutomatico,
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Regla antifraude '{code}' creada.";
        return RedirectToAction(nameof(Index), new { seccion = "antifraude" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EvaluarOrdenAntifraude(long idOrden, long? idReglaAntifraude, int scoreRiesgoTotal, int? distanciaGeograficaKm, bool dispositivoSospechoso)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        int score = Math.Clamp(scoreRiesgoTotal, 0, 100);
        string nivel = score >= 70 ? "ALTO" : (score >= 35 ? "MEDIO" : "BAJO");

        _db.EvaluacionesAntifraude.Add(new EvaluacionesAntifraude
        {
            IdOrden = idOrden,
            IdReglaAntifraude = idReglaAntifraude,
            ScoreRiesgoTotal = score,
            NivelRiesgo = nivel,
            IpOrigen = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1",
            DistanciaGeograficaKm = distanciaGeograficaKm,
            DispositivoSospechoso = dispositivoSospechoso,
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Evaluación antifraude guardada (Score {score} · {nivel}).";
        return RedirectToAction(nameof(Index), new { seccion = "antifraude" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarReembolso(long idTransaccion, decimal montoReembolsado, string motivoReembolso, bool acreditarABilletera)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (montoReembolsado <= 0 || string.IsNullOrWhiteSpace(motivoReembolso))
        {
            TempData["MensajeErr"] = "Indica monto y motivo del reembolso.";
            return RedirectToAction(nameof(Index), new { seccion = "reembolsos" });
        }

        DateTime now = DateTime.Now;
        string folio = $"REF-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            _db.ReembolsosTransaccion.Add(new ReembolsosTransaccion
            {
                IdTransaccion = idTransaccion,
                FolioReembolsoPasarela = folio,
                MontoReembolsado = montoReembolsado,
                MotivoReembolso = motivoReembolso.Trim(),
                FechaReembolso = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            if (acreditarABilletera)
            {
                long? idCliente = await (
                    from t in _db.Transacciones
                    join o in _db.Ordenes on t.IdOrden equals o.Id
                    where t.Id == idTransaccion
                    select (long?)o.IdCliente
                ).FirstOrDefaultAsync();

                if (idCliente.HasValue)
                {
                    var wallet = await _db.BilleteraElectronica.FirstOrDefaultAsync(b => b.Activo && b.IdCliente == idCliente.Value);
                    if (wallet is null)
                    {
                        wallet = new BilleteraElectronica
                        {
                            IdCliente = idCliente.Value,
                            SaldoDisponible = 0m,
                            SaldoBloqueadoRetenido = 0m,
                            Activo = true,
                            FechaCreacion = now,
                            CreadoPor = uid.Value
                        };
                        _db.BilleteraElectronica.Add(wallet);
                        await _db.SaveChangesAsync();
                    }

                    decimal ant = wallet.SaldoDisponible;
                    wallet.SaldoDisponible += montoReembolsado;
                    wallet.FechaModificacion = now;
                    wallet.ModificadoPor = uid.Value;

                    _db.MovimientosBilletera.Add(new MovimientosBilletera
                    {
                        IdBilletera = wallet.Id,
                        TipoMovimiento = "REEMBOLSO_WALLET",
                        Monto = montoReembolsado,
                        SaldoAnterior = ant,
                        SaldoPosterior = wallet.SaldoDisponible,
                        DescripcionMotivo = $"Reembolso {folio}: {motivoReembolso.Trim()}",
                        Activo = true,
                        FechaCreacion = now,
                        CreadoPor = uid.Value
                    });
                }
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            await _audit.RegistrarCambioDatosAsync("pagos.reembolsos_transaccion", idTransaccion, "INSERT", "{}", $"{{\"folio\":\"{folio}\",\"monto\":{montoReembolsado}}}", "Reembolso registrado", uid.Value);
            TempData["MensajeOk"] = $"Reembolso {folio} registrado por ${montoReembolsado:N2}.";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error al registrar reembolso: {ex.Message}";
        }

        return RedirectToAction(nameof(Index), new { seccion = "reembolsos" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarContracargo(long idTransaccion, string motivoDisputa, decimal montoDisputado, DateOnly fechaLimiteEvidencia, string estatusDisputa)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (montoDisputado <= 0 || string.IsNullOrWhiteSpace(motivoDisputa))
        {
            TempData["MensajeErr"] = "Completa motivo y monto disputado.";
            return RedirectToAction(nameof(Index), new { seccion = "reembolsos" });
        }

        DateTime now = DateTime.Now;
        string folio = $"CBK-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        _db.ContracargosChargebacks.Add(new ContracargosChargebacks
        {
            IdTransaccion = idTransaccion,
            FolioDisputaPasarela = folio,
            MotivoDisputa = motivoDisputa.Trim(),
            MontoDisputado = montoDisputado,
            FechaNotificacion = now,
            FechaLimiteEvidencia = fechaLimiteEvidencia < DateOnly.FromDateTime(DateTime.Today) ? DateOnly.FromDateTime(DateTime.Today.AddDays(10)) : fechaLimiteEvidencia,
            EstatusDisputa = (estatusDisputa ?? "ABIERTA").Trim().ToUpperInvariant(),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Contracargo {folio} registrado.";
        return RedirectToAction(nameof(Index), new { seccion = "reembolsos" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearPasarela(string codigoPasarela, string nombreComercial, string urlWebhook)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string code = (codigoPasarela ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(nombreComercial))
        {
            TempData["MensajeErr"] = "Completa código y nombre comercial de la pasarela.";
            return RedirectToAction(nameof(Index), new { seccion = "pasarelas" });
        }

        _db.ProveedoresPasarela.Add(new ProveedoresPasarela
        {
            CodigoPasarela = code,
            NombreComercial = nombreComercial.Trim(),
            UrlWebhook = string.IsNullOrWhiteSpace(urlWebhook) ? $"https://webhooks.dermacare.mx/{code.ToLowerInvariant()}" : urlWebhook.Trim(),
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Pasarela '{nombreComercial}' registrada.";
        return RedirectToAction(nameof(Index), new { seccion = "pasarelas" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarSplitMultipago(long idOrden, long idMetodoPago, decimal montoAsignado, string referenciaComprobante)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (montoAsignado <= 0 || string.IsNullOrWhiteSpace(referenciaComprobante))
        {
            TempData["MensajeErr"] = "Indica monto asignado y referencia del comprobante.";
            return RedirectToAction(nameof(Index), new { seccion = "pasarelas" });
        }

        _db.SplitMultipagos.Add(new SplitMultipagos
        {
            IdOrden = idOrden,
            IdMetodoPago = idMetodoPago,
            MontoAsignado = montoAsignado,
            ReferenciaComprobante = referenciaComprobante.Trim(),
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Split multipago registrado por ${montoAsignado:N2}.";
        return RedirectToAction(nameof(Index), new { seccion = "pasarelas" });
    }

    private static int ClampPagina(int pagina, int totalRegistros, int tamanio)
    {
        int totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanio));
        return Math.Clamp(pagina, 1, totalPaginas);
    }
}
