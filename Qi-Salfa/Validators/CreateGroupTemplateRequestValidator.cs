using FluentValidation;
using QiSalfa.DTOs.GroupTemplates;

namespace QiSalfa.Validators;

public class CreateGroupTemplateRequestValidator : AbstractValidator<CreateGroupTemplateRequest>
{
    private static readonly decimal[] ValidAmounts = [500_000, 1_000_000, 5_000_000, 10_000_000, 15_000_000, 20_000_000, 25_000_000];
    private static readonly int[] ValidDurations = [10, 18, 24];

    // Combos excluded because installment exceeds realistic salary range
    private static readonly (decimal Amount, int Duration)[] InvalidCombos =
    [
        (15_000_000, 10),
        (20_000_000, 10),
        (20_000_000, 18),
        (25_000_000, 10),
        (25_000_000, 18),
    ];

    public CreateGroupTemplateRequestValidator()
    {
        RuleFor(x => x.TotalAmount)
            .Must(a => ValidAmounts.Contains(a))
            .WithMessage($"TotalAmount must be one of: {string.Join(", ", ValidAmounts)}");

        RuleFor(x => x.DurationMonths)
            .Must(d => ValidDurations.Contains(d))
            .WithMessage("DurationMonths must be 10, 18, or 24");

        RuleFor(x => x)
            .Must(x => !InvalidCombos.Contains((x.TotalAmount, x.DurationMonths)))
            .WithMessage("This amount/duration combination is not offered (installment would exceed realistic salary range)");
    }
}
