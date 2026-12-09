using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Identity.Login.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Login.Orchestrators;

public class LoginOrchestratorHandler(
    IMediator mediator,
    ILogger<LoginOrchestratorHandler> logger)
    : IRequestHandler<LoginCommand, RequestResponse<LoginResult>>
{
    private const string InvalidCredentials = "Invalid email or password";
    private const int MaxSessionAttempts = 3;

    public async Task<RequestResponse<LoginResult>> Handle(LoginCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim();

        var checkResponse = await mediator.Send(new CheckCredentialsQuery(email, request.Password), ct);
        if (!checkResponse.Success || checkResponse.Data is not { } check)
        {
            logger.LogError("Credential check failed unexpectedly (status {StatusCode})", checkResponse.StatusCode);
            return Fail(500, "Could not process login, please try again later");
        }

        if (!check.PasswordValid)
        {
            if (check.UserId is { } userId && !check.IsLocked)
            {
                var recorded = await mediator.Send(new RegisterFailedLoginCommand(userId), ct);
                if (!recorded.Success)
                    ReportUnrecordedFailedLogin(userId, recorded.StatusCode);
            }

           
            return Fail(401, InvalidCredentials);
        }

        if (check.IsLocked)
            return Fail(423, "Account is locked due to too many failed attempts. Try again later.");

        if (check.UserId is not { } verifiedUserId || check.SecurityStamp is not { } verifiedStamp)
        {
            logger.LogError("Password was valid but the credential check returned no account proof");
            return Fail(500, "Could not process login, please try again later");
        }

        for (var attempt = 1; attempt <= MaxSessionAttempts; attempt++)
        {
            var session = await mediator.Send(
                new CreateLoginSessionCommand(verifiedUserId, verifiedStamp), ct);

             if (session.Success || session.StatusCode != 409)
                return session;
        }

        return Fail(409, "Could not complete login, please try again");
    }

    private void ReportUnrecordedFailedLogin(Guid userId, int statusCode)
    {
        switch (statusCode)
        {
            case 404:
                // Account disappeared between the check and the increment, nothing to count
                logger.LogInformation("Failed login not recorded: account {UserId} no longer exists", userId);
                break;
            case 409:
                logger.LogWarning(
                    "Failed login NOT recorded for {UserId}: concurrency retries exhausted. Lockout may under-count under heavy contention",
                    userId);
                break;
            default:
                logger.LogError("Failed login NOT recorded for {UserId}: persistence error (status {StatusCode})",
                    userId, statusCode);
                break;
        }
    }

    private static RequestResponse<LoginResult> Fail(int status, string message) =>
        RequestResponse<LoginResult>.Fail(status, new Dictionary<string, string[]>
        {
            ["credentials"] = [message]
        });
}