using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Quizzes.AdminManageOptions.Dtos;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageOptions.Handlers
{
    public class UpdateOptionCommandHandler(IGenericRepository<Option> optionRepo,IUnitOfWork unitOfWork) : IRequestHandler<UpdateOptionCommand, RequestResponse<OptionDto>>
    {
        private readonly IGenericRepository<Option> optionRepo = optionRepo;
        private readonly IUnitOfWork unitOfWork = unitOfWork;

        public async Task<RequestResponse<OptionDto>> Handle(UpdateOptionCommand request, CancellationToken cancellationToken)
        {
            var Option = await optionRepo.GetByIdAsync(request.id);
            if (Option is null || Option.IsDeleted)
            {
                return RequestResponse<OptionDto>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.id)] = new[] { "Option not found or has been deleted" }
                });
            }
            var OptionDto = new OptionDto
            {
               Text = Option.Text 
            };

            Option.Text = OptionDto.Text;
            
            await unitOfWork.SaveChangesAsync();

            return RequestResponse<OptionDto>.Ok(OptionDto);
        }
    }
}
