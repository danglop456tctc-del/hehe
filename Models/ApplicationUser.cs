using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace _2380601787_nhdphuong_Buoi6.Models;

public sealed class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Full name la bat buoc.")]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address la bat buoc.")]
    [StringLength(250)]
    public string Address { get; set; } = string.Empty;
}
