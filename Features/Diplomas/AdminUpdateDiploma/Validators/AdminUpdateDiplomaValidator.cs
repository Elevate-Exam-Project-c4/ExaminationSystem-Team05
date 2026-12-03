using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Validators
{
    public class AdminUpdateDiplomaValidator : AbstractValidator<AdminUpdateDiplomaCommand>
    {
        public AdminUpdateDiplomaValidator()
        {
            RuleFor(x => x.AdminUpdateDiplomaDTO.Title)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(200)
                .OverridePropertyName("Title");

            RuleFor(x => x.AdminUpdateDiplomaDTO.Description)
                .MaximumLength(1000)
                .OverridePropertyName("Description");

            RuleFor(x => x.AdminUpdateDiplomaDTO.DiplomaId)
                .NotEmpty()
                .OverridePropertyName("DiplomaId");
        }
    }
}