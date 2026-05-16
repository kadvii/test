namespace QiSalfa.DTOs.SalfaUsers;

public record CreateSalfaUserRequest(
    string Username,
    string Password,
    string FullName,
    string PhoneNumber,
    decimal SalaryAmount
);
