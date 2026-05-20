using OrderEntity = Order.Domain.Entities.Order;

namespace Order.Application.Interfaces;

public interface IOrderRepository
{
    Task<OrderEntity> AddAsync(OrderEntity order);

    Task<OrderEntity?> GetByIdAsync(int id);

    Task<List<OrderEntity>> GetAllAsync();
}