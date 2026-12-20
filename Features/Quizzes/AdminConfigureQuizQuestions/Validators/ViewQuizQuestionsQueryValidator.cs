using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Validators
{
    public class ViewQuizQuestionsQueryValidator : AbstractValidator<ViewQuizQuestionsQuery>
    {
        public ViewQuizQuestionsQueryValidator()
        {
            RuleFor(x => x.QuizId)
                .NotEmpty().WithMessage("QuizId is required.");
        }
    }
}
