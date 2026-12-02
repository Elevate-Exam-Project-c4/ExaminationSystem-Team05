using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOS;
using exam_system.Features.Identity.Login.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Login.Orchestrators;

public class LoginOrchestratorHandler(IMediator mediator)
    : IRequestHandler<LoginCommand, RequestResponse<LoginResult>>
{
    private const string InvalidCredentials = "Invalid email or password";
    private const int MaxSessionAttempts = 3;

    public async Task<RequestResponse<LoginResult>> Handle(LoginCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim();

        var check = (await mediator.Send(new CheckCredentialsQuery(email, request.Password), ct)).Data!;

        if (!check.PasswordValid)
        {
            if (check.UserId is { } userId && !check.IsLocked)
                await mediator.Send(new RegisterFailedLoginCommand(userId), ct); 
            return Fail(401, InvalidCredentials);
        }


        if (check.IsLocked)
            return Fail(423, "Account is locked due to too many failed attempts. Try again later.");


        for (var attempt = 1; attempt <= MaxSessionAttempts; attempt++)
        {
            var session = await mediator.Send(new CreateLoginSessionCommand(check.UserId!.Value), ct);

            if (session.Success || session.StatusCode != 409)
                return session; 
        }

        return Fail(409, "Could not complete login, please try again");
    }

    private static RequestResponse<LoginResult> Fail(int status, string message) =>
        RequestResponse<LoginResult>.Fail(status, new Dictionary<string, string[]>
        {
            ["credentials"] = [message]
        });
}