using System.Security.Claims;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Models.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Services;

public sealed record AuthenticatedUserDto(
    long UsuarioId,
    long? ClienteId,
    string Email,
    string NombreCompleto,
    string RolCodigo);

public sealed record LoginResult(
    bool Ok,
    bool Locked,
    string? Error,
    AuthenticatedUserDto? Usuario,
    string? SessionToken);

public sealed record RegisterClienteDto(
    string Email,
    string Password,
    string Nombres,
    string PrimerApellido,
    string? SegundoApellido,
    string? TelefonoMovil,
    string? Rfc,
    DateOnly? FechaNacimiento,
    bool AceptaTerminos = true,
    bool AceptaOfertasMarketing = false);

public sealed record RegisterResult(
    bool Ok,
    string? Error,
    long? UsuarioId,
    long? ClienteId);

public sealed record RolPermisoItemDto(
    string CodigoRol,
    string NombreRol,
    int NivelJerarquico,
    string ClavePermiso,
    string ModuloSistema,
    string Accion);

public sealed class AuthService
{
    private readonly DermaEcomDbContext _db;
    private readonly CryptoService _crypto;
    private readonly AuditService _audit;

    public AuthService(DermaEcomDbContext db, CryptoService crypto, AuditService audit)
    {
        _db = db;
        _crypto = crypto;
        _audit = audit;
    }

    public async Task<LoginResult> LoginAsync(string email, string password, string ip, string userAgent)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return new LoginResult(false, false, "Debe ingresar correo electrónico y contraseña.", null, null);

        string cleanEmail = email.Trim();
        string cleanIp = string.IsNullOrWhiteSpace(ip) ? "127.0.0.1" : ip;
        string cleanUa = userAgent.Length > 340 ? userAgent[..340] : (string.IsNullOrWhiteSpace(userAgent) ? "MVC-Web" : userAgent);

        // Consulta LINQ cargando roles activos y perfil de cliente
        var user = await _db.Usuarios
            .Include(u => u.UsuariosRolesLista.Where(ur => ur.Activo))
                .ThenInclude(ur => ur.IdRolNavigation)
            .Include(u => u.ClientesLista.Where(c => c.Activo))
            .FirstOrDefaultAsync(u => u.Email == cleanEmail);

        if (user is null)
        {
            await RegistrarIntentoLoginAsync(cleanEmail, null, cleanIp, cleanUa, "USUARIO_INEXISTENTE", "Correo no registrado");
            return new LoginResult(false, false, "Credenciales inválidas.", null, null);
        }

        if (!user.Activo)
            return new LoginResult(false, false, "Cuenta dada de baja lógicamente.", null, null);

        if (user.CuentaBloqueada)
        {
            await RegistrarIntentoLoginAsync(cleanEmail, user.Id, cleanIp, cleanUa, "CUENTA_BLOQUEADA", "Intento en cuenta bloqueada");
            return new LoginResult(false, true, "Cuenta bloqueada por seguridad tras 5 intentos fallidos. Solicita desbloqueo a un Administrador.", null, null);
        }

        if (!_crypto.VerifyPassword(password, user.PasswordHash, user.PasswordSalt, out bool needsRehash))
        {
            user.IntentosFallidosConsecutivos += 1;
            bool bloquearAhora = user.IntentosFallidosConsecutivos >= 5;
            user.CuentaBloqueada = bloquearAhora;
            if (bloquearAhora)
                user.FechaBloqueo = DateTime.Now;
            user.FechaModificacion = DateTime.Now;
            user.ModificadoPor = user.Id;

            await _db.SaveChangesAsync();

            await RegistrarIntentoLoginAsync(
                cleanEmail,
                user.Id,
                cleanIp,
                cleanUa,
                "PASSWORD_INVALIDO",
                $"Fallo #{user.IntentosFallidosConsecutivos}");

            await _audit.RegistrarEventoSeguridadAsync(
                2,
                user.Id,
                cleanIp,
                cleanUa,
                "AUTH_MVC",
                bloquearAhora
                    ? $"Cuenta bloqueada tras 5 intentos fallidos ({cleanEmail})."
                    : $"Contraseña inválida intento #{user.IntentosFallidosConsecutivos} ({cleanEmail}).");

            string msg = bloquearAhora
                ? "Cuenta BLOQUEADA automáticamente al alcanzar 5 intentos fallidos."
                : $"Contraseña incorrecta (Intento {user.IntentosFallidosConsecutivos} de 5).";

            return new LoginResult(false, bloquearAhora, msg, null, null);
        }

