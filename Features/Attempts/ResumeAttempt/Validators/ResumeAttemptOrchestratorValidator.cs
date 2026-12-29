using exam_system.Features.Attempts.ResumeAttempt.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.ResumeAttempt.Validators;

public sealed class ResumeAttemptOrchestratorValidator : AbstractValidator<ResumeAttemptOrchestrator>
{
    public ResumeAttemptOrchestratorValidator()
    {
        RuleFor(x => x.AttemptId).NotEmpty();
        RuleFor(x => x.StudentId).NotEmpty();
    }
}
