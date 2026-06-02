namespace _2380601787_nhdphuong_Buoi6.Models.ViewModels;

public sealed class HomeIndexViewModel
{
    public IReadOnlyList<Category> Categories { get; init; } = [];
    public IReadOnlyList<Product> FeaturedProducts { get; init; } = [];
}
