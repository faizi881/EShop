using Microsoft.EntityFrameworkCore;
using server.Models;

namespace server.Data;

public class EshopDbContext : DbContext
{
  public EshopDbContext(DbContextOptions<EshopDbContext> options)
      : base(options)
  {
  }

  public DbSet<Product> Products => Set<Product>();
  public DbSet<Cart> Carts => Set<Cart>();
  public DbSet<CartItem> CartItems => Set<CartItem>();
  public DbSet<Order> Orders => Set<Order>();
  public DbSet<OrderItem> OrderItems => Set<OrderItem>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Product>(entity =>
    {
      entity.Property(e => e.Price).HasPrecision(18, 2);
      entity.Property(e => e.Rating).HasPrecision(3, 2);
    });

    modelBuilder.Entity<Cart>(entity =>
    {
      entity.HasIndex(e => e.CartKey).IsUnique();
    });

    modelBuilder.Entity<CartItem>(entity =>
    {
      entity.HasOne(e => e.Cart).WithMany(e => e.Items).HasForeignKey(e => e.CartId);
      entity.HasOne(e => e.Product).WithMany(e => e.CartItems).HasForeignKey(e => e.ProductId);
      entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
    });

    modelBuilder.Entity<Order>(entity =>
    {
      entity.HasIndex(e => e.OrderNumber).IsUnique();
      entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
    });

    modelBuilder.Entity<OrderItem>(entity =>
    {
      entity.HasOne(e => e.Order).WithMany(e => e.Items).HasForeignKey(e => e.OrderId);
      entity.HasOne(e => e.Product).WithMany(e => e.OrderItems).HasForeignKey(e => e.ProductId);
      entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
    });
  }
}
