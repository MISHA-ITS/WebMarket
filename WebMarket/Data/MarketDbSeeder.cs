using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebMarket.Data.Entities.Identity;

namespace WebMarket.Data;

public static class MarketDbSeeder
{
    public static async Task SeedData(this WebApplication webApplication)
    {
        using var scope = webApplication.Services.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<AppMarketDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<RoleEntity>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UserEntity>>();

        await dbContext.Database.MigrateAsync();

        foreach (var role in Constants.Roles.AllRoles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new RoleEntity(role));
            }
        }
    }
}
