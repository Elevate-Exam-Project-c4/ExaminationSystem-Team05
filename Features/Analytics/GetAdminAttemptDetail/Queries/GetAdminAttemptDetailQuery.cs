using exam_system.Features.Analytics.GetAdminAttemptDetail.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Analytics.GetAdminAttemptDetail.Queries;

public record GetAdminAttemptDetailQuery(Guid AttemptId) : IRequest<RequestResponse<AdminAttemptDetailDto>>;
