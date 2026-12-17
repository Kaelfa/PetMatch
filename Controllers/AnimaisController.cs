using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetMatch.Data;
using PetMatch.Models;
using PetMatch.Services;
namespace PetMatch.Controllers;

[Authorize]
public class AnimaisController(Db db, IWebHostEnvironment env) : Controller
{
    public async Task<IActionResult> Index(string? q, string? filtro, int pagina = 1)
    {
        var query = db.Animais.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(a => a.Nome.Contains(q) || a.Regiao.Contains(q));
        if (!string.IsNullOrEmpty(filtro)) query = query.Where(a => a.Tipo == filtro);
        var total = Math.Max(1, (int)Math.Ceiling(await query.CountAsync() / 6.0));
        pagina = Math.Clamp(pagina, 1, total);
        var itens = await query.OrderBy(a => a.ID).Skip((pagina - 1) * 6).Take(6).ToListAsync();
        return View(new Lista<Animal>(itens, pagina, total, q, filtro));
    }

    [HttpGet] public IActionResult Cadastrar() => View("Form", new AnimalForm());

    [HttpPost]
    public async Task<IActionResult> Cadastrar(AnimalForm f)
    {
        if (!ModelState.IsValid) return View("Form", f);
        var a = new Animal { ID = (await db.Animais.MaxAsync(x => (int?)x.ID) ?? 0) + 1 };
        db.Add(a);
        return await Salvar(a, f);
    }

    [HttpGet, Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Editar(int id) =>
        await db.Animais.FindAsync(id) is { } a
            ? View("Form", new AnimalForm { ID = a.ID, Nome = a.Nome, Regiao = a.Regiao, Tipo = a.Tipo, Idade = a.Idade, Disponivel = a.Disponivel == true })
            : NotFound();

    [HttpPost, Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Editar(int id, AnimalForm f)
    {
        if (await db.Animais.FindAsync(id) is not { } a) return NotFound();
        return ModelState.IsValid ? await Salvar(a, f) : View("Form", f);
    }

    async Task<IActionResult> Salvar(Animal a, AnimalForm f)
    {
        (a.Nome, a.Regiao, a.Tipo, a.Idade, a.Disponivel) = (f.Nome, f.Regiao, f.Tipo, f.Idade, f.Disponivel);
        await db.SaveChangesAsync();
        await Fotos.Salvar(env, "animais", a.ID, f.Foto);
        return RedirectToAction(nameof(Index));
    }
}
