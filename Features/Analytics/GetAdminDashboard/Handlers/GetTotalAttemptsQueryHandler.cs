using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Analytics.GetAdminDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetAdminDashboard.Handlers
{
    public class GetTotalAttemptsQueryHandler(IGenericRepository<QuizAttempt> quizAttemptRepo) : IRequestHandler<GetTotalAttemptsQuery, RequestResponse<int>>
    {
        private readonly IGenericRepository<QuizAttempt> quizAttemptRepo = quizAttemptRepo;

        public async Task<RequestResponse<int>> Handle(GetTotalAttemptsQuery request, CancellationToken cancellationToken)
        {
            var totalAttempts = await quizAttemptRepo.GetAll().Where(a =>!a.IsDeleted).CountAsync(cancellationToken);
         

            return RequestResponse<int>.Ok(totalAttempts);

        }
    }
}
