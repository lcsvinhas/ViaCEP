using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ViaCEP.API.Models;

namespace ViaCEP.API.Context;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Endereco> Enderecos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Endereco>().HasKey(e => e.EnderecoId);
        modelBuilder.Entity<Endereco>().Property(e => e.Cep).HasMaxLength(9).IsRequired();
        modelBuilder.Entity<Endereco>().Property(e => e.Logradouro).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<Endereco>().Property(e => e.Complemento).HasMaxLength(100);
        modelBuilder.Entity<Endereco>().Property(e => e.Unidade).HasMaxLength(100);
        modelBuilder.Entity<Endereco>().Property(e => e.Bairro).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Endereco>().Property(e => e.Localidade).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Endereco>().Property(e => e.Uf).HasMaxLength(2).IsRequired();
        modelBuilder.Entity<Endereco>().Property(e => e.Estado).HasMaxLength(30).IsRequired();
        modelBuilder.Entity<Endereco>().Property(e => e.Regiao).HasMaxLength(20).IsRequired();
        modelBuilder.Entity<Endereco>().Property(e => e.Ibge).HasMaxLength(20);
        modelBuilder.Entity<Endereco>().Property(e => e.Gia).HasMaxLength(20);
        modelBuilder.Entity<Endereco>().Property(e => e.Ddd).IsRequired();
        modelBuilder.Entity<Endereco>().Property(e => e.Siafi).HasMaxLength(20);
    }
}
