using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Handlers
{
    public class ReplaceQuestionOptionsOrchestratorHandler(IMediator mediator): IRequestHandler<ReplaceQuestionOptionsOrchestrator, RequestResponse<Guid>>
    {
        public async Task<RequestResponse<Guid>> Handle(ReplaceQuestionOptionsOrchestrator request,CancellationToken cancellationToken)
        {
            var optionIds = request.Options.Select(choice => choice.OptionId).ToArray();

            var optionsCheck = await mediator.Send(new ValidateReplacementOptionsQuery(optionIds),cancellationToken);

            if (!optionsCheck.Success)
            {
                return RequestResponse<Guid>.Fail(optionsCheck.StatusCode, optionsCheck.Errors);
            }

            return await mediator.Send(new ReplaceQuestionOptionsCommand(request.QuestionId, request.Options),cancellationToken);
        }
    }
}
