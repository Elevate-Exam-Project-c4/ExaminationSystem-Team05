using exam_system.Features.Quizzes.AdminManageQuestions.DTO;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Queries
{
    public class GetQuestion : IRequest<RequestResponse<QuestionDto>>
    {
        public Guid QuestionId { get; }

        public GetQuestion(Guid questionId)
        {
            QuestionId = questionId;
        }

    }
}
