using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageOptions.Handlers
{
    public class UpdateOptionCommandHandler(IGenericRepository<Option> optionRepo,
        IUnitOfWork unitOfWork) : IRequestHandler<UpdateOptionCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<Option> optionRepo = optionRepo;
        private readonly IUnitOfWork unitOfWork = unitOfWork;

        public async Task<RequestResponse<Guid>> Handle(UpdateOptionCommand request, CancellationToken cancellationToken)
        {


            var Option = await optionRepo.GetByIdAsync(request.id, cancellationToken);
          

            if (Option is null || Option.IsDeleted)
            {
                return RequestResponse<Guid>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.id)] = new[] { "Option not found or has been deleted" }
                });
            }
          

            var isInUse = await optionRepo.GetAll().AnyAsync(option => option.Id == request.id
            && option.QuestionOptions.Any(link => !link.IsDeleted && !link.Question.IsDeleted), cancellationToken);

            if (isInUse)
            {
                return RequestResponse<Guid>.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.id)] = new[] { "This option is linked to an active question and Cannot be Updated." }
                });
            }

           


            Option.Text = request.OptionText;
            Option.UpdatedAt = DateTime.UtcNow;

            
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse<Guid>.Ok(Option.Id);
        }
    }
}
