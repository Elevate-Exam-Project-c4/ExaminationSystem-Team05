using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Commands
{
    public class DeleteQuestion : IRequest<Guid>
    {
        public Guid QuestionId { get; set; }

        public DeleteQuestion(Guid questionId)
        {
            QuestionId = questionId;
        }
    }
}
