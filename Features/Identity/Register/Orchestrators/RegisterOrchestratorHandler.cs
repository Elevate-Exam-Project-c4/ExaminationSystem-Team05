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
        // 1) Prepare data
        var fullName = request.FullName.Trim();
        var email = request.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        // 2) Fast duplicate check (the unique index is the real guard against races)
        var exists = await mediator.Send(new EmailRegisteredQuery(email), ct);
        if (exists.Data)
            return Fail(409, "Email", "Email already registered");

        // 3) Create the pending student
        var created = await mediator.Send(
            new CreateStudentCommand(fullName, email, request.Password), ct);
        if (!created.Success)
            return RequestResponse<RegisterResponse>.Fail(created.StatusCode, created.Errors);

        // 4) Generate the OTP (the plain code lives in this variable only)
        var code = otpService.GenerateCode();
        var codeHash = otpService.HashCode(normalizedEmail, code);
        var expiresAt = DateTime.UtcNow.AddMinutes(otpSettings.Value.ExpiryMinutes);

        var otp = await mediator.Send(
            new CreateOtpCodeCommand(normalizedEmail, codeHash, expiresAt), ct);
        if (!otp.Success)
            return RequestResponse<RegisterResponse>.Fail(otp.StatusCode, otp.Errors);

        // 5) Send the email; a failure leaves the account Pending (resend via EXAM-3)
        var emailSent = true;
        try
        {
            await emailService.SendAsync(
                email, fullName, "Verify your email",
                OtpEmailTemplate.Verification(fullName, code, otpSettings.Value.ExpiryMinutes),
                ct);
        }
        catch (Exception ex)
        {
            emailSent = false;
            logger.LogError(ex, "Verification email failed for user {UserId}", created.Data);
        }

        // 6) Response: no password hash, no OTP
        return RequestResponse<RegisterResponse>.Ok(
            new RegisterResponse(created.Data, email, fullName, "Pending", emailSent),
            201);
    }

    private static RequestResponse<RegisterResponse> Fail(int code, string key, string message)
        => RequestResponse<RegisterResponse>.Fail(code,
            new Dictionary<string, string[]> { [key] = [message] });
}