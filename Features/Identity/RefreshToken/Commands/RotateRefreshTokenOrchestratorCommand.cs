using System.Data;
using exam_system.Common.Behaviors;
using exam_system.Features.Identity.RefreshToken.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Commands;

public sealed record RotateRefreshTokenOrchestratorCommand(Guid TokenId, Guid UserId)
    : IRequest<RequestResponse<RotatedTokensResult>>, ITransactionalRequest
{
    public IsolationLevel? TransactionIsolationLevel => null;
}