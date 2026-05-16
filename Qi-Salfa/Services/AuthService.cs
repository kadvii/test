using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QiSalfa.Data;
using QiSalfa.DTOs.Auth;
using QiSalfa.DTOs.SalfaUsers;
using QiSalfa.Models;
using QiSalfa.Models.Enums;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Services;

public class AuthService(
    UserManager<AppUser> userManager,
    IConfiguration configuration,
    AppDbContext db) : IAuthService
{
    public const string SalfaUserIdClaim = "salfa_user_id";

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, string requiredRole)
    {
        var user = await userManager.FindByNameAsync(request.Username);
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
            return null;

        if (!await userManager.IsInRoleAsync(user, requiredRole))
            return null;

        Guid? salfaUserId = null;
        if (requiredRole == "User")
        {
            var salfaUser = await db.SalfaUsers
                .FirstOrDefaultAsync(u => u.AppUserId == user.Id);
            salfaUserId = salfaUser?.Id;
        }

        return GenerateToken(user, requiredRole, salfaUserId);
    }

    public async Task<(AuthResponse? Response, string[] Errors)> RegisterAsync(RegisterRequest request)
    {
        if (await userManager.FindByNameAsync(request.Username) is not null)
            return (null, ["Username is already taken"]);

        await using var transaction = await db.Database.BeginTransactionAsync();

        var appUser = new AppUser { UserName = request.Username };
        var result = await userManager.CreateAsync(appUser, request.Password);

        if (!result.Succeeded)
            return (null, result.Errors.Select(e => e.Description).ToArray());

        await userManager.AddToRoleAsync(appUser, "User");

        var now = DateTime.UtcNow;
        var salfaUser = new SalfaUser
        {
            Id = Guid.NewGuid(),
            AppUserId = appUser.Id,
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            SalaryAmount = request.SalaryAmount,
            AccountStatus = SalfaUserStatus.Active,
            SuperQiUserId = string.Empty,
            CreatedAt = now,
            UpdatedAt = now,
            LastSalarySyncAt = now
        };

        db.SalfaUsers.Add(salfaUser);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return (GenerateToken(appUser, "User", salfaUser.Id), []);
    }

    private AuthResponse GenerateToken(AppUser user, string role, Guid? salfaUserId)
    {
        var jwtSettings = configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
        var expires = DateTime.UtcNow.AddDays(int.Parse(jwtSettings["ExpiryDays"]!));

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.UniqueName, user.UserName!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.Role, role)
        };

        if (salfaUserId.HasValue)
            claims.Add(new Claim(SalfaUserIdClaim, salfaUserId.Value.ToString()));

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new AuthResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            user.UserName!,
            role,
            expires
        );
    }
}
