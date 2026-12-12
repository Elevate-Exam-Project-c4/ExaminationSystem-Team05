using exam_system.Features.Analytics.GetAdminDashboard.Orchestrators;
using exam_system.Features.Analytics.GetAdminDashboard.ViewModels;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Analytics.GetAdminDashboard.Controllers
{
    [Route("api/admin/dashboard")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator mediator = mediator;
        [HttpGet]
        public async Task<ActionResult<EndpointResponse<AdminDashboardViewModel>>> GetAdminDashboard(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new AdminDashboardOrchestrator(), cancellationToken);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, EndpointResponse<AdminDashboardViewModel>.
                    Fail(result.StatusCode, "Failed to Retrieve Dashboard", result.Errors));
            }
            var response = new AdminDashboardViewModel
            {
                TotalRegisteredUsers = result.Data!.TotalRegisteredUsers,
                ActiveUsersToday = result.Data!.ActiveUsersToday,
                TotalQuizzes = result.Data!.TotalQuizzes,
                TotalDiplomas = result.Data!.TotalDiplomas,
                TotalAttempts = result.Data!.TotalAttempts,
                OverallPassRate = result.Data!.OverallPassRate
            };
            return StatusCode(result.StatusCode, EndpointResponse<AdminDashboardViewModel>.Ok(response,result.StatusCode, "Dashboard Retrieved Successfully"));
        }
    }
}
