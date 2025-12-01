using Microsoft.EntityFrameworkCore;
using Lab8.Models;

namespace Lab8.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed a small catalog so frontends can list products immediately.
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Apollo Project Evo", Price = 1800000m },
            new Product { Id = 2, Name = "Porsche 911 Turbo S", Price = 420000m },
            new Product { Id = 3, Name = "Koenigsegg Jesko", Price = 3250000m },
            new Product { Id = 4, Name = "McLaren Artura", Price = 235000m },
            new Product { Id = 5, Name = "Ferrari SF90 Stradale", Price = 510000m },
            new Product { Id = 6, Name = "Lamborghini Aventador SVJ", Price = 550000m }
        );
    }
}

