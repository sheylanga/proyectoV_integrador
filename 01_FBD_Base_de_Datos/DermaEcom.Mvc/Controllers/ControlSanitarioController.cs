using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Helpers;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Models.ViewModels;
using DermaEcom.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Controllers;

[Authorize(Roles = "ADMIN,ALMACEN_WMS,AUDITOR_COFEPRIS")]
public sealed class ControlSanitarioController : Controller
{
    private readonly DermaEcomDbContext _db;
    private readonly AuditService _audit;

    public ControlSanitarioController(DermaEcomDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string seccion = "caducidades", int pagina = 1, int tamanio = 10)
    {
        tamanio = tamanio is 10 or 15 or 25 or 50 ? tamanio : 10;
        string sec = (seccion ?? "caducidades").Trim().ToLowerInvariant();
        if (sec is not ("caducidades" or "temperatura" or "conteos" or "transferencias"))
            sec = "caducidades";

        var vm = new ControlSanitarioIndexVm { SeccionActiva = sec };
        int totalRegistros = 0;

        switch (sec)
        {
            case "caducidades":
            {
                var q =
                    from a in _db.AlertasCaducidadProxima
                    join l in _db.LotesFabricacionSanitaria on a.IdLote equals l.Id
                    join vs in _db.VariantesSku on l.IdVarianteSku equals vs.Id
                    join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                    where a.Activo
                    orderby a.Atendida, a.DiasRestantesVidaUtil
                    select new AlertaCaducidadVm
                    {
                        Id = a.Id,
                        NumeroLote = l.NumeroLoteFabricante,
                        Producto = pm.NombreComercial,
                        FechaCaducidad = l.FechaCaducidad,
                        DiasRestantesVidaUtil = a.DiasRestantesVidaUtil,
                        NivelUrgencia = a.NivelUrgencia,
                        AccionComercialSugerida = a.AccionComercialSugerida,
                        Atendida = a.Atendida
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.AlertasCaducidad = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.LotesSelect = await GetLotesSelectAsync();
                break;
            }

            case "temperatura":
            {
                var q =
                    from m in _db.MonitoreoTemperaturaHumedad
                    join z in _db.ZonasAlmacen on m.IdZonaAlmacen equals z.Id
                    join ac in _db.AlmacenesCedis on z.IdAlmacen equals ac.Id
                    where m.Activo
                    orderby m.FechaHoraLectura descending, m.Id descending
                    select new LecturaTempHumedadVm
                    {
                        Id = m.Id,
                        Almacen = ac.NombreAlmacen,
                        Zona = z.CodigoZona,
                        CodigoSensorIot = m.CodigoSensorIot,
                        Temperatura = m.TemperaturaRegistradaCelsius,
                        Humedad = m.HumedadRelativaPorcentaje,
                        AlertaFueraDeRango = m.AlertaFueraDeRango,
                        FechaHoraLectura = m.FechaHoraLectura
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.LecturasTemp = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.ZonasSelect = await (
                    from z in _db.ZonasAlmacen
                    join ac in _db.AlmacenesCedis on z.IdAlmacen equals ac.Id
                    where z.Activo
                    orderby ac.Id, z.Id
                    select new SelectOptionVm { Id = z.Id, Texto = $"{ac.NombreAlmacen} — {z.CodigoZona}" }
                ).ToListAsync();
                break;
            }

            case "conteos":
            {
                var q =
                    from c in _db.ConteosCiclicosAuditoria
                    join ac in _db.AlmacenesCedis on c.IdAlmacen equals ac.Id
                    join cd in _db.ConteosCiclicosDetalles on c.Id equals cd.IdConteoCiclico
                    join inv in _db.InventarioLotesUbicacion on cd.IdInventarioStock equals inv.Id
                    join l in _db.LotesFabricacionSanitaria on inv.IdLote equals l.Id
                    where c.Activo && cd.Activo
                    orderby c.Id descending
                    select new ConteoCiclicoResumenVm
                    {
                        Id = c.Id,
                        FolioAuditoria = c.FolioAuditoria,
                        Almacen = ac.NombreAlmacen,
                        FechaConteo = c.FechaConteo,
                        TipoConteo = c.TipoConteo,
                        Lote = l.NumeroLoteFabricante,
                        StockTeorico = cd.StockSistemaTeorico,
                        StockFisico = cd.StockConteoFisico,
                        Diferencia = cd.DiferenciaPiezas
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.ConteosCiclicos = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                vm.Mermas = await (
                    from m in _db.MermasDestruccionSanitaria
                    join l in _db.LotesFabricacionSanitaria on m.IdLote equals l.Id
                    join vs in _db.VariantesSku on l.IdVarianteSku equals vs.Id
                    join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                    where m.Activo
                    orderby m.Id descending
                    select new MermaResumenVm
                    {
                        Id = m.Id,
                        FolioActaDestruccion = m.FolioActaDestruccion,
                        NumeroLote = l.NumeroLoteFabricante,
                        Producto = pm.NombreComercial,
                        UnidadesDestruidas = m.CantidadUnidadesDestruidas,
                        MotivoSanitario = m.MotivoSanitario,
                        EmpresaManifiesto = m.EmpresaManifiestoEcologico,
                        FechaCreacion = m.FechaCreacion
                    }
                ).Take(15).ToListAsync();

                vm.AlmacenesSelect = await GetAlmacenesSelectAsync();
                vm.InventarioSelect = await (
                    from inv in _db.InventarioLotesUbicacion
                    join l in _db.LotesFabricacionSanitaria on inv.IdLote equals l.Id
                    join vs in _db.VariantesSku on l.IdVarianteSku equals vs.Id
                    where inv.Activo
                    orderby inv.Id descending
                    select new SelectOptionVm { Id = inv.Id, Texto = $"Inv #{inv.Id} · {l.NumeroLoteFabricante} ({vs.SkuCodigo} · Stock: {inv.StockDisponible})" }
                ).Take(60).ToListAsync();
                vm.LotesSelect = await GetLotesSelectAsync();
                break;
            }

            case "transferencias":
            {
                var q =
                    from t in _db.TransferenciasAlmacenes
                    join ao in _db.AlmacenesCedis on t.IdAlmacenOrigen equals ao.Id
                    join ad in _db.AlmacenesCedis on t.IdAlmacenDestino equals ad.Id
                    join td in _db.TransferenciasDetalles on t.Id equals td.IdTransferencia
                    join l in _db.LotesFabricacionSanitaria on td.IdLote equals l.Id
                    where t.Activo && td.Activo
                    orderby t.Id descending
                    select new TransferenciaResumenVm
                    {
                        Id = t.Id,
                        FolioTransferencia = t.FolioTransferencia,
                        AlmacenOrigen = ao.NombreAlmacen,
                        AlmacenDestino = ad.NombreAlmacen,
                        NumeroLote = l.NumeroLoteFabricante,
                        CantidadEnviada = td.CantidadEnviada,
                        EstadoTransferencia = t.EstadoTransferencia
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Transferencias = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.AlmacenesSelect = await GetAlmacenesSelectAsync();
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
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,AUDITOR_COFEPRIS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearAlertaCaducidad(long idLote, string nivelUrgencia, string accionComercialSugerida)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var lote = await _db.LotesFabricacionSanitaria.FirstOrDefaultAsync(l => l.Id == idLote && l.Activo);
        if (lote is null)
        {
            TempData["MensajeErr"] = "Lote no encontrado.";
            return RedirectToAction(nameof(Index), new { seccion = "caducidades" });
        }

        int dias = lote.FechaCaducidad.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;
        _db.AlertasCaducidadProxima.Add(new AlertasCaducidadProxima
        {
            IdLote = lote.Id,
            DiasRestantesVidaUtil = dias,
            NivelUrgencia = string.IsNullOrWhiteSpace(nivelUrgencia) ? (dias <= 60 ? "CRITICA" : "MEDIA") : nivelUrgencia.Trim().ToUpperInvariant(),
            AccionComercialSugerida = string.IsNullOrWhiteSpace(accionComercialSugerida) ? "Priorizar salida FEFO / Venta Flash" : accionComercialSugerida.Trim(),
            Atendida = false,
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Alerta de caducidad registrada para lote {lote.NumeroLoteFabricante}.";
        return RedirectToAction(nameof(Index), new { seccion = "caducidades" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AtenderAlertaCaducidad(long idAlerta)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var al = await _db.AlertasCaducidadProxima.FirstOrDefaultAsync(a => a.Id == idAlerta && a.Activo);
        if (al is not null)
        {
            al.Atendida = true;
            al.FechaModificacion = DateTime.Now;
            al.ModificadoPor = uid.Value;
            await _db.SaveChangesAsync();
            TempData["MensajeOk"] = "Alerta marcada como atendida.";
        }

        return RedirectToAction(nameof(Index), new { seccion = "caducidades" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarLecturaTemperatura(long idZonaAlmacen, string codigoSensorIot, decimal temperaturaRegistradaCelsius, decimal humedadRelativaPorcentaje)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        bool fueraRango = temperaturaRegistradaCelsius < 2m || temperaturaRegistradaCelsius > 25m || humedadRelativaPorcentaje < 30m || humedadRelativaPorcentaje > 70m;
        DateTime now = DateTime.Now;

        _db.MonitoreoTemperaturaHumedad.Add(new MonitoreoTemperaturaHumedad
        {
            IdZonaAlmacen = idZonaAlmacen,
            CodigoSensorIot = string.IsNullOrWhiteSpace(codigoSensorIot) ? "IOT-CEDIS-01" : codigoSensorIot.Trim().ToUpperInvariant(),
            TemperaturaRegistradaCelsius = temperaturaRegistradaCelsius,
            HumedadRelativaPorcentaje = humedadRelativaPorcentaje,
            AlertaFueraDeRango = fueraRango,
            FechaHoraLectura = now,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Lectura {temperaturaRegistradaCelsius:N1}°C / {humedadRelativaPorcentaje:N1}% registrada" + (fueraRango ? " (ALERTA FUERA DE RANGO)." : ".");
        return RedirectToAction(nameof(Index), new { seccion = "temperatura" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,AUDITOR_COFEPRIS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarConteoCiclico(long idAlmacen, string tipoConteo, long idInventarioStock, int stockConteoFisico, string? justificacionAjuste)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var inv = await _db.InventarioLotesUbicacion.FirstOrDefaultAsync(i => i.Id == idInventarioStock && i.Activo);
        if (inv is null)
        {
            TempData["MensajeErr"] = "Registro de inventario no encontrado.";
            return RedirectToAction(nameof(Index), new { seccion = "conteos" });
        }

        DateTime now = DateTime.Now;
        string folio = $"CNT-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        int dif = stockConteoFisico - inv.StockDisponible;

        var conteo = new ConteosCiclicosAuditoria
        {
            FolioAuditoria = folio,
            IdAlmacen = idAlmacen,
            FechaConteo = DateOnly.FromDateTime(DateTime.Today),
            TipoConteo = string.IsNullOrWhiteSpace(tipoConteo) ? "ALEATORIO" : tipoConteo.Trim().ToUpperInvariant(),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };
        _db.ConteosCiclicosAuditoria.Add(conteo);
        await _db.SaveChangesAsync();

        _db.ConteosCiclicosDetalles.Add(new ConteosCiclicosDetalles
        {
            IdConteoCiclico = conteo.Id,
            IdInventarioStock = inv.Id,
            StockSistemaTeorico = inv.StockDisponible,
            StockConteoFisico = stockConteoFisico,
            DiferenciaPiezas = dif,
            JustificacionAjuste = string.IsNullOrWhiteSpace(justificacionAjuste) ? "Conteo físico cíclico" : justificacionAjuste.Trim(),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Conteo cíclico {folio} registrado (diferencia: {dif}).";
        return RedirectToAction(nameof(Index), new { seccion = "conteos" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,AUDITOR_COFEPRIS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarMerma(long idLote, int cantidadUnidadesDestruidas, string motivoSanitario, string empresaManifiestoEcologico)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (cantidadUnidadesDestruidas < 1 || string.IsNullOrWhiteSpace(motivoSanitario))
        {
            TempData["MensajeErr"] = "Indica cantidad y motivo sanitario de la merma.";
            return RedirectToAction(nameof(Index), new { seccion = "conteos" });
        }

        DateTime now = DateTime.Now;
        string folio = $"ACTA-MER-{now:yyyyMMdd}-{Random.Shared.Next(100, 999)}";
        _db.MermasDestruccionSanitaria.Add(new MermasDestruccionSanitaria
        {
            FolioActaDestruccion = folio,
            IdLote = idLote,
            CantidadUnidadesDestruidas = cantidadUnidadesDestruidas,
            MotivoSanitario = motivoSanitario.Trim(),
            EmpresaManifiestoEcologico = string.IsNullOrWhiteSpace(empresaManifiestoEcologico) ? "EcoResiduos Sanitarios MX" : empresaManifiestoEcologico.Trim(),
            ActaCircunstanciadaUrl = $"/cofepris/mermas/{folio}.pdf",
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        await _audit.RegistrarCambioDatosAsync("wms.mermas_destruccion_sanitaria", idLote, "INSERT", "{}", $"{{\"folio\":\"{folio}\",\"unidades\":{cantidadUnidadesDestruidas}}}", "Acta de merma y destrucción sanitaria", uid.Value);
        TempData["MensajeOk"] = $"Acta de destrucción sanitaria {folio} registrada.";
        return RedirectToAction(nameof(Index), new { seccion = "conteos" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearTransferencia(long idAlmacenOrigen, long idAlmacenDestino, long idLote, int cantidadEnviada)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (idAlmacenOrigen == idAlmacenDestino || cantidadEnviada < 1)
        {
            TempData["MensajeErr"] = "Selecciona almacenes distintos y una cantidad válida.";
            return RedirectToAction(nameof(Index), new { seccion = "transferencias" });
        }

        DateTime now = DateTime.Now;
        string folio = $"TRF-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        var trf = new TransferenciasAlmacenes
        {
            FolioTransferencia = folio,
            IdAlmacenOrigen = idAlmacenOrigen,
            IdAlmacenDestino = idAlmacenDestino,
            EstadoTransferencia = "EN_TRANSITO",
            FechaDespacho = now,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };
        _db.TransferenciasAlmacenes.Add(trf);
        await _db.SaveChangesAsync();

        _db.TransferenciasDetalles.Add(new TransferenciasDetalles
        {
            IdTransferencia = trf.Id,
            IdLote = idLote,
            CantidadEnviada = cantidadEnviada,
            CantidadRecibida = 0,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Transferencia {folio} despachada.";
        return RedirectToAction(nameof(Index), new { seccion = "transferencias" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarArriboTransferencia(long idTransferencia)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var trf = await _db.TransferenciasAlmacenes.FirstOrDefaultAsync(t => t.Id == idTransferencia && t.Activo);
        if (trf is not null)
        {
            DateTime now = DateTime.Now;
            trf.EstadoTransferencia = "RECIBIDA";
            trf.FechaArribo = now;
            trf.FechaModificacion = now;
            trf.ModificadoPor = uid.Value;

            var dets = await _db.TransferenciasDetalles.Where(d => d.Activo && d.IdTransferencia == trf.Id).ToListAsync();
            foreach (var d in dets)
            {
                d.CantidadRecibida = d.CantidadEnviada;
                d.FechaModificacion = now;
                d.ModificadoPor = uid.Value;
            }
            await _db.SaveChangesAsync();
            TempData["MensajeOk"] = $"Arribo de transferencia {trf.FolioTransferencia} confirmado.";
        }

        return RedirectToAction(nameof(Index), new { seccion = "transferencias" });
    }

    private static int ClampPagina(int pagina, int totalRegistros, int tamanio)
    {
        int totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanio));
        return Math.Clamp(pagina, 1, totalPaginas);
    }

    private Task<List<SelectOptionVm>> GetAlmacenesSelectAsync()
        => _db.AlmacenesCedis.Where(a => a.Activo).OrderBy(a => a.Id)
            .Select(a => new SelectOptionVm { Id = a.Id, Texto = a.NombreAlmacen })
            .ToListAsync();

    private Task<List<SelectOptionVm>> GetLotesSelectAsync()
        => (from l in _db.LotesFabricacionSanitaria
            join vs in _db.VariantesSku on l.IdVarianteSku equals vs.Id
            where l.Activo
            orderby l.FechaCaducidad
            select new SelectOptionVm { Id = l.Id, Texto = $"{l.NumeroLoteFabricante} — {vs.SkuCodigo} (Cad. {l.FechaCaducidad:yyyy-MM-dd})" })
            .Take(80).ToListAsync();
}
