using System;
using Shop.Api.Features.Customers.Services;
using Shop.Api.Features.Orders.Models;
using Shop.Api.Features.Orders.Services;
using Shop.Api.Features.Products.Services;

namespace Shop.Api.Features.Orders.Endpoints;

public static class OrderEndpoints
{
    public static void MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/orders", GetAll);
    }

    public static IResult GetAll(IOrderService orderService, ICustomerService customerService, IProductService productService)
    {
        var orders = orderService.GetAllOrders().ToList();
        var customers = customerService.GetAllCustomers().ToList();
        var products = productService.GetAllProducts().ToList();

        var response = from o in orders
                       join c in customers on o.CustomerId equals c.Id
                       join p in products on o.ProductId equals p.Id
                       select new OrderResponse(o.Id, o.OrderDate, c.Name, c.Email, p.Name, p.Price, o.Quantity, o.Total);

        return Results.Ok(response);
    }
}
