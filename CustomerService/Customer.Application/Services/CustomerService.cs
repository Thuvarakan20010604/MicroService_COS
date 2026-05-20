using Customer.Application.DTOs;
using Customer.Application.Interfaces;
using CustomerEntity = global::Customer.Domain.Entities.Customer;

namespace Customer.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            throw new Exception("Customer full name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new Exception("Customer email is required.");
        }

        var customer = new CustomerEntity
        {
            FullName = request.FullName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber
        };

        var createdCustomer = await _customerRepository.AddAsync(customer);

        return MapToResponse(createdCustomer);
    }

    public async Task<CustomerResponse?> GetByIdAsync(int id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);

        if (customer == null)
        {
            return null;
        }

        return MapToResponse(customer);
    }

    public async Task<List<CustomerResponse>> GetAllAsync()
    {
        var customers = await _customerRepository.GetAllAsync();

        return customers.Select(MapToResponse).ToList();
    }

    private static CustomerResponse MapToResponse(CustomerEntity customer)
    {
        return new CustomerResponse
        {
            Id = customer.Id,
            FullName = customer.FullName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber
        };
    }
}