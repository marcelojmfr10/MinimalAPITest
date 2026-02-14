using System;
using Shop.Api.Features.Customers.Models;
using Shop.Api.Features.Orders.Models;
using Shop.Api.Features.Products.Models;

namespace Shop.Api.Data;

public static class InMemoryDataSeeder
{
    public static List<Product> GetProducts() =>
    [
        new Product(1, "mouse", 15m, true),
        new Product(2, "monitor", 30m, true),
        new Product(3, "gráfica", 120m, false)
    ];

    public static List<Customer> GetCustomers() =>
    [
        new Customer(1, "Marcelo", "marcelo@gmail.com"),
        new Customer(2, "Rosa", "rosa@gmail.com"),
        new Customer(3, "Julia", "julia@gmail.com")
    ];

    public static List<Order> GetOrders() =>
    [
        new Order(id: 1, orderDate: DateTime.UtcNow.AddHours(-2), total: 150m, customerId: 1, productId: 1, quantity: 10),
        new Order(id:2,orderDate: DateTime.UtcNow.AddHours(-1), total:60m,customerId: 2,productId:2,quantity:2),
    ];
}
