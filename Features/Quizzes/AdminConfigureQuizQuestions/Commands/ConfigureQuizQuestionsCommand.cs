using exam_system.Common.Behaviors;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTO;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands
{
    public class ConfigureQuizQuestionsCommand : IRequest<RequestResponse<ConfigureQuizQuestionsResponseDto>>, ITransactionalRequest
    {
        public Guid QuizId { get; set; }
        public List<QuizQuestionItemDto> Questions { get; set; } = new();
    }
}
