using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageOptions.Dtos;
using exam_system.Features.Quizzes.AdminManageOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageOptions.Handlers
{
    public class GetOptionByIdQueryHandler(IGenericRepository<Option> optionRepo) : IRequestHandler<GetOptionByIdQuery, RequestResponse<OptionDto>>
    {
        private readonly IGenericRepository<Option> optionRepo = optionRepo;

        public async Task<RequestResponse<OptionDto>> Handle(GetOptionByIdQuery request, CancellationToken cancellationToken)
        {
            var Option = await optionRepo.GetByIdAsync(request.id, cancellationToken);

            if(Option == null || Option.IsDeleted)
            {
                return RequestResponse<OptionDto>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.id)] = new[] { "Option not found" }
                });
            }
            var OptionDto = new OptionDto
            {
                Id = Option.Id,
                Text = Option.Text
            };
            return RequestResponse<OptionDto>.Ok(OptionDto);
        }
    }
}
