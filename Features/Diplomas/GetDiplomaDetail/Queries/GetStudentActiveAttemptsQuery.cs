using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using MediatR;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries;

public sealed record GetStudentActiveAttemptsQuery(Guid StudentId): IRequest<List<StudentActiveAttemptDTO>>;