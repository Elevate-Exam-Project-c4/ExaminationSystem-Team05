using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Login.Handlers;

public class RegisterFailedLoginCommandHandler(
    UserManager<ApplicationUser> userManager,
    AppDbContext db,
    ILogger<RegisterFailedLoginCommandHandler> logger)
    : IRequestHandler<RegisterFailedLoginCommand, RequestResponse>
{
    private const int MaxAttempts = 3;

    public async Task<RequestResponse> Handle(RegisterFailedLoginCommand request, CancellationToken ct)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            db.ChangeTracker.Clear(); 

            var user = await userManager.FindByIdAsync(request.UserId.ToString());
            if (user is null)
                return RequestResponse.Fail(404);


            if (user.LockoutEnd is not null && user.LockoutEnd > DateTimeOffset.UtcNow)
                return RequestResponse.Ok();

            var result = await userManager.AccessFailedAsync(user);
            if (result.Succeeded)
                return RequestResponse.Ok();

            if (!result.IsConcurrencyFailure())
                break;
        }

        logger.LogWarning("Could not record failed login for user {UserId}", request.UserId);
        return RequestResponse.Fail(409);
    }
}