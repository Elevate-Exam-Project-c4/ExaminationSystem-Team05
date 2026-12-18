using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Identity.Login.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Features.Shared.Token;
using MediatR;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;

namespace exam_system.Features.Identity.Login.Orchestrators;

public class LoginOrchestratorHandler(
    IMediator mediator,
    IJwtService jwtService,
    IRefreshTokenService refreshTokenService,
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

        // 1) create the login session (retry on concurrency conflicts only)
        LoginSessionResult? sessionData = null;
        var lastStatus = 409;

        for (var attempt = 1; attempt <= MaxSessionAttempts; attempt++)
        {
            var session = await mediator.Send(
                new CreateLoginSessionCommand(verifiedUserId, verifiedStamp), ct);

            if (session.Success && session.Data is { } data)
            {
                sessionData = data;
                break;
            }

            lastStatus = session.StatusCode;
            if (session.StatusCode != 409)
                return Fail(session.StatusCode, MessageFor(session.StatusCode));
        }

        if (sessionData is null)
            return Fail(lastStatus, "Could not complete login, please try again");

        // 2) generate the refresh token (pure, no persistence) and store only its hash
        var refresh = refreshTokenService.Generate();
        var hashed = refreshTokenService.Hash(refresh.Token);

        var stored = await mediator.Send(
            new CreateRefreshTokenCommand(sessionData.UserId, hashed, refresh.ExpiresAt), ct);

        if (!stored.Success)
        {
            logger.LogError("Could not store refresh token for {UserId} (status {StatusCode})",
                sessionData.UserId, stored.StatusCode);
            return Fail(500, "Could not complete login, please try again later");
        }

        // 3) generate the access token
       
        var accessToken = jwtService.GenerateAccessToken
              (sessionData.UserId, sessionData.Email, sessionData.FullName, sessionData.Role);

        var user = new UserInfoDto(sessionData.UserId, sessionData.Email, sessionData.FullName, sessionData.Role);
        var response = new LoginResponse(accessToken, user, jwtSettings.Value.AccessTokenMinutes * 60);

        return RequestResponse<LoginResult>.Ok(
            new LoginResult(response, refresh.Token, refresh.ExpiresAt));
    }

    private static string MessageFor(int status) => status switch
    {
        401 => InvalidCredentials,
        423 => "Account is locked due to too many failed attempts. Try again later.",
        403 => "Email verification is required before you can log in",
        _ => "Could not complete login, please try again later"
    };

    private void ReportUnrecordedFailedLogin(Guid userId, int statusCode)
    {
        // unchanged
    }

    private static RequestResponse<LoginResult> Fail(int status, string message) =>
        RequestResponse<LoginResult>.Fail(status, new Dictionary<string, string[]>
        {
            ["credentials"] = [message]
        });
}