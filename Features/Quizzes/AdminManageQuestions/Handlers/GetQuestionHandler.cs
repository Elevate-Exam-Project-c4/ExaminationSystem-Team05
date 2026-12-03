using exam_system.Common.Exceptions;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminManageQuestions.DTO;
using exam_system.Features.Quizzes.AdminManageQuestions.Queries;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminManageQuestions.Handlers
{
    public class GetQuestionHandler (IUnitOfWork unitOfWork): IRequestHandler<GetQuestion, QuestionDto>
    {
       
        public async Task<QuestionDto> Handle(GetQuestion request, CancellationToken cancellationToken)
        {
            var question = await unitOfWork.GetRepository<Question>().GetAll()
                .Where(q => q.Id == request.QuestionId && !q.IsDeleted )
                .Select(q => new QuestionDto
                {
                    Id = q.Id,
                    Text = q.Text,
                    Explanation = q.Explanation,
                    CreatedAt = q.CreatedAt,
                    UpdatedAt = q.UpdatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);
            return question ?? throw new NotFoundException($"Question with ID {request.QuestionId} not found.");
        }
    }
}
