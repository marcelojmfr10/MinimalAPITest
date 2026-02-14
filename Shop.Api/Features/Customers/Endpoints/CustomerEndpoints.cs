using System;
using Shop.Api.Features.Customers.Models;
using Shop.Api.Features.Customers.Services;

namespace Shop.Api.Features.Customers.Endpoints;

public static class CustomerEndpoints
{
    public static void MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/customers", GetAll);
        app.MapGet("/customers/{id:int}", GetById);
    }

    public static IResult GetAll(ICustomerService customerService)
    {
        var customers = customerService.GetAllCustomers();
        var response = customers.Select(c => new CustomerResponse(c.Id, c.Name, c.Email));
        return Results.Ok(response);
    }

    public static IResult GetById(int id, ICustomerService customerService)
    {
        var customer = customerService.GetCustomerById(id);
        if (customer is null)
        {
            return Results.NotFound();
        }

        var response = new CustomerResponse(customer.Id, customer.Name, customer.Email);
        return Results.Ok(response);
    }
}
