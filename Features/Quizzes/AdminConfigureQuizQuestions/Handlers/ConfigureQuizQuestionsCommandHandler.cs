using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTO;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Handlers;

// Retains the existing public request and its validation/transaction pipeline.
public sealed class ConfigureQuizQuestionsCommandHandler(IMediator mediator)
    : IRequestHandler<ConfigureQuizQuestionsCommand, RequestResponse<ConfigureQuizQuestionsResponseDto>>
{
    public async Task<RequestResponse<ConfigureQuizQuestionsResponseDto>> Handle(
        ConfigureQuizQuestionsCommand request, CancellationToken cancellationToken)
    {
        var editable = await mediator.Send(new CheckQuizMembershipEditableQuery(request.QuizId), cancellationToken);
        if (!editable.Success)
            return RequestResponse<ConfigureQuizQuestionsResponseDto>.Fail(editable.StatusCode, editable.Errors);

        var ids = request.Questions.Select(q => q.QuestionId).ToList();
        var valid = await mediator.Send(new ValidateQuizMembershipQuestionIdsQuery(ids), cancellationToken);
        if (!valid.Success)
            return RequestResponse<ConfigureQuizQuestionsResponseDto>.Fail(valid.StatusCode, valid.Errors);

        var replaced = await mediator.Send(new ReplaceQuizQuestionsCommand(request.QuizId, request.Questions), cancellationToken);
        if (!replaced.Success)
            return RequestResponse<ConfigureQuizQuestionsResponseDto>.Fail(replaced.StatusCode, replaced.Errors);

        return RequestResponse<ConfigureQuizQuestionsResponseDto>.Ok(new ConfigureQuizQuestionsResponseDto
        {
            QuizId = request.QuizId,
            ConfiguredQuestionsCount = request.Questions.Count,
            Questions = request.Questions.OrderBy(i => i.OrderIndex).ToList()
        });
    }
}
