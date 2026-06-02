using System.ComponentModel.DataAnnotations;

namespace _2380601787_nhdphuong_Buoi6.Models.ViewModels;

public sealed class RegisterViewModel
{
    [Required]
    [StringLength(50)]
    [Display(Name = "User name")]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Password))]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
