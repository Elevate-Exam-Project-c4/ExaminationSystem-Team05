using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Validators
{
    public class AdminCreateDiplomaValidator
        : AbstractValidator<AdminCreateDiplomaCommand>
    {
        public AdminCreateDiplomaValidator()
        {
            RuleFor(x => x.AdminCreateDiplomaDTO.Title)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(200)
                .OverridePropertyName("Title");

            RuleFor(x => x.AdminCreateDiplomaDTO.Description)
                .MaximumLength(1000)
                .OverridePropertyName("Description");
        }
    }
}