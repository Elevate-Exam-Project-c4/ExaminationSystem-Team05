using exam_system.Features.Quizzes.AdminUnpublishQuiz.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Queries;

public sealed record GetQuizUnpublishStateQuery(Guid QuizId)
    : IRequest<RequestResponse<QuizUnpublishStateDto>>;
