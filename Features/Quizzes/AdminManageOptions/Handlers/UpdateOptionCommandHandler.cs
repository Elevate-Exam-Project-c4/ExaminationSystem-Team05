using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Quizzes.AdminManageOptions.Dtos;
using exam_system.Features.Quizzes.AdminManageOptions.Validators;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageOptions.Handlers
{
    public class UpdateOptionCommandHandler(IGenericRepository<Option> optionRepo,
        IValidator<UpdateOptionCommand> validator,
        IUnitOfWork unitOfWork) : IRequestHandler<UpdateOptionCommand, RequestResponse<OptionDto>>
    {
        private readonly IGenericRepository<Option> optionRepo = optionRepo;
        private readonly IValidator<UpdateOptionCommand> validator = validator;
        private readonly IUnitOfWork unitOfWork = unitOfWork;

        public async Task<RequestResponse<OptionDto>> Handle(UpdateOptionCommand request, CancellationToken cancellationToken)
        {

            var validation = await validator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
            {
                return RequestResponse<OptionDto>.Fail(400, validation.ToDictionary());
            }

            var Option = await optionRepo.GetByIdAsync(request.id);
          

            if (Option is null || Option.IsDeleted)
            {
                return RequestResponse<OptionDto>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.id)] = new[] { "Option not found or has been deleted" }
                });
            }
          

            var isInUse = await optionRepo.GetAll().AnyAsync(option => option.Id == request.id
            && option.QuestionOptions.Any(link => !link.IsDeleted && !link.Question.IsDeleted));

            if (isInUse)
            {
                return RequestResponse<OptionDto>.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.id)] = new[] { "This option is linked to an active question and Cannot be Updated." }
                });
            }

           


            Option.Text = request.OptionText;
            Option.UpdatedAt = DateTime.UtcNow;

            var OptionDto = new OptionDto
            {
                Id = Option.Id,
                Text = Option.Text
            };
            await unitOfWork.SaveChangesAsync();

            return RequestResponse<OptionDto>.Ok(OptionDto);
        }
    }
}
