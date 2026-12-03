using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Register.Commands;

public sealed record CreateOtpCodeCommand(
    string NormalizedEmail,
    string CodeHash,
    DateTime ExpiresAt,
    bool IsResend = false)
    : IRequest<RequestResponse>;