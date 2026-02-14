using System;
using Shop.Api.Features.Customers.Models;

namespace Shop.Api.Features.Customers.Services;

public interface ICustomerService
{
    IEnumerable<Customer> GetAllCustomers();
    Customer? GetCustomerById(int id);
}
