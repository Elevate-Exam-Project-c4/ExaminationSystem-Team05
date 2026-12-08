using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries
{
    public record ValidateQuizQuestionsQuery(IReadOnlyList<Guid> QuestionIds)
         : IRequest<RequestResponse>;
}
