using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Commands;

public sealed record RevokeUserTokensCommand(Guid UserId)
    : IRequest<RequestResponse<bool>>;