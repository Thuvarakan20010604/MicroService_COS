using Customer.Application.DTOs;

namespace Customer.Application.Interfaces;

public interface ICustomerService
{
    Task<CustomerResponse> CreateAsync(CreateCustomerRequest request);

    Task<CustomerResponse?> GetByIdAsync(int id);

    Task<List<CustomerResponse>> GetAllAsync();
}