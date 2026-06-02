using Microsoft.EntityFrameworkCore;
using _2380601787_nhdphuong_Buoi6.Data;
using _2380601787_nhdphuong_Buoi6.Models;
using _2380601787_nhdphuong_Buoi6.Services;

namespace _2380601787_nhdphuong_Buoi6.Tests;

public sealed class CategoryAdminServiceTests
{
    [Fact]
    public async Task DeleteAsync_RemovesCategoryAndAllProductsInThatCategory()
    {
        await using var dbContext = CreateDbContext();
        var category = new Category { Name = "Laptop" };
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();

        dbContext.Products.AddRange(
            new Product { Name = "Dell XPS", Price = 1200, CategoryId = category.Id, ImageUrl = "/images/dell.jpg" },
            new Product { Name = "ThinkPad", Price = 1300, CategoryId = category.Id, ImageUrl = "/images/lenovo.jpg" });
        await dbContext.SaveChangesAsync();

        var service = new CategoryAdminService(dbContext);

        await service.DeleteAsync(category.Id);

        Assert.Empty(dbContext.Categories);
        Assert.Empty(dbContext.Products);
    }

    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }
}
