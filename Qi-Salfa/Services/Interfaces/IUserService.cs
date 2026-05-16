using QiSalfa.DTOs.Users;

namespace QiSalfa.Services.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserResponse>> GetAllAsync();
    Task<UserResponse?> GetByIdAsync(string id);
    Task<(bool Success, string[] Errors)> CreateAsync(CreateUserRequest request);
    Task<(bool Success, string[] Errors)> UpdateAsync(string id, UpdateUserRequest request);
    Task<bool> DeleteAsync(string id);
}
