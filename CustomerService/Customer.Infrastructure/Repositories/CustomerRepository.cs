using Customer.Application.Interfaces;
using Customer.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using CustomerEntity = global::Customer.Domain.Entities.Customer;

namespace Customer.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly CustomerDbContext _context;

    public CustomerRepository(CustomerDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerEntity> AddAsync(CustomerEntity customer)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return customer;
    }

    public async Task<CustomerEntity?> GetByIdAsync(int id)
    {
        return await _context.Customers.FindAsync(id);
    }

    public async Task<List<CustomerEntity>> GetAllAsync()
    {
        return await _context.Customers.ToListAsync();
    }
}