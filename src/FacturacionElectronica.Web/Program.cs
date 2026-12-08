using BlazorBootstrap;
using FacturacionElectronica.Application.Abstractions;
using FacturacionElectronica.Application.Security;
using FacturacionElectronica.Infrastructure.Persistence;
using FacturacionElectronica.Infrastructure.Security;
using FacturacionElectronica.Web.Components;
using FacturacionElectronica.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Falta ConnectionStrings:DefaultConnection. Configurala mediante User Secrets o una variable de entorno.");
}

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<ICurrentTenant, BlazorCurrentTenant>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<UsuarioSistema, RolSistema>(options =>
{
    options.Password.RequiredLength = 14;
    options.Password.RequiredUniqueChars = 5;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<IUserClaimsPrincipalFactory<UsuarioSistema>, UsuarioClaimsPrincipalFactory>();
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromMinutes(5);
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "__Host-Facturacion.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.Path = "/";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
    options.SlidingExpiration = false;
    options.LoginPath = "/cuenta/iniciar-sesion";
    options.AccessDeniedPath = "/acceso-denegado";
});

builder.Services.AddBlazorBootstrap();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(PoliticasSistema.AdministracionSistema, policy =>
        policy.RequireAuthenticatedUser()
            .RequireRole(RolesSistema.SuperAdministrador));

    options.AddPolicy(PoliticasSistema.AdministracionEmpresa, policy =>
        policy.RequireAuthenticatedUser()
            .RequireRole(RolesSistema.SuperAdministrador, RolesSistema.AdministradorEmpresa));

    options.AddPolicy(PoliticasSistema.EmitirFacturas, policy =>
        policy.RequireAuthenticatedUser()
            .RequireRole(RolesSistema.SuperAdministrador, RolesSistema.AdministradorEmpresa, RolesSistema.Facturador));

    options.AddPolicy(PoliticasSistema.ConsultarReportes, policy =>
        policy.RequireAuthenticatedUser()
            .RequireRole(RolesSistema.SuperAdministrador, RolesSistema.AdministradorEmpresa, RolesSistema.Contador, RolesSistema.Auditor));
});

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";

    await next();
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
    .AllowAnonymous();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