        // Login válido: resetear intentos y migrar hash semilla a PBKDF2-SHA512 si aplica
        DateTime now = DateTime.Now;
        user.IntentosFallidosConsecutivos = 0;
        user.UltimoLoginExitoso = now;
        user.FechaModificacion = now;
        user.ModificadoPor = user.Id;

        if (needsRehash)
        {
            var (newHash, newSalt) = _crypto.HashPassword(password);
            user.PasswordHash = newHash;
            user.PasswordSalt = newSalt;
            user.UltimoCambioPassword = now;

            _db.HistorialPasswords.Add(new HistorialPasswords
            {
                IdUsuario = user.Id,
                PasswordHash = newHash,
                PasswordSalt = newSalt,
                AlgoritmoHashing = "PBKDF2-SHA512",
                Activo = true,
                FechaCreacion = now,
                CreadoPor = user.Id
            });
        }

        // Registrar o actualizar dispositivo de confianza (seguridad.dispositivos_confianza)
        string fp = _crypto.ComputeSha256($"{user.Id}|{cleanIp}|{cleanUa}");
        var dispositivo = await _db.DispositivosConfianza
            .FirstOrDefaultAsync(d => d.IdUsuario == user.Id && d.FingerprintDispositivo == fp && d.Activo);
        string osNombre = cleanUa.Contains("Windows", StringComparison.OrdinalIgnoreCase) ? "Windows"
                        : cleanUa.Contains("Mac", StringComparison.OrdinalIgnoreCase) ? "macOS"
                        : cleanUa.Contains("Android", StringComparison.OrdinalIgnoreCase) ? "Android"
                        : cleanUa.Contains("iPhone", StringComparison.OrdinalIgnoreCase) ? "iOS" : "Linux/Web";
        string navNombre = cleanUa.Contains("Edg/", StringComparison.OrdinalIgnoreCase) ? "Microsoft Edge"
                         : cleanUa.Contains("Chrome/", StringComparison.OrdinalIgnoreCase) ? "Google Chrome"
                         : cleanUa.Contains("Firefox/", StringComparison.OrdinalIgnoreCase) ? "Mozilla Firefox"
                         : cleanUa.Contains("Safari/", StringComparison.OrdinalIgnoreCase) ? "Safari" : "Navegador Web";
        if (dispositivo is null)
        {
            _db.DispositivosConfianza.Add(new DispositivosConfianza
            {
                IdUsuario = user.Id,
                FingerprintDispositivo = fp,
                NombreDispositivo = $"{navNombre} en {osNombre}",
                SistemaOperativo = osNombre,
                Navegador = navNombre,
                EsConfiable = true,
                UltimoAcceso = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = user.Id
            });
        }
        else
        {
            dispositivo.UltimoAcceso = now;
            dispositivo.FechaModificacion = now;
            dispositivo.ModificadoPor = user.Id;
        }

        string rolCodigo = user.UsuariosRolesLista
            .Select(ur => ur.IdRolNavigation.CodigoRol)
            .FirstOrDefault() ?? "CLIENTE";

        var cliente = user.ClientesLista.FirstOrDefault();
        long? clienteId = cliente?.Id;
        string nombreCompleto = cliente is not null
            ? $"{cliente.Nombres} {cliente.PrimerApellido}".Trim()
            : user.Email;

        string sessionToken = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        _db.SesionesActivas.Add(new SesionesActivas
        {
            IdUsuario = user.Id,
            TokenSesionHash = _crypto.ComputeSha256(sessionToken),
            DireccionIp = cleanIp,
            UserAgent = cleanUa,
            FechaInicio = now,
            FechaExpiracion = now.AddHours(8),
            Revocada = false,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = user.Id
        });

        await _db.SaveChangesAsync();

