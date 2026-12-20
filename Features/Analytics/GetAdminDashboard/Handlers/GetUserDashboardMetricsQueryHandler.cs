using exam_system.Domain.Entities.Identity;
using exam_system.Features.Analytics.GetAdminDashboard.Dtos;
using exam_system.Features.Analytics.GetAdminDashboard.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetAdminDashboard.Handlers
{
    public class GetUserDashboardMetricsQueryHandler(UserManager<ApplicationUser> userManager) : IRequestHandler<GetUserDashboardMetricsQuery, RequestResponse<UserDashboardMetricsDto>>
         
    {
        private readonly UserManager<ApplicationUser> userManager = userManager;

        public async Task<RequestResponse<UserDashboardMetricsDto>> Handle(GetUserDashboardMetricsQuery request, CancellationToken cancellationToken)
        {

            var TotalRegisteredUsers = await userManager.Users.Where(u=>!u.IsDeleted).CountAsync(cancellationToken);

            var utcToday = DateTime.UtcNow.Date;
            var Tomorrow = utcToday.AddDays(1);



            var ActiveUsersToday = await userManager.Users.Where(u => u.LastActivityAt >= utcToday && u.LastActivityAt < Tomorrow && !u.IsDeleted).CountAsync(cancellationToken);

           

            var UserMetrics = new UserDashboardMetricsDto(TotalRegisteredUsers,ActiveUsersToday);
            

            return RequestResponse<UserDashboardMetricsDto>.Ok(UserMetrics);
        }
    }
}
