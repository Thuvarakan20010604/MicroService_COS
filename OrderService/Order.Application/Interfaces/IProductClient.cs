using Shared.Contracts;

namespace Order.Application.Interfaces;

public interface IProductClient
{
    Task<ProductDto?> GetProductByIdAsync(int productId);

    Task<bool> ReserveStockAsync(Dictionary<int, int> items);
}