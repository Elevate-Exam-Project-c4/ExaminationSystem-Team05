using exam_system.Features.Attempts.AnswerQuestion.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.AnswerQuestion.Validators
{
    public class SaveAnswerOrchestratorValidator : AbstractValidator<SaveAnswerOrchestrator>
    {
        public SaveAnswerOrchestratorValidator()
        {
            RuleFor(x => x.AttemptId)
                .NotEmpty().WithMessage("Attempt ID is required.");

            RuleFor(x => x.StudentId)
                .NotEmpty().WithMessage("Student ID is required.");

            RuleFor(x => x.QuestionId)
                .NotEmpty().WithMessage("Question ID is required.");

            RuleFor(x => x.SelectedOptionId)
                .Must(id => id!.Value != Guid.Empty)
                .When(x => x.SelectedOptionId is not null)
                .WithMessage("Selected option ID is invalid. Send null to clear or skip the answer.");

            RuleFor(x => x.ExpectedNavigationVersion)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Expected navigation version is required.");
        }
    }
}
