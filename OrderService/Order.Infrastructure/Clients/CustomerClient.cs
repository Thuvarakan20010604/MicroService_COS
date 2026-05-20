using System.Net.Http.Json;
using Order.Application.Interfaces;
using Shared.Contracts;

namespace Order.Infrastructure.Clients;

public class CustomerClient : ICustomerClient
{
    private readonly HttpClient _httpClient;

    public CustomerClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(int customerId)
    {
        return await _httpClient.GetFromJsonAsync<CustomerDto>($"api/customers/{customerId}");
    }
}