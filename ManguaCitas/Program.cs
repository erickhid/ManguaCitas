using ManguaCitas.Data.AdminUsuarios;
using ManguaCitas.Data.ManguaSQL;
using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using System;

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

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddDbContext<TrabajoSocialContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TrabajoSocial")));

builder.Services.AddDbContext<AdminUsuarios>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AdminUsuarios")));

builder.Services.AddDbContext<ManguaSQLContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ManguaSQL_Con")));

builder.Services.AddScoped<CitasService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".ManguaCitasAuth.Session";
        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/Cuenta/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        options.Cookie.IsEssential = true; // Make the cookie essential for the app to function
    });

builder.Services.AddAuthorization();

builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});



var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    
    app.UseHsts();
}

app.UsePathBase("/ManguaCitas");

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
