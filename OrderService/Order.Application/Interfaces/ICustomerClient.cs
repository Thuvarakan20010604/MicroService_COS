using Shared.Contracts;

namespace Order.Application.Interfaces;

public interface ICustomerClient
{
    Task<CustomerDto?> GetCustomerByIdAsync(int customerId);
}