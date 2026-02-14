using System;
using Shop.Api.Features.Products.Models;

namespace Shop.Api.Features.Products.Services;

public interface IProductService
{
    IEnumerable<Product> GetAllProducts();
    Product? GetProductById(int id);
    Product CreateProduct(string name, decimal price, bool inStock);
    bool DeleteProduct(int id);
    bool UpdateProduct(int id, string name, decimal price, bool inStock);
}
