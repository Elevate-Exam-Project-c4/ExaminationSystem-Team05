using exam_system.Domain.Entities.Identity;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Queries
{
    public record GetLatestResetOtpQuery(Guid UserId) : IRequest<PasswordResetOtp?>;

}
