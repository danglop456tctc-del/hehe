using Microsoft.AspNetCore.Identity;
using _2380601787_nhdphuong_Buoi6.Data;
using _2380601787_nhdphuong_Buoi6.Models;

namespace _2380601787_nhdphuong_Buoi6.Services;

public sealed class IdentitySeedService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager)
{
    public async Task SeedAsync()
    {
        await EnsureRoleAsync(AppConstants.AdminRole);
        await EnsureRoleAsync(AppConstants.MemberRole);

        await EnsureUserAsync(
            AppConstants.AdminEmail,
            AppConstants.AdminUserName,
            "System Administrator",
            "Ho Chi Minh City",
            AppConstants.AdminPassword,
            AppConstants.AdminRole);

        await EnsureUserAsync(
            AppConstants.MemberEmail,
            AppConstants.MemberUserName,
            "Demo Member",
            "Ha Noi",
            AppConstants.MemberPassword,
            AppConstants.MemberRole);
    }

    private async Task EnsureRoleAsync(string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    private async Task EnsureUserAsync(
        string email,
        string userName,
        string fullName,
        string address,
        string password,
        string roleName)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = userName,
                Email = email,
                FullName = fullName,
                Address = address,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Khong the tao tai khoan seed: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            await userManager.AddToRoleAsync(user, roleName);
        }
    }
}
