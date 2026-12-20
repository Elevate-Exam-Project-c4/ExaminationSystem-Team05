using exam_system.Common.Behaviors;
using exam_system.Features.Quizzes.AdminManageOptions.Dtos;
using exam_system.Features.Shared;
using MediatR;
using System.Data;

namespace exam_system.Features.Quizzes.AdminManageOptions.Commands
{
    public record UpdateOptionCommand(Guid id,string OptionText) : IRequest<RequestResponse<Guid>>, ITransactionalRequest
    {
        public IsolationLevel? TransactionIsolationLevel => IsolationLevel.Serializable;
    }


}
