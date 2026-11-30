using exam_system.Common.Behaviors;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Register.Commands;

public record RegisterOrchestratorCommand(
    string FullName,
    string Email,
    string Password) : IRequest<RequestResponse<RegisterResponse>>, ITransactionalRequest;