using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Validators
{
    public class AdminCreateDiplomaValidator
        : AbstractValidator<AdminCreateDiplomaCommand>
    {
        public AdminCreateDiplomaValidator()
        {
            RuleFor(x => x.Title)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(title => title.Trim().Length is >= 3 and <= 200)
                .WithMessage("Title must contain 3 to 200 characters after trimming.");

            RuleFor(x => x.Description)
                .MaximumLength(1000);
        }
    }
}