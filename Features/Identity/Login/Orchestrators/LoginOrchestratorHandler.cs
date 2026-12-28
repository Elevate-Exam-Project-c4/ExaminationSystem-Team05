using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Identity.Login.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.TokenService;
using MediatR;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Identity.Login.Orchestrators;

public class LoginOrchestratorHandler(
    IMediator mediator,
    IOptions<JwtSettings> jwtSettings,
    ILogger<LoginOrchestratorHandler> logger)
    : IRequestHandler<LoginOrchestrator, RequestResponse<LoginResult>>
{
    private const string InvalidCredentials = "Invalid email or password";
    private const int MaxSessionAttempts = 3;

    public async Task<RequestResponse<LoginResult>> Handle(LoginOrchestrator request, CancellationToken ct)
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

        // complete the successful login in ONE transaction
        // (session update + refresh token + access token), retry on concurrency conflicts only
        CompleteLoginSessionResult? completed = null;
        var lastStatus = 409;

        for (var attempt = 1; attempt <= MaxSessionAttempts; attempt++)
        {
            var result = await mediator.Send(
                new CompleteLoginSessionOrchestratorCommand(verifiedUserId, verifiedStamp), ct);

            if (result.Success && result.Data is { } data)
            {
                completed = data;
                break;
            }

            lastStatus = result.StatusCode;
            if (result.StatusCode != 409)
                return RequestResponse<LoginResult>.Fail(result.StatusCode, result.Errors);
        }

        if (completed is null)
            return Fail(lastStatus, "Could not complete login, please try again");

        var session = completed.User;
        var user = new UserInfoDto(session.UserId, session.Email, session.FullName, session.Role);
        var response = new LoginResponse(
            completed.AccessToken, user, jwtSettings.Value.AccessTokenMinutes * 60);

        return RequestResponse<LoginResult>.Ok(
            new LoginResult(response, completed.RawRefreshToken, completed.RefreshTokenExpiresAt));
    }

    private void ReportUnrecordedFailedLogin(Guid userId, int statusCode)
    {
        switch (statusCode)
        {
            case 404:
                logger.LogInformation(
                    "Failed login not recorded: account {UserId} no longer exists", userId);
                break;

            case 409:
                logger.LogWarning(
                    "Failed login counter update conflicted for {UserId}", userId);
                break;

            default:
                logger.LogError(
                    "Failed login counter update failed for {UserId} (status {StatusCode})",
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