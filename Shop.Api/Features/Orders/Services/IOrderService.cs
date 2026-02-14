using System;
using Shop.Api.Features.Orders.Models;

namespace Shop.Api.Features.Orders.Services;

public interface IOrderService
{
    IEnumerable<Order> GetAllOrders();
}
