using exam_system.Features.Attempts.NavigateQuizQuestions.Enums;
using exam_system.Features.Attempts.NavigateQuizQuestions.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.Validators;

public sealed class NavigateQuestionOrchestratorValidator : AbstractValidator<NavigateQuestionOrchestrator>
{
    public NavigateQuestionOrchestratorValidator()
    {
        RuleFor(x => x.AttemptId).NotEmpty();
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.CurrentQuestionId).NotEmpty();
        RuleFor(x => x.ExpectedNavigationVersion).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Action).IsInEnum();

        RuleFor(x => x.TargetQuestionNumber).NotNull().GreaterThan(0)
            .When(x => x.Action == NavigationAction.Revisit);

        RuleFor(x => x.TargetQuestionNumber).Null()
            .When(x => x.Action is NavigationAction.Next or NavigationAction.Previous)
            .WithMessage("A target question number is only accepted for Revisit.");
    }
}
