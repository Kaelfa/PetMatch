using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetMatch.Data;
using PetMatch.Models;
using DotNetEnv;

Env.Load();
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddDbContext<Db>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("PetMatch")));
builder.Services.AddSingleton<PasswordHasher<Usuario>>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.LoginPath = o.AccessDeniedPath = "/Conta/Login";
    // Revalida a cada requisição: desativar ou rebaixar um usuário tem efeito imediato
    o.Events.OnValidatePrincipal = async c =>
    {
        var db = c.HttpContext.RequestServices.GetRequiredService<Db>();
        var id = int.Parse(c.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var u = await db.Usuarios.FindAsync(id);
        if (u?.Ativo != true || !c.Principal!.IsInRole(u.Tipo))
        {
            c.RejectPrincipal();
            await c.HttpContext.SignOutAsync();
        }
    };
});
var app = builder.Build();

// Define a senha inicial dos administradores que ainda não têm senha
var senha = app.Configuration["Admin:SenhaInicial"];
if (!string.IsNullOrEmpty(senha))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<Db>();
    var hasher = scope.ServiceProvider.GetRequiredService<PasswordHasher<Usuario>>();
    foreach (var u in db.Usuarios.Where(u => u.Tipo == "Administrador" && u.Senha == null))
        u.Senha = hasher.HashPassword(u, senha);
    db.SaveChanges();
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
