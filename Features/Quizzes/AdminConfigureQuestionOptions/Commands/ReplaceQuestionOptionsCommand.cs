using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Commands
{
    public sealed record ReplaceQuestionOptionsCommand(Guid QuestionId,IReadOnlyList<QuestionOptionInput>Options) : IRequest<RequestResponse<Guid>>;

    public sealed record QuestionOptionInput(Guid OptionId,int OrderIndex,bool IsCorrect);
}
