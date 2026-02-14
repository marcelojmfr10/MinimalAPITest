using System;
using Shop.Api.Data;
using Shop.Api.Features.Orders.Models;

namespace Shop.Api.Features.Orders.Services;

public class InMemoryOrderService : IOrderService
{
    private readonly List<Order> _orders;

    public InMemoryOrderService()
    {
        _orders = InMemoryDataSeeder.GetOrders();
    }

    public IEnumerable<Order> GetAllOrders() => _orders;
}
