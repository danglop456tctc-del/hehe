using System.ComponentModel.DataAnnotations;

namespace _2380601787_nhdphuong_Buoi6.Models;

public sealed class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ten chu de la bat buoc.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
