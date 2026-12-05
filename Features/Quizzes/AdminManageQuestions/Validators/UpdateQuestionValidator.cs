using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Validators
{
    public class UpdateQuestionValidator : AbstractValidator<UpdateQuestion>
    {
        public UpdateQuestionValidator()
        {
            RuleFor(x=>x.Text)
                .NotEmpty().WithMessage("Question text is required.")
                .MaximumLength(500).WithMessage("Question text cannot exceed 500 characters.");
            RuleFor(x => x.Explanation)
                .MaximumLength(500).WithMessage("Explanation cannot exceed 500 characters.");
            RuleFor(x => x.QuestionId)
                .NotEmpty().WithMessage("Question ID is required.");
        }
    }
}
