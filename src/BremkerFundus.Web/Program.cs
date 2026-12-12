using BremkerFundus.Web.Components;
using BremkerFundus.Web.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Net;
using System.Security.Claims;

// Deutsch Zahlen- und Datumsformate
var german = new CultureInfo("de-DE");
CultureInfo.DefaultThreadCurrentCulture = german;
CultureInfo.DefaultThreadCurrentUICulture = german;

// Kommandozeilen-Modus für Sicherungen: dotnet Fundus.Web.dll backup <Quelle> <Ziel>
//if (args is ["backup", var source, var destination])
//{
//    DatabaseBackup.Create(source, destination);
//    return;
//}

var builder = WebApplication.CreateBuilder(args);

// Datenbank
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
var sqlite = new SqliteConnectionStringBuilder(connectionString);
if (!Path.IsPathRooted(sqlite.DataSource) && sqlite.DataSource != ":memory:")
{
    sqlite.DataSource = Path.Combine(builder.Environment.ContentRootPath, sqlite.DataSource);
    Directory.CreateDirectory(Path.GetDirectoryName(sqlite.DataSource)!);
    connectionString = sqlite.ToString();
}

// Registriert sowohl die Factory (für Blazor-Komponenten) als auch den DbContext (für Identity).
builder.Services.AddDbContextFactory<ApplicationDbContext>(options => options.UseSqlite(connectionString), ServiceLifetime.Scoped);
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Identity mit Rollen
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = false;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
        options.Password.RequiredLength = 8;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login";
    options.AccessDeniedPath = "/AccessDenied";
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;

    // Bei jedem Request prüfen, ob das Konto noch aktiv ist und der Security-Stamp passt.
    // So greifen Deaktivierung, Passwortreset und Rollenänderungen sofort.
    options.Events.OnValidatePrincipal = async context =>
    {
        var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.GetUserAsync(context.Principal!);
        var cookieStamp = context.Principal!.FindFirstValue(userManager.Options.ClaimsIdentity.SecurityStampClaimType);
        if (user is null || !user.IsActive || cookieStamp != user.SecurityStamp)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return;
        }
        context.HttpContext.Items[typeof(ApplicationUser)] = user;
    };
});

builder.Services.AddAuthorization();
builder.Services.AddRazorComponents();
builder.Services.AddHttpContextAccessor();

// Eigene Dienste

//// Reverse Proxy (Caddy): weitergeleitete Header nur vom bekannten Proxy akzeptieren
//if (IPAddress.TryParse(builder.Configuration["Fundus:Proxy"], out var proxy))
//{
//    builder.Services.Configure<ForwardedHeadersOptions>(options =>
//    {
//        options.ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedFor;
//        options.KnownProxies.Add(proxy);
//    });
//}

var app = builder.Build();

await DatabaseInitializer.InitializeBremkerFundusDatabaseAsync(app.Services, app.Configuration, app.Logger);

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}


app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>();

app.Run();
