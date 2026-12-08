using exam_system.Features.Analytics.GetAdminDashboard.Dtos;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Analytics.GetAdminDashboard.Orchestrators
{
    public record AdminDashboardOrchestrator() : IRequest<RequestResponse<AdminDashboardDto>>;
    
}
