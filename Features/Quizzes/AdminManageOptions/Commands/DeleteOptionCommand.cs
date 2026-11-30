using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageOptions.Commands
{
    public record DeleteOptionCommand(Guid id) : IRequest<RequestResponse<bool>>;
    
}
