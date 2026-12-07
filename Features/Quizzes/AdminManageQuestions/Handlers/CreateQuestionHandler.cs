using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageQuestions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;


namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class CreateQuestionHandler(IGenericRepository<Question> questionRepo, IUnitOfWork unitOfWork): IRequestHandler<CreateQuestion, RequestResponse<Guid>>
    {
        public async Task<RequestResponse<Guid>> Handle(CreateQuestion request, CancellationToken cancellationToken)
        {
            var time = DateTime.UtcNow;

            var question = new Question
            {
                Id = Guid.NewGuid(),
                Text = request.Text,
                Explanation = request.Explanation,
                CreatedAt = time,
                UpdatedAt = time,
                IsDeleted = false
            };
            await questionRepo.AddAsync(question, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<Guid>.Ok(question.Id, 201);
        }

    }
}
