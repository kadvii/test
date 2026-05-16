namespace QiSalfa.DTOs.Users;

public record UserResponse(string Id, string Username, IList<string> Roles);
