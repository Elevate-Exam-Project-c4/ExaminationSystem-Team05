using exam_system.Features.Diplomas.AdminUpdateDiploma.ViewModels;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Validators
{
    public class AdminUpdateDiplomaValidator: AbstractValidator<AdminUpdateDiplomaViewModel>
    {
        public AdminUpdateDiplomaValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(1000);

            RuleFor(x => x.DiplomaId)
                .NotEmpty();
        }
    }
}