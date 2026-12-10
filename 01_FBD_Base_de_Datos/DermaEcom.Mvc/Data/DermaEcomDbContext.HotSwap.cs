using DermaEcom.Mvc.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DermaEcom.Mvc.Data;

public partial class DermaEcomDbContext
{
    private readonly bool _useLowercasePgIdentifiers = true;

    [ActivatorUtilitiesConstructor]
    public DermaEcomDbContext(DbContextOptions<DermaEcomDbContext> options, DatabaseHotSwapService? hotSwap)
        : base(options)
    {
        if (hotSwap is not null)
            _useLowercasePgIdentifiers = hotSwap.PgLowercaseIdentifiers;
    }

    internal bool IsNpgsqlProvider => Database.IsNpgsql();
    internal bool UseLowercasePgIdentifiers => _useLowercasePgIdentifiers;

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        if (!Database.IsNpgsql())
            return;

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var prop in entityType.GetProperties())
            {
                if (_useLowercasePgIdentifiers)
                {
                    string colName = prop.GetColumnName();
                    if (!string.IsNullOrEmpty(colName))
                        prop.SetColumnName(colName.ToLowerInvariant());
                }

                string? colType = prop.GetColumnType();
                if (colType is not null && colType.StartsWith("datetime2", StringComparison.OrdinalIgnoreCase))
                {
                    // Permite que Npgsql resuelva TIMESTAMP o TIMESTAMPTZ sin forzar sintaxis de SQL Server
                    prop.SetColumnType(null);
                }

                string? defaultSql = prop.GetDefaultValueSql();
                if (string.IsNullOrWhiteSpace(defaultSql))
                    continue;

                if (defaultSql.Equals("SYSDATETIME()", StringComparison.OrdinalIgnoreCase))
                {
                    prop.SetDefaultValueSql("CURRENT_TIMESTAMP");
                }
                else if (defaultSql.Equals("NEWID()", StringComparison.OrdinalIgnoreCase))
                {
                    prop.SetDefaultValueSql("gen_random_uuid()");
                }
                else if ((prop.ClrType == typeof(bool) || prop.ClrType == typeof(bool?)) &&
                         (defaultSql == "0" || defaultSql == "1"))
                {
                    prop.SetDefaultValueSql(defaultSql == "1" ? "TRUE" : "FALSE");
                }
            }
        }
    }
}
