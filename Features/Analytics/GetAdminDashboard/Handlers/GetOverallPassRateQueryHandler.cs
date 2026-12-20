using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Analytics.GetAdminDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetAdminDashboard.Handlers
{
    public class GetOverallPassRateQueryHandler(IGenericRepository<QuizAttempt> quizAttemptRepo) : IRequestHandler<GetOverallPassRateQuery, RequestResponse<decimal>>
    {
        private readonly IGenericRepository<QuizAttempt> quizAttemptRepo = quizAttemptRepo;

        public async Task<RequestResponse<decimal>> Handle(GetOverallPassRateQuery request, CancellationToken cancellationToken)
        {
            var completedAttempts = quizAttemptRepo.GetAll()
                .Where(a =>(a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut)
                &&!a.IsDeleted);

            var totalCompletedAttempts = await completedAttempts
                .CountAsync(cancellationToken);

            var passedCompletedAttempts = await completedAttempts
                .CountAsync(a => a.Passed == true, cancellationToken);

            var overallPassRate = totalCompletedAttempts > 0
                ? (decimal)passedCompletedAttempts / totalCompletedAttempts *100m
                : 0m;

            return RequestResponse<decimal>.Ok(overallPassRate);

        }
    }
}
