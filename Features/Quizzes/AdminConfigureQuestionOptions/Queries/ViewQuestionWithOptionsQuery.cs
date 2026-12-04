using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Dtos;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries
{
    public record ViewQuestionWithOptionsQuery(Guid QuestionId) : IRequest<RequestResponse<QuestionOptionConfigurationDto>>;
    
}
