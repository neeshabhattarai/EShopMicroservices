using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Entity;
using Ordering.Infastructure.Data.Configurations;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> context) : base(context)
    {

    }
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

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
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new ProcessedMessageConfiguraiton());
    }
}