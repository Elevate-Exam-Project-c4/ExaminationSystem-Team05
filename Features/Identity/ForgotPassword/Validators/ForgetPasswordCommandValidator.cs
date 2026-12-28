using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using FluentValidation;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Validators
{
    public class ForgetPasswordCommandValidator : AbstractValidator<ForgetPasswordOrchestrator>
    {
        public ForgetPasswordCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
        }

    }
}
