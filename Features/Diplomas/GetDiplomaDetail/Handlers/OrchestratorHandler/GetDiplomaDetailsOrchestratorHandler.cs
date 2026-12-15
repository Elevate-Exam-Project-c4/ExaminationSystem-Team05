using exam_system.Common.Enums;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.GetDiplomaDetail.Orchestrators;
using exam_system.Features.Diplomas.GetDiplomaDetail.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Handlers.OrchestratorHandler;

public class GetDiplomaDetailsOrchestratorHandler(IMediator mediator):IRequestHandler<GetDiplomaDetailsOrchestrator,RequestResponse<GetDiplomaDetailsDTO>>
{
    public async Task<RequestResponse<GetDiplomaDetailsDTO>> Handle(GetDiplomaDetailsOrchestrator request,CancellationToken cancellationToken)
    {
        var studentId = await mediator.Send(new GetStudentIdQuery(),cancellationToken);

        if (studentId is null || studentId == Guid.Empty)
            return RequestResponse<GetDiplomaDetailsDTO>.Fail(StatusCodes.Status401Unauthorized);
        var diplomaResult = await mediator.Send(new GetDiplomaDetailsQuery(request.DiplomaId, studentId.Value),cancellationToken);

        if (!diplomaResult.Success || diplomaResult.Data is null)
            return diplomaResult;

        var unresolvedAttempts = await mediator.Send(new GetStudentUnresolvedAttemptsQuery(studentId.Value),cancellationToken);

        var quizzes = diplomaResult.Data.Quizzes
            .Select(quiz =>
            {
                var studentAttempt = unresolvedAttempts.FirstOrDefault(a => a.QuizId == quiz.QuizId);
                var canResume = studentAttempt is not null && studentAttempt.Deadline > DateTime.UtcNow;
                var hasExpiredAttempt = studentAttempt is not null && studentAttempt.Deadline <= DateTime.UtcNow;
                var otherAttempt = unresolvedAttempts.FirstOrDefault(a => a.QuizId != quiz.QuizId);

                var canStart = quiz.CanStart;
                var blockingReason = quiz.BlockingReason;

                if (canResume)
                {
                    canStart = false;
                    blockingReason = null;
                }
                else if (hasExpiredAttempt || (otherAttempt is not null && otherAttempt.Deadline <= DateTime.UtcNow))
                {
                    canStart = false;
                    blockingReason = QuizStartBlockReason.AttemptPendingFinalization;
                }
                else if (otherAttempt is not null)
                {
                    canStart = false;
                    blockingReason = QuizStartBlockReason.AnotherActiveAttempt;
                }

                return quiz with
                {
                    AttemptId = canResume ? studentAttempt!.AttemptId : null,
                    CanResume = canResume,
                    CanStart = canStart,
                    BlockingReason = blockingReason
                };
            })
            .ToList();

        var result = diplomaResult.Data with
        {
            Quizzes = quizzes
        };

        return RequestResponse<GetDiplomaDetailsDTO>.Ok(result);
    }
}