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
public sealed class ClinicoController : Controller
{
    private readonly DermaEcomDbContext _db;
    private readonly AuditService _audit;

    public ClinicoController(DermaEcomDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet]
    [Authorize(Roles = "ADMIN,DERMOCONSULTOR,AUDITOR_COFEPRIS")]
    public async Task<IActionResult> Index(string seccion = "clinico", int pagina = 1, int tamanio = 10)
    {
        tamanio = tamanio is 10 or 15 or 25 or 50 ? tamanio : 10;
        string sec = (seccion ?? "clinico").Trim().ToLowerInvariant();
        if (sec is not ("clinico" or "maquillaje" or "kits" or "rutinas"))
            sec = "clinico";

        var vm = new ClinicoIndexVm { SeccionActiva = sec };
        int totalRegistros = 0;

        switch (sec)
        {
            case "clinico":
            {
                var q =
                    from r in _db.RegistrosSanitariosCofepris
                    join p in _db.ProductosMaestros on r.IdProducto equals p.Id
                    where r.Activo
                    orderby r.Id descending
                    select new RegistroCofeprisVm
                    {
                        Producto = p.NombreComercial,
                        NumeroRegistroSanitario = r.NumeroRegistroSanitario,
                        FolioIngresoTramite = r.FolioIngresoTramite,
                        FechaEmision = r.FechaEmision,
                        FechaVencimiento = r.FechaVencimiento,
                        EstatusRegulatorio = r.EstatusRegulatorio
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.RegistrosCofepris = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                vm.Ingredientes = await _db.IngredientesInci.Where(i => i.Activo).OrderBy(i => i.NombreInci)
                    .Take(20)
                    .Select(i => new IngredienteDetalleVm
                    {
                        NombreInci = i.NombreInci,
                        NombreComun = i.NombreComun,
                        FuncionPrincipal = i.FuncionPrincipal,
                        IndiceComedogenico = i.IndiceComedogenico,
                        EsAlergenoFrecuente = i.EsAlergenoFrecuente
                    }).ToListAsync();

                vm.ProductosSelect = await GetProductosSelectAsync();
                break;
            }

            case "maquillaje":
            {
                var q =
                    from tv in _db.TonosVariante
                    join sub in _db.SubtonosMaquillaje on tv.IdSubtono equals sub.Id
                    join ac in _db.AcabadosMaquillaje on tv.IdAcabado equals ac.Id
                    where tv.Activo
                    orderby tv.Id descending
                    select new TonoVarianteVm
                    {
                        CodigoTonoColor = tv.CodigoTonoColor,
                        NombreTono = tv.NombreTono,
                        ColorHexadecimal = tv.ColorHexadecimal,
                        Subtono = sub.NombreSubtono,
                        Acabado = ac.NombreAcabado
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Tonos = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                vm.VariantesSelect = await GetVariantesSelectAsync();
                vm.SubtonosSelect = await _db.SubtonosMaquillaje.Where(s => s.Activo).OrderBy(s => s.Id)
                    .Select(s => new SelectOptionVm { Id = s.Id, Texto = s.NombreSubtono }).ToListAsync();
                vm.AcabadosSelect = await _db.AcabadosMaquillaje.Where(a => a.Activo).OrderBy(a => a.Id)
                    .Select(a => new SelectOptionVm { Id = a.Id, Texto = a.NombreAcabado }).ToListAsync();
                break;
            }

            case "kits":
            {
                var q = _db.HistorialPreciosBase
                    .Join(_db.VariantesSku, h => h.IdVarianteSku, v => v.Id, (h, v) => new { h, v })
                    .Join(_db.ProductosMaestros, hv => hv.v.IdProducto, p => p.Id, (hv, p) => new HistorialPrecioVm
                    {
                        SkuCodigo = hv.v.SkuCodigo,
                        Producto = p.NombreComercial,
                        PrecioAnterior = hv.h.PrecioAnterior,
                        PrecioNuevo = hv.h.PrecioNuevo,
                        MotivoCambio = hv.h.MotivoCambio,
                        FechaCreacion = hv.h.FechaCreacion
                    })
                    .OrderByDescending(x => x.FechaCreacion);

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.HistorialPrecios = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();

                var kitsRaw = await _db.KitsSets.Where(k => k.Activo).OrderByDescending(k => k.Id).Take(20).ToListAsync();
                var kitIds = kitsRaw.Select(k => k.Id).ToList();
                var items = await (
                    from ki in _db.KitsItems
                    join vs in _db.VariantesSku on ki.IdVarianteSku equals vs.Id
                    join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                    where ki.Activo && kitIds.Contains(ki.IdKit)
                    select new { ki.IdKit, Texto = $"{ki.CantidadUnidades}x {pm.NombreComercial} ({vs.SkuCodigo})" }
                ).ToListAsync();

                vm.Kits = kitsRaw.Select(k => new KitResumenVm
                {
                    Id = k.Id,
                    CodigoKit = k.CodigoKit,
                    NombreKit = k.NombreKit,
                    Descripcion = k.Descripcion,
                    DescuentoPorcentualKit = k.DescuentoPorcentualKit,
                    ItemsTexto = items.Where(i => i.IdKit == k.Id).Select(i => i.Texto).ToList()
                }).ToList();

                vm.KitsSelect = kitsRaw.Select(k => new SelectOptionVm { Id = k.Id, Texto = $"{k.CodigoKit} — {k.NombreKit}" }).ToList();
                vm.ProductosSelect = await GetProductosSelectAsync();
                vm.VariantesSelect = await GetVariantesSelectAsync();
                break;
            }

            case "rutinas":
            {
                var q =
                    from r in _db.RutinasBelleza
                    join c in _db.Clientes on r.IdCliente equals c.Id
                    where r.Activo
                    orderby r.Id descending
                    select new RutinaResumenVm
                    {
                        Id = r.Id,
                        NombreRutina = r.NombreRutina,
                        MomentoDia = r.MomentoDia,
                        Cliente = c.Nombres + " " + c.PrimerApellido,
                        EsPublica = r.EsPublica
                    };

                totalRegistros = await q.CountAsync();
                pagina = ClampPagina(pagina, totalRegistros, tamanio);
                vm.Rutinas = await q.Skip((pagina - 1) * tamanio).Take(tamanio).ToListAsync();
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
    [Authorize(Roles = "ADMIN,DERMOCONSULTOR,AUDITOR_COFEPRIS")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearRegistroCofepris(long idProducto, string numeroRegistroSanitario, string folioIngresoTramite, DateOnly fechaEmision, DateOnly fechaVencimiento, string estatusRegulatorio)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(numeroRegistroSanitario))
        {
            TempData["MensajeErr"] = "Ingresa el número de registro sanitario COFEPRIS.";
            return RedirectToAction(nameof(Index), new { seccion = "clinico" });
        }

        _db.RegistrosSanitariosCofepris.Add(new RegistrosSanitariosCofepris
        {
            IdProducto = idProducto,
            NumeroRegistroSanitario = numeroRegistroSanitario.Trim().ToUpperInvariant(),
            FolioIngresoTramite = string.IsNullOrWhiteSpace(folioIngresoTramite) ? $"COF-{DateTime.Now:yyyyMMddHHmm}" : folioIngresoTramite.Trim(),
            FechaEmision = fechaEmision,
            FechaVencimiento = fechaVencimiento <= fechaEmision ? fechaEmision.AddYears(5) : fechaVencimiento,
            EstatusRegulatorio = string.IsNullOrWhiteSpace(estatusRegulatorio) ? "VIGENTE" : estatusRegulatorio.Trim().ToUpperInvariant(),
            DocumentoOficialUrl = $"/cofepris/{numeroRegistroSanitario.Trim()}.pdf",
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = "Registro sanitario COFEPRIS guardado.";
        return RedirectToAction(nameof(Index), new { seccion = "clinico" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,DERMOCONSULTOR")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearAdvertencia(long idProducto, string tipoAdvertencia, string textoAdvertencia, string medidaEnCasoIngestion)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(textoAdvertencia))
        {
            TempData["MensajeErr"] = "Escribe el texto de advertencia.";
            return RedirectToAction(nameof(Index), new { seccion = "clinico" });
        }

        _db.AdvertenciasContraindicaciones.Add(new AdvertenciasContraindicaciones
        {
            IdProducto = idProducto,
            TipoAdvertencia = string.IsNullOrWhiteSpace(tipoAdvertencia) ? "PRECAUCION" : tipoAdvertencia.Trim().ToUpperInvariant(),
            TextoAdvertencia = textoAdvertencia.Trim(),
            MedidaEnCasoIngestion = string.IsNullOrWhiteSpace(medidaEnCasoIngestion) ? "Consultar a un médico de inmediato." : medidaEnCasoIngestion.Trim(),
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = "Advertencia clínica agregada al producto.";
        return RedirectToAction(nameof(Index), new { seccion = "clinico" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,DERMOCONSULTOR")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearTonoVariante(long idVarianteSku, long idSubtono, long idAcabado, string codigoTonoColor, string nombreTono, string colorHexadecimal)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(codigoTonoColor) || string.IsNullOrWhiteSpace(nombreTono))
        {
            TempData["MensajeErr"] = "Completa código y nombre del tono.";
            return RedirectToAction(nameof(Index), new { seccion = "maquillaje" });
        }

        string hex = string.IsNullOrWhiteSpace(colorHexadecimal) ? "#E5B89B" : colorHexadecimal.Trim();
        if (hex.Length > 7) hex = hex[..7];

        _db.TonosVariante.Add(new TonosVariante
        {
            IdVarianteSku = idVarianteSku,
            IdSubtono = idSubtono,
            IdAcabado = idAcabado,
            CodigoTonoColor = codigoTonoColor.Trim().ToUpperInvariant(),
            NombreTono = nombreTono.Trim(),
            ColorHexadecimal = hex,
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Tono '{nombreTono}' agregado.";
        return RedirectToAction(nameof(Index), new { seccion = "maquillaje" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,DERMOCONSULTOR")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarMultimedia(long idVarianteSku, string tipoArchivo, string urlRecurso, string textoAlternativo, bool esImagenPrincipal)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(urlRecurso))
        {
            TempData["MensajeErr"] = "Ingresa la URL del recurso multimedia.";
            return RedirectToAction(nameof(Index), new { seccion = "maquillaje" });
        }

        _db.MultimediaVariantes.Add(new MultimediaVariantes
        {
            IdVarianteSku = idVarianteSku,
            TipoArchivo = string.IsNullOrWhiteSpace(tipoArchivo) ? "IMAGEN" : tipoArchivo.Trim().ToUpperInvariant(),
            UrlRecurso = urlRecurso.Trim(),
            TextoAlternativoAccesibilidad = string.IsNullOrWhiteSpace(textoAlternativo) ? "Imagen de producto" : textoAlternativo.Trim(),
            NumeroOrden = 1,
            EsImagenPrincipal = esImagenPrincipal,
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = "Recurso multimedia registrado.";
        return RedirectToAction(nameof(Index), new { seccion = "maquillaje" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearKit(string codigoKit, string nombreKit, string descripcion, decimal descuentoPorcentualKit)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        string code = (codigoKit ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(nombreKit))
        {
            TempData["MensajeErr"] = "Completa código y nombre del kit.";
            return RedirectToAction(nameof(Index), new { seccion = "kits" });
        }

        _db.KitsSets.Add(new KitsSets
        {
            CodigoKit = code,
            NombreKit = nombreKit.Trim(),
            Descripcion = string.IsNullOrWhiteSpace(descripcion) ? nombreKit.Trim() : descripcion.Trim(),
            DescuentoPorcentualKit = Math.Clamp(descuentoPorcentualKit, 0m, 50m),
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = $"Kit '{nombreKit}' creado.";
        return RedirectToAction(nameof(Index), new { seccion = "kits" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarItemKit(long idKit, long idVarianteSku, int cantidadUnidades)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        _db.KitsItems.Add(new KitsItems
        {
            IdKit = idKit,
            IdVarianteSku = idVarianteSku,
            CantidadUnidades = Math.Max(1, cantidadUnidades),
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = "Producto agregado al kit.";
        return RedirectToAction(nameof(Index), new { seccion = "kits" });
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActualizarPrecioSku(long idVarianteSku, decimal precioNuevo, string motivoCambio)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        var sku = await _db.VariantesSku.FirstOrDefaultAsync(v => v.Id == idVarianteSku && v.Activo);
        if (sku is null || precioNuevo <= 0 || string.IsNullOrWhiteSpace(motivoCambio))
        {
            TempData["MensajeErr"] = "Verifica SKU, precio nuevo y motivo.";
            return RedirectToAction(nameof(Index), new { seccion = "kits" });
        }

        DateTime now = DateTime.Now;
        decimal anterior = sku.PrecioBaseMenudeo;
        sku.PrecioBaseMenudeo = precioNuevo;
        sku.FechaModificacion = now;
        sku.ModificadoPor = uid.Value;

        _db.HistorialPreciosBase.Add(new HistorialPreciosBase
        {
            IdVarianteSku = sku.Id,
            PrecioAnterior = anterior,
            PrecioNuevo = precioNuevo,
            MotivoCambio = motivoCambio.Trim(),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });

        await _db.SaveChangesAsync();
        await _audit.RegistrarCambioDatosAsync("catalogo.variantes_sku", sku.Id, "UPDATE", $"{{\"precio\":{anterior}}}", $"{{\"precio\":{precioNuevo}}}", motivoCambio.Trim(), uid.Value);

        TempData["MensajeOk"] = $"Precio de {sku.SkuCodigo} actualizado: ${anterior:N2} → ${precioNuevo:N2}.";
        return RedirectToAction(nameof(Index), new { seccion = "kits" });
    }

    // =========================================================================
    // CLIENTE: Rutinas de Belleza (comunidad.rutinas_belleza, pasos, productos)
    // =========================================================================
    [HttpGet]
    public async Task<IActionResult> MisRutinas()
    {
        long? cid = User.GetClienteId();
        var vm = new MisRutinasVm
        {
            VariantesSelect = await GetVariantesSelectAsync()
        };

        var todasRutinas = await (
            from r in _db.RutinasBelleza
            join c in _db.Clientes on r.IdCliente equals c.Id
            where r.Activo && (r.EsPublica || (cid.HasValue && r.IdCliente == cid.Value))
            orderby r.Id descending
            select new
            {
                r.Id,
                r.IdCliente,
                r.NombreRutina,
                r.MomentoDia,
                r.EsPublica,
                Cliente = c.Nombres + " " + c.PrimerApellido
            }
        ).Take(30).ToListAsync();

        var rutinaIds = todasRutinas.Select(r => r.Id).ToList();
        var pasosRaw = await _db.RutinasPasos
            .Where(p => p.Activo && rutinaIds.Contains(p.IdRutina))
            .OrderBy(p => p.NumeroPaso)
            .ToListAsync();

        var pasoIds = pasosRaw.Select(p => p.Id).ToList();
        var prodPasos = await (
            from rp in _db.RutinasProductos
            join vs in _db.VariantesSku on rp.IdVarianteSku equals vs.Id
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            where rp.Activo && pasoIds.Contains(rp.IdRutinaPaso)
            select new { rp.IdRutinaPaso, rp.IdVarianteSku, Texto = $"{pm.NombreComercial} ({vs.SkuCodigo})" }
        ).ToListAsync();

        List<RutinaResumenVm> MapRutinas(IEnumerable<long> ids) =>
            todasRutinas.Where(r => ids.Contains(r.Id)).Select(r => new RutinaResumenVm
            {
                Id = r.Id,
                NombreRutina = r.NombreRutina,
                MomentoDia = r.MomentoDia,
                Cliente = r.Cliente,
                EsPublica = r.EsPublica,
                Pasos = pasosRaw.Where(p => p.IdRutina == r.Id).Select(p => new RutinaPasoVm
                {
                    IdPaso = p.Id,
                    NumeroPaso = p.NumeroPaso,
                    NombreFase = p.NombreFase,
                    InstruccionesAplicacion = p.InstruccionesAplicacion,
                    TiempoEsperaSegundos = p.TiempoEsperaSegundos,
                    ProductosPaso = prodPasos.Where(pp => pp.IdRutinaPaso == p.Id).Select(pp => pp.Texto).ToList(),
                    VariantesPasoIds = prodPasos.Where(pp => pp.IdRutinaPaso == p.Id).Select(pp => pp.IdVarianteSku).ToList()
                }).ToList()
            }).ToList();

        if (cid.HasValue)
        {
            var misIds = todasRutinas.Where(r => r.IdCliente == cid.Value).Select(r => r.Id).ToList();
            vm.MisRutinas = MapRutinas(misIds);
            vm.MisPasosSelect = (
                from p in pasosRaw
                join r in todasRutinas on p.IdRutina equals r.Id
                where r.IdCliente == cid.Value
                select new SelectOptionVm { Id = p.Id, Texto = $"{r.NombreRutina} — Paso {p.NumeroPaso}: {p.NombreFase}" }
            ).ToList();
        }

        var pubIds = todasRutinas.Where(r => r.EsPublica && (!cid.HasValue || r.IdCliente != cid.Value)).Select(r => r.Id).ToList();
        vm.RutinasComunidad = MapRutinas(pubIds);

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearRutina(string nombreRutina, string momentoDia, bool esPublica, string nombreFaseInicial, string instruccionesIniciales, long idVarianteSkuInicial)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null)
        {
            TempData["MensajeErr"] = "Inicia sesión con cuenta de cliente para crear rutinas.";
            return RedirectToAction(nameof(MisRutinas));
        }

        if (string.IsNullOrWhiteSpace(nombreRutina))
        {
            TempData["MensajeErr"] = "Ingresa el nombre de tu rutina.";
            return RedirectToAction(nameof(MisRutinas));
        }

        DateTime now = DateTime.Now;
        var rutina = new RutinasBelleza
        {
            IdCliente = cid.Value,
            NombreRutina = nombreRutina.Trim(),
            MomentoDia = string.IsNullOrWhiteSpace(momentoDia) ? "DIA" : momentoDia.Trim().ToUpperInvariant(),
            EsPublica = esPublica,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };
        _db.RutinasBelleza.Add(rutina);
        await _db.SaveChangesAsync();

        var paso = new RutinasPasos
        {
            IdRutina = rutina.Id,
            NumeroPaso = 1,
            NombreFase = string.IsNullOrWhiteSpace(nombreFaseInicial) ? "Limpieza Facial" : nombreFaseInicial.Trim(),
            InstruccionesAplicacion = string.IsNullOrWhiteSpace(instruccionesIniciales) ? "Aplicar sobre rostro húmedo y enjuagar." : instruccionesIniciales.Trim(),
            TiempoEsperaSegundos = 60,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        };
        _db.RutinasPasos.Add(paso);
        await _db.SaveChangesAsync();

        if (idVarianteSkuInicial > 0)
        {
            _db.RutinasProductos.Add(new RutinasProductos
            {
                IdRutinaPaso = paso.Id,
                IdVarianteSku = idVarianteSkuInicial,
                EsProductoPrincipal = true,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });
            await _db.SaveChangesAsync();
        }

        TempData["MensajeOk"] = $"Rutina '{rutina.NombreRutina}' creada con su primer paso.";
        return RedirectToAction(nameof(MisRutinas));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarProductoAPaso(long idRutinaPaso, long idVarianteSku)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        _db.RutinasProductos.Add(new RutinasProductos
        {
            IdRutinaPaso = idRutinaPaso,
            IdVarianteSku = idVarianteSku,
            EsProductoPrincipal = false,
            Activo = true,
            FechaCreacion = DateTime.Now,
            CreadoPor = uid.Value
        });
        await _db.SaveChangesAsync();

        TempData["MensajeOk"] = "Producto vinculado al paso de tu rutina.";
        return RedirectToAction(nameof(MisRutinas));
    }

    private static int ClampPagina(int pagina, int totalRegistros, int tamanio)
    {
        int totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanio));
        return Math.Clamp(pagina, 1, totalPaginas);
    }

    private Task<List<SelectOptionVm>> GetProductosSelectAsync()
        => _db.ProductosMaestros.Where(p => p.Activo).OrderBy(p => p.NombreComercial)
            .Select(p => new SelectOptionVm { Id = p.Id, Texto = $"{p.CodigoProducto} — {p.NombreComercial}" })
            .Take(80).ToListAsync();

    private Task<List<SelectOptionVm>> GetVariantesSelectAsync()
        => (from vs in _db.VariantesSku
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            where vs.Activo
            orderby pm.NombreComercial
            select new SelectOptionVm { Id = vs.Id, Texto = $"{vs.SkuCodigo} — {pm.NombreComercial} (${vs.PrecioBaseMenudeo:N2})" })
            .Take(80).ToListAsync();
}
