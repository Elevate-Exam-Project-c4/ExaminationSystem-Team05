using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Commands
{
    public class CreateQuestion : IRequest<Guid>
    {
        public string Text { get; set; } = string.Empty;

        public string? Explanation { get; set; } 
    }
}
