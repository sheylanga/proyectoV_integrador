using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Helpers;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Models.ViewModels;
using DermaEcom.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Controllers;

[Authorize(Roles = "CLIENTE,DERMOCONSULTOR,ADMIN")]
public sealed class PerfilController : Controller
{
    private static readonly string[] SolaresValidos = ["MUY_BAJA", "MODERADA", "ALTA", "EXTREMA"];
    private static readonly string[] OleosidadValidos = ["SECA", "EQUILIBRADA", "ZONA_T", "GRASA_TOTAL"];

    private readonly DermaEcomDbContext _db;
    private readonly AuditService _audit;

    public PerfilController(DermaEcomDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var vm = await BuildPerfilVmAsync();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarPerfil(GuardarPerfilCutaneoVm form)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null)
        {
            TempData["MensajeErr"] = "Tu cuenta no tiene expediente de cliente asociado.";
            return RedirectToAction(nameof(Index));
        }

        string solNorm = (form.SensibilidadSolar ?? "").Trim().ToUpperInvariant();
        string oleoNorm = (form.NivelOleosidad ?? "").Trim().ToUpperInvariant();

        if (!SolaresValidos.Contains(solNorm))
            ModelState.AddModelError(nameof(form.SensibilidadSolar), $"Valor permitido: {string.Join(", ", SolaresValidos)}.");

        if (!OleosidadValidos.Contains(oleoNorm))
            ModelState.AddModelError(nameof(form.NivelOleosidad), $"Valor permitido: {string.Join(", ", OleosidadValidos)}.");

        if (!ModelState.IsValid)
        {
            var vmErr = await BuildPerfilVmAsync();
            vmErr.FormPerfil = form;
            return View(nameof(Index), vmErr);
        }

