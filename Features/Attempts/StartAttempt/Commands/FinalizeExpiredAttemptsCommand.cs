using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Commands;
public record FinalizeExpiredAttemptsCommand(Guid? StudentId) : IRequest;
