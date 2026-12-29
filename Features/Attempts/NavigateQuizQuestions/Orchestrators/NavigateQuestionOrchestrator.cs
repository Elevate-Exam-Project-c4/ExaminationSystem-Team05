using exam_system.Features.Attempts.NavigateQuizQuestions.Enums;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared;
using MediatR;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.Orchestrators;

// The position command commits before the destination read and any timeout finalization.
public sealed record NavigateQuestionOrchestrator(
    Guid AttemptId, Guid StudentId, Guid CurrentQuestionId,
    int ExpectedNavigationVersion, NavigationAction Action, int? TargetQuestionNumber)
    : IRequest<RequestResponse<CurrentAttemptQuestionDto>>;
