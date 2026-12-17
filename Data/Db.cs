using Microsoft.EntityFrameworkCore;
using PetMatch.Models;
namespace PetMatch.Data;

public class Db(DbContextOptions<Db> o) : DbContext(o)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Animal> Animais => Set<Animal>();
    public DbSet<Administrador> Administradores => Set<Administrador>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Usuario>().ToTable("Usuario");
        b.Entity<Animal>().ToTable("Animal");
        b.Entity<Administrador>().ToTable("Administrador")
            .HasOne<Usuario>().WithOne().HasForeignKey<Administrador>(a => a.ID);
    }
}
