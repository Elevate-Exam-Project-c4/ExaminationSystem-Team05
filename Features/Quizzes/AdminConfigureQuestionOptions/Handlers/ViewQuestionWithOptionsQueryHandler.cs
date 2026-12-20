using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Dtos;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Handlers
{
    public class ViewQuestionWithOptionsQueryHandler(IGenericRepository<Question> questionRepo) : IRequestHandler<ViewQuestionWithOptionsQuery, RequestResponse<QuestionOptionConfigurationDto>>
    {
        private readonly IGenericRepository<Question> questionRepo = questionRepo;

        public async Task<RequestResponse<QuestionOptionConfigurationDto>> Handle(ViewQuestionWithOptionsQuery request, CancellationToken cancellationToken)
        {
            var configuration = await questionRepo.GetAll().Where(question => question.Id == request.QuestionId && !question.IsDeleted)
                .Select(question => new QuestionOptionConfigurationDto
     {
         QuestionId = question.Id,
         Options = question.QuestionOptions
             .Where(link => !link.IsDeleted && !link.Option.IsDeleted)
             .OrderBy(link => link.OrderIndex)
             .ThenBy(link => link.OptionId)
             .Select(link => new QuestionOptionDto
             {
                 OptionId = link.OptionId,
                 OptionText = link.Option.Text,
                 IsCorrect = link.IsCorrect,
                 OrderIndex = link.OrderIndex
             }).ToList()}).SingleOrDefaultAsync(cancellationToken);

            if (configuration is null)
            {
                return RequestResponse<QuestionOptionConfigurationDto>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.QuestionId)] = new[] { "Question not found Or Has been Deleted" }
                });
            }
            return RequestResponse<QuestionOptionConfigurationDto>.Ok(configuration,200);
        }
    }
}
