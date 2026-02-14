using Shop.Api.Features.Customers.Endpoints;
using Shop.Api.Features.Customers.Services;
using Shop.Api.Features.Orders.Endpoints;
using Shop.Api.Features.Orders.Services;
using Shop.Api.Features.Products.Endpoints;
using Shop.Api.Features.Products.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IProductService, InMemoryProductService>();
builder.Services.AddSingleton<ICustomerService, InMemoryCustomerService>();
builder.Services.AddSingleton<IOrderService, InMemoryOrderService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "Shop Api corriendo");
app.MapProductsEndpoints();
app.MapCustomerEndpoints();
app.MapOrderEndpoints();

app.Run();

public partial class Program
{

}
