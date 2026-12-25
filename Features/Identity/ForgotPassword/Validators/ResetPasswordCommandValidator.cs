using exam_system.Common.Security;
using exam_system.Features.Identity.ForgotPassword.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.ForgotPassword.Validators
{
    public class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordOrchestrator>
    {

        public ResetPasswordCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(x => x.resetToken)
                .NotEmpty().WithMessage("Reset token is required.");
            RuleFor(x => x.NewPassword).MustBeValidPassword();
            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.NewPassword).WithMessage("Passwords do not match.");
        }
    }
}
