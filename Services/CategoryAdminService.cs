using Microsoft.EntityFrameworkCore;
using _2380601787_nhdphuong_Buoi6.Data;
using _2380601787_nhdphuong_Buoi6.Models;

namespace _2380601787_nhdphuong_Buoi6.Services;

public sealed class CategoryAdminService(ApplicationDbContext dbContext)
{
    public async Task<IReadOnlyList<Category>> GetAllAsync()
    {
        return await dbContext.Categories
            .Include(category => category.Products)
            .OrderBy(category => category.Name)
            .ToListAsync();
    }

    public Task<Category?> GetByIdAsync(int id)
    {
        return dbContext.Categories
            .Include(category => category.Products)
            .FirstOrDefaultAsync(category => category.Id == id);
    }

    public async Task<int> GetProductCountAsync(int categoryId)
    {
        return await dbContext.Products.CountAsync(product => product.CategoryId == categoryId);
    }

    public async Task CreateAsync(Category category)
    {
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        dbContext.Categories.Update(category);
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int categoryId)
    {
        var category = await dbContext.Categories.FindAsync(categoryId);
        if (category is null)
        {
            return;
        }

        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync();
    }
}
