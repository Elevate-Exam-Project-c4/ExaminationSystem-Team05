using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Queries
{
    public record IsInResendCooldownQuery(Guid UserId) : IRequest<bool>;
}
