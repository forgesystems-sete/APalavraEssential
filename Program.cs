using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using APalavraEssential.Data;
using APalavraEssential.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var connStr = builder.Configuration.GetConnectionString("Default")
              ?? "Data Source=apalavra.db";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connStr));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.LogoutPath = "/Admin/Logout";
        options.AccessDeniedPath = "/Login";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(4);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();

app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"] = "nosniff";
    headers["Referrer-Policy"] = "no-referrer";
    headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    headers["X-Frame-Options"] = "SAMEORIGIN";
    await next();
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    // Cria o admin padrão
    if (!await db.Usuarios.AnyAsync(u => u.Email == "admin@apalavra.com"))
    {
        db.Usuarios.Add(new Usuario
        {
            Nome = "Admin",
            Email = "admin@apalavra.com",
            SenhaHash = BCrypt.Net.BCrypt.HashPassword("Admin@123!"),
            Role = "Admin"
        });
    }

    // Categorias padrão
    if (!db.Categorias.Any())
    {
        db.Categorias.AddRange(
            new Categoria { Nome = "Conhecimento" },
            new Categoria { Nome = "Sabedoria" }
        );
    }

    await db.SaveChangesAsync();
}

app.Run();
