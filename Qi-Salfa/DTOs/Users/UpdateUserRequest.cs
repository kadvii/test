namespace QiSalfa.DTOs.Users;

public record UpdateUserRequest(string? Username, string? CurrentPassword, string? NewPassword);
