using System.Data;
using exam_system.Common.Behaviors;
using exam_system.Features.Identity.RefreshToken.DTOS;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Commands;

public sealed record RotateRefreshTokenCommand(Guid TokenId, Guid UserId)
    : IRequest<RequestResponse<AuthResult>>, ITransactionalRequest
{
    public IsolationLevel? TransactionIsolationLevel => null;
}