using exam_system.Features.Attempts.SubmitAttempt.Queries;
using FluentValidation;

namespace exam_system.Features.Attempts.SubmitAttempt.Validators
{
    public sealed class GetAttemptSubmissionSummaryQueryValidator
        : AbstractValidator<GetAttemptSubmissionSummaryQuery>
    {
        public GetAttemptSubmissionSummaryQueryValidator()
        {
            RuleFor(x => x.AttemptId)
                .NotEmpty()
                .WithMessage("AttemptId is required.");

            RuleFor(x => x.StudentId)
                .NotEmpty()
                .WithMessage("StudentId is required.");
        }
    }
}
