using exam_system.Features.Quizzes.AdminManageQuestions.DTO;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Queries
{
    public class GetQuestion : IRequest<QuestionDto>
    {
        public Guid QuestionId { get; set; }

        public GetQuestion(Guid questionId)
        {
            QuestionId = questionId;
        }

    }
}
