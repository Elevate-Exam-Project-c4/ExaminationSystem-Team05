using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Orchestrators;

public sealed record GetStudentDashboardOrchestrator(Guid StudentId)
    : IRequest<RequestResponse<StudentDashboardDto>>;
