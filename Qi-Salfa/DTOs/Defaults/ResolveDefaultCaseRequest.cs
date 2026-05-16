using QiSalfa.Models.Enums;

namespace QiSalfa.DTOs.Defaults;

public record ResolveDefaultCaseRequest(
    ResolutionMethod Resolution,
    string? AdminNotes
);
