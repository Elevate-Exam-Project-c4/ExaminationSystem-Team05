using exam_system.Domain.Entities.Identity;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Commands
{
    public record ResetPasswordWithTokenCommand(Guid UserId, string Token, string NewPassword)
        : IRequest<RequestResponse>;
}
