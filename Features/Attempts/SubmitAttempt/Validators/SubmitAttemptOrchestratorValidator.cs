using exam_system.Features.Attempts.SubmitAttempt.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.SubmitAttempt.Validators
{
    public sealed class SubmitAttemptOrchestratorValidator
           : AbstractValidator<SubmitAttemptOrchestrator>
    {
        public SubmitAttemptOrchestratorValidator()
        {
            RuleFor(x => x.AttemptId)
                .NotEmpty()
                .WithMessage("AttemptId is required.");

            RuleFor(x => x.StudentId)
                .NotEmpty()
                .WithMessage("StudentId is required.");
        }
    }
}
