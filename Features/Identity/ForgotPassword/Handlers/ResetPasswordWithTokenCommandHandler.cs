using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.ForgotPassword.Commands;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.ForgotPassword.Handlers
{
    public class ResetPasswordWithTokenCommandHandler(UserManager<ApplicationUser> userManager)
        : IRequestHandler<ResetPasswordWithTokenCommand, RequestResponse>
    {
        public async Task<RequestResponse> Handle(ResetPasswordWithTokenCommand request, CancellationToken ct)
        {
            var user = await userManager.FindByIdAsync(request.UserId.ToString());
            if(user is null)
                return RequestResponse.Fail(StatusCodes.Status404NotFound,
                    new Dictionary<string, string[]>
                    {
                    { "UserId",  ["User not found" ] }
                    });

            var result = await userManager.ResetPasswordAsync(
                user, request.Token, request.NewPassword);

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
