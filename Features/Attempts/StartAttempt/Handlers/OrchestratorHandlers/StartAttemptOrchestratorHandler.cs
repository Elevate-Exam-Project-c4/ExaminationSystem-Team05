using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace exam_system.Features.Attempts.StartAttempt.Handlers.OrchestratorHandlers
{
    public class StartAttemptOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork): IRequestHandler<StartAttemptOrchestrator, RequestResponse<StartAttemptDTO>>
    {
        public async Task<RequestResponse<StartAttemptDTO>> Handle(StartAttemptOrchestrator request, CancellationToken ct)
        {
            var studentId = await mediator.Send(new GetStudentIdForQuizAttemptQuery(), ct);
            if (studentId is null || studentId == Guid.Empty)
                return RequestResponse<StartAttemptDTO>.Fail(StatusCodes.Status401Unauthorized);

            //Finalize before Transaction
            await mediator.Send(new FinalizeExpiredAttemptsCommand(studentId.Value), ct);
            await unitOfWork.SaveChangesAsync(ct);

            CreatedAttemptDto? created = null;
            RequestResponse<StartAttemptDTO> response;

            try
            {
                response = await unitOfWork.ExecuteInTransactionAsync(async () =>
                {
                    unitOfWork.ClearChangeTracker();
                    created = null;
                    var quiz = await mediator.Send(new GetQuizStartQuery(request.QuizId), ct);
                    if (quiz is null)
                        return RequestResponse<StartAttemptDTO>.Fail(404);

                    if (!await mediator.Send(new StudentEnrolmentQuery(studentId.Value, quiz.DiplomaId), ct))
                        return RequestResponse<StartAttemptDTO>.Fail(403);

                    var active = await mediator.Send(new GetActiveAttemptQuery(studentId.Value, DateTime.UtcNow), ct);
                    if (active is not null)
                        return active.QuizId == quiz.Id ? RequestResponse<StartAttemptDTO>.Ok(new(active.AttemptId, true), 200): RequestResponse<StartAttemptDTO>.Fail(409);

                    if (DateTime.UtcNow < quiz.StartDate || DateTime.UtcNow >= quiz.EndDate)
                        return RequestResponse<StartAttemptDTO>.Fail(409);

                    if (quiz.MaxAttempts is not null)
                    {
                        var used = await mediator.Send(new CountFinalizedAttemptsQuery(studentId.Value, quiz.Id), ct);
                        if (used >= quiz.MaxAttempts)
                            return RequestResponse<StartAttemptDTO>.Fail(409);
                    }

                    var questions = await mediator.Send(new GetQuestionsSnapshotQuery(quiz.Id), ct);
                    if (questions.Count == 0)
                        return RequestResponse<StartAttemptDTO>.Fail(409);

                    created = await mediator.Send(new CreateAttemptCommand(studentId.Value, quiz, questions), ct);
                    await unitOfWork.SaveChangesAsync(ct);

                    return RequestResponse<StartAttemptDTO>.Ok(new(created.AttemptId, false), 201);
                }, ct, IsolationLevel.Serializable);
            }
            catch (DbUpdateException)
            {
                unitOfWork.ClearChangeTracker();
                var winner = await mediator.Send(new GetActiveAttemptQuery(studentId.Value, DateTime.UtcNow), ct);
                if (winner is null) throw;

                return winner.QuizId == request.QuizId? RequestResponse<StartAttemptDTO>.Ok(new(winner.AttemptId, true), 200): RequestResponse<StartAttemptDTO>.Fail(409);
            }

            return response;
        }
    }
}
