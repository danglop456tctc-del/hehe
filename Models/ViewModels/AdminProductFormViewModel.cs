using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace _2380601787_nhdphuong_Buoi6.Models.ViewModels;

public sealed class AdminProductFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0, 999999999)]
    public decimal Price { get; set; }

    [Required]
    [Display(Name = "Image URL")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public IReadOnlyList<SelectListItem> CategoryOptions { get; init; } = [];
}
