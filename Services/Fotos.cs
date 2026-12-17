using System.ComponentModel.DataAnnotations;
namespace PetMatch.Services;

// Aceita somente JPEG de até 5 MB, conferindo o conteúdo e não apenas o nome
public class FotoJpgAttribute : ValidationAttribute
{
    public FotoJpgAttribute() : base("Envie uma imagem JPG de até 5 MB.") { }
    public override bool IsValid(object? value)
    {
        if (value is not IFormFile f) return true; // foto é opcional
        if (f.Length is < 3 or > 5 * 1024 * 1024) return false;
        using var s = f.OpenReadStream();
        return s.ReadByte() == 0xFF && s.ReadByte() == 0xD8 && s.ReadByte() == 0xFF;
    }
}
public static class Fotos
{
    // Grava em wwwroot/img/{pasta}/{id}.jpg, substituindo a foto anterior
    public static async Task Salvar(IWebHostEnvironment env, string pasta, int id, IFormFile? foto)
    {
        if (foto is null) return;
        var dir = Path.Combine(env.WebRootPath, "img", pasta);
        Directory.CreateDirectory(dir);
        await using var destino = File.Create(Path.Combine(dir, $"{id}.jpg"));
        await foto.CopyToAsync(destino);
    }
}
