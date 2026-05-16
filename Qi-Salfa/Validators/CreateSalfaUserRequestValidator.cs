using FluentValidation;
using QiSalfa.DTOs.SalfaUsers;

namespace QiSalfa.Validators;

public class CreateSalfaUserRequestValidator : AbstractValidator<CreateSalfaUserRequest>
{
    public CreateSalfaUserRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.SalaryAmount).GreaterThan(0);
    }
}
