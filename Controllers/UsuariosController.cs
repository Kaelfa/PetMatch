using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetMatch.Data;
using PetMatch.Models;
using PetMatch.Services;
namespace PetMatch.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuariosController(Db db, PasswordHasher<Usuario> hasher, IWebHostEnvironment env) : Controller
{
    public async Task<IActionResult> Index(string? q, string? filtro, int pagina = 1)
    {
        var query = db.Usuarios.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(u => u.Nome.Contains(q) || u.Email.Contains(q));
        if (!string.IsNullOrEmpty(filtro)) query = query.Where(u => u.Tipo == filtro);
        var total = Math.Max(1, (int)Math.Ceiling(await query.CountAsync() / 6.0));
        pagina = Math.Clamp(pagina, 1, total);
        var itens = await query.OrderBy(u => u.ID).Skip((pagina - 1) * 6).Take(6).ToListAsync();
        return View(new Lista<Usuario>(itens, pagina, total, q, filtro));
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id) =>
        await db.Usuarios.FindAsync(id) is { } u
            ? View(new UsuarioForm { ID = u.ID, Nome = u.Nome, Email = u.Email, Telefone = u.Telefone, Ativo = u.Ativo == true, Administrador = u.Tipo == "Administrador" })
            : NotFound();

    [HttpPost]
    public async Task<IActionResult> Editar(int id, UsuarioForm f)
    {
        if (await db.Usuarios.FindAsync(id) is not { } u) return NotFound();
        if (await db.Usuarios.AnyAsync(x => x.Email == f.Email && x.ID != id))
            ModelState.AddModelError(nameof(f.Email), "Este email já está cadastrado.");
        if (id.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier) && (!f.Ativo || !f.Administrador))
            ModelState.AddModelError("", "Você não pode remover o seu próprio acesso.");
        if (!ModelState.IsValid) return View(f);

        (u.Nome, u.Email, u.Telefone, u.Ativo) = (f.Nome, f.Email, f.Telefone, f.Ativo);
        u.Tipo = f.Administrador ? "Administrador" : "Usuario";
        if (!string.IsNullOrEmpty(f.Senha)) u.Senha = hasher.HashPassword(u, f.Senha);
        var admin = await db.Administradores.FindAsync(id);
        if (f.Administrador && admin is null) db.Add(new Administrador { ID = id });
        if (!f.Administrador && admin is not null) db.Remove(admin);
        await db.SaveChangesAsync();
        await Fotos.Salvar(env, "usuarios", id, f.Foto);
        return RedirectToAction(nameof(Index));
    }
}
