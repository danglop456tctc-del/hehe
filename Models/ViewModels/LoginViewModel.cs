using System.ComponentModel.DataAnnotations;

namespace _2380601787_nhdphuong_Buoi6.Models.ViewModels;

public sealed class LoginViewModel
{
    [Required]
    [Display(Name = "User name / Email")]
    public string UserNameOrEmail { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }
}
