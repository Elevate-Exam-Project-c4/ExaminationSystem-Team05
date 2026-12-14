using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Validators;

public class AdminCreateQuizCommandValidator : AbstractValidator<AdminCreateQuizCommand>
{
    public AdminCreateQuizCommandValidator()
    {
        RuleFor(x => x.AdminCreateQuizDTO.DiplomaId)
            .NotEmpty()
            .OverridePropertyName("DiplomaId");

        RuleFor(x => x.AdminCreateQuizDTO.Title)
            .NotEmpty()
            .Must(title => title is not null && title.Trim().Length >= 3)
            .WithMessage("Title must be at least 3 characters.")
            .Must(title => title is null || title.Trim().Length <= 200)
            .WithMessage("Title must not exceed 200 characters.")
            .OverridePropertyName("Title");

        RuleFor(x => x.AdminCreateQuizDTO.StartDate)
            .NotNull()
            .WithMessage("StartDate is required.")
            .Must(date => !date.HasValue || date.Value.Kind == DateTimeKind.Utc)
            .WithMessage("StartDate must be a UTC date/time.")
            .OverridePropertyName("StartDate");

        RuleFor(x => x.AdminCreateQuizDTO.EndDate)
            .NotNull()
            .WithMessage("EndDate is required.")
            .Must(date => !date.HasValue || date.Value.Kind == DateTimeKind.Utc)
            .WithMessage("EndDate must be a UTC date/time.")
            .OverridePropertyName("EndDate");

        RuleFor(x => x.AdminCreateQuizDTO)
            .Must(dto => dto.EndDate!.Value > dto.StartDate!.Value)
            .When(x =>
                x.AdminCreateQuizDTO.StartDate.HasValue &&
                x.AdminCreateQuizDTO.EndDate.HasValue &&
                x.AdminCreateQuizDTO.StartDate.Value.Kind == DateTimeKind.Utc &&
                x.AdminCreateQuizDTO.EndDate.Value.Kind == DateTimeKind.Utc)
            .WithMessage("EndDate must be strictly later than StartDate.")
            .OverridePropertyName("EndDate");

        RuleFor(x => x.AdminCreateQuizDTO.DurationMinutes)
            .GreaterThan(0)
            .OverridePropertyName("DurationMinutes");

        RuleFor(x => x.AdminCreateQuizDTO.PassScore)
            .InclusiveBetween(0m, 100m)
            .When(x => x.AdminCreateQuizDTO.PassScore.HasValue)
            .OverridePropertyName("PassScore");

        RuleFor(x => x.AdminCreateQuizDTO.MaximumAttempts)
            .GreaterThan(0)
            .When(x => x.AdminCreateQuizDTO.MaximumAttempts.HasValue)
            .OverridePropertyName("MaximumAttempts");
    }
}
