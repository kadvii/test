using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QiSalfa.Models;

namespace QiSalfa.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var db = services.GetRequiredService<AppDbContext>();

        // Roles
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Default admin user
        if (await userManager.FindByNameAsync("admin") is null)
        {
            var admin = new AppUser { UserName = "admin" };
            await userManager.CreateAsync(admin, "Admin@12345");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Phase 1 group templates
        var phase1Templates = new[]
        {
            (TotalAmount: 500_000m,   DurationMonths: 10),
            (TotalAmount: 1_000_000m, DurationMonths: 10),
            (TotalAmount: 5_000_000m, DurationMonths: 18),
        };

        foreach (var (amount, duration) in phase1Templates)
        {
            var exists = await db.GroupTemplates
                .AnyAsync(t => t.TotalAmount == amount && t.DurationMonths == duration);

            if (!exists)
            {
                db.GroupTemplates.Add(new GroupTemplate
                {
                    TotalAmount = amount,
                    DurationMonths = duration,
                    MonthlyInstallment = Math.Round(amount / duration, 0),
                    MemberCapacity = duration,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        await db.SaveChangesAsync();
    }
}
