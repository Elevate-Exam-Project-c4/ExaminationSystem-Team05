using exam_system.Common.Enums;
using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminPublishQuiz.Queries;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Handlers;

public sealed class PublishQuizOrchestratorHandler(IMediator mediator)
    : IRequestHandler<PublishQuizOrchestrator, RequestResponse<QuizReadinessDto>>
{
    public async Task<RequestResponse<QuizReadinessDto>> Handle(
        PublishQuizOrchestrator request, CancellationToken cancellationToken)
    {
        var state = await mediator.Send(new GetQuizPublicationStateQuery(request.QuizId), cancellationToken);

        if (!state.Success)
            return RequestResponse<QuizReadinessDto>.Fail(state.StatusCode, state.Errors);

        var check = await mediator.Send(new CheckQuizReadinessQueryOrchestrator(request.QuizId), cancellationToken);

        if (!check.Success)
            return RequestResponse<QuizReadinessDto>.Fail(check.StatusCode, check.Errors);

        if (check.Data is null)
            return RequestResponse<QuizReadinessDto>.Fail(500);

        // Repeating a completed publication must not update its timestamps.
        if (state.Data == QuizStatus.Published)
            return RequestResponse<QuizReadinessDto>.Ok(check.Data);

        if (!check.Data.IsReady)
            return new RequestResponse<QuizReadinessDto>
            {
                StatusCode = 409,
                Success = false,
                Data = check.Data,
                Errors = new Dictionary<string, string[]>
                {
                    [nameof(request.QuizId)] = ["Quiz is not ready for publication."]
                }
            };

        var publish = await mediator.Send(new PublishQuizCommand(request.QuizId), cancellationToken);

        if (!publish.Success)
            return RequestResponse<QuizReadinessDto>.Fail(publish.StatusCode, publish.Errors);

        return RequestResponse<QuizReadinessDto>.Ok(check.Data with { Status = QuizStatus.Published });
    }
}
