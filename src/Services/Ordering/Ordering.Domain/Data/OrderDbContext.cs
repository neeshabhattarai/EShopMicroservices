using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Entity;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> context) : base(context)
    {

    }
    public DbSet<Order> Orders => Set<Order>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Order>(order =>
        {
            order.OwnsOne(x => x.Address);
        });
        modelBuilder.Entity<Order>(order =>
        {
            order.OwnsMany(x => x.Items, item =>
            {
                item.WithOwner().HasForeignKey("OrderId");
                item.HasKey(x => x.Id);
            });
        });
    }
}