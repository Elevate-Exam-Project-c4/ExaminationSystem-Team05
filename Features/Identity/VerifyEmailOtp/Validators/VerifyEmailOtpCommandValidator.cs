using exam_system.Features.Identity.VerifyEmailOtp.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.VerifyEmailOtp.Validators
{
    public class VerifyEmailOtpCommandValidator : AbstractValidator<VerifyEmailOtpCommand>
    {

        public VerifyEmailOtpCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(x => x.Otp)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("OTP is required.")
                .Matches(@"\A[0-9]{6}\z")
                .WithMessage("OTP must contain exactly six digits.");
        }
    }
}
