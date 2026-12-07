using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.BrowseDiplomas.Orchestrators;
using exam_system.Features.Diplomas.BrowseDiplomas.Queries;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Handlers.OrchestratorHandlers
{
    public class BrowseDiplomasOrchestratorHandler(IMediator mediator)
        : IRequestHandler<BrowseDiplomasOrchestrator, RequestResponse<PaginatedResult<BrowseDiplomasDTO>>>
    {
        public async Task<RequestResponse<PaginatedResult<BrowseDiplomasDTO>>> Handle(BrowseDiplomasOrchestrator request, CancellationToken cancellationToken)
        {

            var studentId = await mediator.Send(new GetCurrentStudentIdQuery(), cancellationToken);
            if (studentId is null)
                return RequestResponse<PaginatedResult<BrowseDiplomasDTO>>.Fail();

            return await mediator.Send(new BrowseDiplomasQuery(studentId.Value,request.PaginationDTO.PageSize,request.PaginationDTO.PageIndex ), 
                cancellationToken);

        }
    }
}
