using System;

namespace Shop.Api.Test.Endpoints;

public class CustomerEndpointsTests
{
    [Fact]
    public void GetAllCustomers_ReturnsOkWithCustomers()
    {
        var serviceMock = new Mock<ICustomerService>();
        var customers = new[]
        {
            new Customer(1, "Marcelo", "marcelo@gmail.com"),
            new Customer(2, "Rosa", "rosa@gmail.com"),
            new Customer(3, "Julia", "julia@gmail.com")
        };

        serviceMock.Setup(s => s.GetAllCustomers()).Returns(customers);
        var result = CustomerEndpoints.GetAll(serviceMock.Object);
        var okResult = result.Should().BeOfType<Ok<IEnumerable<CustomerResponse>>>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().HaveCount(3);
        okResult.Value.Should().AllSatisfy(c =>
        {
            c.Id.Should().BeGreaterThan(0);
            c.Name.Should().NotBeNullOrEmpty();
            c.Email.Should().NotBeNullOrEmpty();
        });
    }

    [Fact]
    public void GetCustomerById_ReturnsOk_WhenExists()
    {
        var customer = new Customer(1, "Marcelo", "marcelo@gmail.com");
        var serviceMock = new Mock<ICustomerService>();
        serviceMock.Setup(s => s.GetCustomerById(1)).Returns(customer);

        var result = CustomerEndpoints.GetById(1, serviceMock.Object);
        var okResult = result.Should().BeOfType<Ok<CustomerResponse>>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(new CustomerResponse(customer.Id, customer.Name, customer.Email));
    }

    [Fact]
    public void GetCustomerById_ReturnsNotFound_WhenCustomerDoesNotExist()
    {
        var serviceMock = new Mock<ICustomerService>();
        serviceMock.Setup(s => s.GetCustomerById(It.IsAny<int>())).Returns((Customer?)null);

        var result = CustomerEndpoints.GetById(0, serviceMock.Object);
        var notFoundResult = result.Should().BeOfType<NotFound>().Subject;
        notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
    }
}
