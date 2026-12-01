using exam_system.Features.Diplomas.AdminCreateDiploma.ViewModels;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Validators
{
    public class AdminCreateDiplomaValidator
        : AbstractValidator<AdminCreateDiplomaViewModel>
    {
        public AdminCreateDiplomaValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(1000);
        }
    }
}