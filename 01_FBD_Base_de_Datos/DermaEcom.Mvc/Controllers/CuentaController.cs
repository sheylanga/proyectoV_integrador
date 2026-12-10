using DermaEcom.Mvc.Helpers;
using DermaEcom.Mvc.Models.ViewModels;
using DermaEcom.Mvc.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DermaEcom.Mvc.Controllers;

public sealed class CuentaController : Controller
{
    private readonly AuthService _auth;

    public CuentaController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Catalogo");

        return View(new LoginVm { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        string ua = Request.Headers.UserAgent.ToString();

        var res = await _auth.LoginAsync(vm.Email, vm.Password, ip, ua);
        if (!res.Ok || res.Usuario is null || res.SessionToken is null)
        {
            ModelState.AddModelError("", res.Error ?? "No fue posible iniciar sesión.");
            return View(vm);
        }

        var principal = _auth.BuildClaimsPrincipal(res.Usuario, res.SessionToken);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = false, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });

        TempData["MensajeOk"] = $"Bienvenido {res.Usuario.NombreCompleto} ({res.Usuario.RolCodigo}).";

        if (!string.IsNullOrWhiteSpace(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            return Redirect(vm.ReturnUrl);

        return res.Usuario.RolCodigo switch
        {
            "ADMIN" => RedirectToAction("Index", "Auditoria"),
            "FACTURACION" => RedirectToAction("Index", "Pedidos"),
            "ALMACEN_WMS" or "AUDITOR_COFEPRIS" => RedirectToAction("Index", "Wms"),
            _ => RedirectToAction("Index", "Catalogo")
        };
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterVm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVm vm)
    {
        if (!vm.AceptaTerminos)
            ModelState.AddModelError(nameof(vm.AceptaTerminos), "Debes leer y aceptar los Términos y Condiciones y el Aviso de Privacidad Integral.");

        if (!ModelState.IsValid)
            return View(vm);

        string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        string ua = Request.Headers.UserAgent.ToString();

        var res = await _auth.RegisterClienteAsync(
            new RegisterClienteDto(vm.Email, vm.Password, vm.Nombres, vm.PrimerApellido, vm.SegundoApellido, vm.TelefonoMovil, vm.Rfc, null, vm.AceptaTerminos, vm.AceptaOfertasMarketing),
            ip,
            ua);

        if (!res.Ok)
        {
            ModelState.AddModelError("", res.Error ?? "Error al crear cuenta.");
            return View(vm);
        }

        TempData["MensajeOk"] = "Cuenta de cliente creada correctamente. Ahora puedes iniciar sesión.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        long? uid = User.GetUsuarioId();
        string? token = User.FindFirstValue("SessionToken");
        if (uid.HasValue)
        {
            string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
            string ua = Request.Headers.UserAgent.ToString();
            await _auth.LogoutAsync(uid.Value, token, ip, ua);
        }

        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["MensajeOk"] = "Sesión cerrada correctamente.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Recuperar(string? email = null)
    {
        return View(new RestablecerPasswordVm { Email = email ?? "" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SolicitarRecuperacion(string email)
    {
        string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        string ua = Request.Headers.UserAgent.ToString();
        var res = await _auth.GenerarTokenRecuperacionAsync(email, ip, ua);
        if (!res.Ok)
        {
            TempData["MensajeErr"] = res.Mensaje;
            return RedirectToAction(nameof(Recuperar), new { email });
        }

        TempData["MensajeOk"] = $"{res.Mensaje} Código de verificación: {res.TokenGenerado}";
        return RedirectToAction(nameof(Recuperar), new { email });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RestablecerPassword(RestablecerPasswordVm vm)
    {
        if (!ModelState.IsValid)
            return View("Recuperar", vm);

        string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        string ua = Request.Headers.UserAgent.ToString();
        var res = await _auth.RestablecerPasswordConTokenAsync(vm.Email, vm.Token, vm.NuevaPassword, ip, ua);
        if (!res.Ok)
        {
            ModelState.AddModelError("", res.Mensaje);
            return View("Recuperar", vm);
        }

        TempData["MensajeOk"] = res.Mensaje;
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccesoDenegado() => View();

    [HttpGet]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> MatrizRoles()
    {
        var matriz = await _auth.ObtenerMatrizRolesPermisosAsync();
        return View(matriz);
    }
}
