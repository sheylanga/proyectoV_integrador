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
public sealed class ComprasController : Controller
{
    private readonly DermaEcomDbContext _db;
    private readonly AuditService _audit;

    public ComprasController(DermaEcomDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string seccion = "proveedores", int pagina = 1, int tamanio = 10)
    {
        tamanio = tamanio is 10 or 15 or 25 or 50 ? tamanio : 10;
        string sec = (seccion ?? "proveedores").Trim().ToLowerInvariant();
        if (sec is not ("proveedores" or "catalogo" or "requisiciones" or "ordenes" or "recepciones"))
            sec = "proveedores";

        var vm = new ComprasIndexVm { SeccionActiva = sec };
        int totalRegistros = 0;

        switch (sec)
        {
            case "proveedores":
            {
                var q =
                    from p in _db.Proveedores
                    where p.Activo
                    orderby p.Id descending
                    select new ProveedorResumenVm
                    {
                        Id = p.Id,
                        CodigoProveedor = p.CodigoProveedor,
                        NombreComercial = p.NombreComercial,
                        RazonSocial = p.RazonSocial,
                        RfcProveedor = p.RfcProveedor,
                        PaisOrigen = p.PaisOrigen,
                        DiasCreditoPago = p.DiasCreditoPago,
                        CalificacionCalidadSanitaria = p.CalificacionCalidadSanitaria,
                        ContactoPrincipal = _db.ContactosProveedor
                            .Where(c => c.Activo && c.IdProveedor == p.Id)
                            .OrderByDescending(c => c.EsContactoPrincipal)
                            .Select(c => c.NombreContacto + " (" + c.PuestoCargo + ")")
                            .FirstOrDefault(),
                        EmailContacto = _db.ContactosProveedor
                            .Where(c => c.Activo && c.IdProveedor == p.Id)
                            .OrderByDescending(c => c.EsContactoPrincipal)
                            .Select(c => c.EmailContacto)
                            .FirstOrDefault(),
                        SlaDiasEntrega = _db.ProveedorSlas
                            .Where(s => s.Activo && s.IdProveedor == p.Id)
                            .OrderByDescending(s => s.Id)
                            .Select(s => (int?)s.TiempoPromedioEntregaDias)
                            .FirstOrDefault(),
                        SlaToleranciaMermas = _db.ProveedorSlas
                            .Where(s => s.Activo && s.IdProveedor == p.Id)
                            .OrderByDescending(s => s.Id)
                            .Select(s => (decimal?)s.PorcentajeToleranciaMermas)
                            .FirstOrDefault()
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Proveedores = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.ProveedoresSelect = await GetProveedoresSelectAsync();
                break;
            }

            case "catalogo":
            {
                var q =
                    from pp in _db.ProveedorProductos
                    join p in _db.Proveedores on pp.IdProveedor equals p.Id
                    join vs in _db.VariantesSku on pp.IdVarianteSku equals vs.Id
                    join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                    where pp.Activo
                    orderby pp.Id descending
                    select new ProveedorProductoVm
                    {
                        Id = pp.Id,
                        Proveedor = p.NombreComercial,
                        SkuCodigo = vs.SkuCodigo,
                        Producto = pm.NombreComercial,
                        CodigoArticuloProveedor = pp.CodigoArticuloProveedor,
                        CostoNegociadoUnitario = pp.CostoNegociadoUnitario,
                        LoteMinimoCompra = pp.LoteMinimoCompra
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.CatalogoProveedor = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.ProveedoresSelect = await GetProveedoresSelectAsync();
                vm.VariantesSelect = await GetVariantesSelectAsync();
                break;
            }

            case "requisiciones":
            {
                var q =
                    from r in _db.Requisiciones
                    join rd in _db.RequisicionesDetalles on r.Id equals rd.IdRequisicion
                    join vs in _db.VariantesSku on rd.IdVarianteSku equals vs.Id
                    join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                    where r.Activo && rd.Activo
                    orderby r.Id descending
                    select new RequisicionResumenVm
                    {
                        Id = r.Id,
                        FolioRequisicion = r.FolioRequisicion,
                        DepartamentoSolicitante = r.DepartamentoSolicitante,
                        Prioridad = r.Prioridad,
                        MotivoSolicitud = r.MotivoSolicitud,
                        FechaLimiteRequerida = r.FechaLimiteRequerida,
                        Producto = pm.NombreComercial,
                        SkuCodigo = vs.SkuCodigo,
                        CantidadRequerida = rd.CantidadRequerida,
                        CantidadAprobada = rd.CantidadAprobada
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Requisiciones = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.VariantesSelect = await GetVariantesSelectAsync();
                break;
            }

            case "ordenes":
            {
                var q =
                    from oc in _db.OrdenesCompra
                    join p in _db.Proveedores on oc.IdProveedor equals p.Id
                    join eo in _db.EstadosOrdenCompra on oc.IdEstadoOc equals eo.Id
                    where oc.Activo
                    orderby oc.Id descending
                    select new OrdenCompraResumenVm
                    {
                        Id = oc.Id,
                        FolioOrdenCompra = oc.FolioOrdenCompra,
                        Proveedor = p.NombreComercial,
                        CodigoEstado = eo.CodigoEstado,
                        NombreEstado = eo.NombreEstado,
                        FechaEmision = oc.FechaEmision,
                        FechaEntregaEsperada = oc.FechaEntregaEsperada,
                        TotalOrdenCompra = oc.TotalOrdenCompra,
                        TotalPedido = _db.OrdenesCompraDetalles.Where(d => d.Activo && d.IdOrdenCompra == oc.Id).Sum(d => (int?)d.CantidadPedida) ?? 0,
                        TotalRecibido = _db.OrdenesCompraDetalles.Where(d => d.Activo && d.IdOrdenCompra == oc.Id).Sum(d => (int?)d.CantidadRecibida) ?? 0
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.OrdenesCompra = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
                vm.ProveedoresSelect = await GetProveedoresSelectAsync();
                vm.VariantesSelect = await GetVariantesSelectAsync();
                break;
            }

            case "recepciones":
            {
                var q =
                    from rm in _db.RecepcionesMercancia
                    join oc in _db.OrdenesCompra on rm.IdOrdenCompra equals oc.Id
                    join rd in _db.RecepcionesDetalles on rm.Id equals rd.IdRecepcion
                    join vs in _db.VariantesSku on rd.IdVarianteSku equals vs.Id
                    join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                    join qa in _db.InspeccionesSanitariasQa.Where(x => x.Activo) on rd.Id equals qa.IdRecepcionDetalle into qaJoin
                    from qa in qaJoin.DefaultIfEmpty()
                    where rm.Activo && rd.Activo
                    orderby rm.Id descending, rd.Id descending
                    select new RecepcionQaResumenVm
                    {
                        IdRecepcion = rm.Id,
                        IdRecepcionDetalle = rd.Id,
                        FolioRecepcion = rm.FolioRecepcion,
                        FolioOrdenCompra = oc.FolioOrdenCompra,
                        NumeroRemisionProveedor = rm.NumeroRemisionProveedor,
                        FechaIngresoMuelle = rm.FechaIngresoMuelle,
                        Producto = pm.NombreComercial,
                        SkuCodigo = vs.SkuCodigo,
                        Bultos = rd.CantidadRecibidaBultos,
                        UnidadesInspeccionadas = rd.CantidadUnidadesInspeccionadas,
                        TemperaturaLlegadaCelsius = rd.TemperaturaLlegadaCelsius,
                        CodigoLoteLaboratorio = qa != null ? qa.CodigoLoteLaboratorio : null,
                        FechaCaducidadImpresa = qa != null ? qa.FechaCaducidadImpresa : null,
                        DictamenQa = qa != null ? qa.DictamenQa : null
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.RecepcionesQa = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                vm.OrdenesCompraSelect = await (
                    from oc in _db.OrdenesCompra
                    join p in _db.Proveedores on oc.IdProveedor equals p.Id
                    where oc.Activo
                    orderby oc.Id descending
                    select new SelectOptionVm { Id = oc.Id, Texto = $"{oc.FolioOrdenCompra} — {p.NombreComercial}" }
                ).Take(60).ToListAsync();

                vm.VariantesSelect = await GetVariantesSelectAsync();

                vm.RecepcionesDetalleSelect = await (
                    from rd in _db.RecepcionesDetalles
                    join rm in _db.RecepcionesMercancia on rd.IdRecepcion equals rm.Id
                    join vs in _db.VariantesSku on rd.IdVarianteSku equals vs.Id
                    where rd.Activo && rm.Activo
                    orderby rd.Id descending
                    select new SelectOptionVm { Id = rd.Id, Texto = $"{rm.FolioRecepcion} — {vs.SkuCodigo} ({rd.CantidadUnidadesInspeccionadas} u.)" }
                ).Take(60).ToListAsync();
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
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearProveedor(string codigoProveedor, string razonSocial, string nombreComercial, string rfcProveedor, string paisOrigen, int diasCreditoPago, decimal calificacionCalidadSanitaria)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string code = (codigoProveedor ?? string.Empty).Trim().ToUpperInvariant();
        string rfc = (rfcProveedor ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(razonSocial) || string.IsNullOrWhiteSpace(nombreComercial) || string.IsNullOrWhiteSpace(rfc))
        {
            TempData["MensajeErr"] = "Completa código, razón social, nombre comercial y RFC del proveedor.";
            return RedirectToAction(nameof(Index), new { seccion = "proveedores" });
        }

        if (await _db.Proveedores.AnyAsync(p => p.CodigoProveedor == code))
        {
            TempData["MensajeErr"] = $"Ya existe un proveedor con el código '{code}'.";
            return RedirectToAction(nameof(Index), new { seccion = "proveedores" });
        }

        DateTime now = DateTime.Now;
        var prov = new Proveedores
        {
            CodigoProveedor = code,
            RazonSocial = razonSocial.Trim(),
            NombreComercial = nombreComercial.Trim(),
            RfcProveedor = rfc.Length > 13 ? rfc[..13] : rfc,
            PaisOrigen = string.IsNullOrWhiteSpace(paisOrigen) ? "México" : paisOrigen.Trim(),
            DiasCreditoPago = Math.Max(0, diasCreditoPago),
            CalificacionCalidadSanitaria = Math.Clamp(calificacionCalidadSanitaria, 1.00m, 5.00m),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };

        _db.Proveedores.Add(prov);
        await _db.SaveChangesAsync();
        await _audit.RegistrarCambioDatosAsync("compras.proveedores", prov.Id, "INSERT", "{}", $"{{\"codigo\":\"{code}\"}}", "Alta de proveedor en Compras", uid.Value);

        TempData["MensajeOk"] = $"Proveedor '{prov.NombreComercial}' registrado.";
        return RedirectToAction(nameof(Index), new { seccion = "proveedores" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearContactoProveedor(long idProveedor, string nombreContacto, string puestoCargo, string emailContacto, string telefonoDirecto, bool esContactoPrincipal)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(nombreContacto) || string.IsNullOrWhiteSpace(emailContacto))
        {
            TempData["MensajeErr"] = "Completa nombre y correo del contacto.";
            return RedirectToAction(nameof(Index), new { seccion = "proveedores" });
        }

        DateTime now = DateTime.Now;
        var contacto = new ContactosProveedor
        {
            IdProveedor = idProveedor,
            NombreContacto = nombreContacto.Trim(),
            PuestoCargo = string.IsNullOrWhiteSpace(puestoCargo) ? "Ejecutivo Comercial" : puestoCargo.Trim(),
            EmailContacto = emailContacto.Trim(),
            TelefonoDirecto = string.IsNullOrWhiteSpace(telefonoDirecto) ? "5500000000" : telefonoDirecto.Trim(),
            EsContactoPrincipal = esContactoPrincipal,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };

        _db.ContactosProveedor.Add(contacto);
        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = $"Contacto '{contacto.NombreContacto}' vinculado al proveedor.";
        return RedirectToAction(nameof(Index), new { seccion = "proveedores" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarSlaProveedor(long idProveedor, int tiempoPromedioEntregaDias, decimal porcentajeToleranciaMermas, decimal penalizacionPorDiaRetrasoPorc, DateOnly vigenciaAcuerdoFin)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        DateTime now = DateTime.Now;
        var sla = new ProveedorSlas
        {
            IdProveedor = idProveedor,
            TiempoPromedioEntregaDias = Math.Max(1, tiempoPromedioEntregaDias),
            PorcentajeToleranciaMermas = Math.Clamp(porcentajeToleranciaMermas, 0m, 25m),
            PenalizacionPorDiaRetrasoPorc = Math.Clamp(penalizacionPorDiaRetrasoPorc, 0m, 25m),
            VigenciaAcuerdoFin = vigenciaAcuerdoFin < DateOnly.FromDateTime(DateTime.Today) ? DateOnly.FromDateTime(DateTime.Today.AddYears(1)) : vigenciaAcuerdoFin,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };

        _db.ProveedorSlas.Add(sla);
        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = $"Acuerdo SLA registrado ({sla.TiempoPromedioEntregaDias} días de entrega).";
        return RedirectToAction(nameof(Index), new { seccion = "proveedores" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VincularProductoProveedor(long idProveedor, long idVarianteSku, string codigoArticuloProveedor, decimal costoNegociadoUnitario, int loteMinimoCompra)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(codigoArticuloProveedor) || costoNegociadoUnitario <= 0)
        {
            TempData["MensajeErr"] = "Completa código de artículo del proveedor y costo negociado.";
            return RedirectToAction(nameof(Index), new { seccion = "catalogo" });
        }

        DateTime now = DateTime.Now;
        _db.ProveedorProductos.Add(new ProveedorProductos
        {
            IdProveedor = idProveedor,
            IdVarianteSku = idVarianteSku,
            CodigoArticuloProveedor = codigoArticuloProveedor.Trim().ToUpperInvariant(),
            CostoNegociadoUnitario = costoNegociadoUnitario,
            LoteMinimoCompra = Math.Max(1, loteMinimoCompra),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });

        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = "Producto vinculado al catálogo del proveedor.";
        return RedirectToAction(nameof(Index), new { seccion = "catalogo" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearRequisicion(string departamentoSolicitante, string prioridad, string motivoSolicitud, DateOnly fechaLimiteRequerida, long idVarianteSku, int cantidadRequerida)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(departamentoSolicitante) || string.IsNullOrWhiteSpace(motivoSolicitud) || cantidadRequerida < 1)
        {
            TempData["MensajeErr"] = "Completa departamento, motivo y cantidad requerida.";
            return RedirectToAction(nameof(Index), new { seccion = "requisiciones" });
        }

        DateTime now = DateTime.Now;
        string folio = $"REQ-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var req = new Requisiciones
            {
                FolioRequisicion = folio,
                DepartamentoSolicitante = departamentoSolicitante.Trim(),
                Prioridad = string.IsNullOrWhiteSpace(prioridad) ? "MEDIA" : prioridad.Trim().ToUpperInvariant(),
                MotivoSolicitud = motivoSolicitud.Trim(),
                FechaLimiteRequerida = fechaLimiteRequerida < DateOnly.FromDateTime(DateTime.Today) ? DateOnly.FromDateTime(DateTime.Today.AddDays(7)) : fechaLimiteRequerida,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.Requisiciones.Add(req);
            await _db.SaveChangesAsync();

            _db.RequisicionesDetalles.Add(new RequisicionesDetalles
            {
                IdRequisicion = req.Id,
                IdVarianteSku = idVarianteSku,
                CantidadRequerida = cantidadRequerida,
                CantidadAprobada = 0,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            TempData["MensajeOk"] = $"Requisición {folio} registrada.";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error al registrar requisición: {ex.Message}";
        }

        return RedirectToAction(nameof(Index), new { seccion = "requisiciones" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AprobarRequisicion(long idRequisicion)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var detalles = await _db.RequisicionesDetalles
            .Where(d => d.Activo && d.IdRequisicion == idRequisicion)
            .ToListAsync();

        foreach (var d in detalles)
        {
            d.CantidadAprobada = d.CantidadRequerida;
            d.FechaModificacion = DateTime.Now;
            d.ModificadoPor = uid.Value;
        }

        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = $"Requisición #{idRequisicion} aprobada por completo.";
        return RedirectToAction(nameof(Index), new { seccion = "requisiciones" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearOrdenCompra(long idProveedor, long idVarianteSku, int cantidadPedida, decimal costoUnitarioCompra, DateOnly fechaEntregaEsperada, string condicionesPago)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (cantidadPedida < 1 || costoUnitarioCompra <= 0)
        {
            TempData["MensajeErr"] = "Ingresa cantidad pedida y costo unitario válidos.";
            return RedirectToAction(nameof(Index), new { seccion = "ordenes" });
        }

        var estadoEnviada = await _db.EstadosOrdenCompra.FirstOrDefaultAsync(e => e.Activo && e.CodigoEstado == "ENVIADA")
                         ?? await _db.EstadosOrdenCompra.FirstOrDefaultAsync(e => e.Activo);
        if (estadoEnviada is null)
        {
            TempData["MensajeErr"] = "No hay estados configurados en compras.estados_orden_compra.";
            return RedirectToAction(nameof(Index), new { seccion = "ordenes" });
        }

        DateTime now = DateTime.Now;
        decimal subtotal = Math.Round(cantidadPedida * costoUnitarioCompra, 2);
        decimal iva = Math.Round(subtotal * 0.16m, 2);
        decimal total = subtotal + iva;
        string folio = $"OC-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var oc = new OrdenesCompra
            {
                FolioOrdenCompra = folio,
                IdProveedor = idProveedor,
                IdEstadoOc = estadoEnviada.Id,
                FechaEmision = now,
                FechaEntregaEsperada = fechaEntregaEsperada < DateOnly.FromDateTime(DateTime.Today) ? DateOnly.FromDateTime(DateTime.Today.AddDays(5)) : fechaEntregaEsperada,
                Subtotal = subtotal,
                TotalIva = iva,
                TotalOrdenCompra = total,
                CondicionesPago = string.IsNullOrWhiteSpace(condicionesPago) ? "Crédito 30 días" : condicionesPago.Trim(),
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.OrdenesCompra.Add(oc);
            await _db.SaveChangesAsync();

            _db.OrdenesCompraDetalles.Add(new OrdenesCompraDetalles
            {
                IdOrdenCompra = oc.Id,
                IdVarianteSku = idVarianteSku,
                CantidadPedida = cantidadPedida,
                CantidadRecibida = 0,
                CostoUnitarioCompra = costoUnitarioCompra,
                ImporteTotalLinea = total,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            await _audit.RegistrarCambioDatosAsync("compras.ordenes_compra", oc.Id, "INSERT", "{}", $"{{\"folio\":\"{folio}\",\"total\":{total}}}", "Emisión de orden de compra a proveedor", uid.Value);

            TempData["MensajeOk"] = $"Orden de compra {folio} emitida por ${total:N2}.";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error al emitir orden de compra: {ex.Message}";
        }

        return RedirectToAction(nameof(Index), new { seccion = "ordenes" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstadoOc(long idOrdenCompra, string codigoEstado)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var oc = await _db.OrdenesCompra.FirstOrDefaultAsync(o => o.Id == idOrdenCompra && o.Activo);
        var estado = await _db.EstadosOrdenCompra.FirstOrDefaultAsync(e => e.Activo && e.CodigoEstado == codigoEstado);
        if (oc is null || estado is null)
        {
            TempData["MensajeErr"] = "Orden de compra o estado no encontrado.";
            return RedirectToAction(nameof(Index), new { seccion = "ordenes" });
        }

        oc.IdEstadoOc = estado.Id;
        oc.FechaModificacion = DateTime.Now;
        oc.ModificadoPor = uid.Value;
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Orden de compra {oc.FolioOrdenCompra} actualizada a '{estado.NombreEstado}'.";
        return RedirectToAction(nameof(Index), new { seccion = "ordenes" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarRecepcion(long idOrdenCompra, string numeroRemisionProveedor, long idVarianteSku, int cantidadRecibidaBultos, int cantidadUnidadesInspeccionadas, decimal? temperaturaLlegadaCelsius, string? observaciones)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(numeroRemisionProveedor) || cantidadUnidadesInspeccionadas < 1)
        {
            TempData["MensajeErr"] = "Completa número de remisión y unidades recibidas.";
            return RedirectToAction(nameof(Index), new { seccion = "recepciones" });
        }

        DateTime now = DateTime.Now;
        string folio = $"REC-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var rec = new RecepcionesMercancia
            {
                FolioRecepcion = folio,
                IdOrdenCompra = idOrdenCompra,
                NumeroRemisionProveedor = numeroRemisionProveedor.Trim(),
                FechaIngresoMuelle = now,
                ObservacionesChoferTransporte = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim(),
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.RecepcionesMercancia.Add(rec);
            await _db.SaveChangesAsync();

            _db.RecepcionesDetalles.Add(new RecepcionesDetalles
            {
                IdRecepcion = rec.Id,
                IdVarianteSku = idVarianteSku,
                CantidadRecibidaBultos = Math.Max(1, cantidadRecibidaBultos),
                CantidadUnidadesInspeccionadas = cantidadUnidadesInspeccionadas,
                TemperaturaLlegadaCelsius = temperaturaLlegadaCelsius,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            var ocDetalle = await _db.OrdenesCompraDetalles
                .FirstOrDefaultAsync(d => d.Activo && d.IdOrdenCompra == idOrdenCompra && d.IdVarianteSku == idVarianteSku);
            if (ocDetalle is not null)
            {
                ocDetalle.CantidadRecibida += cantidadUnidadesInspeccionadas;
                ocDetalle.FechaModificacion = now;
                ocDetalle.ModificadoPor = uid.Value;
            }

            var detallesOc = await _db.OrdenesCompraDetalles
                .Where(d => d.Activo && d.IdOrdenCompra == idOrdenCompra)
                .ToListAsync();

            bool surtidoCompleto = detallesOc.Count > 0 && detallesOc.All(d => d.CantidadRecibida >= d.CantidadPedida);
            string codigoEstadoDestino = surtidoCompleto ? "REC_TOTAL" : "REC_PARCIAL";

            var estadoRec = await _db.EstadosOrdenCompra.FirstOrDefaultAsync(e => e.Activo && e.CodigoEstado == codigoEstadoDestino)
                         ?? await _db.EstadosOrdenCompra.FirstOrDefaultAsync(e => e.Activo && e.CodigoEstado == "REC_PARCIAL")
                         ?? await _db.EstadosOrdenCompra.FirstOrDefaultAsync(e => e.Activo && e.CodigoEstado == "REC_TOTAL");

            var oc = await _db.OrdenesCompra.FirstOrDefaultAsync(o => o.Id == idOrdenCompra);
            if (oc is not null && estadoRec is not null)
            {
                oc.IdEstadoOc = estadoRec.Id;
                oc.FechaModificacion = now;
                oc.ModificadoPor = uid.Value;
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            string etiquetaSurtido = surtidoCompleto ? "Recepción Total (REC_TOTAL)" : "Surtido Parcial (REC_PARCIAL)";
            TempData["MensajeOk"] = $"Recepción en muelle {folio} registrada — {etiquetaSurtido}.";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error al registrar recepción: {ex.Message}";
        }

        return RedirectToAction(nameof(Index), new { seccion = "recepciones" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,ALMACEN_WMS,AUDITOR_COFEPRIS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarInspeccionQa(long idRecepcionDetalle, bool sellosSanitariosIntactos, bool empaqueSinDerrames, string codigoLoteLaboratorio, DateOnly fechaCaducidadImpresa, string dictamenQa, string justificacionSanitaria)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(codigoLoteLaboratorio) || string.IsNullOrWhiteSpace(justificacionSanitaria))
        {
            TempData["MensajeErr"] = "Completa lote de laboratorio y justificación sanitaria QA.";
            return RedirectToAction(nameof(Index), new { seccion = "recepciones" });
        }

        string dictamen = (dictamenQa ?? "APROBADO").Trim().ToUpperInvariant();
        if (dictamen is not ("APROBADO" or "CUARENTENA" or "RECHAZADO"))
            dictamen = "APROBADO";

        DateTime now = DateTime.Now;
        var qa = new InspeccionesSanitariasQa
        {
            IdRecepcionDetalle = idRecepcionDetalle,
            SellosSanitariosIntactos = sellosSanitariosIntactos,
            EmpaqueSinDerrames = empaqueSinDerrames,
            CodigoLoteLaboratorio = codigoLoteLaboratorio.Trim().ToUpperInvariant(),
            FechaCaducidadImpresa = fechaCaducidadImpresa,
            DictamenQa = dictamen,
            JustificacionSanitaria = justificacionSanitaria.Trim(),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };

        _db.InspeccionesSanitariasQa.Add(qa);
        await _db.SaveChangesAsync();

        await _audit.RegistrarCambioDatosAsync("compras.inspecciones_sanitarias_qa", qa.Id, "INSERT", "{}", $"{{\"lote\":\"{qa.CodigoLoteLaboratorio}\",\"dictamen\":\"{dictamen}\"}}", "Dictamen sanitario QA en recepción", uid.Value);
        TempData["MensajeOk"] = $"Inspección QA registrada con dictamen '{dictamen}'.";
        return RedirectToAction(nameof(Index), new { seccion = "recepciones" });
    }

    private static int ClampPagina(int pagina, int totalRegistros, int tamanio)
    {
        int totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanio));
        return Math.Clamp(pagina, 1, totalPaginas);
    }

    private Task<List<SelectOptionVm>> GetProveedoresSelectAsync()
        => _db.Proveedores.Where(p => p.Activo).OrderBy(p => p.NombreComercial)
            .Select(p => new SelectOptionVm { Id = p.Id, Texto = $"{p.CodigoProveedor} — {p.NombreComercial}" })
            .Take(80).ToListAsync();

    private Task<List<SelectOptionVm>> GetVariantesSelectAsync()
        => (from vs in _db.VariantesSku
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            where vs.Activo
            orderby pm.NombreComercial
            select new SelectOptionVm { Id = vs.Id, Texto = $"{vs.SkuCodigo} — {pm.NombreComercial}" })
            .Take(80).ToListAsync();
}
