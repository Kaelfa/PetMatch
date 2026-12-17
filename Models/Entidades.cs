using System.ComponentModel.DataAnnotations.Schema;
namespace PetMatch.Models;

public class Usuario
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)] public int ID { get; set; }
    public string Nome { get; set; } = "";
    public string Telefone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Tipo { get; set; } = "Usuario";
    public bool? Ativo { get; set; }
    public string? Senha { get; set; }
}
public class Animal
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)] public int ID { get; set; }
    public string Nome { get; set; } = "";
    public string Regiao { get; set; } = "";
    public string Tipo { get; set; } = "";
    public int Idade { get; set; }
    public bool? Disponivel { get; set; }
}
public class Administrador
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)] public int ID { get; set; }
}
