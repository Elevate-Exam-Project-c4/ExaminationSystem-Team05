using exam_system.Features.Attempts.GetAttemptHistory.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.GetAttemptHistory.Validators;

public class GetMyAttemptHistoryOrchestratorValidator : AbstractValidator<GetMyAttemptHistoryOrchestrator>
{
    public GetMyAttemptHistoryOrchestratorValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x)
            .Must(x => ((long)x.PageNumber - 1) * x.PageSize <= int.MaxValue)
            .WithMessage("Pagination offset exceeds the maximum supported value.");
    }
}
