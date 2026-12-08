using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Handlers
{
    public class ConfigureQuizQuestionsOrchestratorHandler(IMediator mediator)
        : IRequestHandler<ConfigureQuizQuestionsOrchestrator, RequestResponse<Guid>>
    {
        public async Task<RequestResponse<Guid>> Handle(
            ConfigureQuizQuestionsOrchestrator request, CancellationToken cancellationToken)
        {
            var questionIds = request.Questions.Select(q => q.QuestionId).ToArray();

            var questionsCheck = await mediator.Send(
                new ValidateQuizQuestionsQuery(questionIds), cancellationToken);

            if (!questionsCheck.Success)
            {
                return RequestResponse<Guid>.Fail(questionsCheck.StatusCode, questionsCheck.Errors);
            }

            return await mediator.Send(
                new ConfigureQuizQuestionsCommand(request.QuizId, request.Questions), cancellationToken);
        }
    }
}