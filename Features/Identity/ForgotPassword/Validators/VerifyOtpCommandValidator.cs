using FluentValidation;
using exam_system.Features.Identity.ForgotPassword.Commands;

namespace exam_system.Features.Identity.ForgotPassword.Validators
{
    public class VerifyResetCodeCommandValidator : AbstractValidator<VerifyResetCodeOrchestrator>
    {
        public VerifyResetCodeCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Code is required.")
                .Matches("^[0-9]{6}$").WithMessage("Code must be exactly 6 digits.");
        }
    }
}