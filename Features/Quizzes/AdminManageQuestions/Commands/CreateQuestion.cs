using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Commands
{
    public class CreateQuestion : IRequest<RequestResponse<Guid>>
    {
        public string Text { get; set; } = string.Empty;
        public string? Explanation { get; set; }
    }
}