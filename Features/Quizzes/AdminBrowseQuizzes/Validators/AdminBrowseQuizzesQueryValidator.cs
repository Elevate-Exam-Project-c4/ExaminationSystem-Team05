using exam_system.Features.Quizzes.AdminBrowseQuizzes.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.Validators;

public sealed class AdminBrowseQuizzesQueryValidator : AbstractValidator<AdminBrowseQuizzesQuery>
{
    public AdminBrowseQuizzesQueryValidator()
    {
        RuleFor(q => q.DiplomaId)
            .Must(id => id != Guid.Empty)
            .WithMessage("Diploma ID cannot be empty.");

        RuleFor(q => q.Status)
            .Must(status => !status.HasValue || Enum.IsDefined(status.Value))
            .WithMessage("Status must be Draft or Published.");

        RuleFor(q => q.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);

        RuleFor(q => q)
            .Must(q => ((long)q.PageNumber - 1) * q.PageSize <= int.MaxValue)
            .When(q => q.PageNumber >= 1 && q.PageSize is >= 1 and <= 100)
            .WithMessage("Pagination offset exceeds the supported range.")
            .OverridePropertyName(nameof(AdminBrowseQuizzesQuery.PageNumber));
    }
}
