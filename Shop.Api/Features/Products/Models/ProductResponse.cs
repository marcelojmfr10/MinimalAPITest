using System;

namespace Shop.Api.Features.Products.Models;

public record ProductResponse(int Id, string? Name, decimal Price, bool InStock);
