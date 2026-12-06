using Microsoft.EntityFrameworkCore;
using Discount.Grpc.Models;
using Humanizer;

namespace Discount.Grpc.Data;

public class DiscountDbContext:DbContext
{
    public DiscountDbContext(DbContextOptions<DiscountDbContext> options) : base(options)
    {
    }
    public DbSet<Cupon> Discounts { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cupon>().HasData(
            new Cupon { Id = 1, ProductName = "IPhone X", Description = "IPhone Discount", Amount = 100 },
            new Cupon { Id = 2, ProductName = "IPhone Y", Description = "IPhone Discount", Amount = 200 }
        );
        base.OnModelCreating(modelBuilder);
    }
}
