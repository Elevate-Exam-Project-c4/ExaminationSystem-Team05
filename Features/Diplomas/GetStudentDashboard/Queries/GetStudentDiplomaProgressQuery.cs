using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Queries;

internal sealed record GetStudentDiplomaProgressQuery(Guid StudentId)
    : IRequest<RequestResponse<IReadOnlyList<StudentDiplomaProgressDto>>>;
