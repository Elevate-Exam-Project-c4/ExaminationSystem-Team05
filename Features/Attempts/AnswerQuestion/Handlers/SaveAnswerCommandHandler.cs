using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Attempts.AnswerQuestion.Commands;
using exam_system.Features.Attempts.AnswerQuestion.Queries;
using exam_system.Persistence.DataAccess.Abstraction;
using Microsoft.EntityFrameworkCore;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.AnswerQuestion.Handlers
{
    public class SaveAnswerCommandHandler(IGenericRepository<AttemptAnswer> answerRepo)
         : IRequestHandler<SaveAnswerCommand, RequestResponse>
    {
        public async Task<RequestResponse> Handle(
            SaveAnswerCommand request, CancellationToken cancellationToken)
        {
            var existing = await answerRepo.GetAll()
                .AsTracking()
                .FirstOrDefaultAsync(
                    a => a.AttemptId == request.AttemptId && a.QuestionId == request.QuestionId,
                    cancellationToken);

            var now = DateTime.UtcNow;
            if (now >= request.Deadline)
                return RequestResponse.Fail(409, new Dictionary<string, string[]>
                {
                    [ValidateAnswerSaveQuery.ExpiredAttemptErrorKey] = ["The attempt deadline has passed."]
                });

            if (existing is null)
            {
                if (request.ExpectedAnsweredAt is not null)
                    return Stale();

                await answerRepo.AddAsync(new AttemptAnswer
                {
                    AttemptId = request.AttemptId,
                    QuestionId = request.QuestionId,
                    SelectedOptionId = request.SelectedOptionId,
                    AnsweredAt = now,
                    CreatedAt = now,
                    UpdatedAt = now
                }, cancellationToken);

                return RequestResponse.Ok(204);
            }

            if (!SameRevision(existing.AnsweredAt, request.ExpectedAnsweredAt))
            {
                if (existing.SelectedOptionId == request.SelectedOptionId)
                    return RequestResponse.Ok(204);

                return Stale();
            }

            existing.SelectedOptionId = request.SelectedOptionId;
            existing.AnsweredAt = now;
            existing.UpdatedAt = now;

            return RequestResponse.Ok(204);
        }

        private static bool SameRevision(DateTime stored, DateTime? expected)
            => expected is not null &&
               stored.Ticks / TimeSpan.TicksPerMillisecond ==
               expected.Value.Ticks / TimeSpan.TicksPerMillisecond;

        private static RequestResponse Stale()
            => RequestResponse.Fail(409, new Dictionary<string, string[]>
            {
                ["ExpectedAnsweredAt"] = ["The answer was changed by another save. Reload and try again."]
            });
    }
}
