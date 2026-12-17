using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOS;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Orchestrators
{
    public class CheckQuizReadinessOrchestrator(IMediator mediator)
        : IRequestHandler<CheckQuizReadinessQueryOrchestrator, RequestResponse<QuizReadinessDto>>
    {
        public async Task<RequestResponse<QuizReadinessDto>> Handle(
            CheckQuizReadinessQueryOrchestrator request, CancellationToken cancellationToken)
        {
            // get the quiz readiness data
            var quizResponse = await mediator
                .Send(new GetQuizReadinessDataQuery(request.QuizId), cancellationToken);

            if (!quizResponse.Success)
            {
                return RequestResponse<QuizReadinessDto>.Fail(
                    quizResponse.StatusCode,
                    quizResponse.Errors);
            }

            var quiz = quizResponse.Data!;

            var checks = new List<ReadinessCheckDto>();

            // only current (non-detached) memberships
            var currentLinks = quiz.QuizQuestions
                .Where(x => !x.IsDeleted)
                .ToList();

            var activeQuestions = currentLinks
                .Where(x => !x.Question.IsDeleted)
                .ToList();

            // has active questions
            checks.Add(new ReadinessCheckDto
            {
                Code = ReadinessCodes.HasActiveQuestions,
                Title = "Quiz has at least one active question",
                Issues = activeQuestions.Count > 0
                    ? []
                    : [new ReadinessIssueDto { Message = "Quiz has no active questions." }]
            });

            // no deleted or invalid content
            var contentIssues = new List<ReadinessIssueDto>();
            foreach (var x in currentLinks)
            {
                if (x.Question.IsDeleted)
                {
                    contentIssues.Add(new ReadinessIssueDto
                    {
                        QuestionId = x.QuestionId,
                        Message = "Question is deleted but still linked to the quiz."
                    });
                    continue;
                }

                if (string.IsNullOrWhiteSpace(x.Question.Text))
                    contentIssues.Add(new ReadinessIssueDto
                    {
                        QuestionId = x.QuestionId,
                        Message = "Question text is empty."
                    });

                // only current option links
                foreach (var o in x.Question.QuestionOptions.Where(o => !o.IsDeleted))
                {
                    if (o.Option.IsDeleted)
                        contentIssues.Add(new ReadinessIssueDto
                        {
                            QuestionId = x.QuestionId,
                            ChoiceId = o.OptionId,
                            Message = "Choice is deleted but still linked to the question."
                        });
                    else if (string.IsNullOrWhiteSpace(o.Option.Text))
                        contentIssues.Add(new ReadinessIssueDto
                        {
                            QuestionId = x.QuestionId,
                            ChoiceId = o.OptionId,
                            Message = "Choice text is empty."
                        });
                }
            }
            checks.Add(new ReadinessCheckDto
            {
                Code = ReadinessCodes.NoDeletedOrInvalid,
                Title = "No deleted or invalid content",
                Issues = contentIssues
            });

            // no duplicate positions
            checks.Add(new ReadinessCheckDto
            {
                Code = ReadinessCodes.NoDuplicatePositions,
                Title = "No duplicate question positions",
                Issues = currentLinks
                    .GroupBy(x => x.OrderIndex)
                    .Where(g => g.Count() > 1)
                    .Select(g => new ReadinessIssueDto
                    {
                        Message = $"Position {g.Key} is used by {g.Count()} questions."
                    })
                    .ToList()
            });

            // choices min two
            checks.Add(new ReadinessCheckDto
            {
                Code = ReadinessCodes.ChoicesMinTwo,
                Title = "Each question has at least two active choices",
                Issues = activeQuestions
                    .Where(x => x.Question.QuestionOptions
                        .Count(o => o is { IsDeleted: false, Option.IsDeleted: false }) < 2)
                    .Select(x => new ReadinessIssueDto
                    {
                        QuestionId = x.QuestionId,
                        Message = "Question has fewer than 2 active choices."
                    })
                    .ToList()
            });

            // choices distinct (+ choice positions)
            var distinctIssues = new List<ReadinessIssueDto>();
            foreach (var x in activeQuestions)
            {
                var opts = x.Question.QuestionOptions
                    .Where(o => o is { IsDeleted: false, Option.IsDeleted: false })
                    .ToList();

                foreach (var g in opts.GroupBy(o => o.Option.Id).Where(g => g.Count() > 1))
                {
                    distinctIssues.Add(new ReadinessIssueDto
                    {
                        QuestionId = x.QuestionId,
                        ChoiceId = g.Key,
                        Message = "Duplicate choice ID."
                    });
                }

                foreach (var g in opts
                             .GroupBy(o => (o.Option.Text ?? string.Empty).Trim().ToLowerInvariant())
                             .Where(g => g.Count() > 1))
                {
                    distinctIssues.Add(new ReadinessIssueDto
                    {
                        QuestionId = x.QuestionId,
                        Message = $"Duplicate choice text '{g.First().Option.Text?.Trim()}'."
                    });
                }

                foreach (var g in opts.GroupBy(o => o.OrderIndex).Where(g => g.Count() > 1))
                    distinctIssues.Add(new ReadinessIssueDto
                    {
                        QuestionId = x.QuestionId,
                        Message = $"Choice position {g.Key} is used by {g.Count()} choices."
                    });
            }
            checks.Add(new ReadinessCheckDto
            {
                Code = ReadinessCodes.ChoicesDistinct,
                Title = "Choices have distinct IDs, text and positions",
                Issues = distinctIssues
            });

            // single correct answer
            checks.Add(new ReadinessCheckDto
            {
                Code = ReadinessCodes.SingleCorrectAnswer,
                Title = "Each question has exactly one correct answer",
                Issues = activeQuestions
                    .Select(x => new
                    {
                        x.QuestionId,
                        Count = x.Question.QuestionOptions
                            .Count(o => o is { IsDeleted: false, Option.IsDeleted: false, IsCorrect: true })
                    })
                    .Where(x => x.Count != 1)
                    .Select(x => new ReadinessIssueDto
                    {
                        QuestionId = x.QuestionId,
                        Message = $"Question has {x.Count} correct answers (expected 1)."
                    })
                    .ToList()
            });

            // valid duration
            checks.Add(new ReadinessCheckDto
            {
                Code = ReadinessCodes.ValidDuration,
                Title = "Duration is greater than zero",
                Issues = quiz.DurationMinutes > 0
                    ? []
                    : [new ReadinessIssueDto { Message = "DurationMinutes must be greater than 0." }]
            });

            // valid pass score (0 is allowed)
            checks.Add(new ReadinessCheckDto
            {
                Code = ReadinessCodes.ValidPassScore,
                Title = "Pass score is between 0 and 100",
                Issues = quiz.PassScore is >= 0 and <= 100
                    ? []
                    : [new ReadinessIssueDto { Message = "PassScore must be between 0 and 100." }]
            });

            // valid max attempts
            checks.Add(new ReadinessCheckDto
            {
                Code = ReadinessCodes.ValidMaxAttempts,
                Title = "Max attempts is valid",
                Issues = quiz.MaxAttempts is null or >= 1
                    ? []
                    : [new ReadinessIssueDto { Message = "MaxAttempts must be at least 1." }]
            });

            // valid dates
            var dateIssues = new List<ReadinessIssueDto>();
            if (quiz.StartDate == null)
                dateIssues.Add(new ReadinessIssueDto { Message = "StartDate is required." });
            if (quiz.EndDate == null)
                dateIssues.Add(new ReadinessIssueDto { Message = "EndDate is required." });
            if (quiz is { StartDate: not null, EndDate: not null } && quiz.EndDate <= quiz.StartDate)
                dateIssues.Add(new ReadinessIssueDto { Message = "EndDate must be later than StartDate." });

            checks.Add(new ReadinessCheckDto
            {
                Code = ReadinessCodes.ValidDates,
                Title = "Dates are valid and EndDate is later than StartDate",
                Issues = dateIssues
            });

            var dto = new QuizReadinessDto
            {
                QuizId = quiz.Id,
                Title = quiz.Title,
                Status = quiz.Status,
                IsReady = checks.All(c => c.Passed),
                PassedCount = checks.Count(c => c.Passed),
                FailedCount = checks.Count(c => !c.Passed),
                Checks = checks
            };

            return RequestResponse<QuizReadinessDto>.Ok(dto);
        }
    }
}