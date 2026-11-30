using exam_system.Features.Quizzes.AdminManageOptions.Dtos;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageOptions.Commands
{
    public record UpdateOptionCommand(Guid id,string OptionText) : IRequest<RequestResponse<OptionDto>>;
    
}
