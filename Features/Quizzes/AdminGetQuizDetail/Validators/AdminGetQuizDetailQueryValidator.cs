using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Validators;

public class AdminGetQuizDetailQueryValidator : AbstractValidator<AdminGetQuizDetailQuery>
{
    public AdminGetQuizDetailQueryValidator()
    {
        RuleFor(x => x.QuizId)
            .NotEmpty();
    }
}
