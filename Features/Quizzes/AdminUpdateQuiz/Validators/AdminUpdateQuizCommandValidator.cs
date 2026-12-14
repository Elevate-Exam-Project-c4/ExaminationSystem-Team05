using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Validators;

public class AdminUpdateQuizCommandValidator : AbstractValidator<AdminUpdateQuizCommand>
{
    public AdminUpdateQuizCommandValidator()
    {
        RuleFor(x => x.AdminUpdateQuizDTO.QuizId)
            .NotEmpty()
            .OverridePropertyName("QuizId");

        RuleFor(x => x.AdminUpdateQuizDTO.Title)
            .NotEmpty()
            .Must(title => title is not null && title.Trim().Length >= 3)
            .WithMessage("Title must be at least 3 characters.")
            .Must(title => title is null || title.Trim().Length <= 200)
            .WithMessage("Title must not exceed 200 characters.")
            .OverridePropertyName("Title");

        RuleFor(x => x.AdminUpdateQuizDTO.StartDate)
            .NotNull()
            .WithMessage("StartDate is required.")
            .Must(date => !date.HasValue || date.Value.Kind == DateTimeKind.Utc)
            .WithMessage("StartDate must be a UTC date/time.")
            .OverridePropertyName("StartDate");

        RuleFor(x => x.AdminUpdateQuizDTO.EndDate)
            .NotNull()
            .WithMessage("EndDate is required.")
            .Must(date => !date.HasValue || date.Value.Kind == DateTimeKind.Utc)
            .WithMessage("EndDate must be a UTC date/time.")
            .OverridePropertyName("EndDate");

        RuleFor(x => x.AdminUpdateQuizDTO)
            .Must(dto => dto.EndDate!.Value > dto.StartDate!.Value)
            .When(x =>
                x.AdminUpdateQuizDTO.StartDate.HasValue &&
                x.AdminUpdateQuizDTO.EndDate.HasValue &&
                x.AdminUpdateQuizDTO.StartDate.Value.Kind == DateTimeKind.Utc &&
                x.AdminUpdateQuizDTO.EndDate.Value.Kind == DateTimeKind.Utc)
            .WithMessage("EndDate must be strictly later than StartDate.")
            .OverridePropertyName("EndDate");

        RuleFor(x => x.AdminUpdateQuizDTO.DurationMinutes)
            .GreaterThan(0)
            .OverridePropertyName("DurationMinutes");

        RuleFor(x => x.AdminUpdateQuizDTO.PassScore)
            .InclusiveBetween(0m, 100m)
            .OverridePropertyName("PassScore");

        RuleFor(x => x.AdminUpdateQuizDTO.MaximumAttempts)
            .GreaterThan(0)
            .When(x => x.AdminUpdateQuizDTO.MaximumAttempts.HasValue)
            .OverridePropertyName("MaximumAttempts");
    }
}
