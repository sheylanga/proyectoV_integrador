using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

// Permite operar DateTime.Now (Local) con columnas TIMESTAMP / TIMESTAMPTZ en PostgreSQL durante Hot-Swap
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddSingleton<DatabaseHotSwapService>();

builder.Services.AddDbContext<DermaEcomDbContext>((sp, options) =>
{
    var hotSwap = sp.GetRequiredService<DatabaseHotSwapService>();
    options.ReplaceService<IModelCacheKeyFactory, ProviderModelCacheKeyFactory>();

    if (hotSwap.IsPostgreSql)
        options.UseNpgsql(hotSwap.GetConnectionString(DbEngine.PostgreSql));
    else
        options.UseSqlServer(hotSwap.GetConnectionString(DbEngine.SqlServer));
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

builder.Services.AddSingleton<CryptoService>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<AuthService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Catalogo}/{action=Index}/{id?}");

app.Run();
