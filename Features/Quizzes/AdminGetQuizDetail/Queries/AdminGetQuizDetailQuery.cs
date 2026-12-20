using exam_system.Features.Quizzes.AdminGetQuizDetail.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;

public record AdminGetQuizDetailQuery(Guid QuizId) : IRequest<RequestResponse<AdminQuizDetailDto>>;