        string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        DateTime now = DateTime.Now;

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            // 1. Consentimiento expreso LFPDPPP Art. 9
            _db.ConsentimientosPrivacidad.Add(new ConsentimientosPrivacidad
            {
                IdCliente = cid.Value,
                VersionAvisoPrivacidad = "v2026.1-LFPDPPP",
                AceptaFinalidadesPrimarias = true,
                AceptaFinalidadesSecundariasMarketing = false,
                AceptaTratamientoDatosSaludSensibles = true,
                DireccionIpFirma = ip,
                MedioConsentimiento = "CHECKBOX_DIGITAL",
                FechaConsentimiento = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            // 2. Upsert del perfil cutáneo mediante LINQ
            var perfil = await _db.PerfilCutaneo.FirstOrDefaultAsync(p => p.IdCliente == cid.Value);
            if (perfil is not null)
            {
                perfil.IdTipoPiel = form.IdTipoPiel;
                perfil.SensibilidadSolar = solNorm;
                perfil.NivelOleosidad = oleoNorm;
                perfil.PorosDilatados = form.PorosDilatados;
                perfil.PropensionAcne = form.PropensionAcne;
                perfil.ManchasHiperpigmentacion = form.ManchasHiperpigmentacion;
                perfil.LineasExpresion = form.LineasExpresion;
                perfil.ConsentimientoDatosSensibles = true;
                perfil.FechaDeclaracion = now;
                perfil.Activo = true;
                perfil.FechaModificacion = now;
                perfil.ModificadoPor = uid.Value;
            }
            else
            {
                _db.PerfilCutaneo.Add(new PerfilCutaneo
                {
                    IdCliente = cid.Value,
                    IdTipoPiel = form.IdTipoPiel,
                    SensibilidadSolar = solNorm,
                    NivelOleosidad = oleoNorm,
                    PorosDilatados = form.PorosDilatados,
                    PropensionAcne = form.PropensionAcne,
                    ManchasHiperpigmentacion = form.ManchasHiperpigmentacion,
                    LineasExpresion = form.LineasExpresion,
                    ConsentimientoDatosSensibles = true,
                    FechaDeclaracion = now,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            await _audit.RegistrarEventoSeguridadAsync(1, uid.Value, ip, Request.Headers.UserAgent.ToString(), "PERFIL_CUTANEO_MVC", "Consentimiento LFPDPPP y perfil cutáneo actualizados.");
            TempData["MensajeOk"] = "Consentimiento LFPDPPP registrado y Perfil Cutáneo actualizado.";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error al guardar perfil cutáneo: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearArco(CrearArcoVm form)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null)
        {
            TempData["MensajeErr"] = "Requiere sesión de cliente.";
            return RedirectToAction(nameof(Index));
        }

        string[] derechosValidos = ["ACCESO", "RECTIFICACION", "CANCELACION", "OPOSICION"];
        string tipo = (form.TipoDerecho ?? "").Trim().ToUpperInvariant();
        if (!derechosValidos.Contains(tipo))
            ModelState.AddModelError(nameof(form.TipoDerecho), "Tipo de derecho ARCO inválido.");

        if (!ModelState.IsValid)
        {
            var vmErr = await BuildPerfilVmAsync();
            vmErr.FormArco = form;
            return View(nameof(Index), vmErr);
        }

        DateTime now = DateTime.Now;
        string folio = $"ARCO-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

        _db.SolicitudesArco.Add(new SolicitudesArco
        {
            FolioSolicitud = folio,
            IdCliente = cid.Value,
            TipoDerecho = tipo,
            MotivoSolicitud = form.MotivoSolicitud.Trim(),
            EstadoTramite = "RECIBIDA",
            FechaLimiteRespuesta = DateOnly.FromDateTime(now.AddDays(20)),
            Activo = true,
            FechaCreacion = now,
            CreadoPor = uid.Value
        });

        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = $"Solicitud ARCO {folio} registrada (plazo máximo legal 20 días).";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarDireccion(CrearDireccionVm form)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null)
        {
            TempData["MensajeErr"] = "Requiere sesión de cliente para registrar direcciones.";
            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(form.Calle) ||
            string.IsNullOrWhiteSpace(form.NumeroExterior) ||
            string.IsNullOrWhiteSpace(form.Colonia) ||
            string.IsNullOrWhiteSpace(form.CodigoPostal) ||
            string.IsNullOrWhiteSpace(form.MunicipioAlcaldia) ||
            string.IsNullOrWhiteSpace(form.Estado))
        {
            TempData["MensajeErr"] = "Completa calle, número exterior, colonia, código postal, municipio y estado.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            if (form.EsPredeterminadaEnvio)
            {
                var prev = await _db.Direcciones
                    .Where(d => d.IdCliente == cid.Value && d.Activo && d.EsPredeterminadaEnvio)
                    .ToListAsync();
                foreach (var p in prev)
                {
                    p.EsPredeterminadaEnvio = false;
                    p.FechaModificacion = now;
                    p.ModificadoPor = uid.Value;
                }
            }

            _db.Direcciones.Add(new Direcciones
            {
                IdCliente = cid.Value,
                AliasDireccion = string.IsNullOrWhiteSpace(form.AliasDireccion) ? "Casa" : form.AliasDireccion.Trim(),
                Calle = form.Calle.Trim(),
                NumeroExterior = form.NumeroExterior.Trim(),
                NumeroInterior = string.IsNullOrWhiteSpace(form.NumeroInterior) ? null : form.NumeroInterior.Trim(),
                Colonia = form.Colonia.Trim(),
                CodigoPostal = form.CodigoPostal.Trim(),
                MunicipioAlcaldia = form.MunicipioAlcaldia.Trim(),
                Estado = form.Estado.Trim(),
                Pais = "México",
                Referencias = string.IsNullOrWhiteSpace(form.Referencias) ? null : form.Referencias.Trim(),
                EsPredeterminadaEnvio = form.EsPredeterminadaEnvio,
                EsPredeterminadaFacturacion = form.EsPredeterminadaEnvio,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            TempData["MensajeOk"] = "Dirección de envío agregada correctamente.";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error al guardar dirección: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarcarDireccionPredeterminada(long idDireccion)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null) return RedirectToAction(nameof(Index));

        DateTime now = DateTime.Now;
        var dirs = await _db.Direcciones
            .Where(d => d.IdCliente == cid.Value && d.Activo)
            .ToListAsync();

        var objetivo = dirs.FirstOrDefault(d => d.Id == idDireccion);
        if (objetivo is null)
        {
            TempData["MensajeErr"] = "Dirección no encontrada.";
            return RedirectToAction(nameof(Index));
        }

        foreach (var d in dirs)
        {
            d.EsPredeterminadaEnvio = d.Id == idDireccion;
            d.FechaModificacion = now;
            d.ModificadoPor = uid.Value;
        }

        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = $"Dirección '{objetivo.AliasDireccion}' marcada como predeterminada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarDireccion(long idDireccion)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null) return RedirectToAction(nameof(Index));

        var dir = await _db.Direcciones
            .FirstOrDefaultAsync(d => d.Id == idDireccion && d.IdCliente == cid.Value && d.Activo);

        if (dir is null)
        {
            TempData["MensajeErr"] = "Dirección no encontrada.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        dir.Activo = false;
        dir.EsPredeterminadaEnvio = false;
        dir.FechaBaja = now;
        dir.EliminadoPor = uid.Value;
        dir.FechaModificacion = now;
        dir.ModificadoPor = uid.Value;

        await _db.SaveChangesAsync();
        await _audit.RegistrarCambioDatosAsync("clientes.direcciones", dir.Id, "SOFT_DELETE", "{\"activo\":true}", "{\"activo\":false}", "Baja lógica de dirección por cliente", uid.Value);
        TempData["MensajeOk"] = $"Dirección '{dir.AliasDireccion}' desactivada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<PerfilIndexVm> BuildPerfilVmAsync()
    {
        long? cid = User.GetClienteId();
        var tiposPiel = await _db.TiposPiel
            .Where(t => t.Activo)
            .OrderBy(t => t.Id)
            .Select(t => new SelectOptionVm { Id = t.Id, Texto = $"{t.Nombre} — {t.DescripcionClinica}" })
            .ToListAsync();

        var vm = new PerfilIndexVm
        {
            NombreCliente = User.Identity?.Name ?? "",
            TiposPiel = tiposPiel
        };

        if (cid is null)
            return vm;

        var perfil = await (
            from pc in _db.PerfilCutaneo
            join tp in _db.TiposPiel on pc.IdTipoPiel equals tp.Id
            where pc.IdCliente == cid.Value && pc.Activo
            select new
            {
                pc.IdTipoPiel,
                tp.Nombre,
                tp.CodigoPiel,
                tp.DescripcionClinica,
                pc.SensibilidadSolar,
                pc.NivelOleosidad,
                pc.PorosDilatados,
                pc.PropensionAcne,
                pc.ManchasHiperpigmentacion,
                pc.LineasExpresion,
                pc.ConsentimientoDatosSensibles
            }
        ).FirstOrDefaultAsync();

        if (perfil is not null)
        {
            var condiciones = await (
                from cc in _db.ClienteCondiciones
                join cd in _db.CondicionesDermatologicas on cc.IdCondicionDermatologica equals cd.Id
                where cc.IdCliente == cid.Value && cc.Activo
                select $"{cd.NombreCondicion} ({cd.NivelSeveridadTipica})"
            ).ToListAsync();

            vm.PerfilActual = new PerfilCutaneoResumenVm
            {
                NombreTipoPiel = perfil.Nombre,
                CodigoPiel = perfil.CodigoPiel,
                DescripcionClinica = perfil.DescripcionClinica,
                SensibilidadSolar = perfil.SensibilidadSolar,
                NivelOleosidad = perfil.NivelOleosidad,
                PorosDilatados = perfil.PorosDilatados,
                PropensionAcne = perfil.PropensionAcne,
                ManchasHiperpigmentacion = perfil.ManchasHiperpigmentacion,
                LineasExpresion = perfil.LineasExpresion,
                Condiciones = condiciones
            };

            vm.FormPerfil = new GuardarPerfilCutaneoVm
            {
                IdTipoPiel = perfil.IdTipoPiel,
                SensibilidadSolar = perfil.SensibilidadSolar,
                NivelOleosidad = perfil.NivelOleosidad,
                PorosDilatados = perfil.PorosDilatados,
                PropensionAcne = perfil.PropensionAcne,
                ManchasHiperpigmentacion = perfil.ManchasHiperpigmentacion,
                LineasExpresion = perfil.LineasExpresion,
                AceptaDatosSaludLfpdp = perfil.ConsentimientoDatosSensibles
            };
        }

        vm.SolicitudesArco = await _db.SolicitudesArco
            .Where(a => a.IdCliente == cid.Value && a.Activo)
            .OrderByDescending(a => a.Id)
            .Take(20)
            .Select(a => new ArcoItemVm
            {
                Id = a.Id,
                FolioSolicitud = a.FolioSolicitud,
                TipoDerecho = a.TipoDerecho,
                MotivoSolicitud = a.MotivoSolicitud,
                EstadoTramite = a.EstadoTramite,
                FechaLimiteRespuesta = a.FechaLimiteRespuesta,
                FechaCreacion = a.FechaCreacion
            })
            .ToListAsync();

        vm.Direcciones = await _db.Direcciones
            .Where(d => d.IdCliente == cid.Value && d.Activo)
            .OrderByDescending(d => d.EsPredeterminadaEnvio)
            .ThenByDescending(d => d.Id)
            .Select(d => new DireccionItemVm
            {
                Id = d.Id,
                AliasDireccion = d.AliasDireccion,
                Calle = d.Calle,
                NumeroExterior = d.NumeroExterior,
                NumeroInterior = d.NumeroInterior,
                Colonia = d.Colonia,
                CodigoPostal = d.CodigoPostal,
                MunicipioAlcaldia = d.MunicipioAlcaldia,
                Estado = d.Estado,
                Referencias = d.Referencias,
                EsPredeterminadaEnvio = d.EsPredeterminadaEnvio
            })
            .ToListAsync();

        var cuest = await _db.CuestionariosDiagnostico
            .Where(c => c.Activo)
            .OrderByDescending(c => c.Id)
            .FirstOrDefaultAsync();

        if (cuest is not null)
        {
            vm.IdCuestionarioActivo = cuest.Id;
            vm.TituloCuestionario = cuest.Titulo;
            var pregs = await _db.PreguntasDiagnostico
                .Where(p => p.Activo && p.IdCuestionario == cuest.Id)
                .OrderBy(p => p.NumeroOrden)
                .ToListAsync();
            var pIds = pregs.Select(p => p.Id).ToList();
            var opts = await _db.OpcionesPregunta
                .Where(o => o.Activo && pIds.Contains(o.IdPregunta))
                .OrderBy(o => o.Id)
                .ToListAsync();

            vm.PreguntasCuestionario = pregs.Select(p => new PreguntaDiagnosticoVm
            {
                Id = p.Id,
                NumeroOrden = p.NumeroOrden,
                EnunciadoPregunta = p.EnunciadoPregunta,
                Opciones = opts.Where(o => o.IdPregunta == p.Id)
                    .Select(o => new PreguntaOpcionVm
                    {
                        Id = o.Id,
                        ClaveOpcion = o.ClaveOpcion,
                        TextoOpcion = o.TextoOpcion,
                        PesoClinicoPuntos = o.PesoClinicoPuntos
                    }).ToList()
            }).ToList();
        }

        vm.Evaluaciones = await (
            from ev in _db.EvaluacionesDiagnostico
            join cu in _db.CuestionariosDiagnostico on ev.IdCuestionario equals cu.Id
            where ev.Activo && ev.IdCliente == cid.Value
            orderby ev.Id descending
            select new EvaluacionResumenVm
            {
                Id = ev.Id,
                TituloCuestionario = cu.Titulo,
                FechaRealizacion = ev.FechaRealizacion,
                PuntajeTotal = ev.PuntajeTotal,
                DiagnosticoSugerido = ev.DiagnosticoSugerido,
                ObservacionesDermoconsultor = ev.ObservacionesDermoconsultor
            }
        ).Take(10).ToListAsync();

        var pref = await _db.PreferenciasComunicacion
            .FirstOrDefaultAsync(p => p.Activo && p.IdCliente == cid.Value);
        if (pref is not null)
        {
            vm.Preferencias = new PreferenciasComunicacionVm
            {
                CanalEmail = pref.CanalEmail,
                CanalSms = pref.CanalSms,
                CanalWhatsapp = pref.CanalWhatsapp,
                NotificacionesOfertas = pref.NotificacionesOfertas,
                AlertasReabastecimientoRutina = pref.AlertasReabastecimientoRutina
            };
        }

        return vm;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResponderCuestionario(long idCuestionario, Dictionary<long, long> respuestas, string? observaciones)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null)
        {
            TempData["MensajeErr"] = "Inicia sesión como cliente para responder el diagnóstico.";
            return RedirectToAction(nameof(Index));
        }

        if (respuestas is null || respuestas.Count == 0)
        {
            TempData["MensajeErr"] = "Selecciona al menos una respuesta del cuestionario.";
            return RedirectToAction(nameof(Index));
        }

        var opcionIds = respuestas.Values.Distinct().ToList();
        var opcionesDb = await _db.OpcionesPregunta
            .Where(o => o.Activo && opcionIds.Contains(o.Id))
            .ToDictionaryAsync(o => o.Id);

        int puntajeTotal = respuestas.Values.Sum(idOp => opcionesDb.TryGetValue(idOp, out var op) ? op.PesoClinicoPuntos : 0);
        string diagnostico = puntajeTotal >= 15
            ? "Piel reactiva / fotoprotección intensiva y barrera calmante"
            : (puntajeTotal >= 8 ? "Piel mixta / control seborregulador e hidratación ligera" : "Piel equilibrada / rutina preventiva diaria");

        DateTime now = DateTime.Now;
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var eval = new EvaluacionesDiagnostico
            {
                IdCliente = cid.Value,
                IdCuestionario = idCuestionario,
                FechaRealizacion = now,
                PuntajeTotal = puntajeTotal,
                DiagnosticoSugerido = diagnostico,
                ObservacionesDermoconsultor = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim(),
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            };
            _db.EvaluacionesDiagnostico.Add(eval);
            await _db.SaveChangesAsync();

            foreach (var kv in respuestas)
            {
                _db.RespuestasEvaluacion.Add(new RespuestasEvaluacion
                {
                    IdEvaluacion = eval.Id,
                    IdPregunta = kv.Key,
                    IdOpcionSeleccionada = kv.Value,
                    Activo = true,
                    FechaCreacion = now,
                    CreadoPor = uid.Value
                });
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            TempData["MensajeOk"] = $"Diagnóstico completado ({puntajeTotal} pts): {diagnostico}.";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            TempData["MensajeErr"] = $"Error al guardar diagnóstico: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarPreferencias(PreferenciasComunicacionVm form)
    {
        long? uid = User.GetUsuarioId();
        long? cid = User.GetClienteId();
        if (uid is null || cid is null) return Unauthorized();

        DateTime now = DateTime.Now;
        var pref = await _db.PreferenciasComunicacion.FirstOrDefaultAsync(p => p.Activo && p.IdCliente == cid.Value);
        if (pref is null)
        {
            _db.PreferenciasComunicacion.Add(new PreferenciasComunicacion
            {
                IdCliente = cid.Value,
                CanalEmail = form.CanalEmail,
                CanalSms = form.CanalSms,
                CanalWhatsapp = form.CanalWhatsapp,
                NotificacionesOfertas = form.NotificacionesOfertas,
                AlertasReabastecimientoRutina = form.AlertasReabastecimientoRutina,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = uid.Value
            });
        }
        else
        {
            pref.CanalEmail = form.CanalEmail;
            pref.CanalSms = form.CanalSms;
            pref.CanalWhatsapp = form.CanalWhatsapp;
            pref.NotificacionesOfertas = form.NotificacionesOfertas;
            pref.AlertasReabastecimientoRutina = form.AlertasReabastecimientoRutina;
            pref.FechaModificacion = now;
            pref.ModificadoPor = uid.Value;
        }

        await _db.SaveChangesAsync();
        TempData["MensajeOk"] = "Preferencias de comunicación actualizadas.";
        return RedirectToAction(nameof(Index));
    }
}
