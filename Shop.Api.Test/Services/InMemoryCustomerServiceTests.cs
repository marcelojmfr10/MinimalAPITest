using System;

namespace Shop.Api.Test.Services;

public class InMemoryCustomerServiceTests
{
    private readonly InMemoryCustomerService _sut;

    public InMemoryCustomerServiceTests()
    {
        _sut = new InMemoryCustomerService();
    }

    [Fact]
    public void GetAll_ReturnsAllCustomers()
    {
        var customers = _sut.GetAllCustomers();
        customers.Should().NotBeEmpty();
        customers.Should().HaveCount(3);
    }

    [Fact]
    public void GetById_ReturnsCustomer_WhenExists()
    {
        var customerId = _sut.GetAllCustomers().First().Id;
        var customer = _sut.GetCustomerById(customerId);
        customer.Should().NotBeNull();
        customer!.Id.Should().Be(customerId);
        customer.Email.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void GetById_ReturnsNull_WhenCustomerNotFound()
    {
        var customer = _sut.GetCustomerById(0);
        customer.Should().BeNull();
    }
}
