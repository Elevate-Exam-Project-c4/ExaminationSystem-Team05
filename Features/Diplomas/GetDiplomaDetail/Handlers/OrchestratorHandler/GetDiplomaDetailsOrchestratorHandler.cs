using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.GetDiplomaDetail.Orchestrators;
using exam_system.Features.Diplomas.GetDiplomaDetail.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Handlers.OrchestratorHandler;

public class GetDiplomaDetailsOrchestratorHandler(IMediator mediator)
    : IRequestHandler<GetDiplomaDetailsOrchestrator, RequestResponse<GetDiplomaDetailsDTO>>
{
    public async Task<RequestResponse<GetDiplomaDetailsDTO>> Handle(
        GetDiplomaDetailsOrchestrator request, CancellationToken cancellationToken)
    {
        var studentId = await mediator.Send(new GetStudentIdQuery(), cancellationToken);
        if (studentId is null || studentId == Guid.Empty)
            return RequestResponse<GetDiplomaDetailsDTO>.Fail(StatusCodes.Status401Unauthorized);

        return await mediator.Send(new GetDiplomaDetailsQuery(request.DiplomaId, studentId.Value), cancellationToken);
    }
}