using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Validators
{
    public class SearchQuestionsValidator : AbstractValidator<SearchQuestions>
    {
        public SearchQuestionsValidator()
        {
            RuleFor(x => x.page).GreaterThanOrEqualTo(1);

            RuleFor(x => x.pageSize).InclusiveBetween(1, 100);

            RuleFor(x => x)
                .Must(x => ((long)x.page - 1) * x.pageSize <= int.MaxValue)
                .WithMessage("The requested pagination offset is invalid.");
        }
    }
}
