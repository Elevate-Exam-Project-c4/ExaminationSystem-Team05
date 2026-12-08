using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Handlers;

public sealed class ConfigureQuizQuestionsOrchestratorHandler(IMediator mediator)
    : IRequestHandler<ConfigureQuizQuestionsOrchestrator, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        ConfigureQuizQuestionsOrchestrator request, CancellationToken cancellationToken)
    {
        var editable = await mediator.Send(
            new CheckQuizMembershipEditableQuery(request.QuizId), cancellationToken);
        if (!editable.Success)
            return RequestResponse<Guid>.Fail(editable.StatusCode, editable.Errors);

        var ids = request.Questions.Select(q => q.QuestionId).ToList();
        var valid = await mediator.Send(
            new ValidateQuizMembershipQuestionIdsQuery(ids), cancellationToken);
        if (!valid.Success)
            return RequestResponse<Guid>.Fail(valid.StatusCode, valid.Errors);

        // Reuse master's safe two-phase replacement within this orchestrator's transaction.
        var replaced = await mediator.Send(
            new ReplaceQuizQuestionsCommand(request.QuizId, request.Questions.ToList()),
            cancellationToken);
        if (!replaced.Success)
            return RequestResponse<Guid>.Fail(replaced.StatusCode, replaced.Errors);

        return RequestResponse<Guid>.Ok(request.QuizId);
    }
}

