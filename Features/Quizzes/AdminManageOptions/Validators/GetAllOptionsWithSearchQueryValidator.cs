using exam_system.Features.Quizzes.AdminManageOptions.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageOptions.Validators
{
    public class GetAllOptionsWithSearchQueryValidator : AbstractValidator<GetAllOptionsWithSearchQuery>
    {
        public GetAllOptionsWithSearchQueryValidator()
        {
            RuleFor(query => query.PageNumber).GreaterThanOrEqualTo(1);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);

            RuleFor(query => query)
                .Must(query =>
                    ((long)query.PageNumber - 1) * query.PageSize <= int.MaxValue)
                .When(query => query.PageNumber >= 1 && query.PageSize is >= 1 and <= 100)
                .WithMessage("Pagination offset exceeds the supported range.")
                .OverridePropertyName(nameof(GetAllOptionsWithSearchQuery.PageNumber));
        }
    }
}
