using Microsoft.EntityFrameworkCore;
using PriceMon.Api.Controllers;
using PriceMon.Core.Entities;
using PriceMon.Infrastructure.Data;
using Xunit;

namespace PriceMon.Tests;

public class ProductTests
{
    [Fact]
    public async Task GetProducts_ReturnsAllProducts()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "PriceMonTestDb")
            .Options;

        using (var context = new ApplicationDbContext(options))
        {
            context.Products.Add(new Product { Name = "Test Product 1" });
            context.Products.Add(new Product { Name = "Test Product 2" });
            context.SaveChanges();
        }

        using (var context = new ApplicationDbContext(options))
        {
            var controller = new ProductsController(context);

            // Act
            var result = await controller.GetProducts();

            // Assert
            var products = Assert.IsAssignableFrom<IEnumerable<Product>>(result.Value);
            Assert.Equal(2, products.Count());
        }
    }
}
