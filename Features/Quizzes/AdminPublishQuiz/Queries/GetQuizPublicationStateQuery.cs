using exam_system.Common.Enums;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Queries;

public sealed record GetQuizPublicationStateQuery(Guid QuizId)
    : IRequest<RequestResponse<QuizStatus>>;
