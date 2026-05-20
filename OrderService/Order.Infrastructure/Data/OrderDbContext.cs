using Microsoft.EntityFrameworkCore;
using OrderEntity = global::Order.Domain.Entities.Order;
using OrderItemEntity = global::Order.Domain.Entities.OrderItem;

namespace Order.Infrastructure.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options)
        : base(options)
    {
    }

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();

    public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();
}