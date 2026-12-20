using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.AnswerQuestion.Queries;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AnswerQuestion.Handlers
{
    public class ValidateAnswerSaveQueryHandler(IGenericRepository<QuizAttempt> attemptRepo)
        : IRequestHandler<ValidateAnswerSaveQuery, RequestResponse>
    {
        public async Task<RequestResponse> Handle(
            ValidateAnswerSaveQuery request, CancellationToken cancellationToken)
        {
            var questionId = request.QuestionId;
            var selectedOptionId = request.SelectedOptionId;

            var attempt = await attemptRepo.GetAll()
                .Where(a => a.Id == request.AttemptId && !a.IsDeleted)
                .Select(a => new
                {
                    a.StudentId,
                    a.Status,
                    a.Deadline,
                    a.NavigationVersion,
                    CurrentQuestionId = a.Questions
                        .Where(q => q.OrderIndex == a.CurrentQuestionIndex)
                        .Select(q => (Guid?)q.QuestionId)
                        .FirstOrDefault(),
                    OptionBelongsToQuestion = a.Questions.Any(q =>
                        q.QuestionId == questionId &&
                        q.Options.Any(o => o.OptionId == selectedOptionId))
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (attempt is null)
            {
                return RequestResponse.Fail(404, new Dictionary<string, string[]>
                {
                    [nameof(request.AttemptId)] = [$"Attempt with ID {request.AttemptId} not found."]
                });
            }

            if (attempt.StudentId != request.StudentId)
            {
                return RequestResponse.Fail(403, new Dictionary<string, string[]>
                {
                    [nameof(request.AttemptId)] = ["This attempt does not belong to the current student."]
                });
            }

            if (attempt.Status != AttemptStatus.InProgress)
            {
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.AttemptId)] = ["The attempt is no longer in progress."]
                });
            }

            if (DateTime.UtcNow >= attempt.Deadline)
            {
                
                // TODO: EXAM-21 invoke the timeout finalization path here.


                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.AttemptId)] = ["The attempt deadline has passed."]
                });
            }

            if (attempt.CurrentQuestionId != request.QuestionId)
            {
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.QuestionId)] = ["The question is not the current question of this attempt."]
                });
            }

            if (attempt.NavigationVersion != request.ExpectedNavigationVersion)
            {
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    [nameof(request.ExpectedNavigationVersion)] = ["The navigation position is outdated."]
                });
            }

            if (request.SelectedOptionId is not null && !attempt.OptionBelongsToQuestion)
            {
                return RequestResponse.Fail(400, new Dictionary<string, string[]>
                {
                    [nameof(request.SelectedOptionId)] = ["The selected option does not belong to this question."]
                });
            }

            return RequestResponse.Ok();
        }
    }
}
