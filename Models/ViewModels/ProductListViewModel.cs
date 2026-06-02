namespace _2380601787_nhdphuong_Buoi6.Models.ViewModels;

public sealed class ProductListViewModel
{
    public IReadOnlyList<Category> Categories { get; init; } = [];
    public IReadOnlyList<Product> Products { get; init; } = [];
    public int? SelectedCategoryId { get; init; }
    public string? SelectedCategoryName { get; init; }
}
