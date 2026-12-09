using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Queries;

public record GetQuizPerformanceAnalyticsQuery(
    DateTime? StartDate,
    DateTime? EndDate,
    Guid? DiplomaId) : IRequest<RequestResponse<QuizPerformanceAnalyticsDto>>;
