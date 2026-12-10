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
public sealed class WmsController : Controller
{
    private readonly DermaEcomDbContext _db;
    private readonly AuditService _audit;

    public WmsController(DermaEcomDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        int paginaLotes = 1,
        int tamanioLotes = 10,
        int paginaRma = 1,
        int tamanioRma = 10,
        int paginaPaq = 1,
        int tamanioPaq = 10)
    {
        tamanioLotes = tamanioLotes is 10 or 15 or 25 or 50 ? tamanioLotes : 10;
        tamanioRma = tamanioRma is 10 or 15 or 25 or 50 ? tamanioRma : 10;
        tamanioPaq = tamanioPaq is 10 or 15 or 25 or 50 ? tamanioPaq : 10;

        var queryLotes =
            from ilu in _db.InventarioLotesUbicacion
            join wls in _db.LotesFabricacionSanitaria on ilu.IdLote equals wls.Id
            join pu in _db.PasillosUbicaciones on ilu.IdUbicacion equals pu.Id
            join za in _db.ZonasAlmacen on pu.IdZonaAlmacen equals za.Id
            join ac in _db.AlmacenesCedis on za.IdAlmacen equals ac.Id
            join vs in _db.VariantesSku on wls.IdVarianteSku equals vs.Id
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            where ilu.Activo && wls.Activo
            orderby wls.FechaCaducidad ascending, ilu.StockDisponible descending
            select new LoteFefoVm
            {
                InventarioId = ilu.Id,
                LoteId = wls.Id,
                NumeroLoteFabricante = wls.NumeroLoteFabricante,
                FechaFabricacion = wls.FechaFabricacion,
                FechaCaducidad = wls.FechaCaducidad,
                CuarentenaSanitaria = wls.CuarentenaSanitaria,
                Producto = pm.NombreComercial,
                SkuCodigo = vs.SkuCodigo,
                NombreAlmacen = ac.NombreAlmacen,
                CodigoZona = za.CodigoZona,
                CodigoUbicacion = pu.CodigoUbicacion,
                StockDisponible = ilu.StockDisponible,
                StockApartadoPedidos = ilu.StockApartadoPedidos
            };

        int totalLotes = await queryLotes.CountAsync();
        int totalPaginasLotes = Math.Max(1, (int)Math.Ceiling(totalLotes / (double)tamanioLotes));
        paginaLotes = Math.Clamp(paginaLotes, 1, totalPaginasLotes);

        var lotes = await queryLotes
            .Skip((paginaLotes - 1) * tamanioLotes)
            .Take(tamanioLotes)
            .ToListAsync();

        var queryRma =
            from s in _db.SolicitudesRma
            join o in _db.Ordenes on s.IdOrden equals o.Id
            join m in _db.MotivosDevolucionRma on s.IdMotivoRma equals m.Id
            where s.Activo
            orderby s.Id descending
            select new RmaResumenVm
            {
                Id = s.Id,
                FolioRma = s.FolioRma,
                FolioOrden = o.FolioOrden,
                CodigoMotivo = m.CodigoMotivo,
                EstadoRma = s.EstadoRma,
                DescripcionCasoCliente = s.DescripcionCasoCliente,
                FechaCreacion = s.FechaCreacion
            };

        int totalRmas = await queryRma.CountAsync();
        int totalPaginasRma = Math.Max(1, (int)Math.Ceiling(totalRmas / (double)tamanioRma));
        paginaRma = Math.Clamp(paginaRma, 1, totalPaginasRma);

        var rmas = await queryRma
            .Skip((paginaRma - 1) * tamanioRma)
            .Take(tamanioRma)
            .ToListAsync();

        var queryPaq = _db.TransportistasPaqueterias
            .OrderByDescending(p => p.Activo)
            .ThenBy(p => p.Id)
            .Select(p => new PaqueteriaVm
            {
                Id = p.Id,
                CodigoTransportista = p.CodigoTransportista,
                NombreComercial = p.NombreComercial,
                ApiEndpointTracking = p.ApiEndpointTracking,
                Activo = p.Activo,
                FechaCreacion = p.FechaCreacion
            });

        int totalPaq = await queryPaq.CountAsync();
        int totalPaginasPaq = Math.Max(1, (int)Math.Ceiling(totalPaq / (double)tamanioPaq));
        paginaPaq = Math.Clamp(paginaPaq, 1, totalPaginasPaq);

        var paqueterias = await queryPaq
            .Skip((paginaPaq - 1) * tamanioPaq)
            .Take(tamanioPaq)
            .ToListAsync();

        var vm = new WmsIndexVm
        {
            LotesFefo = lotes,
            PaginacionLotes = new PaginacionVm
            {
                PaginaActual = paginaLotes,
                TamanioPagina = tamanioLotes,
                TotalRegistros = totalLotes,
                ActionName = nameof(Index),
                ParamPagina = "paginaLotes",
                ParamTamanio = "tamanioLotes",
                ExtraRouteValues = new Dictionary<string, string>
                {
                    ["paginaRma"] = paginaRma.ToString(),
                    ["tamanioRma"] = tamanioRma.ToString(),
                    ["paginaPaq"] = paginaPaq.ToString(),
                    ["tamanioPaq"] = tamanioPaq.ToString()
                }
            },
            SolicitudesRma = rmas,
            PaginacionRma = new PaginacionVm
            {
                PaginaActual = paginaRma,
                TamanioPagina = tamanioRma,
                TotalRegistros = totalRmas,
                ActionName = nameof(Index),
                ParamPagina = "paginaRma",
                ParamTamanio = "tamanioRma",
                ExtraRouteValues = new Dictionary<string, string>
                {
                    ["paginaLotes"] = paginaLotes.ToString(),
                    ["tamanioLotes"] = tamanioLotes.ToString(),
                    ["paginaPaq"] = paginaPaq.ToString(),
                    ["tamanioPaq"] = tamanioPaq.ToString()
                }
            },
            Paqueterias = paqueterias,
            PaginacionPaqueterias = new PaginacionVm
            {
                PaginaActual = paginaPaq,
                TamanioPagina = tamanioPaq,
                TotalRegistros = totalPaq,
                ActionName = nameof(Index),
                ParamPagina = "paginaPaq",
                ParamTamanio = "tamanioPaq",
                ExtraRouteValues = new Dictionary<string, string>
                {
                    ["paginaLotes"] = paginaLotes.ToString(),
                    ["tamanioLotes"] = tamanioLotes.ToString(),
                    ["paginaRma"] = paginaRma.ToString(),
                    ["tamanioRma"] = tamanioRma.ToString()
                }
            },
            Variantes = await (
                from vs in _db.VariantesSku
                join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                where vs.Activo
                orderby vs.Id
                select new SelectOptionVm { Id = vs.Id, Texto = $"{vs.SkuCodigo} — {pm.NombreComercial} ({vs.NombrePresentacion})" }
            ).ToListAsync(),
            Ubicaciones = await (
                from pu in _db.PasillosUbicaciones
                join za in _db.ZonasAlmacen on pu.IdZonaAlmacen equals za.Id
                join ac in _db.AlmacenesCedis on za.IdAlmacen equals ac.Id
                where pu.Activo
                orderby pu.Id
                select new SelectOptionVm { Id = pu.Id, Texto = $"{ac.NombreAlmacen} / {za.CodigoZona} / {pu.CodigoUbicacion}" }
            ).ToListAsync(),
            TiposMovimiento = await _db.TiposMovimientoInventario
                .Where(t => t.Activo)
                .OrderBy(t => t.Id)
                .Select(t => new SelectOptionVm
                {
                    Id = t.Id,
                    Texto = $"{t.CodigoMovimiento} ({(t.SignoAfectacion > 0 ? "+" : "-")}) — {t.NombreMovimiento}"
                }).ToListAsync(),
            MotivosRma = await _db.MotivosDevolucionRma
                .Where(m => m.Activo)
                .OrderBy(m => m.Id)
                .Select(m => new SelectOptionVm { Id = m.Id, Texto = $"{m.CodigoMotivo} — {m.DescripcionMotivo}" })
                .ToListAsync()
        };

        return View(vm);
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearLote(CrearLoteVm form)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (form.FechaCaducidad <= form.FechaFabricacion)
        {
            TempData["MensajeErr"] = "La fecha de caducidad debe ser posterior a la fabricación.";
            return RedirectToAction(nameof(Index));
        }

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var sku = await _db.VariantesSku.FirstOrDefaultAsync(v => v.Id == form.VarianteSkuId && v.Activo);
            if (sku is null)
            {
                TempData["MensajeErr"] = "Variante SKU no encontrada.";
                return RedirectToAction(nameof(Index));
            }

            DateTime now = DateTime.Now;
            string loteNum = form.NumeroLoteFabricante.Trim();
            var lote = new LotesFabricacionSanitaria
            {
                IdVarianteSku = form.VarianteSkuId,
                NumeroLoteFabricante = loteNum,
                FechaFabricacion = form.FechaFabricacion,
                FechaCaducidad = form.FechaCaducidad,
                CertificadoCalidadLoteUrl = string.IsNullOrWhiteSpace(form.CertificadoUrl)
                    ? $"https://qa.dermacare.mx/coa/{loteNum}.pdf"
                    : form.CertificadoUrl.Trim(),
                CuarentenaSanitaria = false,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.LotesFabricacionSanitaria.Add(lote);
            await _db.SaveChangesAsync();

            var inv = new InventarioLotesUbicacion
            {
                IdLote = lote.Id,
                IdUbicacion = form.UbicacionId,
                StockDisponible = form.StockInicial,
                StockApartadoPedidos = 0,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.InventarioLotesUbicacion.Add(inv);
            await _db.SaveChangesAsync();

            long tipoMovId = await _db.TiposMovimientoInventario
                .Where(t => t.SignoAfectacion > 0 && t.Activo)
                .OrderBy(t => t.Id)
                .Select(t => t.Id)
                .FirstOrDefaultAsync();

            if (tipoMovId > 0)
            {
                _db.KardexMovimientos.Add(new KardexMovimientos
                {
                    IdInventarioStock = inv.Id,
                    IdTipoMovimiento = tipoMovId,
                    CantidadMovimiento = form.StockInicial,
                    SaldoAnterior = 0,
                    SaldoResultante = form.StockInicial,
                    FolioDocumentoOrigen = $"LOTE-ALTA-{lote.Id}",
                    CostoUnitarioMovimiento = sku.CostoEstandarCompra,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
                await _db.SaveChangesAsync();
            }

            await tx.CommitAsync();

            await _audit.RegistrarEventoSeguridadAsync(1, uid.Value, HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1", Request.Headers.UserAgent.ToString(), "WMS_FEFO_MVC", $"Alta de lote sanitario {loteNum} (ID={lote.Id}) con {form.StockInicial} piezas.");
            TempData["MensajeOk"] = $"Lote {loteNum} registrado en inventario FEFO y Kardex.";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error al registrar lote: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MovimientoKardex(MovimientoKardexVm form)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var tm = await _db.TiposMovimientoInventario.FirstOrDefaultAsync(t => t.Id == form.TipoMovimientoId && t.Activo);
            if (tm is null)
            {
                TempData["MensajeErr"] = "Tipo de movimiento inválido.";
                return RedirectToAction(nameof(Index));
            }

            var invData = await (
                from ilu in _db.InventarioLotesUbicacion
                join wls in _db.LotesFabricacionSanitaria on ilu.IdLote equals wls.Id
                join vs in _db.VariantesSku on wls.IdVarianteSku equals vs.Id
                where ilu.Id == form.InventarioStockId && ilu.Activo
                select new { Inventario = ilu, vs.CostoEstandarCompra }
            ).FirstOrDefaultAsync();

            if (invData is null)
            {
                TempData["MensajeErr"] = "Registro de inventario no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            int saldoAnt = invData.Inventario.StockDisponible;
            int nuevoSaldo = saldoAnt + (tm.SignoAfectacion * form.Cantidad);
            if (nuevoSaldo < 0)
            {
                TempData["MensajeErr"] = $"Stock insuficiente: disponible {saldoAnt}, salida solicitada {form.Cantidad}.";
                return RedirectToAction(nameof(Index));
            }

            DateTime now = DateTime.Now;
            invData.Inventario.StockDisponible = nuevoSaldo;
            invData.Inventario.FechaModificacion = now;
            invData.Inventario.ModificadoPor = uid.Value;

            _db.KardexMovimientos.Add(new KardexMovimientos
            {
                IdInventarioStock = invData.Inventario.Id,
                IdTipoMovimiento = tm.Id,
                CantidadMovimiento = form.Cantidad,
                SaldoAnterior = saldoAnt,
                SaldoResultante = nuevoSaldo,
                FolioDocumentoOrigen = string.IsNullOrWhiteSpace(form.FolioDocumento) ? $"KDX-{now:yyyyMMddHHmmss}" : form.FolioDocumento.Trim(),
                CostoUnitarioMovimiento = invData.CostoEstandarCompra,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            TempData["MensajeOk"] = $"Movimiento Kardex aplicado. Saldo: {saldoAnt} → {nuevoSaldo}.";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error en movimiento Kardex: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearRma(CrearRmaVm form)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        bool existeOrden = await _db.Ordenes.AnyAsync(o => o.Id == form.OrdenId && o.Activo);
        if (!existeOrden)
        {
            TempData["MensajeErr"] = $"La orden #{form.OrdenId} no existe o está inactiva.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        string folio = $"RMA-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        _db.SolicitudesRma.Add(new SolicitudesRma
        {
            FolioRma = folio,
            IdOrden = form.OrdenId,
            IdMotivoRma = form.MotivoRmaId,
            EstadoRma = "SOLICITADA",
            FotografiaEvidenciaUrl = $"https://evidencias.dermacare.mx/{folio}.jpg",
            DescripcionCasoCliente = form.DescripcionCaso.Trim(),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });

        await _db.SaveChangesAsync();
        await _audit.RegistrarEventoSeguridadAsync(1, uid.Value, HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1", Request.Headers.UserAgent.ToString(), "POSTVENTA_RMA_MVC", $"Solicitud RMA {folio} creada para orden ID={form.OrdenId}.");
        TempData["MensajeOk"] = $"Solicitud RMA {folio} registrada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearPaqueteria(CrearPaqueteriaVm form)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string codigo = (form.CodigoTransportista ?? string.Empty).Trim().ToUpperInvariant();
        string nombre = (form.NombreComercial ?? string.Empty).Trim();
        string endpoint = (form.ApiEndpointTracking ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(endpoint))
        {
            TempData["MensajeErr"] = "Completa código, nombre comercial y endpoint de rastreo.";
            return RedirectToAction(nameof(Index));
        }

        bool existe = await _db.TransportistasPaqueterias.AnyAsync(p => p.CodigoTransportista == codigo);
        if (existe)
        {
            TempData["MensajeErr"] = $"Ya existe una paquetería registrada con el código '{codigo}'.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        var nueva = new TransportistasPaqueterias
        {
            CodigoTransportista = codigo,
            NombreComercial = nombre,
            ApiEndpointTracking = endpoint,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };

        _db.TransportistasPaqueterias.Add(nueva);
        await _db.SaveChangesAsync();

        await _audit.RegistrarCambioDatosAsync(
            "envios.transportistas_paqueterias",
            nueva.Id,
            "INSERT",
            "{}",
            $"{{\"codigo\":\"{codigo}\",\"nombre\":\"{nombre}\"}}",
            "Alta de paquetería en catálogo WMS",
            uid.Value);

        TempData["MensajeOk"] = $"Paquetería {nombre} ({codigo}) registrada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstadoPaqueteria(long idPaqueteria)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var paq = await _db.TransportistasPaqueterias.FirstOrDefaultAsync(p => p.Id == idPaqueteria);
        if (paq is null)
        {
            TempData["MensajeErr"] = "Paquetería no encontrada.";
            return RedirectToAction(nameof(Index));
        }

        bool previo = paq.Activo;
        DateTime now = DateTime.Now;
        paq.Activo = !previo;
        paq.FechaModificacion = now;
        paq.ModificadoPor = uid.Value;
        paq.FechaBaja = paq.Activo ? null : now;
        paq.EliminadoPor = paq.Activo ? null : uid.Value;

        await _db.SaveChangesAsync();

        await _audit.RegistrarCambioDatosAsync(
            "envios.transportistas_paqueterias",
            paq.Id,
            paq.Activo ? "REACTIVATE" : "SOFT_DELETE",
            $"{{\"activo\":{(previo ? "true" : "false")}}}",
            $"{{\"activo\":{(paq.Activo ? "true" : "false")}}}",
            paq.Activo ? "Reactivación de paquetería" : "Baja lógica de paquetería",
            uid.Value);

        TempData["MensajeOk"] = $"Paquetería {paq.NombreComercial} marcada como {(paq.Activo ? "Activa" : "Inactiva")}.";
        return RedirectToAction(nameof(Index));
    }
}
