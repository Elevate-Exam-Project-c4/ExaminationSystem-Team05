using exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries;
using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Handlers;

public class AdminCreateQuizOrchestratorHandler(IMediator mediator)
    : IRequestHandler<AdminCreateQuizOrchestrator, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        AdminCreateQuizOrchestrator request,
        CancellationToken cancellationToken)
    {
        var diplomaResult = await mediator.Send(
            new AdminGetDiplomaDetailsQuery(request.DiplomaId),
            cancellationToken);

        if (!diplomaResult.Success)
        {
            return RequestResponse<Guid>.Fail(
                diplomaResult.StatusCode,
                diplomaResult.Errors);
        }

        var command = new AdminCreateQuizCommand(
            request.DiplomaId,
            request.Title,
            request.Instructions,
            request.StartDate,
            request.EndDate,
            request.DurationMinutes,
            request.PassScore,
            request.MaximumAttempts);

        return await mediator.Send(command, cancellationToken);
    }
}
