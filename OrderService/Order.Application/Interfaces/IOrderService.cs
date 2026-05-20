using Order.Application.DTOs;

namespace Order.Application.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request);

    Task<OrderResponse?> GetByIdAsync(int id);

    Task<List<OrderResponse>> GetAllAsync();
}