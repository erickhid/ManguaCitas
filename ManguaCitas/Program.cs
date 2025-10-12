using ManguaCitas.Data.AdminUsuarios;
using ManguaCitas.Data.ManguaSQL;
using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using System;
using ManguaCitas.Services.Seguridad;

var builder = WebApplication.CreateBuilder(args);

// Cargar configuraciones según el entorno (Development, Production, etc.)
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddMemoryCache();

// Servicio del menú (DI)
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<ISeguridadService, SeguridadService>();
builder.Services.AddScoped<ICitasFuturasService, CitasFuturasService>();

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddDbContext<TrabajoSocialContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TrabajoSocial")));

builder.Services.AddDbContext<AdminUsuarios>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AdminUsuarios")));

builder.Services.AddDbContext<ManguaSQLContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ManguaSQL_Con")));

builder.Services.AddScoped<CitasService>();

bool IsAjaxOrApi(HttpRequest req) =>
    req.Path.StartsWithSegments("/api") ||
    (req.Headers.TryGetValue("X-Requested-With", out var xreq) && xreq == "XMLHttpRequest") ||
    (req.Headers.TryGetValue("Accept", out var acc) && acc.Any(a => a.Contains("application/json")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".ManguaCitasAuth.Session";
        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/Cuenta/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        options.Cookie.IsEssential = true; // Make the cookie essential for the app to function
        options.SlidingExpiration = true;                // renueva con actividad
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        // Opcional: validación/revalidación de sesión:
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = context =>
            {
                // Aquí podrías comprobar un "permVersion" en DB vs claim y forzar SignOut
                // if (desincronizado) await context.HttpContext.SignOutAsync();
                return Task.CompletedTask;
            },
            OnRedirectToLogin = ctx =>
            {
                if (IsAjaxOrApi(ctx.Request))
                {
                    ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                }
                ctx.Response.Redirect(ctx.RedirectUri);
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = ctx =>
            {
                if (IsAjaxOrApi(ctx.Request))
                {
                    ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                }
                ctx.Response.Redirect(ctx.RedirectUri);
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});

builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromMinutes(30);
    o.Cookie.IsEssential = true;
    o.Cookie.HttpOnly = true;
});




var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    
    app.UseHsts();
}

app.UsePathBase("/ManguaCitas");

app.UseSession();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
