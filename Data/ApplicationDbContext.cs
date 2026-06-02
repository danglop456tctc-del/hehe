using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using _2380601787_nhdphuong_Buoi6.Models;

namespace _2380601787_nhdphuong_Buoi6.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>()
            .Property(category => category.Name)
            .HasMaxLength(100);

        builder.Entity<Product>()
            .Property(product => product.Name)
            .HasMaxLength(150);

        builder.Entity<Product>()
            .Property(product => product.Price)
            .HasPrecision(18, 2);

        builder.Entity<Product>()
            .HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ApplicationUser>()
            .Property(user => user.FullName)
            .HasMaxLength(150);

        builder.Entity<ApplicationUser>()
            .Property(user => user.Address)
            .HasMaxLength(250);
    }
}
