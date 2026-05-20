using Product.Application.DTOs;

namespace Product.Application.Interfaces;

public interface IProductService
{
    Task<ProductResponse> CreateAsync(CreateProductRequest request);

    Task<ProductResponse?> GetByIdAsync(int id);

    Task<List<ProductResponse>> GetAllAsync();

    Task<bool> ReserveStockAsync(ReserveStockRequest request);
}