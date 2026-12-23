using exam_system.Features.Attempts.StartAttempt.Queries;
using FluentValidation;

namespace exam_system.Features.Attempts.StartAttempt.Validators;

public sealed class GetCurrentAttemptQuestionQueryValidator : AbstractValidator<GetCurrentAttemptQuestionQuery>
{
    public GetCurrentAttemptQuestionQueryValidator()
    {
        RuleFor(x => x.AttemptId).NotEmpty();
        RuleFor(x => x.StudentId).NotEmpty();
    }
}
