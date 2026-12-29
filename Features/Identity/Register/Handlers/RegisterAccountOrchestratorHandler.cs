using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Register.Handlers;

public class RegisterAccountOrchestratorHandler(IMediator mediator)
    : IRequestHandler<RegisterAccountOrchestrator, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        RegisterAccountOrchestrator request, CancellationToken ct)
    {
        var created = await mediator.Send(
            new CreateStudentCommand(request.FullName, request.Email, request.Password), ct);
        if (!created.Success)
            return created;

        var otp = await mediator.Send(
            new CreateOtpCodeCommand(request.NormalizedEmail, request.CodeHash, request.ExpiresAt), ct);
        if (!otp.Success)
            return RequestResponse<Guid>.Fail(otp.StatusCode, otp.Errors);

        return created;
    }
}