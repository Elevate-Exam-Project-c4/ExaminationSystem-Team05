using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTO;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries
{
    public record ViewQuizQuestionsQuery(Guid QuizId)
        : IRequest<RequestResponse<QuizQuestionConfigurationDto>>;
}
