using System.ComponentModel.DataAnnotations;

namespace _2380601787_nhdphuong_Buoi6.Models;

public sealed class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ten san pham la bat buoc.")]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0, 999999999)]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Anh san pham la bat buoc.")]
    [StringLength(500)]
    [Display(Name = "Image URL")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}
