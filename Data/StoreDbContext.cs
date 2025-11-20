using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(256);
            entity.Property(e => e.BirthDate).HasColumnType("date");
            entity.Property(e => e.RegisteredAt).HasColumnType("date");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Category).IsRequired().HasMaxLength(128);
            entity.Property(e => e.Sku).IsRequired().HasMaxLength(64);
            entity.HasIndex(e => e.Sku).IsUnique();
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.Property(e => e.Number).IsRequired().HasMaxLength(32);
            entity.HasIndex(e => e.Number).IsUnique();

            entity.HasOne(p => p.Customer)
                .WithMany(c => c.Purchases)
                .HasForeignKey(p => p.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PurchaseItem>(entity =>
        {
            entity.HasOne(i => i.Purchase)
                .WithMany(p => p.Items)
                .HasForeignKey(i => i.PurchaseId);

            entity.HasOne(i => i.Product)
                .WithMany(p => p.PurchaseItems)
                .HasForeignKey(i => i.ProductId);
        });
    }
}

