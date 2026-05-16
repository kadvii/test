using QiSalfa.Models.Enums;

namespace QiSalfa.DTOs.Finance;

public record ManualFundTransactionRequest(
    EmergencyFundTransactionType Type,
    decimal Amount,
    string? Notes
);
