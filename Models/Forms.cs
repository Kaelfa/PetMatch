using System.ComponentModel.DataAnnotations;
using PetMatch.Services;
namespace PetMatch.Models;

public class LoginForm
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Senha { get; set; } = "";
}
public class CadastroForm
{
    [Required, StringLength(255)] public string Nome { get; set; } = "";
    [Required, EmailAddress, StringLength(255)] public string Email { get; set; } = "";
    [Required, StringLength(255)] public string Telefone { get; set; } = "";
    [Required, MinLength(8), DataType(DataType.Password)] public string Senha { get; set; } = "";
    [Compare(nameof(Senha)), DataType(DataType.Password), Display(Name = "Confirmar senha")] public string Confirmar { get; set; } = "";
    public bool ReceberNoticias { get; set; }
    [Range(typeof(bool), "true", "true", ErrorMessage = "Aceite a política de privacidade.")] public bool Aceito { get; set; }
}
public class UsuarioForm
{
    [FotoJpg] public IFormFile? Foto { get; set; }
    public int ID { get; set; }
    [Required, StringLength(255)] public string Nome { get; set; } = "";
    [Required, EmailAddress, StringLength(255)] public string Email { get; set; } = "";
    [Required, StringLength(255)] public string Telefone { get; set; } = "";
    [MinLength(8), DataType(DataType.Password)] public string? Senha { get; set; }
    [Compare(nameof(Senha)), DataType(DataType.Password), Display(Name = "Confirmar senha")] public string? Confirmar { get; set; }
    public bool Ativo { get; set; }
    public bool Administrador { get; set; }
}
public class AnimalForm
{
    [FotoJpg] public IFormFile? Foto { get; set; }
    public int ID { get; set; }
    [Required, StringLength(255)] public string Nome { get; set; } = "";
    [Required, StringLength(255), Display(Name = "Região")] public string Regiao { get; set; } = "";
    [Required, RegularExpression("Gato|Cachorro")] public string Tipo { get; set; } = "Gato";
    [Range(0, 40)] public int Idade { get; set; }
    public bool Disponivel { get; set; } = true;
}
public record Lista<T>(List<T> Itens, int Pagina, int Total, string? Q, string? Filtro);
