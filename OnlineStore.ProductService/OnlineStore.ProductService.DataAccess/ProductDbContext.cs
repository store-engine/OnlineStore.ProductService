using Microsoft.EntityFrameworkCore;
using OnlineStore.ProductService.Models;

namespace OnlineStore.ProductService.DataAccess;

public class ProductDbContext : DbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<SubCategory> SubCategories { get; set; }
    public DbSet<Discount> Discounts { get; set; }
    public DbSet<Photo> Photos { get; set; }
    public DbSet<Shop> Shops { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasOne(p => p.SubCategory)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.SubCategoryId);

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Category>()
            .HasMany(c => c.SubCategories)
            .WithOne(s => s.Category)
            .HasForeignKey(s => s.CategoryId);

        modelBuilder.Entity<Photo>()
            .HasOne(p => p.Product)
            .WithMany(p => p.Photos)
            .HasForeignKey(p => p.ProductId);

        modelBuilder.Entity<Discount>()
            .HasMany(d => d.Products)
            .WithOne(p => p.Discount)
            .HasForeignKey(p => p.DiscountId);

        modelBuilder.Entity<Discount>()
            .Property(d => d.Percentage)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Shop>()
            .HasMany(s => s.Products)
            .WithOne(p => p.Shop)
            .HasForeignKey(p => p.ShopId);

        modelBuilder.Entity<Shop>()
            .HasMany(s => s.Discounts)
            .WithOne(d => d.Shop)
            .HasForeignKey(d => d.ShopId);
    }
}
