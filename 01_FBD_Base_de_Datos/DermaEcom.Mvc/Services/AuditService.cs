using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Services;

public sealed class AuditService
{
    private readonly DermaEcomDbContext _db;
    private readonly CryptoService _crypto;

    public AuditService(DermaEcomDbContext db, CryptoService crypto)
    {
        _db = db;
        _crypto = crypto;
    }

    public async Task RegistrarEventoSeguridadAsync(
        long idTipoEvento,
        long? idUsuario,
        string ip,
        string userAgent,
        string moduloOrigen,
        string descripcionEvento)
    {
        string uaTrim = userAgent.Length > 340 ? userAgent[..340] : userAgent;
        string descTrim = descripcionEvento.Length > 490 ? descripcionEvento[..490] : descripcionEvento;
        DateTime now = DateTime.Now;
        string firma = _crypto.ComputeHmacSha256($"{idTipoEvento}|{idUsuario}|{ip}|{moduloOrigen}|{descTrim}|{now:O}");

        // Si el ID de tipo evento no existe aún, fallback al primer evento activo
        bool existeTipo = await _db.TiposEventoSistema.AnyAsync(t => t.Id == idTipoEvento && t.Activo);
        long tipoEfectivo = existeTipo
            ? idTipoEvento
            : await _db.TiposEventoSistema.Where(t => t.Activo).Select(t => t.Id).FirstOrDefaultAsync();

        if (tipoEfectivo == 0)
            return;

        _db.BitacoraSeguridadGlobal.Add(new BitacoraSeguridadGlobal
        {
            IdTipoEvento = tipoEfectivo,
            IdUsuario = idUsuario,
            DireccionIp = string.IsNullOrWhiteSpace(ip) ? "127.0.0.1" : ip,
            UserAgent = string.IsNullOrWhiteSpace(uaTrim) ? "MVC-Web" : uaTrim,
            ModuloOrigen = moduloOrigen,
            DescripcionEvento = descTrim,
            FirmaIntegridadHash = firma,
            FechaEvento = now,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = idUsuario ?? 1
        });

        await _db.SaveChangesAsync();
    }

    public async Task RegistrarCambioDatosAsync(
        string nombreTabla,
        long idRegistro,
        string tipoOperacion,
        string? valoresAnterioresJson,
        string valoresNuevosJson,
        string motivoCambio,
        long ejecutadoPorUsuarioId)
    {
        DateTime now = DateTime.Now;
        _db.BitacoraCambiosDatos.Add(new BitacoraCambiosDatos
        {
            NombreTabla = nombreTabla,
            IdRegistroAfectado = idRegistro,
            TipoOperacion = tipoOperacion,
            ValoresAnterioresJson = valoresAnterioresJson,
            ValoresNuevosJson = valoresNuevosJson,
            MotivoCambio = motivoCambio,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = ejecutadoPorUsuarioId
        });

        await _db.SaveChangesAsync();
    }
}
