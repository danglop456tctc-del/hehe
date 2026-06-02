using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using _2380601787_nhdphuong_Buoi6.Data;
using _2380601787_nhdphuong_Buoi6.Models;
using _2380601787_nhdphuong_Buoi6.Services;

namespace _2380601787_nhdphuong_Buoi6.Tests;

public sealed class IdentitySeedServiceTests
{
    [Fact]
    public async Task SeedAsync_CreatesAdminAndMemberRolesAndUsers()
    {
        await using var dbContext = CreateDbContext();
        var roleStore = new RoleStore<IdentityRole, ApplicationDbContext>(dbContext);
        var userStore = new UserStore<ApplicationUser, IdentityRole, ApplicationDbContext>(dbContext);
        var roleManager = new RoleManager<IdentityRole>(
            roleStore,
            Array.Empty<IRoleValidator<IdentityRole>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<IdentityRole>>.Instance);
        var userManager = new UserManager<ApplicationUser>(
            userStore,
            Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            new ServiceCollection().BuildServiceProvider(),
            NullLogger<UserManager<ApplicationUser>>.Instance);

        var service = new IdentitySeedService(userManager, roleManager);

        await service.SeedAsync();

        Assert.True(await roleManager.RoleExistsAsync("Admin"));
        Assert.True(await roleManager.RoleExistsAsync("Member"));

        var admin = await userManager.FindByEmailAsync("admin@qlbanhang.local");
        var member = await userManager.FindByEmailAsync("member@qlbanhang.local");

        Assert.NotNull(admin);
        Assert.NotNull(member);
        Assert.True(await userManager.IsInRoleAsync(admin!, "Admin"));
        Assert.True(await userManager.IsInRoleAsync(member!, "Member"));
    }

    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }
}
