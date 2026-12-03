using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Validators
{
    public class SearchQuestionsValidator : AbstractValidator<SearchQuestions>
    {
        public SearchQuestionsValidator()
        {
            RuleFor(x => x.page).GreaterThan(0).WithMessage("Page number must be greater than 0.");
            RuleFor(x => x.pageSize).GreaterThan(0).WithMessage("Page size must be greater than 0.");
        }
    }
}
