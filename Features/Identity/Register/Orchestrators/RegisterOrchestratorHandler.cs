using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Identity.Register.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Email;
using exam_system.Features.Shared.OTP;
using MediatR;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Identity.Register.Orchestrators;

public class RegisterOrchestratorHandler(
    IMediator mediator,
    IOtpService otpService,
    IEmailService emailService,
    IOptions<OtpSettings> otpSettings,
    ILogger<RegisterOrchestratorHandler> logger)
    : IRequestHandler<RegisterOrchestratorCommand, RequestResponse<RegisterResponse>>
{
    public async Task<RequestResponse<RegisterResponse>> Handle(
        RegisterOrchestratorCommand request, CancellationToken ct)
    {
        //  Prepare data
        var fullName = request.FullName.Trim();
        var email = request.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        //  Fast duplicate check
        var exists = await mediator.Send(new EmailRegisteredQuery(email), ct);
        if (!exists.Success)
            return RequestResponse<RegisterResponse>.Fail(exists.StatusCode, exists.Errors);

        if (exists.Data)
            return Fail(409, "Email", "Email already registered");

        //  Generate the OTP (the plain code lives in this variable only)
        var code = otpService.GenerateCode();
        var codeHash = otpService.HashCode(normalizedEmail, code);
        var expiresAt = DateTime.UtcNow.AddMinutes(otpSettings.Value.ExpiryMinutes);

        //  Transactional part
        var created = await mediator.Send(
            new RegisterAccountOrchestrator(
                fullName, email, request.Password, normalizedEmail, codeHash, expiresAt), ct);
        if (!created.Success)
            return RequestResponse<RegisterResponse>.Fail(created.StatusCode, created.Errors);

        //  Send the email AFTER the commit; a failure leaves the account Pending
        var emailSent = true;
        try
        {
            await emailService.SendAsync(
                email, fullName, "Verify your email",
                OtpEmailTemplate.Verification(fullName, code, otpSettings.Value.ExpiryMinutes),
                ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            emailSent = false;
            logger.LogError(ex, "Verification email failed for user {UserId}", created.Data);
        }

        //  Response: no password hash, no OTP
        return RequestResponse<RegisterResponse>.Ok(
            new RegisterResponse(created.Data, email, fullName, "Pending", emailSent),
            201);
    }

    private static RequestResponse<RegisterResponse> Fail(int code, string key, string message)
        => RequestResponse<RegisterResponse>.Fail(code,
            new Dictionary<string, string[]> { [key] = [message] });
}