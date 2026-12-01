using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Commands
{
    public class UpdateQuestion : IRequest<Guid>
    {
        public Guid QuestionId { get; set; }

        public string Text { get; set; } = string.Empty;
        public string? Explanation { get; set; }
    }
}
