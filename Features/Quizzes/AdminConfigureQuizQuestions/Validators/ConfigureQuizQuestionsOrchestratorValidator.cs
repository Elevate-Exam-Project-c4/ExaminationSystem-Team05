using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Validators
{
    public class ConfigureQuizQuestionsOrchestratorValidator : AbstractValidator<ConfigureQuizQuestionsOrchestrator>
    {
        public ConfigureQuizQuestionsOrchestratorValidator()
        {
            RuleFor(x => x.QuizId)
               .NotEmpty().WithMessage("QuizId is required.");

            RuleFor(x => x.Questions)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Questions list is required.")
                .Must(questions => questions.All(q => q is not null && q.QuestionId != Guid.Empty))
                .WithMessage("All questions must have a valid QuestionId.")
                .Must(questions => questions.Select(q => q.QuestionId).Distinct().Count() == questions.Count)
                .WithMessage("Duplicate QuestionId values are not allowed.")
                .Must(questions => questions.Select(q => q.OrderIndex).Distinct().Count() == questions.Count)
                .WithMessage("OrderIndex values must be unique.")
                .Must(questions => questions.All(q => q.OrderIndex >= 0))
                .WithMessage("OrderIndex values must be non-negative.");
        }
    }
}
