using Microsoft.EntityFrameworkCore;
using _2380601787_nhdphuong_Buoi6.Data;
using _2380601787_nhdphuong_Buoi6.Models;
using _2380601787_nhdphuong_Buoi6.Services;

namespace _2380601787_nhdphuong_Buoi6.Tests;

public sealed class ProductCatalogServiceTests
{
    [Fact]
    public async Task GetProductsByCategoryAsync_ReturnsOnlyProductsInRequestedCategory()
    {
        await using var dbContext = CreateDbContext();
        var laptop = new Category { Name = "Laptop" };
        var phone = new Category { Name = "Phone" };

        dbContext.Categories.AddRange(laptop, phone);
        await dbContext.SaveChangesAsync();

        dbContext.Products.AddRange(
            new Product { Name = "MacBook", Price = 1500, CategoryId = laptop.Id, ImageUrl = "/images/macbook.jpg" },
            new Product { Name = "iPhone", Price = 999, CategoryId = phone.Id, ImageUrl = "/images/iphone.jpg" });
        await dbContext.SaveChangesAsync();

        var service = new ProductCatalogService(dbContext);

        var products = await service.GetProductsByCategoryAsync(laptop.Id);

        var product = Assert.Single(products);
        Assert.Equal("MacBook", product.Name);
    }

    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }
}
