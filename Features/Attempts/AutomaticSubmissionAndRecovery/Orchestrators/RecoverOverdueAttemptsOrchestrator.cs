using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators
{
    public sealed record RecoverOverdueAttemptsOrchestrator() : IRequest<RequestResponse>;
}
