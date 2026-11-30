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
        }
    }
}
