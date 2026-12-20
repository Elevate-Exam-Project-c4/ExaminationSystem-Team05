using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries
{
    public record ValidateReplacementOptionsQuery(IReadOnlyList<Guid> OptionIds) : IRequest<RequestResponse>;
    
}
