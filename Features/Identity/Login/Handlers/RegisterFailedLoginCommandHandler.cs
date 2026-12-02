using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Login.Handlers;

public class RegisterFailedLoginCommandHandler(
    UserManager<ApplicationUser> userManager,
    IUnitOfWork unitOfWork,
    ILogger<RegisterFailedLoginCommandHandler> logger)
    : IRequestHandler<RegisterFailedLoginCommand, RequestResponse>
{
    private const int MaxAttempts = 5;

    public async Task<RequestResponse> Handle(RegisterFailedLoginCommand request, CancellationToken ct)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            unitOfWork.ClearChangeTracker();

            var user = await userManager.FindByIdAsync(request.UserId.ToString());
            if (user is null || user.IsDeleted)
                return RequestResponse.Fail(404);

            if (user.LockoutEnd is not null && user.LockoutEnd > DateTimeOffset.UtcNow)
                return RequestResponse.Ok();

            var result = await userManager.AccessFailedAsync(user);
            if (result.Succeeded)
                return RequestResponse.Ok();

            if (!result.IsConcurrencyFailure())
            {
                logger.LogError(
                    "Could not record failed login for user {UserId}. Identity error codes: {Codes}",
                    request.UserId, string.Join(", ", result.Errors.Select(e => e.Code)));
                return RequestResponse.Fail(500);
            }

            // Concurrent attempts hit the same row: back off briefly so they dont collide again
            if (attempt < MaxAttempts)
                await Task.Delay(Random.Shared.Next(10, 50), ct);
        }

        return RequestResponse.Fail(409);
    }
}