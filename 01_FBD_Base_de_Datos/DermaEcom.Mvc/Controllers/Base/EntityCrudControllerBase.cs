using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Helpers;
using DermaEcom.Mvc.Models.ViewModels;
using DermaEcom.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace DermaEcom.Mvc.Controllers.Base;

/// <summary>
/// Controlador base genérico para dotar a cada modelo/entidad de la base de datos
/// de su propio controlador CRUD con soporte multi-SGBD (Hot-Swap), Soft Delete y auditoría.
/// </summary>
[Authorize(Roles = "ADMIN")]
public abstract class EntityCrudControllerBase<TEntity> : Controller where TEntity : class, new()
{
    private static readonly HashSet<string> AuditFields = new(StringComparer.OrdinalIgnoreCase)
    {
        "Id", "Activo", "FechaCreacion", "CreadoPor", "FechaModificacion", "ModificadoPor", "FechaBaja", "EliminadoPor"
    };

    private static readonly HashSet<string> SensitiveFields = new(StringComparer.OrdinalIgnoreCase)
    {
        "PasswordHash", "PasswordSalt", "MfaSecreto", "TokenSesionHash", "TokenHash", "FirmaIntegridadHash"
    };

    protected readonly DermaEcomDbContext _db;
    protected readonly AuditService _audit;

