using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Commands
{
    public class DetachQuestionOptions : IRequest<RequestResponse>
    {
        public Guid QuestionId { get; set; }
    }
}
