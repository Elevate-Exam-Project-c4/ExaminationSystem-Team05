using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Analytics.GetAdminDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetAdminDashboard.Handlers
{
    public class GetTotalQuizzesQueryHandler(IGenericRepository<Quiz> quizRepo) : IRequestHandler<GetTotalQuizzesQuery, RequestResponse<int>>
    {
        private readonly IGenericRepository<Quiz> quizRepo = quizRepo;

        public async Task<RequestResponse<int>> Handle(GetTotalQuizzesQuery request, CancellationToken cancellationToken)
        {
            var totalQuizzes = await quizRepo.GetAll().Where(q => !q.IsDeleted).CountAsync(cancellationToken);
            return RequestResponse<int>.Ok(totalQuizzes);
        }
    
    }
}
