using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DermaEcom.Mvc.Controllers;

[AllowAnonymous]
public sealed class LegalController : Controller
{
    [HttpGet]
    public IActionResult Terminos()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Privacidad()
    {
        return View();
    }

    [HttpGet]
    public IActionResult VentasControladas()
    {
        return View();
    }
}
