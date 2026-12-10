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
public sealed class EnviosController : Controller
{
    private readonly DermaEcomDbContext _db;
    private readonly AuditService _audit;

    public EnviosController(DermaEcomDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,FACTURACION")]
    public async Task<IActionResult> Index(string seccion = "despachos", int pagina = 1, int tamanio = 10)
    {
        tamanio = tamanio is 10 or 15 or 25 or 50 ? tamanio : 10;
        string sec = (seccion ?? "despachos").Trim().ToLowerInvariant();
        if (sec is not ("despachos" or "tracking" or "incidencias" or "tarifas"))
            sec = "despachos";

        var vm = new EnviosIndexVm { SeccionActiva = sec };
        int totalRegistros = 0;

        switch (sec)
        {
            case "despachos":
            {
                var q =
                    from d in _db.DespachosOrden
                    join sp in _db.OrdenesSplitsAlmacen on d.IdOrdenSplit equals sp.Id
                    join o in _db.Ordenes on sp.IdOrden equals o.Id
                    join tr in _db.TransportistasPaqueterias on d.IdTransportista equals tr.Id
                    join se in _db.TiposServicioEnvio on d.IdServicioEnvio equals se.Id
                    where d.Activo
                    orderby d.Id descending
                    select new DespachoResumenVm
                    {
                        IdDespacho = d.Id,
                        FolioDespacho = d.FolioDespacho,
                        FolioOrden = o.FolioOrden,
                        Transportista = tr.NombreComercial,
                        ServicioEnvio = se.NombreServicio,
                        FechaPromesaEntrega = d.FechaPromesaEntrega,
                        EstadoEnvio = d.EstadoEnvio,
                        IdPaqueteBulto = _db.PaquetesBultos.Where(b => b.Activo && b.IdDespacho == d.Id).Select(b => (long?)b.Id).FirstOrDefault(),
                        CodigoBulto = _db.PaquetesBultos.Where(b => b.Activo && b.IdDespacho == d.Id).Select(b => b.CodigoBulto).FirstOrDefault(),
                        PesoBrutoKg = _db.PaquetesBultos.Where(b => b.Activo && b.IdDespacho == d.Id).Select(b => (decimal?)b.PesoBrutoKg).FirstOrDefault(),
                        NumeroGuiaTracking = (
                            from b in _db.PaquetesBultos
                            join g in _db.GuiasRastreo on b.Id equals g.IdPaqueteBulto
                            where b.Activo && g.Activo && b.IdDespacho == d.Id
                            select g.NumeroGuiaTracking
                        ).FirstOrDefault(),
                        PolizaSeguro = _db.SegurosMercancia.Where(s => s.Activo && s.IdDespacho == d.Id).Select(s => s.NumeroPoliza).FirstOrDefault()
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Despachos = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                vm.OrdenesSelect = await _db.Ordenes.Where(o => o.Activo).OrderByDescending(o => o.Id)
                    .Select(o => new SelectOptionVm { Id = o.Id, Texto = $"{o.FolioOrden} (${o.TotalNeto:N2})" })
                    .Take(60).ToListAsync();
                vm.TransportistasSelect = await GetTransportistasSelectAsync();
                vm.ServiciosSelect = await GetServiciosSelectAsync();
                vm.BultosSelect = await (
                    from b in _db.PaquetesBultos
                    join d in _db.DespachosOrden on b.IdDespacho equals d.Id
                    where b.Activo && d.Activo
                    orderby b.Id descending
                    select new SelectOptionVm { Id = b.Id, Texto = $"{b.CodigoBulto} — {d.FolioDespacho} ({b.PesoBrutoKg:N2} kg)" }
                ).Take(60).ToListAsync();
                vm.OrdenesDetallesSelect = await (
                    from od in _db.OrdenesDetalles
                    join o in _db.Ordenes on od.IdOrden equals o.Id
                    join vs in _db.VariantesSku on od.IdVarianteSku equals vs.Id
                    where od.Activo && o.Activo
                    orderby od.Id descending
                    select new SelectOptionVm { Id = od.Id, Texto = $"{o.FolioOrden} · {vs.SkuCodigo} (x{od.CantidadComprada})" }
                ).Take(60).ToListAsync();
                vm.LotesSelect = await (
                    from l in _db.LotesFabricacionSanitaria
                    join vs in _db.VariantesSku on l.IdVarianteSku equals vs.Id
                    where l.Activo
                    orderby l.FechaCaducidad
                    select new SelectOptionVm { Id = l.Id, Texto = $"{l.NumeroLoteFabricante} — {vs.SkuCodigo} (Cad. {l.FechaCaducidad:yyyy-MM-dd})" }
                ).Take(60).ToListAsync();
                vm.SplitsSelect = await (
                    from sp in _db.OrdenesSplitsAlmacen
                    join o in _db.Ordenes on sp.IdOrden equals o.Id
                    where sp.Activo
                    orderby sp.Id descending
                    select new SelectOptionVm { Id = sp.Id, Texto = $"{sp.SubFolioSplit} — {o.FolioOrden} [{sp.EstadoSplit}]" }
                ).Take(60).ToListAsync();
                vm.SplitsOrdenes = await (
                    from sp in _db.OrdenesSplitsAlmacen
                    join o in _db.Ordenes on sp.IdOrden equals o.Id
                    join n in _db.OrdenesNotasInstrucciones.Where(x => x.Activo) on o.Id equals n.IdOrden into nJoin
                    from n in nJoin.DefaultIfEmpty()
                    where sp.Activo
                    orderby sp.Id descending
                    select new OrdenSplitResumenVm
                    {
                        Id = sp.Id,
                        FolioOrden = o.FolioOrden,
                        SubFolioSplit = sp.SubFolioSplit,
                        EstadoSplit = sp.EstadoSplit,
                        NotaInstruccion = n != null ? n.InstruccionesEntregaRepartidor : null,
                        FechaCreacion = sp.FechaCreacion
                    }
                ).Take(20).ToListAsync();
                break;
            }

            case "tracking":
            {
                var q =
                    from ev in _db.EventosTrackingBitacora
                    join g in _db.GuiasRastreo on ev.IdGuiaRastreo equals g.Id
                    join b in _db.PaquetesBultos on g.IdPaqueteBulto equals b.Id
                    join d in _db.DespachosOrden on b.IdDespacho equals d.Id
                    where ev.Activo && g.Activo
                    orderby ev.FechaHoraEvento descending, ev.Id descending
                    select new TrackingEventoVm
                    {
                        Id = ev.Id,
                        NumeroGuiaTracking = g.NumeroGuiaTracking,
                        FolioDespacho = d.FolioDespacho,
                        CodigoEstatusPaqueteria = ev.CodigoEstatusPaqueteria,
                        DescripcionEvento = ev.DescripcionEvento,
                        UbicacionCiudadEvento = ev.UbicacionCiudadEvento,
                        FechaHoraEvento = ev.FechaHoraEvento
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.EventosTracking = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.GuiasSelect = await (
                    from g in _db.GuiasRastreo
                    join b in _db.PaquetesBultos on g.IdPaqueteBulto equals b.Id
                    join d in _db.DespachosOrden on b.IdDespacho equals d.Id
                    where g.Activo
                    orderby g.Id descending
                    select new SelectOptionVm { Id = g.Id, Texto = $"{g.NumeroGuiaTracking} — {d.FolioDespacho}" }
                ).Take(60).ToListAsync();
                break;
            }

            case "incidencias":
            {
                var incRows = await (
                    from inc in _db.IncidenciasLogisticas
                    join d in _db.DespachosOrden on inc.IdDespacho equals d.Id
                    where inc.Activo
                    orderby inc.Id descending
                    select new IncidenciaLogisticaVm
                    {
                        Categoria = "INCIDENCIA",
                        FolioDespacho = d.FolioDespacho,
                        Titulo = inc.TipoIncidencia,
                        Detalle = inc.DescripcionHechos,
                        Indemnizacion = inc.IndemnizacionReclamada,
                        Fecha = inc.FechaCreacion
                    }
                ).Take(100).ToListAsync();

                var intRows = await (
                    from it in _db.IntentosEntregaFallidos
                    join d in _db.DespachosOrden on it.IdDespacho equals d.Id
                    where it.Activo
                    orderby it.Id descending
                    select new IncidenciaLogisticaVm
                    {
                        Categoria = "ENTREGA_FALLIDA",
                        FolioDespacho = d.FolioDespacho,
                        Titulo = $"Visita #{it.NumeroVisita}",
                        Detalle = it.MotivoNoEntrega,
                        Indemnizacion = null,
                        Fecha = it.FechaIntento
                    }
                ).Take(100).ToListAsync();

                var combinados = incRows.Concat(intRows).OrderByDescending(x => x.Fecha).ToList();
                totalRegistros = combinados.Count;
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Incidencias = combinados.Skip((pagina - 1) * tamanio).Take(tamanio).ToList();
                vm.DespachosSelect = await _db.DespachosOrden.Where(d => d.Activo).OrderByDescending(d => d.Id)
                    .Select(d => new SelectOptionVm { Id = d.Id, Texto = $"{d.FolioDespacho} ({d.EstadoEnvio})" })
                    .Take(60).ToListAsync();
                break;
            }

            case "tarifas":
            {
                var q =
                    from t in _db.TarifasZonasPostales
                    join tr in _db.TransportistasPaqueterias on t.IdTransportista equals tr.Id
                    join se in _db.TiposServicioEnvio on t.IdServicioEnvio equals se.Id
                    where t.Activo
                    orderby t.Id descending
                    select new TarifaPostalVm
                    {
                        Id = t.Id,
                        Transportista = tr.NombreComercial,
                        Servicio = se.NombreServicio,
                        CpOrigenPrefijo = t.CodigoPostalOrigenPrefijo,
                        CpDestinoPrefijo = t.CodigoPostalDestinoPrefijo,
                        PesoLimiteKg = t.PesoLimiteKg,
                        CostoBaseEnvio = t.CostoBaseEnvio,
                        CostoKgAdicional = t.CostoKgAdicional
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Tarifas = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                vm.PuntosPickup = await (
                    from p in _db.PuntosRecoleccionPickup
                    join tr in _db.TransportistasPaqueterias on p.IdTransportista equals tr.Id
                    where p.Activo
                    orderby p.Id descending
                    select new PuntoPickupVm
                    {
                        CodigoLocker = p.CodigoLocker,
                        NombreEstablecimiento = p.NombreEstablecimiento,
                        Transportista = tr.NombreComercial,
                        DireccionCompleta = p.DireccionCompleta,
                        HorarioAtencion = p.HorarioAtencion
                    }
                ).Take(30).ToListAsync();

                vm.TransportistasSelect = await GetTransportistasSelectAsync();
                vm.ServiciosSelect = await GetServiciosSelectAsync();
                vm.AlmacenesSelect = await _db.AlmacenesCedis.Where(a => a.Activo).OrderBy(a => a.Id)
                    .Select(a => new SelectOptionVm { Id = a.Id, Texto = a.NombreAlmacen })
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
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,FACTURACION")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearDespacho(
        long idOrden,
        long idTransportista,
        long idServicioEnvio,
        decimal pesoBrutoKg,
        decimal altoCm,
        decimal anchoCm,
        decimal largoCm,
        string? aseguradora,
        decimal valorAsegurado,
        long? idOrdenSplit = null)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var orden = await _db.Ordenes.FirstOrDefaultAsync(o => o.Id == idOrden && o.Activo);
        if (orden is null)
        {
            TempData["MensajeErr"] = "Orden no encontrada.";
            return RedirectToAction(nameof(Index), new { seccion = "despachos" });
        }

        DateTime now = DateTime.Now;
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            OrdenesSplitsAlmacen? split = idOrdenSplit.HasValue && idOrdenSplit.Value > 0
                ? await _db.OrdenesSplitsAlmacen.FirstOrDefaultAsync(s => s.Activo && s.Id == idOrdenSplit.Value && s.IdOrden == orden.Id)
                : await _db.OrdenesSplitsAlmacen.FirstOrDefaultAsync(s => s.Activo && s.IdOrden == orden.Id && s.EstadoSplit == "SURTIENDO")
                  ?? await _db.OrdenesSplitsAlmacen.FirstOrDefaultAsync(s => s.Activo && s.IdOrden == orden.Id);

            if (split is null)
            {
                int siguienteNum = await _db.OrdenesSplitsAlmacen.CountAsync(s => s.IdOrden == orden.Id) + 1;
                split = new OrdenesSplitsAlmacen
                {
                    IdOrden = orden.Id,
                    SubFolioSplit = $"{orden.FolioOrden}-S{siguienteNum}",
                    EstadoSplit = "EN_RUTA",
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                };
                _db.OrdenesSplitsAlmacen.Add(split);
                await _db.SaveChangesAsync();
            }
            else if (split.EstadoSplit != "EN_RUTA")
            {
                split.EstadoSplit = "EN_RUTA";
                split.FechaModificacion = now;
                split.ModificadoPor = uid.Value;
            }

            string folioDesp = $"DSP-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
            var despacho = new DespachosOrden
            {
                FolioDespacho = folioDesp,
                IdOrdenSplit = split.Id,
                IdTransportista = idTransportista,
                IdServicioEnvio = idServicioEnvio,
                FechaRecoleccionPaqueteria = now,
                FechaPromesaEntrega = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
                EstadoEnvio = "EN_TRANSITO",
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.DespachosOrden.Add(despacho);
            await _db.SaveChangesAsync();

            decimal pesoVol = Math.Round((altoCm * anchoCm * largoCm) / 5000m, 2);
            var bulto = new PaquetesBultos
            {
                IdDespacho = despacho.Id,
                CodigoBulto = $"PKG-{despacho.Id}-{Random.Shared.Next(100, 999)}",
                PesoBrutoKg = Math.Max(0.1m, pesoBrutoKg),
                AltoCm = Math.Max(1m, altoCm),
                AnchoCm = Math.Max(1m, anchoCm),
                LargoCm = Math.Max(1m, largoCm),
                PesoVolumetricoKg = pesoVol,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.PaquetesBultos.Add(bulto);
            await _db.SaveChangesAsync();

            string numGuia = $"TRK{now:yyyyMMdd}{Random.Shared.Next(100000, 999999)}";
            var guia = new GuiasRastreo
            {
                IdPaqueteBulto = bulto.Id,
                NumeroGuiaTracking = numGuia,
                UrlRastreoDirecto = $"https://rastreo.dermacare.mx/track/{numGuia}",
                EtiquetaPdfBase64Url = $"/etiquetas/{numGuia}.pdf",
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.GuiasRastreo.Add(guia);
            await _db.SaveChangesAsync();

            _db.EventosTrackingBitacora.Add(new EventosTrackingBitacora
            {
                IdGuiaRastreo = guia.Id,
                CodigoEstatusPaqueteria = "RECOLECTADO",
                DescripcionEvento = "Paquete recolectado en CEDIS y guía generada.",
                UbicacionCiudadEvento = "CEDIS Monclova",
                FechaHoraEvento = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            if (!string.IsNullOrWhiteSpace(aseguradora) && valorAsegurado > 0)
            {
                _db.SegurosMercancia.Add(new SegurosMercancia
                {
                    IdDespacho = despacho.Id,
                    Aseguradora = aseguradora.Trim(),
                    NumeroPoliza = $"POL-{now:yyMMdd}-{Random.Shared.Next(1000, 9999)}",
                    ValorAsegurado = valorAsegurado,
                    CostoPrima = Math.Round(valorAsegurado * 0.015m, 2),
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }

            var estadoTransito = await _db.EstadosOrden.FirstOrDefaultAsync(e => e.Activo && e.CodigoEstado == "EN_TRANSITO");
            if (estadoTransito is not null)
            {
                orden.IdEstadoOrden = estadoTransito.Id;
                orden.FechaModificacion = now;
                orden.ModificadoPor = uid.Value;
                _db.OrdenesHistorialEstados.Add(new OrdenesHistorialEstados
                {
                    IdOrden = orden.Id,
                    IdEstadoOrden = estadoTransito.Id,
                    ComentarioOperativo = $"Despacho {folioDesp} generado (Split {split.SubFolioSplit}, Guía {numGuia})",
                    FechaRegistro = now,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            await _audit.RegistrarCambioDatosAsync("envios.despachos_orden", despacho.Id, "INSERT", "{}", $"{{\"folio\":\"{folioDesp}\",\"guia\":\"{numGuia}\"}}", "Despacho y guía generados", uid.Value);
            TempData["MensajeOk"] = $"Despacho {folioDesp} y guía {numGuia} creados; orden {orden.FolioOrden} marcada EN_TRANSITO.";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error al crear despacho: {ex.Message}";
        }

        return RedirectToAction(nameof(Index), new { seccion = "despachos" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,FACTURACION")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearSplitParcial(long idOrden, string? notaParcial)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var orden = await _db.Ordenes.FirstOrDefaultAsync(o => o.Id == idOrden && o.Activo);
        if (orden is null)
        {
            TempData["MensajeErr"] = "Orden no encontrada.";
            return RedirectToAction(nameof(Index), new { seccion = "despachos" });
        }

        DateTime now = DateTime.Now;
        int numSplit = await _db.OrdenesSplitsAlmacen.CountAsync(s => s.IdOrden == orden.Id) + 1;
        string subFolio = $"{orden.FolioOrden}-S{numSplit}";

        var split = new OrdenesSplitsAlmacen
        {
            IdOrden = orden.Id,
            SubFolioSplit = subFolio,
            EstadoSplit = "SURTIENDO",
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };
        _db.OrdenesSplitsAlmacen.Add(split);

        if (!string.IsNullOrWhiteSpace(notaParcial))
        {
            string texto = $"SURTIDO_PARCIAL ({subFolio}): {notaParcial.Trim()}";
            if (texto.Length > 300) texto = texto[..300];
            var notaExistente = await _db.OrdenesNotasInstrucciones.FirstOrDefaultAsync(n => n.IdOrden == orden.Id);
            if (notaExistente is null)
            {
                _db.OrdenesNotasInstrucciones.Add(new OrdenesNotasInstrucciones
                {
                    IdOrden = orden.Id,
                    EsParaRegalo = false,
                    InstruccionesEntregaRepartidor = texto,
                    EmpaqueEspecialEcologico = false,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }
            else
            {
                notaExistente.InstruccionesEntregaRepartidor = texto;
                notaExistente.Activo = true;
                notaExistente.FechaModificacion = now;
                notaExistente.ModificadoPor = uid.Value;
            }
        }

        var estadoPrep = await _db.EstadosOrden.FirstOrDefaultAsync(e => e.Activo && e.CodigoEstado == "PREPARANDO");
        if (estadoPrep is not null)
        {
            orden.IdEstadoOrden = estadoPrep.Id;
            orden.FechaModificacion = now;
            orden.ModificadoPor = uid.Value;
            _db.OrdenesHistorialEstados.Add(new OrdenesHistorialEstados
            {
                IdOrden = orden.Id,
                IdEstadoOrden = estadoPrep.Id,
                ComentarioOperativo = $"Split de surtido parcial creado: {subFolio}",
                FechaRegistro = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });
        }

        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = $"Surtido parcial {subFolio} generado para la orden {orden.FolioOrden}.";
        return RedirectToAction(nameof(Index), new { seccion = "despachos" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EmpacarLoteBulto(long idPaqueteBulto, long idOrdenDetalle, long idLote, int cantidadPiezas)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        DateTime now = DateTime.Now;
        _db.PaquetesContenidoLotes.Add(new PaquetesContenidoLotes
        {
            IdPaqueteBulto = idPaqueteBulto,
            IdOrdenDetalle = idOrdenDetalle,
            IdLote = idLote,
            CantidadPiezasEnPaquete = Math.Max(1, cantidadPiezas),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = "Lote sanitario empacado en el bulto.";
        return RedirectToAction(nameof(Index), new { seccion = "despachos" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,FACTURACION")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarEventoTracking(long idGuiaRastreo, string codigoEstatusPaqueteria, string ubicacionCiudadEvento, string descripcionEvento)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string estatus = (codigoEstatusPaqueteria ?? "EN_TRANSITO").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(ubicacionCiudadEvento) || string.IsNullOrWhiteSpace(descripcionEvento))
        {
            TempData["MensajeErr"] = "Completa ciudad y descripción del evento.";
            return RedirectToAction(nameof(Index), new { seccion = "tracking" });
        }

        DateTime now = DateTime.Now;
        _db.EventosTrackingBitacora.Add(new EventosTrackingBitacora
        {
            IdGuiaRastreo = idGuiaRastreo,
            CodigoEstatusPaqueteria = estatus,
            UbicacionCiudadEvento = ubicacionCiudadEvento.Trim(),
            DescripcionEvento = descripcionEvento.Trim(),
            FechaHoraEvento = now,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });

        if (estatus == "ENTREGADO")
        {
            var despacho = await (
                from g in _db.GuiasRastreo
                join b in _db.PaquetesBultos on g.IdPaqueteBulto equals b.Id
                join d in _db.DespachosOrden on b.IdDespacho equals d.Id
                where g.Id == idGuiaRastreo
                select d
            ).FirstOrDefaultAsync();

            if (despacho is not null)
            {
                despacho.EstadoEnvio = "ENTREGADO";
                despacho.FechaEntregaReal = now;
                despacho.FechaModificacion = now;
                despacho.ModificadoPor = uid.Value;
            }
        }

        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = $"Evento de rastreo '{estatus}' registrado.";
        return RedirectToAction(nameof(Index), new { seccion = "tracking" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarIncidencia(long idDespacho, string tipoIncidencia, string descripcionHechos, decimal indemnizacionReclamada)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(descripcionHechos))
        {
            TempData["MensajeErr"] = "Describe los hechos de la incidencia.";
            return RedirectToAction(nameof(Index), new { seccion = "incidencias" });
        }

        DateTime now = DateTime.Now;
        _db.IncidenciasLogisticas.Add(new IncidenciasLogisticas
        {
            IdDespacho = idDespacho,
            TipoIncidencia = (tipoIncidencia ?? "RETRASO").Trim().ToUpperInvariant(),
            DescripcionHechos = descripcionHechos.Trim(),
            IndemnizacionReclamada = Math.Max(0, indemnizacionReclamada),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = "Incidencia logística registrada.";
        return RedirectToAction(nameof(Index), new { seccion = "incidencias" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarIntentoFallido(long idDespacho, int numeroVisita, string motivoNoEntrega)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(motivoNoEntrega))
        {
            TempData["MensajeErr"] = "Indica el motivo de no entrega.";
            return RedirectToAction(nameof(Index), new { seccion = "incidencias" });
        }

        DateTime now = DateTime.Now;
        _db.IntentosEntregaFallidos.Add(new IntentosEntregaFallidos
        {
            IdDespacho = idDespacho,
            NumeroVisita = Math.Max(1, numeroVisita),
            MotivoNoEntrega = motivoNoEntrega.Trim(),
            FechaIntento = now,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Intento fallido visita #{Math.Max(1, numeroVisita)} registrado.";
        return RedirectToAction(nameof(Index), new { seccion = "incidencias" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearServicioEnvio(string codigoServicio, string nombreServicio, int tiempoGarantizadoHoras)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string code = (codigoServicio ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(nombreServicio))
        {
            TempData["MensajeErr"] = "Completa código y nombre del servicio de envío.";
            return RedirectToAction(nameof(Index), new { seccion = "tarifas" });
        }

        _db.TiposServicioEnvio.Add(new TiposServicioEnvio
        {
            CodigoServicio = code,
            NombreServicio = nombreServicio.Trim(),
            TiempoGarantizadoHoras = Math.Max(12, tiempoGarantizadoHoras),
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Tipo de servicio '{nombreServicio}' creado.";
        return RedirectToAction(nameof(Index), new { seccion = "tarifas" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearTarifaPostal(long idTransportista, long idServicioEnvio, string cpOrigenPrefijo, string cpDestinoPrefijo, decimal pesoLimiteKg, decimal costoBaseEnvio, decimal costoKgAdicional)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string orig = (cpOrigenPrefijo ?? "257").Trim();
        string dest = (cpDestinoPrefijo ?? "066").Trim();
        if (orig.Length > 3) orig = orig[..3];
        if (dest.Length > 3) dest = dest[..3];

        _db.TarifasZonasPostales.Add(new TarifasZonasPostales
        {
            IdTransportista = idTransportista,
            IdServicioEnvio = idServicioEnvio,
            CodigoPostalOrigenPrefijo = orig,
            CodigoPostalDestinoPrefijo = dest,
            PesoLimiteKg = Math.Max(1m, pesoLimiteKg),
            CostoBaseEnvio = Math.Max(0m, costoBaseEnvio),
            CostoKgAdicional = Math.Max(0m, costoKgAdicional),
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Tarifa CP {orig} → {dest} guardada.";
        return RedirectToAction(nameof(Index), new { seccion = "tarifas" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearPuntoPickup(long idTransportista, long idAlmacenOrigen, string codigoLocker, string nombreEstablecimiento, string direccionCompleta, string horarioAtencion)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(codigoLocker) || string.IsNullOrWhiteSpace(nombreEstablecimiento))
        {
            TempData["MensajeErr"] = "Completa código de locker y establecimiento.";
            return RedirectToAction(nameof(Index), new { seccion = "tarifas" });
        }

        _db.PuntosRecoleccionPickup.Add(new PuntosRecoleccionPickup
        {
            IdTransportista = idTransportista,
            IdAlmacenOrigen = idAlmacenOrigen,
            CodigoLocker = codigoLocker.Trim().ToUpperInvariant(),
            NombreEstablecimiento = nombreEstablecimiento.Trim(),
            DireccionCompleta = string.IsNullOrWhiteSpace(direccionCompleta) ? "Centro" : direccionCompleta.Trim(),
            HorarioAtencion = string.IsNullOrWhiteSpace(horarioAtencion) ? "Lun-Sáb 9:00-20:00" : horarioAtencion.Trim(),
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Punto pickup '{nombreEstablecimiento}' registrado.";
        return RedirectToAction(nameof(Index), new { seccion = "tarifas" });
    }

    // Vista de rastreo en línea para el CLIENTE desde MisPedidos
    [HttpGet]
    public async Task<IActionResult> Rastreo(long idOrden)
    {
        long? cid = User.GetClienteId();
        var orden = await (
            from o in _db.Ordenes
            join eo in _db.EstadosOrden on o.IdEstadoOrden equals eo.Id
            where o.Id == idOrden && o.Activo
            select new { o.Id, o.FolioOrden, o.IdCliente, Estado = eo.NombreEstado }
        ).FirstOrDefaultAsync();

        if (orden is null)
        {
            TempData["MensajeErr"] = "Pedido no encontrado.";
            return RedirectToAction("MisPedidos", "Pedidos");
        }

        if (User.IsInRole("CLIENTE") && (!cid.HasValue || orden.IdCliente != cid.Value))
        {
            TempData["MensajeErr"] = "Solo puedes rastrear tus propios pedidos.";
            return RedirectToAction("MisPedidos", "Pedidos");
        }

        var despacho = await (
            from sp in _db.OrdenesSplitsAlmacen
            join d in _db.DespachosOrden on sp.Id equals d.IdOrdenSplit
            join tr in _db.TransportistasPaqueterias on d.IdTransportista equals tr.Id
            join se in _db.TiposServicioEnvio on d.IdServicioEnvio equals se.Id
            join b in _db.PaquetesBultos on d.Id equals b.IdDespacho into bJoin
            from b in bJoin.DefaultIfEmpty()
            join g in _db.GuiasRastreo on b.Id equals g.IdPaqueteBulto into gJoin
            from g in gJoin.DefaultIfEmpty()
            where sp.Activo && d.Activo && sp.IdOrden == orden.Id
            orderby d.Id descending
            select new
            {
                d.FolioDespacho,
                Transportista = tr.NombreComercial,
                Servicio = se.NombreServicio,
                d.FechaPromesaEntrega,
                GuiaId = (long?)g.Id,
                NumeroGuia = g != null ? g.NumeroGuiaTracking : null,
                UrlRastreo = g != null ? g.UrlRastreoDirecto : null
            }
        ).FirstOrDefaultAsync();

        var vm = new RastreoClienteVm
        {
            IdOrden = orden.Id,
            FolioOrden = orden.FolioOrden,
            EstadoOrden = orden.Estado,
            FolioDespacho = despacho?.FolioDespacho,
            Transportista = despacho?.Transportista,
            ServicioEnvio = despacho?.Servicio,
            NumeroGuiaTracking = despacho?.NumeroGuia,
            UrlRastreoDirecto = despacho?.UrlRastreo,
            FechaPromesaEntrega = despacho?.FechaPromesaEntrega
        };

        if (despacho?.GuiaId is long gid)
        {
            vm.Eventos = await _db.EventosTrackingBitacora
                .Where(e => e.Activo && e.IdGuiaRastreo == gid)
                .OrderByDescending(e => e.FechaHoraEvento)
                .Select(e => new TrackingEventoVm
                {
                    Id = e.Id,
                    NumeroGuiaTracking = despacho.NumeroGuia ?? "",
                    FolioDespacho = despacho.FolioDespacho,
                    CodigoEstatusPaqueteria = e.CodigoEstatusPaqueteria,
                    DescripcionEvento = e.DescripcionEvento,
                    UbicacionCiudadEvento = e.UbicacionCiudadEvento,
                    FechaHoraEvento = e.FechaHoraEvento
                }).ToListAsync();
        }

        return View(vm);
    }

    private static int ClampPagina(int pagina, int totalRegistros, int tamanio)
    {
        int totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanio));
        return Math.Clamp(pagina, 1, totalPaginas);
    }

    private Task<List<SelectOptionVm>> GetTransportistasSelectAsync()
        => _db.TransportistasPaqueterias.Where(t => t.Activo).OrderBy(t => t.NombreComercial)
            .Select(t => new SelectOptionVm { Id = t.Id, Texto = $"{t.CodigoTransportista} — {t.NombreComercial}" })
            .ToListAsync();

    private Task<List<SelectOptionVm>> GetServiciosSelectAsync()
        => _db.TiposServicioEnvio.Where(s => s.Activo).OrderBy(s => s.NombreServicio)
            .Select(s => new SelectOptionVm { Id = s.Id, Texto = $"{s.CodigoServicio} — {s.NombreServicio} ({s.TiempoGarantizadoHoras}h)" })
            .ToListAsync();
}
