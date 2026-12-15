using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using FluentValidation;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Validators
{
    public sealed class ValidateAttemptExpiredQueryValidator
            : AbstractValidator<ValidateAttemptExpiredQuery>
    {
        public ValidateAttemptExpiredQueryValidator()
        {
            RuleFor(x => x.AttemptId)
                .NotEmpty()
                .WithMessage("AttemptId is required.");
        }
    }
}
