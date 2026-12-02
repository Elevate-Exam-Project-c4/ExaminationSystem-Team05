using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using FluentValidation;
using MediatR;

namespace exam_system.Features.Quizzes.AdminManageOptions.Handlers
{
    public class CreateOptionCommandHandler(IUnitOfWork unitOfWork,
        IValidator<CreateOptionCommand> validator
        ,IGenericRepository<Option> optionRepo) : IRequestHandler<CreateOptionCommand, RequestResponse<Guid>>
    {
        private readonly IUnitOfWork unitOfWork = unitOfWork;
        private readonly IValidator<CreateOptionCommand> validator = validator;
        private readonly IGenericRepository<Option> optionRepo = optionRepo;

        public async Task<RequestResponse<Guid>> Handle(CreateOptionCommand request, CancellationToken cancellationToken)
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
            {
                return RequestResponse<Guid>.Fail(400, validation.ToDictionary());
            }

            var Option = new Option
            {
             Text = request.OptionText
            };
            
            await optionRepo.AddAsync(Option, cancellationToken);
            
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<Guid>.Ok(data:Option.Id, statusCode: 201);
        }
    }
}
