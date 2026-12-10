using System.Diagnostics;
using System.Text.Json;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Helpers;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Models.ViewModels;
using DermaEcom.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Controllers;

[Authorize(Roles = "ADMIN")]
public sealed class AuditoriaController : Controller
{
    private readonly DermaEcomDbContext _db;
    private readonly AuthService _auth;
    private readonly AuditService _audit;
    private readonly DatabaseHotSwapService _hotSwap;

    public AuditoriaController(
        DermaEcomDbContext db,
        AuthService auth,
        AuditService audit,
        DatabaseHotSwapService hotSwap)
    {
        _db = db;
        _auth = auth;
        _audit = audit;
        _hotSwap = hotSwap;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarMotor(string motor)
    {
        long? adminId = User.GetUsuarioId();
        if (adminId is null) return Unauthorized();

        if (!Enum.TryParse<DbEngine>(motor, ignoreCase: true, out var target))
        {
            TempData["MensajeErr"] = "Motor no válido. Selecciona SqlServer o PostgreSql.";
            return RedirectToAction(nameof(Index));
        }

        var res = await _hotSwap.TrySwapAsync(target);
        if (!res.Ok)
        {
            TempData["MensajeErr"] = res.Message;
            return RedirectToAction(nameof(Index));
        }

        // Registrar evento usando un scope nuevo ya enlazado al motor recién activado
        try
        {
            using var newScope = HttpContext.RequestServices.CreateScope();
            var newAudit = newScope.ServiceProvider.GetRequiredService<AuditService>();
            await newAudit.RegistrarEventoSeguridadAsync(
                1,
                adminId.Value,
                HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1",
                Request.Headers.UserAgent.ToString(),
                "MOTOR_DUAL_HOTSWAP",
                $"Hot-Swap ejecutado hacia {_hotSwap.ActiveEngineDisplay} ({res.Ping.TableCount} tablas, {res.Ping.LatencyMs} ms).");
        }
        catch
        {
            // No bloquear la conmutación si falla la escritura secundaria de bitácora
        }

        TempData["MensajeOk"] = res.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? consulta = null, bool tablero = false)
    {
        var vm = await BuildAuditoriaVmAsync(consulta, tablero);
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> RegistrosTabla(string tabla)
    {
        var items = await ObtenerRegistrosActivosLinqAsync((tabla ?? string.Empty).Trim().ToLowerInvariant());
        return Json(items.Select(x => new { id = x.Id, texto = x.Texto }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DesbloquearUsuario(long idUsuario)
    {
        long? adminId = User.GetUsuarioId();
        if (adminId is null) return Unauthorized();

        var (_, msg) = await _auth.DesbloquearUsuarioAsync(
            adminId.Value,
            idUsuario,
            HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1",
            Request.Headers.UserAgent.ToString());

        TempData["MensajeOk"] = msg;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearAdmin(CrearAdminVm form)
    {
        long? adminId = User.GetUsuarioId();
        if (adminId is null) return Unauthorized();

        if (!ModelState.IsValid)
        {
            TempData["MensajeErr"] = "Ingresa un correo válido y una contraseña de al menos 8 caracteres.";
            return RedirectToAction(nameof(Index));
        }

        var res = await _auth.CreateAdminAccountAsync(
            form.Email,
            form.Password,
            form.TelefonoMovil,
            adminId.Value,
            HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1",
            Request.Headers.UserAgent.ToString());

        if (!res.Ok)
            TempData["MensajeErr"] = res.Error ?? "No se pudo crear la cuenta de administrador.";
        else
            TempData["MensajeOk"] = $"Cuenta ADMIN creada correctamente para {form.Email.Trim()} (ID={res.UsuarioId}).";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActualizarParametro(long idParametro, string valorParametro)
    {
        long? adminId = User.GetUsuarioId();
        if (adminId is null) return Unauthorized();

        var param = await _db.ParametrosConfiguracion.FirstOrDefaultAsync(p => p.Id == idParametro && p.Activo);
        if (param is null)
        {
            TempData["MensajeErr"] = "Parámetro de configuración no encontrado.";
            return RedirectToAction(nameof(Index));
        }

        if (!param.EsModificableEnCaliente)
        {
            TempData["MensajeErr"] = $"El parámetro '{param.ClaveParametro}' es de solo lectura en caliente.";
            return RedirectToAction(nameof(Index));
        }

        string anterior = param.ValorParametro;
        string nuevo = (valorParametro ?? string.Empty).Trim();
        param.ValorParametro = nuevo;
        param.FechaModificacion = DateTime.Now;
        param.ModificadoPor = adminId.Value;
        await _db.SaveChangesAsync();

        await _audit.RegistrarCambioDatosAsync(
            "sistema.parametros_configuracion",
            param.Id,
            "UPDATE",
            JsonSerializer.Serialize(new { valor = anterior }),
            JsonSerializer.Serialize(new { valor = nuevo }),
            $"Actualización en caliente de {param.ClaveParametro}",
            adminId.Value);

        TempData["MensajeOk"] = $"Parámetro '{param.ClaveParametro}' actualizado a '{nuevo}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RevocarDispositivo(long idDispositivo)
    {
        long? adminId = User.GetUsuarioId();
        if (adminId is null) return Unauthorized();

        var res = await _auth.RevocarDispositivoAsync(adminId.Value, idDispositivo);
        TempData[res.Ok ? "MensajeOk" : "MensajeErr"] = res.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SoftDelete(SoftDeleteVm form)
    {
        long? adminId = User.GetUsuarioId();
        if (adminId is null) return Unauthorized();

        if (!ModelState.IsValid)
        {
            TempData["MensajeErr"] = "Completa tabla, ID y motivo formal de auditoría.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            bool found = await AplicarBajaLogicaLinqAsync(form.Tabla.Trim().ToLowerInvariant(), form.RegistroId, adminId.Value, now);
            if (!found)
            {
                await tx.RollbackAsync();
                TempData["MensajeErr"] = $"No se encontró el registro ID={form.RegistroId} en {form.Tabla}.";
                return RedirectToAction(nameof(Index));
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            await _audit.RegistrarCambioDatosAsync(
                form.Tabla.Trim(),
                form.RegistroId,
                "SOFT_DELETE",
                JsonSerializer.Serialize(new { activo = true }),
                JsonSerializer.Serialize(new { activo = false, eliminado_por = adminId.Value }),
                form.MotivoCambio.Trim(),
                adminId.Value);

            await _audit.RegistrarEventoSeguridadAsync(
                4,
                adminId.Value,
                HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1",
                Request.Headers.UserAgent.ToString(),
                "AUDITORIA_SOFT_DELETE_MVC",
                $"Baja lógica (Activo=false) en {form.Tabla} ID={form.RegistroId}. Motivo: {form.MotivoCambio.Trim()}");

            TempData["MensajeOk"] = $"Baja lógica ejecutada en {form.Tabla} (ID={form.RegistroId}) y auditada sin DELETE físico.";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error en baja lógica: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> AplicarBajaLogicaLinqAsync(string tabla, long id, long adminId, DateTime now)
    {
        switch (tabla)
        {
            case "catalogo.productos_maestros":
                var p = await _db.ProductosMaestros.FirstOrDefaultAsync(x => x.Id == id);
                if (p is null) return false;
                p.Activo = false; p.FechaBaja = now; p.EliminadoPor = adminId; p.FechaModificacion = now; p.ModificadoPor = adminId;
                return true;

            case "catalogo.variantes_sku":
                var v = await _db.VariantesSku.FirstOrDefaultAsync(x => x.Id == id);
                if (v is null) return false;
                v.Activo = false; v.FechaBaja = now; v.EliminadoPor = adminId; v.FechaModificacion = now; v.ModificadoPor = adminId;
                return true;

            case "wms.lotes_fabricacion_sanitaria":
                var l = await _db.LotesFabricacionSanitaria.FirstOrDefaultAsync(x => x.Id == id);
                if (l is null) return false;
                l.Activo = false; l.FechaBaja = now; l.EliminadoPor = adminId; l.FechaModificacion = now; l.ModificadoPor = adminId;
                return true;

            case "postventa.solicitudes_rma":
                var r = await _db.SolicitudesRma.FirstOrDefaultAsync(x => x.Id == id);
                if (r is null) return false;
                r.Activo = false; r.FechaBaja = now; r.EliminadoPor = adminId; r.FechaModificacion = now; r.ModificadoPor = adminId;
                return true;

            case "clientes.solicitudes_arco":
                var a = await _db.SolicitudesArco.FirstOrDefaultAsync(x => x.Id == id);
                if (a is null) return false;
                a.Activo = false; a.FechaBaja = now; a.EliminadoPor = adminId; a.FechaModificacion = now; a.ModificadoPor = adminId;
                return true;

            case "ventas.ordenes":
                var o = await _db.Ordenes.FirstOrDefaultAsync(x => x.Id == id);
                if (o is null) return false;
                o.Activo = false; o.FechaBaja = now; o.EliminadoPor = adminId; o.FechaModificacion = now; o.ModificadoPor = adminId;
                return true;

            default:
                throw new InvalidOperationException("Tabla no permitida para baja lógica.");
        }
    }

    private async Task<List<SelectOptionVm>> ObtenerRegistrosActivosLinqAsync(string tabla)
    {
        switch (tabla)
        {
            case "catalogo.productos_maestros":
            {
                var rows = await (
                    from p in _db.ProductosMaestros
                    join m in _db.Marcas on p.IdMarca equals m.Id
                    where p.Activo
                    orderby p.NombreComercial
                    select new { p.Id, p.NombreComercial, m.NombreMarca, p.CodigoProducto }
                ).Take(200).ToListAsync();

                return rows.Select(r => new SelectOptionVm
                {
                    Id = r.Id,
                    Texto = $"{r.NombreComercial} ({r.NombreMarca}) — [{r.CodigoProducto}] (ID: {r.Id})"
                }).ToList();
            }

            case "catalogo.variantes_sku":
            {
                var rows = await (
                    from v in _db.VariantesSku
                    join p in _db.ProductosMaestros on v.IdProducto equals p.Id
                    where v.Activo
                    orderby p.NombreComercial, v.NombrePresentacion
                    select new { v.Id, p.NombreComercial, v.NombrePresentacion, v.SkuCodigo, v.PrecioBaseMenudeo }
                ).Take(200).ToListAsync();

                return rows.Select(r => new SelectOptionVm
                {
                    Id = r.Id,
                    Texto = $"{r.NombreComercial} — {r.NombrePresentacion} [{r.SkuCodigo}] · ${r.PrecioBaseMenudeo:N2} (ID: {r.Id})"
                }).ToList();
            }

            case "wms.lotes_fabricacion_sanitaria":
            {
                var rows = await (
                    from l in _db.LotesFabricacionSanitaria
                    join v in _db.VariantesSku on l.IdVarianteSku equals v.Id
                    join p in _db.ProductosMaestros on v.IdProducto equals p.Id
                    where l.Activo
                    orderby l.FechaCaducidad
                    select new { l.Id, l.NumeroLoteFabricante, p.NombreComercial, v.SkuCodigo, l.FechaCaducidad }
                ).Take(200).ToListAsync();

                return rows.Select(r => new SelectOptionVm
                {
                    Id = r.Id,
                    Texto = $"Lote {r.NumeroLoteFabricante} — {r.NombreComercial} ({r.SkuCodigo}) · Cad. {r.FechaCaducidad:yyyy-MM-dd} (ID: {r.Id})"
                }).ToList();
            }

            case "postventa.solicitudes_rma":
            {
                var rows = await (
                    from r in _db.SolicitudesRma
                    join o in _db.Ordenes on r.IdOrden equals o.Id
                    where r.Activo
                    orderby r.Id descending
                    select new { r.Id, r.FolioRma, o.FolioOrden, r.EstadoRma }
                ).Take(200).ToListAsync();

                return rows.Select(r => new SelectOptionVm
                {
                    Id = r.Id,
                    Texto = $"{r.FolioRma} — Orden {r.FolioOrden} [{r.EstadoRma}] (ID: {r.Id})"
                }).ToList();
            }

            case "clientes.solicitudes_arco":
            {
                var rows = await (
                    from a in _db.SolicitudesArco
                    join c in _db.Clientes on a.IdCliente equals c.Id
                    where a.Activo
                    orderby a.Id descending
                    select new { a.Id, a.FolioSolicitud, c.Nombres, c.PrimerApellido, a.TipoDerecho, a.EstadoTramite }
                ).Take(200).ToListAsync();

                return rows.Select(r => new SelectOptionVm
                {
                    Id = r.Id,
                    Texto = $"{r.FolioSolicitud} — {r.Nombres} {r.PrimerApellido} ({r.TipoDerecho} · {r.EstadoTramite}) (ID: {r.Id})"
                }).ToList();
            }

            case "ventas.ordenes":
            {
                var rows = await (
                    from o in _db.Ordenes
                    join c in _db.Clientes on o.IdCliente equals c.Id
                    join eo in _db.EstadosOrden on o.IdEstadoOrden equals eo.Id
                    where o.Activo
                    orderby o.Id descending
                    select new { o.Id, o.FolioOrden, c.Nombres, c.PrimerApellido, o.TotalNeto, eo.NombreEstado }
                ).Take(200).ToListAsync();

                return rows.Select(r => new SelectOptionVm
                {
                    Id = r.Id,
                    Texto = $"{r.FolioOrden} — {r.Nombres} {r.PrimerApellido} · ${r.TotalNeto:N2} [{r.NombreEstado}] (ID: {r.Id})"
                }).ToList();
            }

            default:
                return new List<SelectOptionVm>();
        }
    }

    private async Task<AuditoriaIndexVm> BuildAuditoriaVmAsync(int? consultaNumero, bool tablero)
    {
        var vm = new AuditoriaIndexVm
        {
            MostrarTablero = tablero,
            UsuariosEstado = await (
                from u in _db.Usuarios
                join ur in _db.UsuariosRoles on u.Id equals ur.IdUsuario into urJoin
                from ur in urJoin.DefaultIfEmpty()
                join r in _db.Roles on ur.IdRol equals r.Id into rJoin
                from r in rJoin.DefaultIfEmpty()
                orderby u.CuentaBloqueada descending, u.Id descending
                select new UsuarioEstadoVm
                {
                    Id = u.Id,
                    Email = u.Email,
                    CodigoRol = r != null ? r.CodigoRol : "SIN_ROL",
                    CuentaBloqueada = u.CuentaBloqueada,
                    IntentosFallidos = u.IntentosFallidosConsecutivos
                }
            ).Take(35).ToListAsync(),

            BitacoraSeguridad = await (
                from b in _db.BitacoraSeguridadGlobal
                join t in _db.TiposEventoSistema on b.IdTipoEvento equals t.Id
                orderby b.Id descending
                select new BitacoraSeguridadVm
                {
                    Id = b.Id,
                    CodigoEvento = t.CodigoEvento,
                    NivelSeveridad = t.NivelSeveridad,
                    IdUsuario = b.IdUsuario,
                    DireccionIp = b.DireccionIp,
                    ModuloOrigen = b.ModuloOrigen,
                    DescripcionEvento = b.DescripcionEvento,
                    FirmaIntegridadHash = b.FirmaIntegridadHash,
                    FechaEvento = b.FechaEvento
                }
            ).Take(15).ToListAsync(),

            BitacoraCambios = await _db.BitacoraCambiosDatos
                .OrderByDescending(b => b.Id)
                .Take(15)
                .Select(b => new BitacoraCambioVm
                {
                    Id = b.Id,
                    NombreTabla = b.NombreTabla,
                    IdRegistroAfectado = b.IdRegistroAfectado,
                    TipoOperacion = b.TipoOperacion,
                    MotivoCambio = b.MotivoCambio,
                    FechaCreacion = b.FechaCreacion
                })
                .ToListAsync(),

            IntentosLogin = await _db.IntentosLogin
                .OrderByDescending(i => i.Id)
                .Take(15)
                .Select(i => new IntentoLoginVm
                {
                    Id = i.Id,
                    EmailIngresado = i.EmailIngresado,
                    DireccionIp = i.DireccionIp,
                    Resultado = i.Resultado,
                    MensajeDetalle = i.MensajeDetalle,
                    FechaCreacion = i.FechaCreacion
                })
                .ToListAsync(),

            ParametrosConfig = await _db.ParametrosConfiguracion
                .Where(p => p.Activo)
                .OrderBy(p => p.ClaveParametro)
                .Select(p => new ParametroConfigVm
                {
                    Id = p.Id,
                    ClaveParametro = p.ClaveParametro,
                    ValorParametro = p.ValorParametro,
                    TipoDato = p.TipoDato,
                    Descripcion = p.Descripcion,
                    EsModificableEnCaliente = p.EsModificableEnCaliente
                })
                .ToListAsync(),

            DispositivosConfianza = await (
                from d in _db.DispositivosConfianza
                join u in _db.Usuarios on d.IdUsuario equals u.Id
                where d.Activo
                orderby d.UltimoAcceso descending
                select new DispositivoConfianzaVm
                {
                    Id = d.Id,
                    EmailUsuario = u.Email,
                    NombreDispositivo = d.NombreDispositivo,
                    SistemaOperativo = d.SistemaOperativo,
                    Navegador = d.Navegador,
                    EsConfiable = d.EsConfiable,
                    UltimoAcceso = d.UltimoAcceso
                }
            ).Take(20).ToListAsync(),

            RegistrosSoftDeleteIniciales = await ObtenerRegistrosActivosLinqAsync("catalogo.productos_maestros")
        };

        using var pingCts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        var sqlPing = await _hotSwap.PingEngineAsync(DbEngine.SqlServer, pingCts.Token);
        var pgPing = await _hotSwap.PingEngineAsync(DbEngine.PostgreSql, pingCts.Token);

        vm.HotSwap = new HotSwapPanelVm
        {
            MotorActivoCode = _hotSwap.ActiveEngineCode,
            MotorActivoNombre = _hotSwap.ActiveEngineDisplay,
            SqlServer = new DbEngineStatusVm
            {
                EngineCode = "SqlServer",
                Nombre = sqlPing.Nombre,
                Ok = sqlPing.Ok,
                LatencyMs = sqlPing.LatencyMs,
                TableCount = sqlPing.TableCount,
                ResumenConexion = _hotSwap.GetMaskedConnectionSummary(DbEngine.SqlServer),
                Error = sqlPing.Error
            },
            PostgreSql = new DbEngineStatusVm
            {
                EngineCode = "PostgreSql",
                Nombre = pgPing.Nombre,
                Ok = pgPing.Ok,
                LatencyMs = pgPing.LatencyMs,
                TableCount = pgPing.TableCount,
                ResumenConexion = _hotSwap.GetMaskedConnectionSummary(DbEngine.PostgreSql),
                Error = pgPing.Error
            }
        };

        if (tablero)
        {
            for (int n = 1; n <= 10; n++)
                vm.TableroGraficas.Add(await EjecutarConsultaLinqAsync(n));
        }
        else if (consultaNumero is >= 1 and <= 10)
        {
            vm.ConsultaActiva = await EjecutarConsultaLinqAsync(consultaNumero.Value);
        }

        return vm;
    }

    private async Task<ConsultaAvanzadaResultVm> EjecutarConsultaLinqAsync(int numero)
    {
        var sw = Stopwatch.StartNew();
        ConsultaAvanzadaResultVm res = numero switch
        {
            1 => await Query1ClientesPorTipoPielAsync(),
            2 => await Query2ClientesPorCondicionAsync(),
            3 => await Query3ProductosPorCategoriaAsync(),
            4 => await Query4OrdenesPorEstadoAsync(),
            5 => await Query5VentasPorMarcaAsync(),
            6 => await Query6CobrosPorMetodoPagoAsync(),
            7 => await Query7StockPorAlmacenAsync(),
            8 => await Query8SuscripcionesPorPlanAsync(),
            9 => await Query9RmaPorMotivoAsync(),
            10 => await Query10UsuariosPorRolAsync(),
            _ => throw new ArgumentOutOfRangeException(nameof(numero))
        };
        sw.Stop();
        res.Numero = numero;
        res.ElapsedMs = sw.ElapsedMilliseconds;
        return res;
    }

    // Q1: Clientes por Tipo de Piel
    private async Task<ConsultaAvanzadaResultVm> Query1ClientesPorTipoPielAsync()
    {
        var rows = await (
            from pc in _db.PerfilCutaneo
            join tp in _db.TiposPiel on pc.IdTipoPiel equals tp.Id
            where pc.Activo && tp.Activo
            group pc.Id by new { tp.Nombre, tp.CodigoPiel } into g
            orderby g.Count() descending
            select new { TipoPiel = g.Key.Nombre, Codigo = g.Key.CodigoPiel, Total = g.Count() }
        ).ToListAsync();

        return BuildResult(
            "Clientes por Tipo de Piel",
            "Álgebra Relacional + LINQ (Módulo Clientes)",
            "γ nombre, COUNT(ID) (σ activo=1 (perfil_cutaneo) ⋈ tipos_piel)",
            "bar",
            "Clientes",
            rows.Select(r => r.TipoPiel),
            rows.Select(r => (decimal)r.Total),
            ["Tipo de Piel", "Código", "Cantidad de Clientes"],
            rows.Select(r => new List<string> { r.TipoPiel, r.Codigo, r.Total.ToString() }));
    }

    // Q2: Clientes por Condición Dermatológica
    private async Task<ConsultaAvanzadaResultVm> Query2ClientesPorCondicionAsync()
    {
        var rows = await (
            from cc in _db.ClienteCondiciones
            join cd in _db.CondicionesDermatologicas on cc.IdCondicionDermatologica equals cd.Id
            where cc.Activo && cd.Activo
            group cc.Id by new { cd.NombreCondicion, cd.NivelSeveridadTipica } into g
            orderby g.Count() descending
            select new { Condicion = g.Key.NombreCondicion, Severidad = g.Key.NivelSeveridadTipica, Total = g.Count() }
        ).Take(10).ToListAsync();

        return BuildResult(
            "Clientes por Condición Dermatológica",
            "Álgebra Relacional + LINQ (Módulo Clínico)",
            "γ nombre_condicion, COUNT(ID) (σ activo=1 (cliente_condiciones) ⋈ condiciones_dermatologicas)",
            "bar",
            "Pacientes",
            rows.Select(r => r.Condicion),
            rows.Select(r => (decimal)r.Total),
            ["Condición Dermatológica", "Severidad", "Pacientes"],
            rows.Select(r => new List<string> { r.Condicion, r.Severidad, r.Total.ToString() }));
    }

    // Q3: Productos por Categoría Dermatológica
    private async Task<ConsultaAvanzadaResultVm> Query3ProductosPorCategoriaAsync()
    {
        var rows = await (
            from pm in _db.ProductosMaestros
            join sub in _db.Subcategorias on pm.IdSubcategoria equals sub.Id
            join cat in _db.Categorias on sub.IdCategoria equals cat.Id
            where pm.Activo && cat.Activo
            group pm.Id by cat.NombreCategoria into g
            orderby g.Count() descending
            select new { Categoria = g.Key, Total = g.Count() }
        ).Take(10).ToListAsync();

        return BuildResult(
            "Productos por Categoría Dermatológica",
            "Álgebra Relacional + LINQ (Módulo Catálogo)",
            "γ nombre_categoria, COUNT(ID) (σ activo=1 (productos_maestros) ⋈ subcategorias ⋈ categorias)",
            "bar",
            "Productos",
            rows.Select(r => r.Categoria),
            rows.Select(r => (decimal)r.Total),
            ["Categoría", "Productos Activos"],
            rows.Select(r => new List<string> { r.Categoria, r.Total.ToString() }));
    }

    // Q4: Órdenes por Estado del Pedido
    private async Task<ConsultaAvanzadaResultVm> Query4OrdenesPorEstadoAsync()
    {
        var rows = await (
            from o in _db.Ordenes
            join eo in _db.EstadosOrden on o.IdEstadoOrden equals eo.Id
            where o.Activo
            group o.TotalNeto by eo.NombreEstado into g
            orderby g.Count() descending
            select new { Estado = g.Key, Cantidad = g.Count(), Monto = g.Sum() }
        ).ToListAsync();

        return BuildResult(
            "Órdenes por Estado del Pedido",
            "Álgebra Relacional + LINQ (Módulo Ventas)",
            "γ nombre_estado, COUNT(ID), SUM(total_neto) (σ activo=1 (ordenes) ⋈ estados_orden)",
            "doughnut",
            "Órdenes",
            rows.Select(r => r.Estado),
            rows.Select(r => (decimal)r.Cantidad),
            ["Estado de Orden", "Cantidad", "Monto Total MXN"],
            rows.Select(r => new List<string> { r.Estado, r.Cantidad.ToString(), $"${r.Monto:N2}" }));
    }

    // Q5: Ventas Totales MXN por Marca
    private async Task<ConsultaAvanzadaResultVm> Query5VentasPorMarcaAsync()
    {
        var rows = await (
            from od in _db.OrdenesDetalles
            join vs in _db.VariantesSku on od.IdVarianteSku equals vs.Id
            join pm in _db.ProductosMaestros on vs.IdProducto equals pm.Id
            join m in _db.Marcas on pm.IdMarca equals m.Id
            where od.Activo
            group new { od.CantidadComprada, od.TotalLinea } by m.NombreMarca into g
            orderby g.Sum(x => x.TotalLinea) descending
            select new { Marca = g.Key, Unidades = g.Sum(x => x.CantidadComprada), VentasMxn = g.Sum(x => x.TotalLinea) }
        ).Take(10).ToListAsync();

        return BuildResult(
            "Ventas Totales MXN por Marca",
            "Álgebra Relacional + LINQ (Módulo Comercial)",
            "γ nombre_marca, SUM(total_linea) (ordenes_detalles ⋈ variantes_sku ⋈ productos_maestros ⋈ marcas)",
            "bar",
            "MXN",
            rows.Select(r => r.Marca),
            rows.Select(r => r.VentasMxn),
            ["Marca", "Unidades Vendidas", "Ventas Totales MXN"],
            rows.Select(r => new List<string> { r.Marca, r.Unidades.ToString(), $"${r.VentasMxn:N2}" }));
    }

    // Q6: Cobros por Método de Pago
    private async Task<ConsultaAvanzadaResultVm> Query6CobrosPorMetodoPagoAsync()
    {
        var rows = await (
            from tx in _db.Transacciones
            join mp in _db.MetodosPago on tx.IdMetodoPago equals mp.Id
            where tx.Activo
            group tx.MontoTransaccion by mp.NombreMetodo into g
            orderby g.Sum() descending
            select new { Metodo = g.Key, Transacciones = g.Count(), Monto = g.Sum() }
        ).ToListAsync();

        return BuildResult(
            "Cobros por Método de Pago",
            "Álgebra Relacional + LINQ (Módulo Pagos)",
            "γ nombre_metodo, COUNT(ID), SUM(monto_transaccion) (σ activo=1 (transacciones) ⋈ metodos_pago)",
            "doughnut",
            "MXN",
            rows.Select(r => r.Metodo),
            rows.Select(r => r.Monto),
            ["Método de Pago", "Transacciones", "Monto Total MXN"],
            rows.Select(r => new List<string> { r.Metodo, r.Transacciones.ToString(), $"${r.Monto:N2}" }));
    }

    // Q7: Stock Disponible por Almacén CEDIS
    private async Task<ConsultaAvanzadaResultVm> Query7StockPorAlmacenAsync()
    {
        var rows = await (
            from ilu in _db.InventarioLotesUbicacion
            join pu in _db.PasillosUbicaciones on ilu.IdUbicacion equals pu.Id
            join za in _db.ZonasAlmacen on pu.IdZonaAlmacen equals za.Id
            join ac in _db.AlmacenesCedis on za.IdAlmacen equals ac.Id
            where ilu.Activo && ac.Activo
            group ilu.StockDisponible by ac.NombreAlmacen into g
            orderby g.Sum() descending
            select new { Almacen = g.Key, Lotes = g.Count(), Piezas = g.Sum() }
        ).Take(10).ToListAsync();

        return BuildResult(
            "Stock Disponible por Almacén CEDIS",
            "Álgebra Relacional + LINQ (Módulo WMS)",
            "γ nombre_almacen, SUM(stock_disponible) (inventario_lotes_ubicacion ⋈ pasillos_ubicaciones ⋈ zonas_almacen ⋈ almacenes_cedis)",
            "bar",
            "Piezas",
            rows.Select(r => r.Almacen),
            rows.Select(r => (decimal)r.Piezas),
            ["Almacén CEDIS", "Registros de Lote", "Stock Disponible (piezas)"],
            rows.Select(r => new List<string> { r.Almacen, r.Lotes.ToString(), r.Piezas.ToString() }));
    }

    // Q8: Suscripciones Beauty-Box por Plan
    private async Task<ConsultaAvanzadaResultVm> Query8SuscripcionesPorPlanAsync()
    {
        var rows = await (
            from sc in _db.SuscripcionesCliente
            join ps in _db.PlanesSuscripcion on sc.IdPlanSuscripcion equals ps.Id
            where sc.Activo && ps.Activo
            group sc.Id by ps.NombrePlan into g
            orderby g.Count() descending
            select new { Plan = g.Key, Suscriptores = g.Count() }
        ).Take(10).ToListAsync();

        return BuildResult(
            "Suscripciones Beauty-Box por Plan",
            "Álgebra Relacional + LINQ (Módulo Suscripciones)",
            "γ nombre_plan, COUNT(ID) (σ activo=1 (suscripciones_cliente) ⋈ planes_suscripcion)",
            "doughnut",
            "Suscriptores",
            rows.Select(r => r.Plan),
            rows.Select(r => (decimal)r.Suscriptores),
            ["Plan Beauty-Box", "Suscriptores"],
            rows.Select(r => new List<string> { r.Plan, r.Suscriptores.ToString() }));
    }

    // Q9: Solicitudes RMA por Motivo de Devolución
    private async Task<ConsultaAvanzadaResultVm> Query9RmaPorMotivoAsync()
    {
        var rows = await (
            from s in _db.SolicitudesRma
            join m in _db.MotivosDevolucionRma on s.IdMotivoRma equals m.Id
            where s.Activo && m.Activo
            group s.Id by new { m.CodigoMotivo, m.DescripcionMotivo } into g
            orderby g.Count() descending
            select new { Motivo = g.Key.CodigoMotivo, Descripcion = g.Key.DescripcionMotivo, Cantidad = g.Count() }
        ).Take(10).ToListAsync();

        return BuildResult(
            "Devoluciones RMA por Motivo",
            "Álgebra Relacional + LINQ (Módulo Postventa)",
            "γ codigo_motivo, COUNT(ID) (σ activo=1 (solicitudes_rma) ⋈ motivos_devolucion_rma)",
            "bar",
            "Solicitudes",
            rows.Select(r => r.Motivo),
            rows.Select(r => (decimal)r.Cantidad),
            ["Motivo", "Descripción", "Solicitudes RMA"],
            rows.Select(r => new List<string> { r.Motivo, r.Descripcion, r.Cantidad.ToString() }));
    }

    // Q10: Usuarios Registrados por Rol de Seguridad
    private async Task<ConsultaAvanzadaResultVm> Query10UsuariosPorRolAsync()
    {
        var rows = await (
            from ur in _db.UsuariosRoles
            join r in _db.Roles on ur.IdRol equals r.Id
            where ur.Activo && r.Activo
            group ur.Id by new { r.CodigoRol, r.NombreRol } into g
            orderby g.Count() descending
            select new { Rol = g.Key.NombreRol, Codigo = g.Key.CodigoRol, Usuarios = g.Count() }
        ).ToListAsync();

        return BuildResult(
            "Usuarios Activos por Rol de Seguridad",
            "Álgebra Relacional + LINQ (Módulo Seguridad)",
            "γ codigo_rol, COUNT(ID) (σ activo=1 (usuarios_roles) ⋈ roles)",
            "doughnut",
            "Usuarios",
            rows.Select(r => r.Codigo),
            rows.Select(r => (decimal)r.Usuarios),
            ["Código Rol", "Nombre del Rol", "Usuarios Asignados"],
            rows.Select(r => new List<string> { r.Codigo, r.Rol, r.Usuarios.ToString() }));
    }

    private static ConsultaAvanzadaResultVm BuildResult(
        string titulo,
        string modulos,
        string expresionAlgebraica,
        string tipoGrafica,
        string unidadMetrica,
        IEnumerable<string> labels,
        IEnumerable<decimal> valores,
        List<string> cols,
        IEnumerable<List<string>> filas)
        => new()
        {
            Titulo = titulo,
            Modulos = modulos,
            ExpresionAlgebraica = expresionAlgebraica,
            TipoGrafica = tipoGrafica,
            UnidadMetrica = unidadMetrica,
            Labels = labels.ToList(),
            Valores = valores.ToList(),
            Columnas = cols,
            Filas = filas.ToList()
        };
}
