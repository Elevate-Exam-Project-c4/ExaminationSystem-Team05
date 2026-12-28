using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;
using exam_system.Features.Diplomas.GetStudentDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Handlers;

internal sealed class GetStudentAttemptActivityQueryHandler(IGenericRepository<QuizAttempt> attemptRepo)
    : IRequestHandler<GetStudentAttemptActivityQuery, RequestResponse<StudentAttemptActivityDto>>
{
    private const int RecentAttemptLimit = 10;

    public async Task<RequestResponse<StudentAttemptActivityDto>> Handle(
        GetStudentAttemptActivityQuery request, CancellationToken cancellationToken)
    {
        var attempts = attemptRepo.GetAll().Where(a => a.StudentId == request.StudentId && !a.IsDeleted);

        var totals = await attempts
            .Where(a => a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut)
            .Select(a => new
            {
                a.Score,
                a.Passed,
                a.StartTime,
                EndTime = a.SubmittedAt.HasValue && a.SubmittedAt.Value < a.Deadline
                    ? a.SubmittedAt
                    : a.SubmittedAt.HasValue || a.Status == AttemptStatus.TimedOut ? a.Deadline : (DateTime?)null
            })
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Count = g.Count(),
                AverageScore = g.Average(a => a.Score),
                PassedCount = g.Count(a => a.Passed == true),
                TimeSpentSeconds = g.Sum(a => a.EndTime.HasValue && a.EndTime.Value > a.StartTime
                    ? (long)EF.Functions.DateDiffSecond(a.StartTime, a.EndTime.Value)
                    : 0L)
            })
            .SingleOrDefaultAsync(cancellationToken);

        var metrics = totals is null
            ? new StudentAttemptMetricsDto(0, 0, 0, 0)
            : new StudentAttemptMetricsDto(
                totals.Count, totals.AverageScore ?? 0,
                100m * totals.PassedCount / totals.Count, totals.TimeSpentSeconds);

        var recent = await attempts
            .OrderByDescending(a => a.StartTime).ThenByDescending(a => a.Id)
            .Take(RecentAttemptLimit)
            .Select(a => new StudentRecentAttemptDto(
                a.Id, a.QuizId, a.QuizTitleSnapshot, a.Status, a.StartTime, a.SubmittedAt,
                a.Status == AttemptStatus.InProgress ? null : a.Score,
                a.Status == AttemptStatus.InProgress ? null : a.Passed))
            .ToListAsync(cancellationToken);

        return RequestResponse<StudentAttemptActivityDto>.Ok(new(metrics, recent));
    }
}
