using ProductEntity = Product.Domain.Entities.Product;

namespace Product.Application.Interfaces;

public interface IProductRepository
{
    Task<ProductEntity> AddAsync(ProductEntity product);

    Task<ProductEntity?> GetByIdAsync(int id);

    Task<List<ProductEntity>> GetAllAsync();

    Task UpdateAsync(ProductEntity product);
}