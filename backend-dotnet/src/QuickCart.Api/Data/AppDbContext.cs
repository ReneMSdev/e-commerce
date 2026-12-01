using Microsoft.EntityFrameworkCore;
using QuickCart.Api.Domain;

namespace QuickCart.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    public DbSet<User> Users => Set<User>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    public DbSet<Address> Addresses => Set<Address>();

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(product =>
        {
            product.Property(p => p.Name).HasMaxLength(ProductLimits.Name);
            product.Property(p => p.Description).HasMaxLength(ProductLimits.Description);
            product.HasOne<User>().WithMany().HasForeignKey(p => p.SellerId).OnDelete(DeleteBehavior.Restrict);
            product.HasIndex(p => new { p.SellerId, p.CreatedAt });
            product.ToTable(t =>
            {
                t.HasCheckConstraint("ck_products_prices", "price >= 0 AND offer_price >= 0 AND offer_price <= price");
                t.HasCheckConstraint("ck_products_images", "cardinality(images) BETWEEN 1 AND 4");
            });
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

        modelBuilder.Entity<CartItem>(item =>
        {
            item.HasKey(i => new { i.UserId, i.ProductId });
            item.HasOne<User>().WithMany().HasForeignKey(i => i.UserId).OnDelete(DeleteBehavior.Cascade);
            // A product removed from the store leaves every cart.
            item.HasOne<Product>().WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Cascade);
            item.ToTable(t => t.HasCheckConstraint("ck_cart_items_quantity", "quantity BETWEEN 1 AND 99"));
        });

        modelBuilder.Entity<Address>(address =>
        {
            address.HasOne<User>().WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Cascade);
            address.HasIndex(a => new { a.UserId, a.CreatedAt });
            address.Property(a => a.FullName).HasMaxLength(AddressLimits.FullName);
            address.Property(a => a.PhoneNumber).HasMaxLength(AddressLimits.PhoneNumber);
            address.Property(a => a.PostalCode).HasMaxLength(AddressLimits.PostalCode);
            address.Property(a => a.Area).HasMaxLength(AddressLimits.Area);
            address.Property(a => a.City).HasMaxLength(AddressLimits.City);
            address.Property(a => a.State).HasMaxLength(AddressLimits.State);
        });

        modelBuilder.Entity<Order>(order =>
        {
            order.HasOne<User>().WithMany().HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
            order.HasIndex(o => new { o.UserId, o.CreatedAt });
            order.Property(o => o.Subtotal).HasPrecision(10, 2);
            order.Property(o => o.Tax).HasPrecision(10, 2);
            order.Property(o => o.Amount).HasPrecision(10, 2);
            order.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
            order.Property(o => o.PaymentMethod).HasConversion<string>().HasMaxLength(20);
            order.Property(o => o.PaymentStatus).HasConversion<string>().HasMaxLength(20);
            order.OwnsOne(o => o.Address, address =>
            {
                address.Property(a => a.FullName).HasMaxLength(AddressLimits.FullName);
                address.Property(a => a.PhoneNumber).HasMaxLength(AddressLimits.PhoneNumber);
                address.Property(a => a.PostalCode).HasMaxLength(AddressLimits.PostalCode);
                address.Property(a => a.Area).HasMaxLength(AddressLimits.Area);
                address.Property(a => a.City).HasMaxLength(AddressLimits.City);
                address.Property(a => a.State).HasMaxLength(AddressLimits.State);
            });
            order.HasMany(o => o.Items).WithOne().HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
            order.ToTable(t => t.HasCheckConstraint("ck_orders_amount", "amount = subtotal + tax"));
        });

        modelBuilder.Entity<OrderItem>(item =>
        {
            item.Property(i => i.Name).HasMaxLength(200);
            item.Property(i => i.Image).HasMaxLength(2000);
            item.Property(i => i.UnitPrice).HasPrecision(10, 2);
            item.HasIndex(i => i.SellerId);
            item.ToTable("order_items", t => t.HasCheckConstraint("ck_order_items_quantity", "quantity BETWEEN 1 AND 99"));
        });
    }
}
