using Microsoft.EntityFrameworkCore;
using _2380601787_nhdphuong_Buoi6.Models;

namespace _2380601787_nhdphuong_Buoi6.Data;

public sealed class SampleDataSeeder(ApplicationDbContext dbContext)
{
    public async Task SeedAsync()
    {
        if (await dbContext.Categories.AnyAsync())
        {
            return;
        }

        var laptop = new Category { Name = "Laptop", Description = "Laptop cho hoc tap, van phong va lap trinh." };
        var phone = new Category { Name = "Dien thoai", Description = "Smartphone phuc vu lien lac va giai tri." };
        var accessory = new Category { Name = "Phu kien", Description = "Chuot, ban phim, tai nghe va phu kien khac." };

        dbContext.Categories.AddRange(laptop, phone, accessory);
        await dbContext.SaveChangesAsync();

        dbContext.Products.AddRange(
            new Product
            {
                Name = "Dell XPS 13",
                Description = "Laptop man hinh nho gon, hieu nang tot cho sinh vien va lap trinh vien.",
                Price = 32500000,
                ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?auto=format&fit=crop&w=900&q=80",
                CategoryId = laptop.Id
            },
            new Product
            {
                Name = "iPhone 15",
                Description = "Dien thoai camera dep, hieu nang manh va dong bo tot trong he sinh thai Apple.",
                Price = 21990000,
                ImageUrl = "https://images.unsplash.com/photo-1592750475338-74b7b21085ab?auto=format&fit=crop&w=900&q=80",
                CategoryId = phone.Id
            },
            new Product
            {
                Name = "Ban phim co",
                Description = "Ban phim co tactile phu hop hoc tap va lam viec trong thoi gian dai.",
                Price = 1590000,
                ImageUrl = "https://images.unsplash.com/photo-1511467687858-23d96c32e4ae?auto=format&fit=crop&w=900&q=80",
                CategoryId = accessory.Id
            });

        await dbContext.SaveChangesAsync();
    }
}
