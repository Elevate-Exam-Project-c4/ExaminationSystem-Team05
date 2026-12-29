using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.StartAttempt.Validators;

public sealed class StartQuizAttemptOrchestratorValidator : AbstractValidator<StartQuizAttemptOrchestrator>
{
    public StartQuizAttemptOrchestratorValidator()
    {
        RuleFor(x => x.QuizId).NotEmpty();
        RuleFor(x => x.StudentId).NotEmpty();
    }
}
