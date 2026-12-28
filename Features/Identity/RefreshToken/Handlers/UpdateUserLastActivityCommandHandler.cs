using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.RefreshToken.Handlers;

public class UpdateUserLastActivityCommandHandler(
    UserManager<ApplicationUser> userManager,
    ILogger<UpdateUserLastActivityCommandHandler> logger)
    : IRequestHandler<UpdateUserLastActivityCommand, RequestResponse<bool>>
{
    public async Task<RequestResponse<bool>> Handle(UpdateUserLastActivityCommand request, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null)
            return RefreshTokenErrors.Unauthorized<bool>();

        user.LastActivityAt = DateTime.UtcNow;

        var update = await userManager.UpdateAsync(user);
        if (update.Succeeded)
            return RequestResponse<bool>.Ok(true);

        if (update.IsConcurrencyFailure())
            return RefreshTokenErrors.Conflict<bool>();

        logger.LogError(
            "Could not update activity for account {UserId} during refresh. Identity error codes: {Codes}",
            user.Id, string.Join(", ", update.Errors.Select(e => e.Code)));

        return RefreshTokenErrors.ServerError<bool>();
    }
}