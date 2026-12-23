using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Entity;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> context) : base(context)
    {

    }
    public DbSet<Order> Orders => Set<Order>();
}