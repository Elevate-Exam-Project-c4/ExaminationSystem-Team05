using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.ForgotPassword.DTOS.Handlers
{
    public class ResetPasswordWithTokenCommandHandler(UserManager<ApplicationUser> userManager)
        : IRequestHandler<ResetPasswordWithTokenCommand, RequestResponse>
    {
        public async Task<RequestResponse> Handle(ResetPasswordWithTokenCommand request, CancellationToken ct)
        {
            var result = await userManager.ResetPasswordAsync(
                request.User, request.Token, request.NewPassword);

            if (result.Succeeded)
                return RequestResponse.Ok();

            // token problem -> generic message
            if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.InvalidToken)))
                return RequestResponse.Fail(StatusCodes.Status400BadRequest,
                    new Dictionary<string, string[]>
                    {
                    { "ResetToken",  ["Invalid or expired reset token" ] }
                    });

            // password policy problems
            return RequestResponse.Fail(StatusCodes.Status400BadRequest,
                new Dictionary<string, string[]>
                {
                { "NewPassword", result.Errors.Select(e => e.Description).ToArray() }
                });
        }
    }
}
