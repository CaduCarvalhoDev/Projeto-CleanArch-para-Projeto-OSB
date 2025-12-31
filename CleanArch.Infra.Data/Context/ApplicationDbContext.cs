using CleanArch.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Infra.Data.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options) { }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Configuração simples para garantir que os campos não sejam nulos
        builder.Entity<Product>().Property(p => p.Name).HasMaxLength(100).IsRequired();
        builder.Entity<Product>().Property(p => p.Description).HasMaxLength(200).IsRequired();
        builder.Entity<Product>().Property(p => p.Price).HasPrecision(10, 2);
    }
}