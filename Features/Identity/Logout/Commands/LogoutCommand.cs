using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Logout.Commands;

public sealed record LogoutCommand(string? RefreshToken) : IRequest<RequestResponse>;