using exam_system.Features.Analytics.GetAdminDashboard.Dtos;
using exam_system.Features.Analytics.GetAdminDashboard.Orchestrators;
using exam_system.Features.Analytics.GetAdminDashboard.Queries;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace exam_system.Features.Analytics.GetAdminDashboard.Handlers
{
    public class AdminDashboardOrchestratorHandler(IMediator mediator , IMemoryCache memoryCache) : IRequestHandler<AdminDashboardOrchestrator, RequestResponse<AdminDashboardDto>>
    {
        private readonly IMediator mediator = mediator;
        private readonly IMemoryCache memoryCache = memoryCache;

        public async Task<RequestResponse<AdminDashboardDto>> Handle(AdminDashboardOrchestrator request, CancellationToken cancellationToken)
        {
            
            if (memoryCache.TryGetValue("admin-dashboard", out AdminDashboardDto? cached) && cached is not null)
            {
                return RequestResponse<AdminDashboardDto>.Ok(cached);
            }

            var userMetricsResponse = await mediator.Send(new GetUserDashboardMetricsQuery(), cancellationToken);
            if (!userMetricsResponse.Success)
            {
                return RequestResponse<AdminDashboardDto>.Fail(userMetricsResponse.StatusCode, userMetricsResponse.Errors);
            }
            var totalQuizzesResponse = await mediator.Send(new GetTotalQuizzesQuery(), cancellationToken);
            if (!totalQuizzesResponse.Success)
            {
                return RequestResponse<AdminDashboardDto>.Fail(totalQuizzesResponse.StatusCode, totalQuizzesResponse.Errors);
            }
            var totalDiplomasResponse = await mediator.Send(new GetTotalDiplomasQuery(), cancellationToken);
            if (!totalDiplomasResponse.Success)
            {
                return RequestResponse<AdminDashboardDto>.Fail(totalDiplomasResponse.StatusCode, totalDiplomasResponse.Errors);
            }
            var totalAttemptsResponse = await mediator.Send(new GetTotalAttemptsQuery(), cancellationToken);
            if (!totalAttemptsResponse.Success)
            {
                return RequestResponse<AdminDashboardDto>.Fail(totalAttemptsResponse.StatusCode, totalAttemptsResponse.Errors);
            }



            var overallPassRateResponse = await mediator.Send(new GetOverallPassRateQuery(), cancellationToken);
            if (!overallPassRateResponse.Success)
            {
                return RequestResponse<AdminDashboardDto>.Fail(overallPassRateResponse.StatusCode, overallPassRateResponse.Errors);
            }

            if (userMetricsResponse.Data == null ||
               totalQuizzesResponse.Data == null ||
               totalDiplomasResponse.Data == null ||
               totalAttemptsResponse.Data == null ||
               overallPassRateResponse.Data == null)
            {
                return RequestResponse<AdminDashboardDto>.Fail(500);
            }


            var AdminDashboard = new AdminDashboardDto
            {
                ActiveUsersToday = userMetricsResponse.Data.ActiveUsersToday,
                TotalRegisteredUsers = userMetricsResponse.Data.TotalRegisteredUsers,
                TotalQuizzes = totalQuizzesResponse.Data,
                TotalDiplomas = totalDiplomasResponse.Data,
                TotalAttempts = totalAttemptsResponse.Data,
                OverallPassRate = overallPassRateResponse.Data
            };

            memoryCache.Set("admin-dashboard",AdminDashboard,TimeSpan.FromMinutes(5));

            return RequestResponse<AdminDashboardDto>.Ok(AdminDashboard);

        }
    }
}
