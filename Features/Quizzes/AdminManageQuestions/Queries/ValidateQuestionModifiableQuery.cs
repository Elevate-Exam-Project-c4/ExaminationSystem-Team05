using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Queries
{
    public record ValidateQuestionModifiableQuery(Guid QuestionId, string Operation)
        : IRequest<RequestResponse>;
}
