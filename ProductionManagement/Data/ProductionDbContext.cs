using Microsoft.EntityFrameworkCore;
using ProductionManagement.Models;

namespace ProductionManagement.Data;

public class ProductionDbContext : DbContext
{
    public ProductionDbContext(DbContextOptions<ProductionDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductionLine> ProductionLines => Set<ProductionLine>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<ProductMaterial> ProductMaterials => Set<ProductMaterial>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductMaterial>()
            .HasKey(productMaterial => new { productMaterial.ProductId, productMaterial.MaterialId });

        modelBuilder.Entity<ProductMaterial>()
            .HasOne(productMaterial => productMaterial.Product)
            .WithMany(product => product.ProductMaterials)
            .HasForeignKey(productMaterial => productMaterial.ProductId);

        modelBuilder.Entity<ProductMaterial>()
            .HasOne(productMaterial => productMaterial.Material)
            .WithMany(material => material.ProductMaterials)
            .HasForeignKey(productMaterial => productMaterial.MaterialId);

        modelBuilder.Entity<ProductionLine>()
            .HasMany(line => line.WorkOrders)
            .WithOne(order => order.ProductionLine)
            .HasForeignKey(order => order.ProductionLineId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ProductionLine>()
            .HasOne(line => line.CurrentWorkOrder)
            .WithMany()
            .HasForeignKey(line => line.CurrentWorkOrderId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Material>().Property(material => material.Quantity).HasPrecision(12, 3);
        modelBuilder.Entity<Material>().Property(material => material.MinimalStock).HasPrecision(12, 3);
        modelBuilder.Entity<ProductMaterial>().Property(productMaterial => productMaterial.QuantityNeeded).HasPrecision(12, 3);
    }
}
