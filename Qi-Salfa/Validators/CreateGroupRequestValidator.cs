using FluentValidation;
using QiSalfa.DTOs.Groups;

namespace QiSalfa.Validators;

public class CreateGroupRequestValidator : AbstractValidator<CreateGroupRequest>
{
    public CreateGroupRequestValidator()
    {
        RuleFor(x => x.GroupTemplateId).GreaterThan(0);
    }
}
