using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Handlers
{
    public class ValidateReplacementOptionsQueryHandler(IGenericRepository<Option> optionRepo) : IRequestHandler<ValidateReplacementOptionsQuery, RequestResponse>
    {
        private readonly IGenericRepository<Option> optionRepo = optionRepo;

        public async Task<RequestResponse> Handle(ValidateReplacementOptionsQuery request, CancellationToken cancellationToken)
        {
            var optionTexts = await optionRepo.GetAll()
           .Where(option => !option.IsDeleted && request.OptionIds.Contains(option.Id))
           .Select(option => option.Text)
           .ToListAsync(cancellationToken);

            if (optionTexts.Count != request.OptionIds.Count)
            {
                return RequestResponse.Fail(400, new Dictionary<string, string[]>
                {
                    [nameof(request.OptionIds)] =["One or more options do not exist or have been deleted."]
                });
            }

            var distinctTextCount = optionTexts
                .Select(text => text.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();

            if (distinctTextCount != optionTexts.Count)
            {
                return RequestResponse.Fail(400, new Dictionary<string, string[]>
                {
                    [nameof(request.OptionIds)] =
                        ["Each choice must have different option text."]
                });
            }
            return RequestResponse.Ok();

        }
    }
}
