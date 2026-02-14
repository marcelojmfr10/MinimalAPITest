using System;
using Shop.Api.Data;
using Shop.Api.Features.Customers.Models;

namespace Shop.Api.Features.Customers.Services;

public class InMemoryCustomerService : ICustomerService
{
    private readonly List<Customer> _customers;

    public InMemoryCustomerService()
    {
        _customers = InMemoryDataSeeder.GetCustomers();
    }

    public IEnumerable<Customer> GetAllCustomers() => _customers;

    public Customer? GetCustomerById(int id) => _customers.FirstOrDefault(c => c.Id == id);
}
