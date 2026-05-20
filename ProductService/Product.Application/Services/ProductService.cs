using Product.Application.DTOs;
using Product.Application.Interfaces;
using ProductEntity = global::Product.Domain.Entities.Product;

namespace Product.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new Exception("Product name is required.");
        }

        if (request.Price <= 0)
        {
            throw new Exception("Product price must be greater than zero.");
        }

        if (request.StockQuantity < 0)
        {
            throw new Exception("Stock quantity cannot be negative.");
        }

        var product = new ProductEntity
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity
        };

        var createdProduct = await _productRepository.AddAsync(product);

        return MapToResponse(createdProduct);
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
        {
            return null;
        }

        return MapToResponse(product);
    }

    public async Task<List<ProductResponse>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();

        return products.Select(MapToResponse).ToList();
    }

    public async Task<bool> ReserveStockAsync(ReserveStockRequest request)
    {
        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
            {
                return false;
            }

            var product = await _productRepository.GetByIdAsync(item.ProductId);

            if (product == null)
            {
                return false;
            }

            if (product.StockQuantity < item.Quantity)
            {
                return false;
            }
        }

        foreach (var item in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);

            if (product == null)
            {
                return false;
            }

            product.StockQuantity -= item.Quantity;

            await _productRepository.UpdateAsync(product);
        }

        return true;
    }

    private static ProductResponse MapToResponse(ProductEntity product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity
        };
    }
}