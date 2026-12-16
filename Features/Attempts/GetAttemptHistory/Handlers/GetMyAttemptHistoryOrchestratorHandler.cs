using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Orchestrators;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;
using exam_system.Features.Attempts.GetAttemptHistory.DTOs;
using exam_system.Features.Attempts.GetAttemptHistory.Orchestrators;
using exam_system.Features.Attempts.GetAttemptHistory.Queries;
using exam_system.Features.Identity.GetCurrentUser.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.GetAttemptHistory.Handlers
{
    public class GetMyAttemptHistoryOrchestratorHandler :
         IRequestHandler<
       GetMyAttemptHistoryOrchestrator,
       RequestResponse<PaginatedResult<AttemptHistoryDTO>>>
    {
        private readonly IMediator _mediator;

        public GetMyAttemptHistoryOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<RequestResponse<PaginatedResult<AttemptHistoryDTO>>> Handle(GetMyAttemptHistoryOrchestrator request, CancellationToken cancellationToken)
        {
            var studentResponse = await _mediator.Send(new GetCurrentUserIdQuery(), cancellationToken);
            if (!studentResponse.Success)
            {
                IDictionary<string, string[]> errors = new Dictionary<string, string[]>
                {
                    { "Unauthorized", new string[] { "Current user ID could not be identified." } }

                };
                return RequestResponse<PaginatedResult<AttemptHistoryDTO>>.Fail(401, errors);

            }

            var overdueResult = await _mediator.Send(new GetOverAttemptsQuery(studentResponse.Data), cancellationToken);

            if (!overdueResult.Success || overdueResult.Data is null)
                return RequestResponse<PaginatedResult<AttemptHistoryDTO>>.Fail(
                    overdueResult.Success ? 500 : overdueResult.StatusCode,
                    overdueResult.Errors);

            foreach (var attemptId in overdueResult.Data)
            {
                var finalized = await _mediator.Send(
                    new FinalizeExpiredAttemptOrchestrator(attemptId),
                    cancellationToken);

                // A missing/deleted attempt is an intentional skip; any other failure is surfaced.
                if (!finalized.Success && finalized.StatusCode != 404)
                    return RequestResponse<PaginatedResult<AttemptHistoryDTO>>.Fail(
                        finalized.StatusCode, finalized.Errors);
            }

            var query = new GetMyAttemptHistoryQuery(studentResponse.Data, request.PageNumber, request.PageSize);
            return await _mediator.Send(query, cancellationToken);
        }
    }
}

