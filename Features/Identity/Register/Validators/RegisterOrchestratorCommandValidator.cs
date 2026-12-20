using exam_system.Common.Security;
using exam_system.Features.Identity.Register.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.Register.Validators;

public class RegisterOrchestratorCommandValidator
    : AbstractValidator<RegisterOrchestratorCommand>
{
    public RegisterOrchestratorCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .Must(n => n is null || (n.Trim().Length >= 2 && n.Trim().Length <= 100))
            .WithMessage("Full name must be between 2 and 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters.")
            .EmailAddress().WithMessage("Email format is invalid.");

        RuleFor(x => x.Password).MustBeValidPassword();
    }
}