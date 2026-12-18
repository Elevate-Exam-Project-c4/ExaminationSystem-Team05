using exam_system.Features.Identity.Login.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.Login.Validators
{
    public class LoginCommandValidator : AbstractValidator<LoginOrchestrator>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty();
        }
    }
}
