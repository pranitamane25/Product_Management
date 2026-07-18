using Microsoft.EntityFrameworkCore;
using Product_Management.Domain.Entities;

namespace Product_Management.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Item> Items => Set<Item>();

   protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Product>().ToTable("Product");

    modelBuilder.Entity<Item>().ToTable("Item");

    modelBuilder.Entity<Item>()
        .HasOne(i => i.Product)
        .WithMany(p => p.Items)
        .HasForeignKey(i => i.ProductId);
}
}