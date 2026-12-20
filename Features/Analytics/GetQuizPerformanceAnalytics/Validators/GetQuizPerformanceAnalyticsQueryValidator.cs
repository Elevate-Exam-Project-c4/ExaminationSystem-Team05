using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Queries;
using FluentValidation;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Validators;

public class GetQuizPerformanceAnalyticsQueryValidator : AbstractValidator<GetQuizPerformanceAnalyticsQuery>
{
    public GetQuizPerformanceAnalyticsQueryValidator()
    {
        When(x => x.StartDate.HasValue && x.EndDate.HasValue, () =>
        {
            RuleFor(x => x)
                .Must(x => x.StartDate!.Value < x.EndDate!.Value)
                .WithName("DateRange")
                .WithMessage("StartDateUtc must be earlier than EndDateUtc.");
        });
    }
}
