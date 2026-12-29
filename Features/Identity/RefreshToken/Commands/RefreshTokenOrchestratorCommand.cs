using exam_system.Features.Identity.RefreshToken.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Commands
{
    public sealed record RefreshTokenOrchestratorCommand(string RefreshToken) 
        : IRequest<RequestResponse<AuthResult>>;

}
