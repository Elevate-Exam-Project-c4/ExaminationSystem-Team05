using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Quizzes.AdminManageOptions.Dtos;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageOptions.Handlers
{
    public class DeleteOptionCommandHandler(IGenericRepository<Option> optionRepo,IUnitOfWork unitOfWork ) : IRequestHandler<DeleteOptionCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<Option> optionRepo = optionRepo;
        private readonly IUnitOfWork unitOfWork = unitOfWork;

        public async Task<RequestResponse<bool>> Handle(DeleteOptionCommand request, CancellationToken cancellationToken)
        {
            var Option = await optionRepo.GetByIdAsync(request.id, cancellationToken);

            
            if (Option is null || Option.IsDeleted)
            {
                return RequestResponse<bool>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.id)] = new[] { "Option not found" }
                });
            }

            var isInUse = await optionRepo.GetAll().AnyAsync(option => option.Id == request.id
            && option.QuestionOptions.Any(link => !link.IsDeleted && !link.Question.IsDeleted), cancellationToken);

            if (isInUse)
            {
                return RequestResponse<bool>.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.id)] = new[] { "This option is linked to an active question." }
                });
            }

            Option.IsDeleted = true;
            Option.DeletedAt = DateTime.UtcNow;
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<bool>.Ok(true);
        }
    }
}
