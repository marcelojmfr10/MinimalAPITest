using System;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Features.Products.Models;
using Shop.Api.Features.Products.Services;

namespace Shop.Api.Features.Products.Endpoints;

public static class ProductsEndpoints
{
    public static void MapProductsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/products", GetAll);
        app.MapGet("/products/{id:int}", GetById);
        app.MapPost("/products", Create);
        app.MapPut("/products/{id:int}", Update);
        app.MapDelete("/products/{id:int}", Delete);
    }

    public static IResult GetAll(IProductService productService)
    {
        var products = productService.GetAllProducts();
        var response = products.Select(p => new ProductResponse(p.Id, p.Name, p.Price, p.InStock));
        return Results.Ok(response);
    }

    public static IResult GetById(int id, IProductService productService)
    {
        var product = productService.GetProductById(id);
        if (product is null)
        {
            return Results.NotFound();
        }

        var response = new ProductResponse(product.Id, product.Name, product.Price, product.InStock);
        return Results.Ok(response);
    }

    public static IResult Create(CreateProductRequest request, IProductService productService)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Results.BadRequest("El nombre del producto es requerido");
        }

        if (request.Price <= 0)
        {
            return Results.BadRequest("El precio del producto debe ser mayor a 0");
        }

        var product = productService.CreateProduct(request.Name, request.Price, request.InStock);
        var response = new ProductResponse(product.Id, product.Name, product.Price, product.InStock);
        return Results.Created($"/products/{product.Id}", response);
    }

    public static IResult Update(int id, UpdateProductRequest request, IProductService productService)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Results.BadRequest("El nombre del producto es requerido");
        }

        if (request.Price <= 0)
        {
            return Results.BadRequest("El precio del producto debe ser mayor a 0");
        }

        var updatedProduct = productService.UpdateProduct(id, request.Name, request.Price, request.InStock);
        if (!updatedProduct)
        {
            return Results.NotFound();
        }

        var product = productService.GetProductById(id);
        var response = new ProductResponse(product!.Id, product.Name, product.Price, product.InStock);
        return Results.Ok(response);
    }

    public static IResult Delete(int id, IProductService productService)
    {
        var deletedProduct = productService.DeleteProduct(id);
        if (!deletedProduct)
        {
            return Results.NotFound();
        }

        return Results.NoContent();
    }


    public record CreateProductRequest(string Name, decimal Price, bool InStock);
    public record UpdateProductRequest(string Name, decimal Price, bool InStock);
}
