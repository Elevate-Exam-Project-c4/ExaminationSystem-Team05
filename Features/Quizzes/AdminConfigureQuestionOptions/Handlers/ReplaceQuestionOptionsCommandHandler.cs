using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using exam_system.Persistence.DataAccess.Implementation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Handlers
{
    public class ReplaceQuestionOptionsCommandHandler(IGenericRepository<Question> questionRepo,IUnitOfWork unitOfWork) : IRequestHandler<ReplaceQuestionOptionsCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<Question> questionRepo = questionRepo;
        private readonly IUnitOfWork unitOfWork = unitOfWork;

        public async Task<RequestResponse<Guid>> Handle(ReplaceQuestionOptionsCommand request, CancellationToken cancellationToken)
        {
            var Question = await questionRepo.GetByIdAsync(request.QuestionId,cancellationToken);
            if (Question is null || Question.IsDeleted)
            {
                return RequestResponse<Guid>.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.QuestionId)] = new[] { "Question not found Or Has been Deleted" }
                });
            }
            var isLocked = await questionRepo.GetAll().AnyAsync(question => question.Id == request.QuestionId 
            && question.QuizQuestions.Any(link=>!link.IsDeleted&&!link.Quiz.IsDeleted&&(link.Quiz.Status == QuizStatus.Published
            || link.Quiz.Attempts.Any())),cancellationToken);
            if (isLocked)
            {
                return RequestResponse<Guid>.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.QuestionId)] =
                        ["This Question is used by a published quiz or a quiz that has already had an attempt."]
                });
            }
            var existingLinks = await questionRepo.GetAll().AsTracking().Where(question => question.Id == request.QuestionId)
                .SelectMany(question => question.QuestionOptions)
                .ToListAsync(cancellationToken);

            var submittedById = request.Options.ToDictionary(choice => choice.OptionId);
            var existingById = existingLinks.ToDictionary(link => link.OptionId);
            var newCorrectId = request.Options.Single(choice => choice.IsCorrect).OptionId;
            var now = DateTime.UtcNow;

            // Release the unique-index slot before assigning a different correct answer.
            var oldCorrectLink = existingLinks.SingleOrDefault(link =>
                !link.IsDeleted && link.IsCorrect);

            if (oldCorrectLink is not null && oldCorrectLink.OptionId != newCorrectId)
            {
                oldCorrectLink.IsCorrect = false;
                oldCorrectLink.UpdatedAt = now;
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }

            // Retire links the Admin left out.
            foreach (var link in existingLinks)
            {
                if (!link.IsDeleted && !submittedById.ContainsKey(link.OptionId))
                {
                    link.IsDeleted = true;
                    link.DeletedAt = now;
                    link.UpdatedAt = now;
                }
            }

            // Update, reactivate, or add each submitted choice.
            foreach (var choice in request.Options)
            {
                if (!existingById.TryGetValue(choice.OptionId, out var link))
                {
                    link = new QuestionOption
                    {
                        QuestionId = Question.Id,
                        OptionId = choice.OptionId,
                        CreatedAt = now
                    };

                    Question.QuestionOptions.Add(link);
                }

                link.OrderIndex = choice.OrderIndex;
                link.IsCorrect = choice.IsCorrect;
                link.IsDeleted = false;
                link.DeletedAt = null;
                link.UpdatedAt = now;
            }

            return RequestResponse<Guid>.Ok(Question.Id);

        }
    }
}
