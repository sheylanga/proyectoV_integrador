using System.Diagnostics;
using Microsoft.Data.SqlClient;
using Npgsql;

namespace DermaEcom.Mvc.Services;

public enum DbEngine
{
    SqlServer,
    PostgreSql
}

public sealed record DbPingStatus(
    DbEngine Engine,
    string Nombre,
    bool Ok,
    long LatencyMs,
    int TableCount,
    bool LowercaseIdentifiers,
    string? Error);

/// <summary>
/// Administra en caliente (Hot-Swap) el motor activo entre SQL Server y PostgreSQL
/// para Entity Framework Core y verificaciones de conectividad.
/// </summary>
public sealed class DatabaseHotSwapService
{
    private readonly IConfiguration _config;
    private readonly object _lock = new();
    private DbEngine _activeEngine;
    private bool _pgLowercaseIdentifiers = true;

    public DatabaseHotSwapService(IConfiguration config)
    {
        _config = config;
        string initial = config["DatabaseSettings:ActiveEngine"] ?? "SqlServer";
        _activeEngine = initial.Equals("PostgreSql", StringComparison.OrdinalIgnoreCase)
            ? DbEngine.PostgreSql
            : DbEngine.SqlServer;
    }

    public DbEngine ActiveEngine
    {
        get { lock (_lock) return _activeEngine; }
    }

    public bool IsPostgreSql => ActiveEngine == DbEngine.PostgreSql;

    public string ActiveEngineDisplay => IsPostgreSql ? "PostgreSQL" : "SQL Server";

    public string ActiveEngineCode => IsPostgreSql ? "PostgreSql" : "SqlServer";

    public bool PgLowercaseIdentifiers
    {
        get { lock (_lock) return _pgLowercaseIdentifiers; }
    }

    public string GetConnectionString(DbEngine engine)
    {
        if (engine == DbEngine.SqlServer)
        {
            return _config["DatabaseSettings:SqlServerConnection"]
                ?? _config.GetConnectionString("DermaEcomConnection")
                ?? throw new InvalidOperationException("Falta SqlServerConnection o DermaEcomConnection en appsettings.json.");
        }

        return _config["DatabaseSettings:PostgreSqlConnection"]
            ?? _config.GetConnectionString("PostgreSqlConnection")
            ?? throw new InvalidOperationException("Falta PostgreSqlConnection en appsettings.json.");
    }

    public string GetMaskedConnectionSummary(DbEngine engine)
    {
        string raw = GetConnectionString(engine);
        try
        {
            if (engine == DbEngine.SqlServer)
            {
                var b = new SqlConnectionStringBuilder(raw);
                return $"{b.DataSource} / DB: {b.InitialCatalog}";
            }

            var pg = new NpgsqlConnectionStringBuilder(raw);
            return $"{pg.Host}:{pg.Port} / DB: {pg.Database} (Usuario: {pg.Username})";
        }
        catch
        {
            return engine == DbEngine.SqlServer ? "SQL Server configurado" : "PostgreSQL configurado";
        }
    }

    public async Task<DbPingStatus> PingEngineAsync(DbEngine engine, CancellationToken ct = default)
    {
        string nombre = engine == DbEngine.SqlServer ? "SQL Server" : "PostgreSQL";
        var sw = Stopwatch.StartNew();
        try
        {
            string connStr = GetConnectionString(engine);
            if (engine == DbEngine.SqlServer)
            {
                await using var conn = new SqlConnection(connStr);
                await conn.OpenAsync(ct);
                await using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0 AND name <> 'sysdiagrams';";
                int tables = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct) ?? 0);
                sw.Stop();
                return new DbPingStatus(engine, nombre, true, sw.ElapsedMilliseconds, tables, false, null);
            }
            else
            {
                await using var conn = new NpgsqlConnection(connStr);
                await conn.OpenAsync(ct);

                await using var cmdTables = conn.CreateCommand();
                cmdTables.CommandText =
                    "SELECT COUNT(*) FROM information_schema.tables " +
                    "WHERE table_type = 'BASE TABLE' AND table_schema NOT IN ('pg_catalog','information_schema');";
                int tables = Convert.ToInt32(await cmdTables.ExecuteScalarAsync(ct) ?? 0);

                // Auto-detecta si PostgreSQL usa identificadores en minúsculas (id) o exactos con comillas ("ID")
                bool lowercase = true;
                await using var cmdCol = conn.CreateCommand();
                cmdCol.CommandText =
                    "SELECT column_name FROM information_schema.columns " +
                    "WHERE table_schema = 'seguridad' AND table_name = 'usuarios' AND column_name IN ('ID','id') LIMIT 1;";
                object? colObj = await cmdCol.ExecuteScalarAsync(ct);
                if (colObj is string colName && colName == "ID")
                    lowercase = false;

                sw.Stop();
                return new DbPingStatus(engine, nombre, true, sw.ElapsedMilliseconds, tables, lowercase, null);
            }
        }
        catch (Exception ex)
        {
            sw.Stop();
            return new DbPingStatus(engine, nombre, false, sw.ElapsedMilliseconds, 0, true, ex.Message);
        }
    }

    public async Task<(bool Ok, DbPingStatus Ping, string Message)> TrySwapAsync(DbEngine target, CancellationToken ct = default)
    {
        var ping = await PingEngineAsync(target, ct);
        if (!ping.Ok)
        {
            return (false, ping, $"No fue posible cambiar a {ping.Nombre}: {ping.Error}");
        }

        lock (_lock)
        {
            _activeEngine = target;
            if (target == DbEngine.PostgreSql)
                _pgLowercaseIdentifiers = ping.LowercaseIdentifiers;
        }

        return (true, ping, $"Motor activo cambiado en caliente a {ping.Nombre} ({ping.TableCount} tablas, {ping.LatencyMs} ms).");
    }

    /// <summary>
    /// Permite asignar el motor directamente (principalmente para pruebas de conmutación de modelo).
    /// </summary>
    public void ForceEngineForTest(DbEngine target, bool pgLowercaseIdentifiers = true)
    {
        lock (_lock)
        {
            _activeEngine = target;
            _pgLowercaseIdentifiers = pgLowercaseIdentifiers;
        }
    }
}
