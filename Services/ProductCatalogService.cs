using Microsoft.EntityFrameworkCore;
using _2380601787_nhdphuong_Buoi6.Data;
using _2380601787_nhdphuong_Buoi6.Models;
using _2380601787_nhdphuong_Buoi6.Models.ViewModels;

namespace _2380601787_nhdphuong_Buoi6.Services;

public sealed class ProductCatalogService(ApplicationDbContext dbContext)
{
    public async Task<HomeIndexViewModel> GetHomeDataAsync()
    {
        var categories = await dbContext.Categories
            .OrderBy(category => category.Name)
            .ToListAsync();

        var featuredProducts = await dbContext.Products
            .Include(product => product.Category)
            .OrderBy(product => product.Name)
            .Take(6)
            .ToListAsync();

        return new HomeIndexViewModel
        {
            Categories = categories,
            FeaturedProducts = featuredProducts
        };
    }

    public async Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        return await dbContext.Products
            .Include(product => product.Category)
            .Where(product => product.CategoryId == categoryId)
            .OrderBy(product => product.Name)
            .ToListAsync();
    }

    public async Task<ProductListViewModel> GetProductListAsync(int? categoryId)
    {
        var categories = await dbContext.Categories
            .OrderBy(category => category.Name)
            .ToListAsync();

        var query = dbContext.Products
            .Include(product => product.Category)
            .AsQueryable();

        string? selectedCategoryName = null;
        if (categoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == categoryId.Value);
            selectedCategoryName = categories.FirstOrDefault(category => category.Id == categoryId.Value)?.Name;
        }

        var products = await query
            .OrderBy(product => product.Name)
            .ToListAsync();

        return new ProductListViewModel
        {
            Categories = categories,
            Products = products,
            SelectedCategoryId = categoryId,
            SelectedCategoryName = selectedCategoryName
        };
    }

    public Task<Product?> GetDetailsAsync(int id)
    {
        return dbContext.Products
            .Include(product => product.Category)
            .FirstOrDefaultAsync(product => product.Id == id);
    }
}
