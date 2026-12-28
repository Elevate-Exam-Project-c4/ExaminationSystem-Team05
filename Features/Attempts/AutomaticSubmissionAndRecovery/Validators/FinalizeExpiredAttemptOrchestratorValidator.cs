using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Validators
{
    public sealed class FinalizeExpiredAttemptOrchestratorValidator
          : AbstractValidator<FinalizeExpiredAttemptOrchestrator>
    {
        public FinalizeExpiredAttemptOrchestratorValidator()
        {
            RuleFor(x => x.AttemptId)
                .NotEmpty()
                .WithMessage("AttemptId is required.");
        }
    }
}
