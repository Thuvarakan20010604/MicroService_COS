using CustomerEntity = Customer.Domain.Entities.Customer;

namespace Customer.Application.Interfaces;

public interface ICustomerRepository
{
    Task<CustomerEntity> AddAsync(CustomerEntity customer);

    Task<CustomerEntity?> GetByIdAsync(int id);

    Task<List<CustomerEntity>> GetAllAsync();
}