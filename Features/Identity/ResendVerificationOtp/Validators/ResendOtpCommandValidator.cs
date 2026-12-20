using exam_system.Features.Identity.ResendVerificationOtp.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.ResendVerificationOtp.Validators
{
    public class ResendOtpCommandValidator : AbstractValidator<ResendOtpCommand>
    {

        public ResendOtpCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.")
                .MaximumLength(256).WithMessage("Email must not exceed 256 characters.");
        }
    }
}
