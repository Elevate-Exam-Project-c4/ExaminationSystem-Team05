using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Validators
{
    public class DeleteQuestionValidator : AbstractValidator<DeleteQuestion>
    {
        public DeleteQuestionValidator()
        {
            RuleFor(x => x.QuestionId)
                .NotEmpty().WithMessage("Question ID is required.");
        }
    }
}
