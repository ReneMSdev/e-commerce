using Microsoft.EntityFrameworkCore;
using QuickCart.Api.Domain;

namespace QuickCart.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(product =>
        {
            product.Property(p => p.Name).HasMaxLength(200);
            product.Property(p => p.Description).HasMaxLength(5000);
            // Stored as text so the database stays readable and enum order doesn't matter.
            product.Property(p => p.Category).HasConversion<string>().HasMaxLength(30);
            product.Property(p => p.Price).HasPrecision(10, 2);
            product.Property(p => p.OfferPrice).HasPrecision(10, 2);
            product.HasIndex(p => p.Category);
            product.HasIndex(p => p.CreatedAt);
            product.HasData(SeedData.Products);
        });

        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.ExternalId).HasMaxLength(UserLimits.ExternalId);
            user.HasIndex(u => u.ExternalId).IsUnique();
            user.Property(u => u.Name).HasMaxLength(UserLimits.Name);
            user.Property(u => u.Email).HasMaxLength(UserLimits.Email);
            user.Property(u => u.ImageUrl).HasMaxLength(UserLimits.ImageUrl);
        });
    }
}
