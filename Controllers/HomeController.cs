using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetMatch.Data;
namespace PetMatch.Controllers;

public class HomeController(Db db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Animais.Where(a => a.Disponivel == true).OrderBy(a => a.ID).ToListAsync());
}
