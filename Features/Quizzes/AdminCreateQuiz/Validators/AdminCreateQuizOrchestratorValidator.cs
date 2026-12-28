using exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Validators;

public class AdminCreateQuizOrchestratorValidator : AbstractValidator<AdminCreateQuizOrchestrator>
{
    public AdminCreateQuizOrchestratorValidator()
    {
        RuleFor(x => x.DiplomaId)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .Must(title => title is not null && title.Trim().Length >= 3)
            .WithMessage("Title must be at least 3 characters.")
            .Must(title => title is null || title.Trim().Length <= 200)
            .WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.StartDate)
            .NotNull()
            .WithMessage("StartDate is required.")
            .Must(date => !date.HasValue || date.Value.Kind == DateTimeKind.Utc)
            .WithMessage("StartDate must be a UTC date/time.");

        RuleFor(x => x.EndDate)
            .NotNull()
            .WithMessage("EndDate is required.")
            .Must(date => !date.HasValue || date.Value.Kind == DateTimeKind.Utc)
            .WithMessage("EndDate must be a UTC date/time.");

        RuleFor(x => x)
            .Must(cmd => cmd.EndDate!.Value > cmd.StartDate!.Value)
            .When(x =>
                x.StartDate.HasValue &&
                x.EndDate.HasValue &&
                x.StartDate.Value.Kind == DateTimeKind.Utc &&
                x.EndDate.Value.Kind == DateTimeKind.Utc)
            .WithMessage("EndDate must be strictly later than StartDate.")
            .OverridePropertyName(nameof(AdminCreateQuizOrchestrator.EndDate));

        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0);

        RuleFor(x => x.PassScore)
            .InclusiveBetween(0m, 100m)
            .When(x => x.PassScore.HasValue);

        RuleFor(x => x.MaximumAttempts)
            .GreaterThan(0)
            .When(x => x.MaximumAttempts.HasValue);
    }
}
