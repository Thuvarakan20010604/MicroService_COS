using System.Net.Http.Json;
using Order.Application.Interfaces;
using Shared.Contracts;

namespace Order.Infrastructure.Clients;

public class ProductClient : IProductClient
{
    private readonly HttpClient _httpClient;

    public ProductClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ProductDto?> GetProductByIdAsync(int productId)
    {
        return await _httpClient.GetFromJsonAsync<ProductDto>($"api/products/{productId}");
    }

    public async Task<bool> ReserveStockAsync(Dictionary<int, int> items)
    {
        var request = new
        {
            Items = items.Select(item => new
            {
                ProductId = item.Key,
                Quantity = item.Value
            }).ToList()
        };

        var response = await _httpClient.PostAsJsonAsync("api/products/reserve-stock", request);

        return response.IsSuccessStatusCode;
    }
}