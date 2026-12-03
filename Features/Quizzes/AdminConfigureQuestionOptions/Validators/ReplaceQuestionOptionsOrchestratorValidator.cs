using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Validators
{
    public class ReplaceQuestionOptionsOrchestratorValidator : AbstractValidator<ReplaceQuestionOptionsOrchestrator>
    {
        public ReplaceQuestionOptionsOrchestratorValidator()
        {
            RuleFor(command => command.Options)
           .Cascade(CascadeMode.Stop)
           .NotNull()
           .WithMessage("Options are required.")
           .Must(options => options.Count >= 2)
           .WithMessage("Select at least two options.")
           .Must(options => options.All(option => option is not null))
           .WithMessage("Each option entry must be provided.")
           .Must(options => options.Select(option => option.OptionId)
               .Distinct().Count() == options.Count)
           .WithMessage("Each option can appear only once.")
           .Must(options => options.Select(option => option.OrderIndex)
               .Distinct().Count() == options.Count)
           .WithMessage("Each option must have a unique order index.")
           .Must(options => options.Count(option => option.IsCorrect) == 1)
           .WithMessage("Mark exactly one option as correct.");

            RuleForEach(command => command.Options).ChildRules(option =>
            {
                option.RuleFor(choice => choice.OptionId).NotEmpty();
                option.RuleFor(choice => choice.OrderIndex).GreaterThanOrEqualTo(0);
            });
        }
    }
}
