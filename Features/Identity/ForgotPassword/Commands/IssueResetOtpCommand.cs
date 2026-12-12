using exam_system.Domain.Entities.Identity;
using MediatR;

namespace exam_system.Features.Identity.ForgotPassword.Commands
{
    public record IssueResetOtpCommand(ApplicationUser User) : IRequest<string>;
}
