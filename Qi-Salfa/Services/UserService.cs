using Microsoft.AspNetCore.Identity;
using QiSalfa.DTOs.Users;
using QiSalfa.Models;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Services;

public class UserService(UserManager<AppUser> userManager) : IUserService
{
    public async Task<IEnumerable<UserResponse>> GetAllAsync()
    {
        var users = userManager.Users.ToList();
        var result = new List<UserResponse>();
        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            result.Add(new UserResponse(user.Id, user.UserName!, roles));
        }
        return result;
    }

    public async Task<UserResponse?> GetByIdAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return null;
        var roles = await userManager.GetRolesAsync(user);
        return new UserResponse(user.Id, user.UserName!, roles);
    }

    public async Task<(bool Success, string[] Errors)> CreateAsync(CreateUserRequest request)
    {
        var user = new AppUser { UserName = request.Username };
        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return (false, result.Errors.Select(e => e.Description).ToArray());

        var roleResult = await userManager.AddToRoleAsync(user, request.Role);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            return (false, roleResult.Errors.Select(e => e.Description).ToArray());
        }

        return (true, []);
    }

    public async Task<(bool Success, string[] Errors)> UpdateAsync(string id, UpdateUserRequest request)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return (false, ["User not found"]);

        if (!string.IsNullOrWhiteSpace(request.Username))
        {
            var setUsername = await userManager.SetUserNameAsync(user, request.Username);
            if (!setUsername.Succeeded)
                return (false, setUsername.Errors.Select(e => e.Description).ToArray());
        }

        if (!string.IsNullOrWhiteSpace(request.NewPassword))
        {
            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
                return (false, ["Current password is required to set a new password"]);

            var changePassword = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!changePassword.Succeeded)
                return (false, changePassword.Errors.Select(e => e.Description).ToArray());
        }

        return (true, []);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return false;
        var result = await userManager.DeleteAsync(user);
        return result.Succeeded;
    }
}
