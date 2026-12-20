using exam_system.Features.Analytics.GetAdminAttemptDetail.Queries;
using FluentValidation;

namespace exam_system.Features.Analytics.GetAdminAttemptDetail.Validators;

public class GetAdminAttemptDetailQueryValidator : AbstractValidator<GetAdminAttemptDetailQuery>
{
    public GetAdminAttemptDetailQueryValidator()
    {
        RuleFor(x => x.AttemptId)
            .NotEmpty();
    }
}
