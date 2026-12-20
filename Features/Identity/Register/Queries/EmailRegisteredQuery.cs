using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Identity.Register.Queries;

public record EmailRegisteredQuery(string Email) :  IRequest<RequestResponse<bool>>;