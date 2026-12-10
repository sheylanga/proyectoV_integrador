using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Helpers;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Models.ViewModels;
using DermaEcom.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Controllers;

[Authorize(Roles = "ADMIN,DERMOCONSULTOR,CLIENTE")]
public sealed class RecetasController : Controller
{
    private readonly DermaEcomDbContext _db;
    private readonly AuditService _audit;

    public RecetasController(DermaEcomDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int pagina = 1, int tamanio = 10)
    {
        tamanio = tamanio is 10 or 15 or 25 or 50 ? tamanio : 10;
        long? cid = User.GetClienteId();
        bool soloCliente = User.IsInRole("CLIENTE") && !User.IsInRole("ADMIN") && !User.IsInRole("DERMOCONSULTOR");

        var rxOrdenIdsQuery = (
            from o in _db.Ordenes
            join od in _db.OrdenesDetalles on o.Id equals od.IdOrden
            join vs in _db.VariantesSku on od.IdVarianteSku equals vs.Id
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            where o.Activo && od.Activo && pm.RequierePrescripcionMedica
                  && (!soloCliente || (cid.HasValue && o.IdCliente == cid.Value))
            select o.Id
        ).Distinct();

        int totalRegistros = await rxOrdenIdsQuery.CountAsync();
        int totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanio));
        pagina = Math.Clamp(pagina, 1, totalPaginas);

        var ordenIds = await rxOrdenIdsQuery
            .OrderByDescending(id => id)
            .Skip((pagina - 1) * tamanio)
            .Take(tamanio)
            .ToListAsync();

        var recetas = new List<RecetaOrdenResumenVm>();
        if (ordenIds.Count > 0)
        {
            var ordenes = await (
                from o in _db.Ordenes
                join c in _db.Clientes on o.IdCliente equals c.Id
                join eo in _db.EstadosOrden on o.IdEstadoOrden equals eo.Id
                where ordenIds.Contains(o.Id)
                orderby o.Id descending
                select new
                {
                    o.Id,
                    o.FolioOrden,
                    o.FechaOrden,
                    o.IdCliente,
                    PacienteNombre = c.Nombres + " " + c.PrimerApellido,
                    EstadoOrden = eo.NombreEstado
                }
            ).ToListAsync();

            var clienteIds = ordenes.Select(x => x.IdCliente).Distinct().ToList();
            var perfiles = await (
                from pc in _db.PerfilCutaneo
                join tp in _db.TiposPiel on pc.IdTipoPiel equals tp.Id
                where pc.Activo && clienteIds.Contains(pc.IdCliente)
                select new { pc.IdCliente, tp.Nombre }
            ).ToListAsync();
            var perfilPorCliente = perfiles
                .GroupBy(p => p.IdCliente)
                .ToDictionary(g => g.Key, g => g.First().Nombre);

            var notas = await _db.OrdenesNotasInstrucciones
                .Where(n => n.Activo && ordenIds.Contains(n.IdOrden))
                .OrderByDescending(n => n.Id)
                .ToListAsync();
            var notaPorOrden = notas
                .GroupBy(n => n.IdOrden)
                .ToDictionary(g => g.Key, g => g.First().InstruccionesEntregaRepartidor ?? g.First().MensajeTarjetaRegalo);

            var splits = await _db.OrdenesSplitsAlmacen
                .Where(s => s.Activo && ordenIds.Contains(s.IdOrden))
                .ToListAsync();
            var splitsPorOrden = splits
                .GroupBy(s => s.IdOrden)
                .ToDictionary(g => g.Key, g => g.ToList());

            var itemsRaw = await (
                from od in _db.OrdenesDetalles
                join vs in _db.VariantesSku on od.IdVarianteSku equals vs.Id
                join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
                where od.Activo && ordenIds.Contains(od.IdOrden) && pm.RequierePrescripcionMedica
                select new
                {
                    od.IdOrden,
                    IdProducto = pm.Id,
                    vs.SkuCodigo,
                    pm.NombreComercial,
                    vs.NombrePresentacion,
                    od.CantidadComprada,
                    pm.ModoEmpleo
                }
            ).ToListAsync();

            var prodIds = itemsRaw.Select(i => i.IdProducto).Distinct().ToList();
            var activosRaw = await (
                from fi in _db.FormulaIngredientes
                join ing in _db.IngredientesInci on fi.IdIngrediente equals ing.Id
                where fi.Activo && fi.EsPrincipioActivo && prodIds.Contains(fi.IdProducto)
                orderby fi.OrdenEnEtiqueta
                select new
                {
                    fi.IdProducto,
                    ing.NombreInci,
                    fi.PorcentajeConcentracion
                }
            ).ToListAsync();

            var activosPorProd = activosRaw
                .GroupBy(a => a.IdProducto)
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(", ", g.Select(x => x.PorcentajeConcentracion.HasValue ? $"{x.NombreInci} ({x.PorcentajeConcentracion:0.##}%)" : x.NombreInci)));

            foreach (var o in ordenes)
            {
                string estadoSurtido = "COMPLETO";
                if (splitsPorOrden.TryGetValue(o.Id, out var spList) && spList.Count > 0)
                {
                    estadoSurtido = spList.Any(s => s.EstadoSplit != "EN_RUTA")
                        ? $"SURTIDO PARCIAL ({spList.Count(s => s.EstadoSplit == "EN_RUTA")}/{spList.Count} despachados)"
                        : $"DESPACHADO ({spList.Count} split/s)";
                }

                recetas.Add(new RecetaOrdenResumenVm
                {
                    IdOrden = o.Id,
                    FolioOrden = o.FolioOrden,
                    FechaOrden = o.FechaOrden,
                    PacienteNombre = o.PacienteNombre,
                    EstadoOrden = o.EstadoOrden,
                    TipoPiel = perfilPorCliente.TryGetValue(o.IdCliente, out var tp) ? tp : "No declarado",
                    IndicacionesMedicas = notaPorOrden.TryGetValue(o.Id, out var ind) ? ind : null,
                    EstadoSurtido = estadoSurtido,
                    ProductosRx = itemsRaw
                        .Where(i => i.IdOrden == o.Id)
                        .Select(i => new RecetaProductoItemVm
                        {
                            IdProducto = i.IdProducto,
                            SkuCodigo = i.SkuCodigo,
                            NombreComercial = i.NombreComercial,
                            Presentacion = i.NombrePresentacion,
                            Cantidad = i.CantidadComprada,
                            ModoEmpleo = i.ModoEmpleo,
                            PrincipiosActivos = activosPorProd.TryGetValue(i.IdProducto, out var act) ? act : "Fórmula dermatológica Rx"
                        })
                        .ToList()
                });
            }
        }

        var vm = new RecetasIndexVm
        {
            Recetas = recetas,
            Paginacion = new PaginacionVm
            {
                PaginaActual = pagina,
                TamanioPagina = tamanio,
                TotalRegistros = totalRegistros,
                ActionName = nameof(Index),
                ParamPagina = "pagina",
                ParamTamanio = "tamanio"
            }
        };

        return View(vm);
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,DERMOCONSULTOR")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarIndicacionMedica(long idOrden, string indicacionesMedicas)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(indicacionesMedicas))
        {
            TempData["MensajeErr"] = "Ingresa las indicaciones médicas de posología o uso tópico.";
            return RedirectToAction(nameof(Index));
        }

        var orden = await _db.Ordenes.FirstOrDefaultAsync(o => o.Id == idOrden && o.Activo);
        if (orden is null)
        {
            TempData["MensajeErr"] = "Orden no encontrada.";
            return RedirectToAction(nameof(Index));
        }

        string texto = $"RX MÉDICA: {indicacionesMedicas.Trim()}";
        if (texto.Length > 300) texto = texto[..300];
        DateTime now = DateTime.Now;

        var notaExistente = await _db.OrdenesNotasInstrucciones
            .FirstOrDefaultAsync(n => n.IdOrden == idOrden);

        bool esNueva = notaExistente is null;
        if (esNueva)
        {
            _db.OrdenesNotasInstrucciones.Add(new OrdenesNotasInstrucciones
            {
                IdOrden = idOrden,
                EsParaRegalo = false,
                InstruccionesEntregaRepartidor = texto,
                EmpaqueEspecialEcologico = true,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });
        }
        else
        {
            notaExistente!.InstruccionesEntregaRepartidor = texto;
            notaExistente.Activo = true;
            notaExistente.FechaModificacion = now;
            notaExistente.ModificadoPor = uid.Value;
        }

        await _db.SaveChangesAsync();
        await _audit.RegistrarCambioDatosAsync("ventas.ordenes_notas_instrucciones", orden.Id, esNueva ? "INSERT" : "UPDATE", null, $"{{\"indicacion\":\"{texto.Replace("\"", "'")}\"}}", "Registro de indicación médica en Receta Digital HTML", uid.Value);

        TempData["MensajeOk"] = $"Indicación médica guardada en la receta de la orden {orden.FolioOrden}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Imprimir(long idOrden)
    {
        long? cid = User.GetClienteId();
        bool soloCliente = User.IsInRole("CLIENTE") && !User.IsInRole("ADMIN") && !User.IsInRole("DERMOCONSULTOR");

        var orden = await (
            from o in _db.Ordenes
            join c in _db.Clientes on o.IdCliente equals c.Id
            join eo in _db.EstadosOrden on o.IdEstadoOrden equals eo.Id
            where o.Id == idOrden && o.Activo && (!soloCliente || (cid.HasValue && o.IdCliente == cid.Value))
            select new
            {
                o.Id,
                o.FolioOrden,
                o.FechaOrden,
                o.IdCliente,
                PacienteNombre = c.Nombres + " " + c.PrimerApellido,
                c.Rfc,
                EstadoOrden = eo.NombreEstado
            }
        ).FirstOrDefaultAsync();

        if (orden is null)
        {
            TempData["MensajeErr"] = "Receta no encontrada o sin acceso autorizado.";
            return RedirectToAction(nameof(Index));
        }

        var itemsRx = await (
            from od in _db.OrdenesDetalles
            join vs in _db.VariantesSku on od.IdVarianteSku equals vs.Id
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            where od.Activo && od.IdOrden == orden.Id && pm.RequierePrescripcionMedica
            select new
            {
                IdProducto = pm.Id,
                vs.SkuCodigo,
                pm.NombreComercial,
                vs.NombrePresentacion,
                od.CantidadComprada,
                pm.ModoEmpleo
            }
        ).ToListAsync();

        if (itemsRx.Count == 0)
        {
            TempData["MensajeErr"] = "Esta orden no contiene productos sujetos a prescripción médica.";
            return RedirectToAction(nameof(Index));
        }

        var prodIds = itemsRx.Select(i => i.IdProducto).Distinct().ToList();
        var activosRaw = await (
            from fi in _db.FormulaIngredientes
            join ing in _db.IngredientesInci on fi.IdIngrediente equals ing.Id
            where fi.Activo && fi.EsPrincipioActivo && prodIds.Contains(fi.IdProducto)
            orderby fi.OrdenEnEtiqueta
            select new { fi.IdProducto, ing.NombreInci, fi.PorcentajeConcentracion }
        ).ToListAsync();

        var activosPorProd = activosRaw
            .GroupBy(a => a.IdProducto)
            .ToDictionary(
                g => g.Key,
                g => string.Join(", ", g.Select(x => x.PorcentajeConcentracion.HasValue ? $"{x.NombreInci} ({x.PorcentajeConcentracion:0.##}%)" : x.NombreInci)));

        var perfil = await (
            from pc in _db.PerfilCutaneo
            join tp in _db.TiposPiel on pc.IdTipoPiel equals tp.Id
            where pc.Activo && pc.IdCliente == orden.IdCliente
            select new { tp.Nombre, pc.SensibilidadSolar, pc.NivelOleosidad }
        ).FirstOrDefaultAsync();

        var nota = await _db.OrdenesNotasInstrucciones
            .Where(n => n.Activo && n.IdOrden == orden.Id)
            .OrderByDescending(n => n.Id)
            .FirstOrDefaultAsync();

        var splits = await _db.OrdenesSplitsAlmacen
            .Where(s => s.Activo && s.IdOrden == orden.Id)
            .OrderBy(s => s.Id)
            .Select(s => new OrdenSplitResumenVm
            {
                Id = s.Id,
                FolioOrden = orden.FolioOrden,
                SubFolioSplit = s.SubFolioSplit,
                EstadoSplit = s.EstadoSplit,
                FechaCreacion = s.FechaCreacion
            })
            .ToListAsync();

        string estadoSurtido = splits.Count == 0
            ? "SURTIDO COMPLETO"
            : splits.Any(s => s.EstadoSplit != "EN_RUTA")
                ? $"SURTIDO PARCIAL ({splits.Count(s => s.EstadoSplit == "EN_RUTA")}/{splits.Count} despachados)"
                : $"DESPACHO COMPLETO ({splits.Count} split/s)";

        var vm = new RecetaImpresionVm
        {
            IdOrden = orden.Id,
            FolioOrden = orden.FolioOrden,
            FechaEmision = orden.FechaOrden,
            PacienteNombre = orden.PacienteNombre,
            RfcPaciente = orden.Rfc,
            TipoPiel = perfil?.Nombre ?? "No declarado",
            SensibilidadSolar = perfil?.SensibilidadSolar ?? "MODERADA",
            NivelOleosidad = perfil?.NivelOleosidad ?? "EQUILIBRADA",
            EstadoOrden = orden.EstadoOrden,
            EstadoSurtido = estadoSurtido,
            IndicacionesMedicas = nota?.InstruccionesEntregaRepartidor ?? nota?.MensajeTarjetaRegalo,
            EmpaqueEcologico = nota?.EmpaqueEspecialEcologico ?? true,
            CodigoVerificacion = $"RX-{orden.Id:D5}-{orden.FechaOrden:yyyyMMdd}",
            SplitsDespacho = splits,
            ProductosRx = itemsRx.Select(i => new RecetaProductoItemVm
            {
                IdProducto = i.IdProducto,
                SkuCodigo = i.SkuCodigo,
                NombreComercial = i.NombreComercial,
                Presentacion = i.NombrePresentacion,
                Cantidad = i.CantidadComprada,
                ModoEmpleo = i.ModoEmpleo,
                PrincipiosActivos = activosPorProd.TryGetValue(i.IdProducto, out var act) ? act : "Principio activo dermatológico Rx"
            }).ToList()
        };

        return View(vm);
    }
}