    protected EntityCrudControllerBase(DermaEcomDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    protected string ControllerRouteName =>
        ControllerContext.ActionDescriptor?.ControllerName ?? typeof(TEntity).Name;

    [HttpGet]
    public virtual async Task<IActionResult> Index(string? q = null, bool incluirInactivos = false, int pagina = 1, int tamanio = 15)
    {
        tamanio = Math.Clamp(tamanio, 5, 50);
        IEntityType et = GetEntityType();
        string schema = et.GetSchema() ?? "dbo";
        string tableName = et.GetTableName() ?? typeof(TEntity).Name;

        IQueryable<TEntity> query = _db.Set<TEntity>().AsNoTracking();
        if (!incluirInactivos)
            query = query.Where(e => EF.Property<bool>(e, "Activo"));

        string? qClean = string.IsNullOrWhiteSpace(q) ? null : q.Trim();
        if (qClean is not null)
        {
            var filter = BuildSearchPredicate(et, qClean);
            if (filter is not null)
                query = query.Where(filter);
        }

        int total = await query.CountAsync();
        int totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)tamanio));
        pagina = Math.Clamp(pagina, 1, totalPaginas);

        var items = await query
            .OrderByDescending(e => EF.Property<long>(e, "Id"))
            .Skip((pagina - 1) * tamanio)
            .Take(tamanio)
            .ToListAsync();

        var allCols = BuildColumnsMeta(et, includeAudit: false, includeFkOptions: false);
        var listCols = allCols.Take(7).ToList();

        var vm = new EntityListVm
        {
            Schema = schema,
            TableName = tableName,
            ModelName = typeof(TEntity).Name,
            ControllerName = ControllerRouteName,
            Busqueda = qClean,
            IncluirInactivos = incluirInactivos,
            Columns = listCols,
            Rows = items.Select(item =>
            {
                var row = new EntityRowVm
                {
                    Id = ReadLongProp(item, "Id"),
                    Activo = ReadBoolProp(item, "Activo")
                };
                foreach (var c in listCols)
                    row.Values[c.PropertyName] = FormatDisplayValue(item, c.PropertyName, c.IsSensitive);
                return row;
            }).ToList(),
            Paginacion = new PaginacionVm
            {
                PaginaActual = pagina,
                TamanioPagina = tamanio,
                TotalRegistros = total,
                ActionName = nameof(Index),
                ParamPagina = "pagina",
                ParamTamanio = "tamanio",
                ExtraRouteValues = new Dictionary<string, string>
                {
                    ["q"] = qClean ?? "",
                    ["incluirInactivos"] = incluirInactivos.ToString().ToLowerInvariant()
                }
            }
        };

        return View("~/Views/Entidades/Lista.cshtml", vm);
    }

    [HttpGet]
    public virtual async Task<IActionResult> Detalle(long id)
    {
        IEntityType et = GetEntityType();
        var entity = await _db.Set<TEntity>().AsNoTracking()
            .FirstOrDefaultAsync(e => EF.Property<long>(e, "Id") == id);

        if (entity is null)
        {
            TempData["MensajeErr"] = $"Registro #{id} no encontrado en {typeof(TEntity).Name}.";
            return RedirectToAction(nameof(Index));
        }

        var cols = BuildColumnsMeta(et, includeAudit: true, includeFkOptions: false);
        var vm = new EntityDetalleVm
        {
            Id = ReadLongProp(entity, "Id"),
            Activo = ReadBoolProp(entity, "Activo"),
            Schema = et.GetSchema() ?? "dbo",
            TableName = et.GetTableName() ?? typeof(TEntity).Name,
            ModelName = typeof(TEntity).Name,
            ControllerName = ControllerRouteName,
            Fields = cols.Select(c => new EntityFieldValueVm
            {
                Meta = c,
                DisplayValue = FormatDisplayValue(entity, c.PropertyName, c.IsSensitive)
            }).ToList()
        };

        return View("~/Views/Entidades/Detalle.cshtml", vm);
    }

    [HttpGet]
    public virtual async Task<IActionResult> Crear()
    {
        IEntityType et = GetEntityType();
        var cols = BuildColumnsMeta(et, includeAudit: false, includeFkOptions: true);
        await PopulateFkOptionsAsync(et, cols);

        var vm = new EntityFormVm
        {
            EsEdicion = false,
            Schema = et.GetSchema() ?? "dbo",
            TableName = et.GetTableName() ?? typeof(TEntity).Name,
            ModelName = typeof(TEntity).Name,
            ControllerName = ControllerRouteName,
            Fields = cols.Select(c => new EntityFieldValueVm
            {
                Meta = c,
                RawValue = GetDefaultFormValue(c)
            }).ToList()
        };

        return View("~/Views/Entidades/Formulario.cshtml", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Crear(IFormCollection form)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        IEntityType et = GetEntityType();
        var cols = BuildColumnsMeta(et, includeAudit: false, includeFkOptions: false);
        var entity = new TEntity();

        if (!TryBindForm(entity, cols, form, out string? errorMsg))
        {
            TempData["MensajeErr"] = errorMsg ?? "Datos inválidos al crear el registro.";
            return RedirectToAction(nameof(Crear));
        }

        DateTime now = DateTime.Now;
        SetPropValue(entity, "Activo", true);
        SetPropValue(entity, "FechaCreacion", now);
        SetPropValue(entity, "CreadoPor", uid.Value);

        try
        {
            _db.Set<TEntity>().Add(entity);
            await _db.SaveChangesAsync();

            long newId = ReadLongProp(entity, "Id");
            string fullTable = $"{et.GetSchema() ?? "dbo"}.{et.GetTableName() ?? typeof(TEntity).Name}";
            await _audit.RegistrarCambioDatosAsync(
                fullTable,
                newId,
                "INSERT",
                null,
                JsonSerializer.Serialize(new { modelo = typeof(TEntity).Name, id = newId }),
                $"Alta desde controlador {ControllerRouteName}",
                uid.Value);

            TempData["MensajeOk"] = $"Registro #{newId} creado en {typeof(TEntity).Name}.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["MensajeErr"] = $"Error al guardar en {typeof(TEntity).Name}: {ex.InnerException?.Message ?? ex.Message}";
            return RedirectToAction(nameof(Crear));
        }
    }

    [HttpGet]
    public virtual async Task<IActionResult> Editar(long id)
    {
        IEntityType et = GetEntityType();
        var entity = await _db.Set<TEntity>().AsNoTracking()
            .FirstOrDefaultAsync(e => EF.Property<long>(e, "Id") == id);

        if (entity is null)
        {
            TempData["MensajeErr"] = $"Registro #{id} no encontrado en {typeof(TEntity).Name}.";
            return RedirectToAction(nameof(Index));
        }

        var cols = BuildColumnsMeta(et, includeAudit: false, includeFkOptions: true);
        await PopulateFkOptionsAsync(et, cols);

        var vm = new EntityFormVm
        {
            EsEdicion = true,
            Id = id,
            Schema = et.GetSchema() ?? "dbo",
            TableName = et.GetTableName() ?? typeof(TEntity).Name,
            ModelName = typeof(TEntity).Name,
            ControllerName = ControllerRouteName,
            Fields = cols.Select(c => new EntityFieldValueVm
            {
                Meta = c,
                RawValue = FormatRawInputValue(entity, c.PropertyName, c.IsSensitive)
            }).ToList()
        };

        return View("~/Views/Entidades/Formulario.cshtml", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Editar(long id, IFormCollection form)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        IEntityType et = GetEntityType();
        var entity = await _db.Set<TEntity>()
            .FirstOrDefaultAsync(e => EF.Property<long>(e, "Id") == id);

        if (entity is null)
        {
            TempData["MensajeErr"] = $"Registro #{id} no encontrado.";
            return RedirectToAction(nameof(Index));
        }

        var cols = BuildColumnsMeta(et, includeAudit: false, includeFkOptions: false);
        if (!TryBindForm(entity, cols, form, out string? errorMsg, isEdit: true))
        {
            TempData["MensajeErr"] = errorMsg ?? "Datos inválidos al actualizar el registro.";
            return RedirectToAction(nameof(Editar), new { id });
        }

        DateTime now = DateTime.Now;
        SetPropValue(entity, "FechaModificacion", now);
        SetPropValue(entity, "ModificadoPor", uid.Value);

        try
        {
            await _db.SaveChangesAsync();

            string fullTable = $"{et.GetSchema() ?? "dbo"}.{et.GetTableName() ?? typeof(TEntity).Name}";
            await _audit.RegistrarCambioDatosAsync(
                fullTable,
                id,
                "UPDATE",
                null,
                JsonSerializer.Serialize(new { modelo = typeof(TEntity).Name, id }),
                $"Edición desde controlador {ControllerRouteName}",
                uid.Value);

            TempData["MensajeOk"] = $"Registro #{id} actualizado en {typeof(TEntity).Name}.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["MensajeErr"] = $"Error al actualizar #{id}: {ex.InnerException?.Message ?? ex.Message}";
            return RedirectToAction(nameof(Editar), new { id });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Eliminar(long id)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        IEntityType et = GetEntityType();
        var entity = await _db.Set<TEntity>()
            .FirstOrDefaultAsync(e => EF.Property<long>(e, "Id") == id);

        if (entity is null)
        {
            TempData["MensajeErr"] = $"Registro #{id} no encontrado.";
            return RedirectToAction(nameof(Index));
        }

        DateTime now = DateTime.Now;
        SetPropValue(entity, "Activo", false);
        SetPropValue(entity, "FechaBaja", now);
        SetPropValue(entity, "EliminadoPor", uid.Value);
        SetPropValue(entity, "FechaModificacion", now);
        SetPropValue(entity, "ModificadoPor", uid.Value);

        await _db.SaveChangesAsync();

        string fullTable = $"{et.GetSchema() ?? "dbo"}.{et.GetTableName() ?? typeof(TEntity).Name}";
        await _audit.RegistrarCambioDatosAsync(
            fullTable,
            id,
            "SOFT_DELETE",
            "{\"activo\":true}",
            "{\"activo\":false}",
            $"Baja lógica desde controlador {ControllerRouteName}",
            uid.Value);

        TempData["MensajeOk"] = $"Registro #{id} dado de baja lógica en {typeof(TEntity).Name}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Reactivar(long id)
    {
        long? uid = User.GetUsuarioId();
        if (uid is null) return Unauthorized();

        IEntityType et = GetEntityType();
        var entity = await _db.Set<TEntity>()
            .FirstOrDefaultAsync(e => EF.Property<long>(e, "Id") == id);

        if (entity is null)
        {
            TempData["MensajeErr"] = $"Registro #{id} no encontrado.";
            return RedirectToAction(nameof(Index), new { incluirInactivos = true });
        }

        DateTime now = DateTime.Now;
        SetPropValue(entity, "Activo", true);
        SetPropValue(entity, "FechaBaja", null);
        SetPropValue(entity, "EliminadoPor", null);
        SetPropValue(entity, "FechaModificacion", now);
        SetPropValue(entity, "ModificadoPor", uid.Value);

        await _db.SaveChangesAsync();

        string fullTable = $"{et.GetSchema() ?? "dbo"}.{et.GetTableName() ?? typeof(TEntity).Name}";
        await _audit.RegistrarCambioDatosAsync(
            fullTable,
            id,
            "UPDATE",
            "{\"activo\":false}",
            "{\"activo\":true}",
            $"Reactivación desde controlador {ControllerRouteName}",
            uid.Value);

        TempData["MensajeOk"] = $"Registro #{id} reactivado en {typeof(TEntity).Name}.";
        return RedirectToAction(nameof(Index));
    }

    private IEntityType GetEntityType()
        => _db.Model.FindEntityType(typeof(TEntity))
           ?? throw new InvalidOperationException($"La entidad {typeof(TEntity).Name} no está registrada en DermaEcomDbContext.");

    private static List<EntityColumnMetaVm> BuildColumnsMeta(IEntityType et, bool includeAudit, bool includeFkOptions)
    {
        var fkMap = et.GetForeignKeys()
            .SelectMany(fk => fk.Properties.Select(p => new { PropName = p.Name, Target = fk.PrincipalEntityType.ClrType.Name }))
            .GroupBy(x => x.PropName)
            .ToDictionary(g => g.Key, g => g.First().Target);

        var cols = new List<EntityColumnMetaVm>();
        foreach (var prop in et.GetProperties())
        {
            if (prop.IsShadowProperty() || prop.PropertyInfo is null)
                continue;

            if (!includeAudit && AuditFields.Contains(prop.Name))
                continue;

            Type underlying = Nullable.GetUnderlyingType(prop.ClrType) ?? prop.ClrType;
            bool isNullable = Nullable.GetUnderlyingType(prop.ClrType) is not null || prop.IsNullable;
            int? maxLen = prop.GetMaxLength()
                ?? prop.PropertyInfo.GetCustomAttribute<StringLengthAttribute>()?.MaximumLength;

            cols.Add(new EntityColumnMetaVm
            {
                PropertyName = prop.Name,
                ColumnName = prop.GetColumnName(),
                TypeLabel = ResolveTypeLabel(underlying),
                IsRequired = !isNullable && prop.ClrType != typeof(bool),
                MaxLength = maxLen,
                IsSensitive = SensitiveFields.Contains(prop.Name),
                FkTargetModel = includeFkOptions && fkMap.TryGetValue(prop.Name, out var tgt) ? tgt : fkMap.GetValueOrDefault(prop.Name)
            });
        }
        return cols;
    }

    private async Task PopulateFkOptionsAsync(IEntityType et, List<EntityColumnMetaVm> cols)
    {
        var fkByProp = et.GetForeignKeys()
            .SelectMany(fk => fk.Properties.Select(p => new { PropName = p.Name, Principal = fk.PrincipalEntityType }))
            .GroupBy(x => x.PropName)
            .ToDictionary(g => g.Key, g => g.First().Principal);

        var cache = new Dictionary<Type, List<SelectOptionVm>>();
        foreach (var col in cols)
        {
            if (!fkByProp.TryGetValue(col.PropertyName, out var principalType))
                continue;

            Type clr = principalType.ClrType;
            if (!cache.TryGetValue(clr, out var options))
            {
                options = await LoadPrincipalOptionsAsync(clr, principalType);
                cache[clr] = options;
            }
            col.FkOptions = options;
        }
    }

    private async Task<List<SelectOptionVm>> LoadPrincipalOptionsAsync(Type principalClr, IEntityType principalMeta)
    {
        var method = typeof(EntityCrudControllerBase<TEntity>)
            .GetMethod(nameof(QueryPrincipalOptionsGenericAsync), BindingFlags.NonPublic | BindingFlags.Instance)!
            .MakeGenericMethod(principalClr);

        var task = (Task<List<SelectOptionVm>>)method.Invoke(this, [principalMeta])!;
        return await task;
    }

    private async Task<List<SelectOptionVm>> QueryPrincipalOptionsGenericAsync<TPrincipal>(IEntityType principalMeta)
        where TPrincipal : class
    {
        var list = await _db.Set<TPrincipal>()
            .AsNoTracking()
            .Where(e => EF.Property<bool>(e, "Activo"))
            .OrderByDescending(e => EF.Property<long>(e, "Id"))
            .Take(80)
            .ToListAsync();

        var labelProp = principalMeta.GetProperties()
            .FirstOrDefault(p =>
                p.ClrType == typeof(string) &&
                p.PropertyInfo is not null &&
                !SensitiveFields.Contains(p.Name));

        return list.Select(item =>
        {
            long id = ReadLongProp(item, "Id");
            string? lbl = labelProp?.PropertyInfo?.GetValue(item)?.ToString();
            string text = string.IsNullOrWhiteSpace(lbl)
                ? $"#{id}"
                : $"#{id} · {(lbl.Length > 55 ? lbl[..55] + "…" : lbl)}";
            return new SelectOptionVm { Id = id, Texto = text };
        }).ToList();
    }

    private static Expression<Func<TEntity, bool>>? BuildSearchPredicate(IEntityType et, string term)
    {
        var param = Expression.Parameter(typeof(TEntity), "e");
        Expression? body = null;

        if (long.TryParse(term, out long idVal))
        {
            var idProp = Expression.Property(param, "Id");
            body = Expression.Equal(idProp, Expression.Constant(idVal));
        }

        var containsMethod = typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;
        var termConst = Expression.Constant(term);

        foreach (var prop in et.GetProperties())
        {
            if (prop.IsShadowProperty() || prop.ClrType != typeof(string) || SensitiveFields.Contains(prop.Name))
                continue;

            var propExpr = Expression.Property(param, prop.Name);
            var notNull = Expression.NotEqual(propExpr, Expression.Constant(null, typeof(string)));
            var contains = Expression.Call(propExpr, containsMethod, termConst);
            var combined = Expression.AndAlso(notNull, contains);
            body = body is null ? combined : Expression.OrElse(body, combined);
        }

        return body is null ? null : Expression.Lambda<Func<TEntity, bool>>(body, param);
    }

    private static bool TryBindForm(
        TEntity entity,
        List<EntityColumnMetaVm> cols,
        IFormCollection form,
        out string? errorMsg,
        bool isEdit = false)
    {
        errorMsg = null;
        foreach (var col in cols)
        {
            var pi = typeof(TEntity).GetProperty(col.PropertyName);
            if (pi is null || !pi.CanWrite)
                continue;

            if (col.IsSensitive && isEdit && string.IsNullOrWhiteSpace(form[col.PropertyName]))
                continue;

            Type targetType = Nullable.GetUnderlyingType(pi.PropertyType) ?? pi.PropertyType;
            bool isNullable = Nullable.GetUnderlyingType(pi.PropertyType) is not null || pi.PropertyType == typeof(string);

            if (targetType == typeof(bool))
            {
                bool val = form[col.PropertyName].Any(v =>
                    string.Equals(v, "true", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(v, "on", StringComparison.OrdinalIgnoreCase));
                pi.SetValue(entity, val);
                continue;
            }

            string raw = form[col.PropertyName].ToString().Trim();
            if (string.IsNullOrEmpty(raw))
            {
                if (pi.PropertyType == typeof(string) && col.IsRequired)
                {
                    errorMsg = $"El campo '{col.ColumnName}' es obligatorio.";
                    return false;
                }
                if (!isNullable)
                {
                    errorMsg = $"El campo '{col.ColumnName}' es obligatorio.";
                    return false;
                }
                pi.SetValue(entity, null);
                continue;
            }

            try
            {
                object parsed = targetType switch
                {
                    var t when t == typeof(string) => col.MaxLength.HasValue && raw.Length > col.MaxLength.Value ? raw[..col.MaxLength.Value] : raw,
                    var t when t == typeof(long) => long.Parse(raw, CultureInfo.InvariantCulture),
                    var t when t == typeof(int) => int.Parse(raw, CultureInfo.InvariantCulture),
                    var t when t == typeof(decimal) => decimal.Parse(raw, CultureInfo.InvariantCulture),
                    var t when t == typeof(DateOnly) => DateOnly.Parse(raw, CultureInfo.InvariantCulture),
                    var t when t == typeof(DateTime) => DateTime.Parse(raw, CultureInfo.InvariantCulture),
                    var t when t == typeof(Guid) => Guid.Parse(raw),
                    _ => Convert.ChangeType(raw, targetType, CultureInfo.InvariantCulture)
                };
                pi.SetValue(entity, parsed);
            }
            catch
            {
                errorMsg = $"Formato inválido en el campo '{col.ColumnName}' (esperado: {col.TypeLabel}).";
                return false;
            }
        }
        return true;
    }

    private static string ResolveTypeLabel(Type t)
    {
        if (t == typeof(bool)) return "bool";
        if (t == typeof(int) || t == typeof(long)) return "number";
        if (t == typeof(decimal)) return "decimal";
        if (t == typeof(DateOnly)) return "date";
        if (t == typeof(DateTime)) return "datetime";
        if (t == typeof(Guid)) return "uuid";
        return "text";
    }

    private static string? GetDefaultFormValue(EntityColumnMetaVm col)
    {
        return col.TypeLabel switch
        {
            "uuid" => Guid.NewGuid().ToString(),
            "date" => DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            "datetime" => DateTime.Now.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture),
            "bool" => "false",
            _ => null
        };
    }

    private static string FormatDisplayValue(object obj, string propName, bool sensitive)
    {
        if (sensitive)
            return "•••••••• [PROTEGIDO]";

        object? val = obj.GetType().GetProperty(propName)?.GetValue(obj);
        return val switch
        {
            null => "—",
            bool b => b ? "Sí" : "No",
            DateOnly d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            DateTime dt => dt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
            decimal dec => dec.ToString("N2", CultureInfo.InvariantCulture),
            string s => s.Length > 75 ? s[..75] + "…" : s,
            _ => val.ToString() ?? "—"
        };
    }

    private static string? FormatRawInputValue(object obj, string propName, bool sensitive)
    {
        if (sensitive)
            return "";

        object? val = obj.GetType().GetProperty(propName)?.GetValue(obj);
        return val switch
        {
            null => "",
            bool b => b ? "true" : "false",
            DateOnly d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            DateTime dt => dt.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture),
            decimal dec => dec.ToString(CultureInfo.InvariantCulture),
            _ => val.ToString() ?? ""
        };
    }

    private static long ReadLongProp(object obj, string name)
    {
        object? v = obj.GetType().GetProperty(name)?.GetValue(obj);
        return v is long l ? l : Convert.ToInt64(v ?? 0L);
    }

    private static bool ReadBoolProp(object obj, string name)
    {
        object? v = obj.GetType().GetProperty(name)?.GetValue(obj);
        return v is bool b && b;
    }

    private static void SetPropValue(object obj, string name, object? value)
    {
        var pi = obj.GetType().GetProperty(name);
        if (pi is not null && pi.CanWrite)
            pi.SetValue(obj, value);
    }
}
