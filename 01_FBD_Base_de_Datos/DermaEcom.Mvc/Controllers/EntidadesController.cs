using System.Reflection;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Controllers;

[Authorize(Roles = "ADMIN")]
public sealed class EntidadesController : Controller
{
    private readonly DermaEcomDbContext _db;

    public EntidadesController(DermaEcomDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q = null)
    {
        string? qClean = string.IsNullOrWhiteSpace(q) ? null : q.Trim();

        var entidades = _db.Model.GetEntityTypes()
            .Select(et => new
            {
                ClrType = et.ClrType,
                Schema = et.GetSchema() ?? "dbo",
                TableName = et.GetTableName() ?? et.ClrType.Name,
                ModelName = et.ClrType.Name
            })
            .OrderBy(x => x.Schema)
            .ThenBy(x => x.TableName)
            .ToList();

        var filtradas = qClean is null
            ? entidades
            : entidades.Where(e =>
                e.Schema.Contains(qClean, StringComparison.OrdinalIgnoreCase) ||
                e.TableName.Contains(qClean, StringComparison.OrdinalIgnoreCase) ||
                e.ModelName.Contains(qClean, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var items = new List<EntityModelCatalogItemVm>(filtradas.Count);
        foreach (var e in filtradas)
        {
            int count = await CountActivosAsync(e.ClrType);
            items.Add(new EntityModelCatalogItemVm
            {
                Schema = e.Schema,
                TableName = e.TableName,
                ModelName = e.ModelName,
                ControllerName = e.ModelName,
                TotalActivos = count
            });
        }

        return View(new EntidadesDirectorioVm
        {
            Filtro = qClean,
            TotalModelos = entidades.Count,
            Modelos = items
        });
    }

    private async Task<int> CountActivosAsync(Type entityClrType)
    {
        var method = typeof(EntidadesController)
            .GetMethod(nameof(CountActivosGenericAsync), BindingFlags.NonPublic | BindingFlags.Instance)!
            .MakeGenericMethod(entityClrType);

        var task = (Task<int>)method.Invoke(this, null)!;
        return await task;
    }

    private Task<int> CountActivosGenericAsync<TEntity>() where TEntity : class
        => _db.Set<TEntity>().CountAsync(e => EF.Property<bool>(e, "Activo"));
}
