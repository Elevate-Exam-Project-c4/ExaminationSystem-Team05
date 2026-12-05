using MediatR;

namespace exam_system.Features.Quizzes.AdminManageQuestions.DTO
{
    public class CreateQuestionDto : IRequest<Guid>
    {
        public string Text { get; set; } = string.Empty;
        public string? Explanation { get; set; } = string.Empty;
       
    } 
}

