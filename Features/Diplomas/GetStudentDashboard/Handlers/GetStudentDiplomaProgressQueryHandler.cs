using exam_system.Common.Enums;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;
using exam_system.Features.Diplomas.GetStudentDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Handlers;

internal sealed class GetStudentDiplomaProgressQueryHandler(IGenericRepository<Enrollment> enrollmentRepo)
    : IRequestHandler<GetStudentDiplomaProgressQuery, RequestResponse<IReadOnlyList<StudentDiplomaProgressDto>>>
{
    public async Task<RequestResponse<IReadOnlyList<StudentDiplomaProgressDto>>> Handle(
        GetStudentDiplomaProgressQuery request, CancellationToken cancellationToken)
    {
        var enrollments = await enrollmentRepo.GetAll()
            .Where(e => e.StudentId == request.StudentId && !e.IsDeleted && !e.Diploma.IsDeleted)
            .OrderBy(e => e.Diploma.Title).ThenBy(e => e.DiplomaId)
            .Select(e => new
            {
                e.DiplomaId,
                e.Diploma.Title,
                Quizzes = e.Diploma.Quizzes
                    .Where(q => !q.IsDeleted && q.Status == QuizStatus.Published)
                    .OrderBy(q => q.Title).ThenBy(q => q.Id)
                    .Select(q => new
                    {
                        q.Id,
                        q.Title,
                        Attempts = q.Attempts.Where(a => a.StudentId == request.StudentId && !a.IsDeleted
                            && (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut))
                    })
                    .Select(q => new StudentQuizProgressDto(
                        q.Id, q.Title, q.Attempts.Max(a => a.Score),
                        q.Attempts.Any(), q.Attempts.Any(a => a.Passed == true)))
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        var diplomas = enrollments.Select(e =>
        {
            var total = e.Quizzes.Count;
            var passed = e.Quizzes.Count(q => q.IsPassed);
            return new StudentDiplomaProgressDto(
                e.DiplomaId, e.Title, total, e.Quizzes.Count(q => q.IsAttempted),
                passed, total > 0 && passed == total, e.Quizzes);
        }).ToList();

        return RequestResponse<IReadOnlyList<StudentDiplomaProgressDto>>.Ok(diplomas);
    }
}
