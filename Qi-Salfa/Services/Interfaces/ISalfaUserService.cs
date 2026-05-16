using QiSalfa.DTOs.SalfaUsers;

namespace QiSalfa.Services.Interfaces;

public interface ISalfaUserService
{
    Task<IEnumerable<SalfaUserResponse>> GetAllAsync();
    Task<SalfaUserResponse?> GetByIdAsync(Guid id);
    Task<(bool Success, string[] Errors)> CreateAsync(CreateSalfaUserRequest request);
}
