using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetMatch.Data;
using PetMatch.Models;
namespace PetMatch.Controllers;

public class ContaController(Db db, PasswordHasher<Usuario> hasher) : Controller
{
    [HttpGet] public IActionResult Login() => View(new LoginForm());
    [HttpGet] public IActionResult Cadastro() => View(new CadastroForm());

    [HttpPost]
    public async Task<IActionResult> Login(LoginForm f, string? returnUrl)
    {
        if (!ModelState.IsValid) return View(f);
        var u = await db.Usuarios.FirstOrDefaultAsync(x => x.Email == f.Email);
        if (u?.Senha is null || u.Ativo != true ||
            hasher.VerifyHashedPassword(u, u.Senha, f.Senha) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Email ou senha inválidos.");
            return View(f);
        }
        await Entrar(u);
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Animais");
    }

    [HttpPost]
    public async Task<IActionResult> Cadastro(CadastroForm f)
    {
        if (await db.Usuarios.AnyAsync(x => x.Email == f.Email))
            ModelState.AddModelError(nameof(f.Email), "Este email já está cadastrado.");
        if (!ModelState.IsValid) return View(f);
        var u = new Usuario
        {
            ID = (await db.Usuarios.MaxAsync(x => (int?)x.ID) ?? 0) + 1,
            Nome = f.Nome, Email = f.Email, Telefone = f.Telefone,
            Ativo = true
        };
        u.Senha = hasher.HashPassword(u, f.Senha);
        db.Add(u);
        await db.SaveChangesAsync();
        await Entrar(u);
        return RedirectToAction("Index", "Animais");
    }

    [HttpPost]
    public async Task<IActionResult> Sair()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    Task Entrar(Usuario u) => HttpContext.SignInAsync(new ClaimsPrincipal(new ClaimsIdentity(
        [new(ClaimTypes.NameIdentifier, u.ID.ToString()), new(ClaimTypes.Name, u.Nome), new(ClaimTypes.Role, u.Tipo)],
        CookieAuthenticationDefaults.AuthenticationScheme)));
}
