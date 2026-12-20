using exam_system.Features.Analytics.SearchAttempts.Queries;
using FluentValidation;

namespace exam_system.Features.Analytics.SearchAttempts.Validators;

public class SearchAttemptsQueryValidator : AbstractValidator<SearchAttemptsQuery>
{
    public SearchAttemptsQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x)
            .Must(x => ((long)x.PageNumber - 1) * x.PageSize <= int.MaxValue)
            .When(x => x.PageNumber >= 1 && x.PageSize is >= 1 and <= 100)
            .WithMessage("Pagination offset exceeds the supported range.")
            .OverridePropertyName(nameof(SearchAttemptsQuery.PageNumber));

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue);

        RuleFor(x => x.SortDirection)
            .Must(dir =>
                string.Equals(dir, "asc", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("SortDirection must be either 'asc' or 'desc'.");
    }
}
