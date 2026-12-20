using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminManageOptions.Validators
{
    public class UpdateOptionCommandValidator : AbstractValidator<UpdateOptionCommand>
    {
        public UpdateOptionCommandValidator()
        {
            RuleFor(command => command.OptionText).NotEmpty().WithMessage("Option Text is Required and Cannot be Empty");
        }
    }
}
