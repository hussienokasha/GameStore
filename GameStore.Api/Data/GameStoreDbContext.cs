using GameStore.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public class GameStoreDbContext(DbContextOptions<GameStoreDbContext> options) : DbContext(options)
{

    public DbSet<Game> Games => Set<Game>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<OrderItem>()
        .HasKey(x => new { x.OrderId, x.GameId });

    modelBuilder.Entity<Game>()
        .Property(x => x.Price)
        .HasPrecision(18, 2);

    modelBuilder.Entity<Order>()
        .Property(x => x.TotalPrice)
        .HasPrecision(18, 2);

    modelBuilder.Entity<OrderItem>()
        .Property(x => x.UnitPrice)
        .HasPrecision(18, 2);
}
}
