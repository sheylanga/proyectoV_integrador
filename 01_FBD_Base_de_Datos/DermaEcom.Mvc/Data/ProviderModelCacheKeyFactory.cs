using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace DermaEcom.Mvc.Data;

/// <summary>
/// Separa la caché del modelo EF Core por motor (SQL Server vs PostgreSQL)
/// y estrategia de mayúsculas/minúsculas para permitir Hot-Swap en tiempo de ejecución.
/// </summary>
public sealed class ProviderModelCacheKeyFactory : IModelCacheKeyFactory
{
    public object Create(DbContext context, bool designTime)
    {
        if (context is DermaEcomDbContext db)
            return (context.GetType(), db.IsNpgsqlProvider, db.IsNpgsqlProvider && db.UseLowercasePgIdentifiers, designTime);

        return (context.GetType(), designTime);
    }
}