        await RegistrarIntentoLoginAsync(cleanEmail, user.Id, cleanIp, cleanUa, "EXITOSO", $"Login exitoso con rol {rolCodigo}");
        await _audit.RegistrarEventoSeguridadAsync(1, user.Id, cleanIp, cleanUa, "AUTH_MVC", $"Inicio de sesión MVC exitoso: {cleanEmail} ({rolCodigo})");

        var dto = new AuthenticatedUserDto(user.Id, clienteId, user.Email, nombreCompleto, rolCodigo);
        return new LoginResult(true, false, null, dto, sessionToken);
    }

    public async Task<RegisterResult> RegisterClienteAsync(RegisterClienteDto dto, string ip, string userAgent)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8)
            return new RegisterResult(false, "El correo es obligatorio y la contraseña debe tener al menos 8 caracteres.", null, null);

        if (string.IsNullOrWhiteSpace(dto.Nombres) || string.IsNullOrWhiteSpace(dto.PrimerApellido))
            return new RegisterResult(false, "Nombre y primer apellido son obligatorios.", null, null);

        if (!dto.AceptaTerminos)
            return new RegisterResult(false, "Debes aceptar los Términos y Condiciones y el Aviso de Privacidad Integral.", null, null);

        string cleanEmail = dto.Email.Trim();
        bool exists = await _db.Usuarios.AnyAsync(u => u.Email == cleanEmail);
        if (exists)
            return new RegisterResult(false, "Ese correo electrónico ya está registrado.", null, null);

        long? rolClienteId = await _db.Roles
            .Where(r => r.CodigoRol == "CLIENTE" && r.Activo)
            .Select(r => (long?)r.Id)
            .FirstOrDefaultAsync();

        if (rolClienteId is null)
            return new RegisterResult(false, "No se encontró el rol CLIENTE en la base de datos.", null, null);

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            DateTime now = DateTime.Now;
            var (hash, salt) = _crypto.HashPassword(dto.Password);

            var usuario = new Usuarios
            {
                UuidUsuario = Guid.NewGuid(),
                Email = cleanEmail,
                PasswordHash = hash,
                PasswordSalt = salt,
                TelefonoMovil = string.IsNullOrWhiteSpace(dto.TelefonoMovil) ? null : dto.TelefonoMovil.Trim(),
                EmailVerificado = true,
                CuentaBloqueada = false,
                IntentosFallidosConsecutivos = 0,
                MfaHabilitado = false,
                UltimoCambioPassword = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = 1
            };
            _db.Usuarios.Add(usuario);
            await _db.SaveChangesAsync();

            _db.UsuariosRoles.Add(new UsuariosRoles
            {
                IdUsuario = usuario.Id,
                IdRol = rolClienteId.Value,
                FechaAsignacion = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = usuario.Id
            });

            _db.HistorialPasswords.Add(new HistorialPasswords
            {
                IdUsuario = usuario.Id,
                PasswordHash = hash,
                PasswordSalt = salt,
                AlgoritmoHashing = "PBKDF2-SHA512",
                Activo = true,
                FechaCreacion = now,
                CreadoPor = usuario.Id
            });

            var cliente = new Clientes
            {
                IdUsuario = usuario.Id,
                Nombres = dto.Nombres.Trim(),
                PrimerApellido = dto.PrimerApellido.Trim(),
                SegundoApellido = string.IsNullOrWhiteSpace(dto.SegundoApellido) ? null : dto.SegundoApellido.Trim(),
                FechaNacimiento = dto.FechaNacimiento ?? new DateOnly(1995, 1, 1),
                Rfc = string.IsNullOrWhiteSpace(dto.Rfc) ? null : dto.Rfc.Trim().ToUpperInvariant(),
                AceptaTerminos = true,
                FechaAceptacionTerminos = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = usuario.Id
            };
            _db.Clientes.Add(cliente);
            await _db.SaveChangesAsync();

            _db.ConsentimientosPrivacidad.Add(new ConsentimientosPrivacidad
            {
                IdCliente = cliente.Id,
                VersionAvisoPrivacidad = "v2026.1-LFPDPPP",
                AceptaFinalidadesPrimarias = true,
                AceptaFinalidadesSecundariasMarketing = dto.AceptaOfertasMarketing,
                AceptaTratamientoDatosSaludSensibles = false,
                DireccionIpFirma = string.IsNullOrWhiteSpace(ip) ? "127.0.0.1" : ip,
                MedioConsentimiento = "CHECKBOX_DIGITAL",
                FechaConsentimiento = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = usuario.Id
            });

            _db.PreferenciasComunicacion.Add(new PreferenciasComunicacion
            {
                IdCliente = cliente.Id,
                CanalEmail = true,
                CanalSms = false,
                CanalWhatsapp = false,
                NotificacionesOfertas = dto.AceptaOfertasMarketing,
                AlertasReabastecimientoRutina = true,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = usuario.Id
            });
            await _db.SaveChangesAsync();

            await tx.CommitAsync();

            await _audit.RegistrarEventoSeguridadAsync(1, usuario.Id, ip, userAgent, "AUTH_REGISTRO_MVC", $"Nuevo cliente registrado: {cleanEmail}");
            return new RegisterResult(true, null, usuario.Id, cliente.Id);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return new RegisterResult(false, $"Error al registrar cliente: {ex.Message}", null, null);
        }
    }

    public async Task<RegisterResult> CreateAdminAccountAsync(
        string email,
        string password,
        string? telefonoMovil,
        long adminUsuarioId,
        string ip,
        string userAgent)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || password.Length < 8)
            return new RegisterResult(false, "El correo es obligatorio y la contraseña debe tener al menos 8 caracteres.", null, null);

        string cleanEmail = email.Trim();
        bool exists = await _db.Usuarios.AnyAsync(u => u.Email == cleanEmail);
        if (exists)
            return new RegisterResult(false, "Ese correo electrónico ya está registrado.", null, null);

        long? rolAdminId = await _db.Roles
            .Where(r => r.CodigoRol == "ADMIN" && r.Activo)
            .Select(r => (long?)r.Id)
            .FirstOrDefaultAsync();

        if (rolAdminId is null)
            return new RegisterResult(false, "No se encontró el rol ADMIN en la base de datos.", null, null);

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            DateTime now = DateTime.Now;
            var (hash, salt) = _crypto.HashPassword(password);

            var usuario = new Usuarios
            {
                UuidUsuario = Guid.NewGuid(),
                Email = cleanEmail,
                PasswordHash = hash,
                PasswordSalt = salt,
                TelefonoMovil = string.IsNullOrWhiteSpace(telefonoMovil) ? null : telefonoMovil.Trim(),
                EmailVerificado = true,
                CuentaBloqueada = false,
                IntentosFallidosConsecutivos = 0,
                MfaHabilitado = false,
                UltimoCambioPassword = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = adminUsuarioId
            };
            _db.Usuarios.Add(usuario);
            await _db.SaveChangesAsync();

            _db.UsuariosRoles.Add(new UsuariosRoles
            {
                IdUsuario = usuario.Id,
                IdRol = rolAdminId.Value,
                FechaAsignacion = now,
                Activo = true,
                FechaCreacion = now,
                CreadoPor = adminUsuarioId
            });

            _db.HistorialPasswords.Add(new HistorialPasswords
            {
                IdUsuario = usuario.Id,
                PasswordHash = hash,
                PasswordSalt = salt,
                AlgoritmoHashing = "PBKDF2-SHA512",
                Activo = true,
                FechaCreacion = now,
                CreadoPor = adminUsuarioId
            });
            await _db.SaveChangesAsync();

            await tx.CommitAsync();

            await _audit.RegistrarCambioDatosAsync(
                "seguridad.usuarios_roles",
                usuario.Id,
                "INSERT",
                null,
                $"{{\"email\":\"{cleanEmail}\",\"rol\":\"ADMIN\"}}",
                "Alta de nueva cuenta ADMIN por administrador",
                adminUsuarioId);

            await _audit.RegistrarEventoSeguridadAsync(
                1,
                adminUsuarioId,
                ip,
                userAgent,
                "ADMIN_ALTA_MVC",
                $"Administrador ID={adminUsuarioId} creó nueva cuenta ADMIN: {cleanEmail} (ID={usuario.Id}).");

            return new RegisterResult(true, null, usuario.Id, null);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return new RegisterResult(false, $"Error al crear administrador: {ex.Message}", null, null);
        }
    }

    public async Task LogoutAsync(long usuarioId, string? sessionToken, string ip, string userAgent)
    {
        DateTime now = DateTime.Now;
        var query = _db.SesionesActivas.Where(s => s.IdUsuario == usuarioId && !s.Revocada && s.Activo);

        if (!string.IsNullOrWhiteSpace(sessionToken))
        {
            string tokenHash = _crypto.ComputeSha256(sessionToken);
            query = query.Where(s => s.TokenSesionHash == tokenHash);
        }

        var sesiones = await query.ToListAsync();
        foreach (var ses in sesiones)
        {
            ses.Revocada = true;
            ses.FechaRevocacion = now;
            ses.MotivoRevocacion = "CIERRE_SESION_USUARIO";
            ses.FechaModificacion = now;
            ses.ModificadoPor = usuarioId;
        }

        if (sesiones.Count > 0)
            await _db.SaveChangesAsync();

        await _audit.RegistrarEventoSeguridadAsync(1, usuarioId, ip, userAgent, "AUTH_MVC", "Cierre de sesión de usuario.");
    }

    public async Task<(bool Ok, string Mensaje)> DesbloquearUsuarioAsync(long adminUsuarioId, long targetUsuarioId, string ip, string userAgent)
    {
        var user = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == targetUsuarioId);
        if (user is null)
            return (false, "Usuario no encontrado.");

        DateTime now = DateTime.Now;
        user.CuentaBloqueada = false;
        user.IntentosFallidosConsecutivos = 0;
        user.FechaBloqueo = null;
        user.FechaModificacion = now;
        user.ModificadoPor = adminUsuarioId;

        await _db.SaveChangesAsync();

        await _audit.RegistrarCambioDatosAsync(
            "seguridad.usuarios",
            targetUsuarioId,
            "UPDATE",
            "{\"cuenta_bloqueada\":true}",
            "{\"cuenta_bloqueada\":false,\"intentos_fallidos_consecutivos\":0}",
            "Desbloqueo administrativo de cuenta",
            adminUsuarioId);

        await _audit.RegistrarEventoSeguridadAsync(
            1,
            adminUsuarioId,
            ip,
            userAgent,
            "ADMIN_DESBLOQUEO_MVC",
            $"Administrador ID={adminUsuarioId} desbloqueó usuario ID={targetUsuarioId} ({user.Email}).");

        return (true, $"Cuenta {user.Email} desbloqueada correctamente.");
    }

    public async Task<List<RolPermisoItemDto>> ObtenerMatrizRolesPermisosAsync()
    {
        return await (
            from r in _db.Roles
            join rp in _db.RolesPermisos on r.Id equals rp.IdRol
            join p in _db.Permisos on rp.IdPermiso equals p.Id
            where r.Activo && rp.Activo && rp.Permitir && p.Activo
            orderby r.NivelJerarquico descending, p.ModuloSistema, p.ClavePermiso
            select new RolPermisoItemDto(
                r.CodigoRol,
                r.NombreRol,
                r.NivelJerarquico,
                p.ClavePermiso,
                p.ModuloSistema,
                p.Accion)
        ).ToListAsync();
    }

    public ClaimsPrincipal BuildClaimsPrincipal(AuthenticatedUserDto user, string sessionToken)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UsuarioId.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.NombreCompleto),
            new(ClaimTypes.Role, user.RolCodigo),
            new("SessionToken", sessionToken)
        };

        if (user.ClienteId.HasValue)
            claims.Add(new Claim("ClienteId", user.ClienteId.Value.ToString()));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }

    private async Task RegistrarIntentoLoginAsync(
        string email,
        long? idUsuario,
        string ip,
        string userAgent,
        string resultado,
        string detalle)
    {
        DateTime now = DateTime.Now;
        _db.IntentosLogin.Add(new IntentosLogin
        {
            EmailIngresado = email,
            IdUsuario = idUsuario,
            DireccionIp = ip,
            UserAgent = userAgent,
            Resultado = resultado,
            MensajeDetalle = detalle,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = idUsuario ?? 1
        });
        await _db.SaveChangesAsync();
    }

    public async Task<(bool Ok, string? TokenGenerado, string Mensaje)> GenerarTokenRecuperacionAsync(string email, string ip, string userAgent)
    {
        if (string.IsNullOrWhiteSpace(email))
            return (false, null, "Ingresa tu correo electrónico registrado.");

        string cleanEmail = email.Trim();
        var user = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == cleanEmail && u.Activo);
        if (user is null)
            return (false, null, "No existe una cuenta activa asociada a ese correo.");

        DateTime now = DateTime.Now;
        string plainToken = $"DERMA-{Random.Shared.Next(100000, 999999)}";
        _db.TokensRecuperacion.Add(new TokensRecuperacion
        {
            IdUsuario = user.Id,
            TokenHash = _crypto.ComputeSha256(plainToken),
            TipoToken = "RESET_PASSWORD",
            FechaExpiracion = now.AddMinutes(30),
            Utilizado = false,
            Activo = true,
            FechaCreacion = now,
            CreadoPor = user.Id
        });
        await _db.SaveChangesAsync();

        await _audit.RegistrarEventoSeguridadAsync(2, user.Id, ip, userAgent, "AUTH_RECOVERY_MVC", $"Token de recuperación emitido para {cleanEmail}.");
        return (true, plainToken, "Token de recuperación generado con vigencia de 30 minutos.");
    }

    public async Task<(bool Ok, string Mensaje)> RestablecerPasswordConTokenAsync(string email, string token, string nuevaPassword, string ip, string userAgent)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(nuevaPassword) || nuevaPassword.Length < 8)
            return (false, "Completa correo, código válido y contraseña mínima de 8 caracteres.");

        string cleanEmail = email.Trim();
        var user = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == cleanEmail && u.Activo);
        if (user is null)
            return (false, "Usuario no encontrado.");

        DateTime now = DateTime.Now;
        string tokenHash = _crypto.ComputeSha256(token.Trim().ToUpperInvariant());
        var regToken = await _db.TokensRecuperacion
            .Where(t => t.Activo && t.IdUsuario == user.Id && !t.Utilizado && t.TokenHash == tokenHash && t.FechaExpiracion >= now)
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync();

        if (regToken is null)
            return (false, "El token de recuperación es inválido, expiró o ya fue utilizado.");

        var (newHash, newSalt) = _crypto.HashPassword(nuevaPassword);
        user.PasswordHash = newHash;
        user.PasswordSalt = newSalt;
        user.UltimoCambioPassword = now;
        user.IntentosFallidosConsecutivos = 0;
        user.CuentaBloqueada = false;
        user.FechaBloqueo = null;
        user.FechaModificacion = now;
        user.ModificadoPor = user.Id;

        regToken.Utilizado = true;
        regToken.FechaUtilizacion = now;
        regToken.FechaModificacion = now;
        regToken.ModificadoPor = user.Id;

        _db.HistorialPasswords.Add(new HistorialPasswords
        {
            IdUsuario = user.Id,
            PasswordHash = newHash,
            PasswordSalt = newSalt,
            AlgoritmoHashing = "PBKDF2-SHA512",
            Activo = true,
            FechaCreacion = now,
            CreadoPor = user.Id
        });

        await _db.SaveChangesAsync();
        await _audit.RegistrarEventoSeguridadAsync(2, user.Id, ip, userAgent, "AUTH_RESET_MVC", $"Contraseña restablecida mediante token para {cleanEmail}.");
        return (true, "Contraseña actualizada correctamente. Ya puedes iniciar sesión.");
    }

    public async Task<(bool Ok, string Mensaje)> RevocarDispositivoAsync(long adminId, long idDispositivo)
    {
        var disp = await _db.DispositivosConfianza.FirstOrDefaultAsync(d => d.Id == idDispositivo && d.Activo);
        if (disp is null) return (false, "Dispositivo no encontrado.");

        DateTime now = DateTime.Now;
        disp.EsConfiable = false;
        disp.Activo = false;
        disp.FechaBaja = now;
        disp.EliminadoPor = adminId;
        disp.FechaModificacion = now;
        disp.ModificadoPor = adminId;
        await _db.SaveChangesAsync();

        return (true, $"Dispositivo '{disp.NombreDispositivo}' revocado correctamente.");
    }
}
