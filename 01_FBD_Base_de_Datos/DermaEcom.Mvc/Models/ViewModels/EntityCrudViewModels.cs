namespace DermaEcom.Mvc.Models.ViewModels;

public sealed class EntityModelCatalogItemVm
{
    public string Schema { get; set; } = "";
    public string TableName { get; set; } = "";
    public string ModelName { get; set; } = "";
    public string ControllerName { get; set; } = "";
    public int TotalActivos { get; set; }
}

public sealed class EntidadesDirectorioVm
{
    public string? Filtro { get; set; }
    public int TotalModelos { get; set; }
    public List<EntityModelCatalogItemVm> Modelos { get; set; } = new();
}

public sealed class EntityColumnMetaVm
{
    public string PropertyName { get; set; } = "";
    public string ColumnName { get; set; } = "";
    public string TypeLabel { get; set; } = "";
    public bool IsRequired { get; set; }
    public int? MaxLength { get; set; }
    public bool IsSensitive { get; set; }
    public string? FkTargetModel { get; set; }
    public List<SelectOptionVm> FkOptions { get; set; } = new();
}

public sealed class EntityRowVm
{
    public long Id { get; set; }
    public bool Activo { get; set; }
    public Dictionary<string, string> Values { get; set; } = new();
}

public sealed class EntityListVm
{
    public string Schema { get; set; } = "";
    public string TableName { get; set; } = "";
    public string ModelName { get; set; } = "";
    public string ControllerName { get; set; } = "";
    public string? Busqueda { get; set; }
    public bool IncluirInactivos { get; set; }
    public List<EntityColumnMetaVm> Columns { get; set; } = new();
    public List<EntityRowVm> Rows { get; set; } = new();
    public PaginacionVm Paginacion { get; set; } = new();
}

public sealed class EntityFieldValueVm
{
    public EntityColumnMetaVm Meta { get; set; } = new();
    public string? RawValue { get; set; }
    public string DisplayValue { get; set; } = "";
}

public sealed class EntityDetalleVm
{
    public long Id { get; set; }
    public bool Activo { get; set; }
    public string Schema { get; set; } = "";
    public string TableName { get; set; } = "";
    public string ModelName { get; set; } = "";
    public string ControllerName { get; set; } = "";
    public List<EntityFieldValueVm> Fields { get; set; } = new();
}

public sealed class EntityFormVm
{
    public bool EsEdicion { get; set; }
    public long? Id { get; set; }
    public string Schema { get; set; } = "";
    public string TableName { get; set; } = "";
    public string ModelName { get; set; } = "";
    public string ControllerName { get; set; } = "";
    public List<EntityFieldValueVm> Fields { get; set; } = new();
}
