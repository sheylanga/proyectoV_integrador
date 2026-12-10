using DermaEcom.Mvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly DermaEcomDbContext _db;

    public HomeController(DermaEcomDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var entityTypes = _db.Model.GetEntityTypes()
            .Select(e => new
            {
                Schema = e.GetSchema() ?? "dbo",
                Tabla = e.GetTableName() ?? e.ClrType.Name,
                Entidad = e.ClrType.Name
            })
            .OrderBy(x => x.Schema)
            .ThenBy(x => x.Tabla)
            .ToList();

        ViewBag.TotalTablas = entityTypes.Count;
        ViewBag.Esquemas = entityTypes
            .GroupBy(x => x.Schema)
            .Select(g => new { Schema = g.Key, Cantidad = g.Count() })
            .ToList();

        try
        {
            ViewBag.DbConectada = await _db.Database.CanConnectAsync();
            if (ViewBag.DbConectada == true)
            {
                // Ejemplo LINQ con Entity Framework Core
                ViewBag.TotalProductos = await _db.ProductosMaestros.CountAsync(p => p.Activo);
                ViewBag.TotalUsuarios = await _db.Usuarios.CountAsync(u => u.Activo);
            }
        }
        catch (Exception ex)
        {
            ViewBag.DbConectada = false;
            ViewBag.DbError = ex.Message;
        }

        return View();
    }
}
