using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;

public sealed record CheckQuizMembershipEditableQuery(Guid QuizId) : IRequest<RequestResponse>;
public sealed record ValidateQuizMembershipQuestionIdsQuery(List<Guid> QuestionIds) : IRequest<RequestResponse>;
