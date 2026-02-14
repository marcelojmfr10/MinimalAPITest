using System;

namespace Shop.Api.Test.Services;

public class InMemoryProductServiceTests
{
    private readonly InMemoryProductService _sut; // system under test

    public InMemoryProductServiceTests()
    {
        _sut = new InMemoryProductService();
    }

    [Fact]
    public void Create_ShouldAddProductWithIncrementalId()
    {
        var created = _sut.CreateProduct("celular", 55m, true);
        created.Id.Should().BeGreaterThan(0);
        _sut.GetAllProducts().Should().ContainEquivalentOf(created);
    }

    [Fact]
    public void Update_ShouldPersistChanges_WhenProductExists()
    {
        var existingId = _sut.GetAllProducts().First().Id;
        var updated = _sut.UpdateProduct(existingId, "producto actualizado", 25m, false);
        updated.Should().BeTrue();
        var product = _sut.GetProductById(existingId);
        product!.Name.Should().Be("producto actualizado");
        product.Price.Should().Be(25m);
        product.InStock.Should().BeFalse();
    }

    [Fact]
    public void Update_ShouldReturnFalse_WhenProductNotFound()
    {
        var updated = _sut.UpdateProduct(0, "producto actualizado", 25m, false);
        updated.Should().BeFalse();
    }

    [Fact]
    public void Delete_ShouldReturnFalse_WhenProductNotFound()
    {
        var deleted = _sut.DeleteProduct(0);
        deleted.Should().BeFalse();
    }
}
