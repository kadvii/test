namespace QiSalfa.DTOs.Auth;

public record RegisterRequest(
    string Username,
    string Password,
    string FullName,
    string PhoneNumber,
    decimal SalaryAmount
);
