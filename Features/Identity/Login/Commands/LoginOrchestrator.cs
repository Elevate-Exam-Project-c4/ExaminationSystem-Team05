using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Login.Commands
{
    public record LoginOrchestrator(
        string Email,
        string Password
        ) : IRequest<RequestResponse<LoginResult>>;
}
