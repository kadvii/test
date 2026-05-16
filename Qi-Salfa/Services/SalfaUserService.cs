using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QiSalfa.Data;
using QiSalfa.DTOs.SalfaUsers;
using QiSalfa.Models;
using QiSalfa.Models.Enums;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Services;

public class SalfaUserService(
    AppDbContext db,
    UserManager<AppUser> userManager,
    ICapacityService capacityService) : ISalfaUserService
{
    public async Task<IEnumerable<SalfaUserResponse>> GetAllAsync()
    {
        var users = await db.SalfaUsers
            .Include(u => u.AppUser)
            .OrderBy(u => u.FullName)
            .ToListAsync();

        var result = new List<SalfaUserResponse>();
        foreach (var u in users)
        {
            var used = await capacityService.GetUsedCapacityAsync(u.Id);
            result.Add(ToResponse(u, used));
        }
        return result;
    }

    public async Task<SalfaUserResponse?> GetByIdAsync(Guid id)
    {
        var user = await db.SalfaUsers
            .Include(u => u.AppUser)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user is null) return null;

        var used = await capacityService.GetUsedCapacityAsync(id);
        return ToResponse(user, used);
    }

    public async Task<(bool Success, string[] Errors)> CreateAsync(CreateSalfaUserRequest request)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();

        var appUser = new AppUser { UserName = request.Username };
        var identityResult = await userManager.CreateAsync(appUser, request.Password);

        if (!identityResult.Succeeded)
            return (false, identityResult.Errors.Select(e => e.Description).ToArray());

        await userManager.AddToRoleAsync(appUser, "User");

        var now = DateTime.UtcNow;
        db.SalfaUsers.Add(new SalfaUser
        {
            Id = Guid.NewGuid(),
            AppUserId = appUser.Id,
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            SalaryAmount = request.SalaryAmount,
            AccountStatus = SalfaUserStatus.Active,
            SuperQiUserId = string.Empty, // will be filled when Super Qi is integrated
            CreatedAt = now,
            UpdatedAt = now,
            LastSalarySyncAt = now
        });

        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return (true, []);
    }

    private static SalfaUserResponse ToResponse(SalfaUser u, decimal usedCapacity)
    {
        var max = u.SalaryAmount * 0.40m;
        return new SalfaUserResponse(
            u.Id,
            u.AppUser?.UserName ?? string.Empty,
            u.FullName,
            u.PhoneNumber,
            u.SalaryAmount,
            max,
            usedCapacity,
            max - usedCapacity,
            u.AccountStatus.ToString(),
            u.IsRestricted,
            u.RestrictionReason
        );
    }
}
