using exam_system.Features.Attempts.StartAttempt.DTOs;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Commands
{
    public record CreateAttemptCommand(Guid StudentId, QuizStartDto Quiz, List<QuestionDto> Questions) : IRequest<CreatedAttemptDto>;
}
