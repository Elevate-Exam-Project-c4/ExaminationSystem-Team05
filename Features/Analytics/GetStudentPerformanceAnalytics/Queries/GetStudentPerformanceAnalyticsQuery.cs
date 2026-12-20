using exam_system.Features.Analytics.GetStudentPerformanceAnalytics.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Analytics.GetStudentPerformanceAnalytics.Queries
{
    public record GetStudentPerformanceAnalyticsQuery(DateTime? StartDate, DateTime? EndDate, Guid? DiplomaId) : IRequest<RequestResponse<StudentPerformanceAnalyticsDto>>;
 

}
