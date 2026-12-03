using exam_system.Features.Quizzes.AdminManageOptions.Dtos;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageOptions.Queries
{
    public record GetOptionByIdQuery(Guid id) : IRequest<RequestResponse<OptionDto>>;
   
}
