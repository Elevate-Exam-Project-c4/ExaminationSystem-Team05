using exam_system.Common.Enums;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.DTOs;

public sealed record QuizUnpublishStateDto(QuizStatus Status, IReadOnlyList<Guid> ExpiredAttemptIds);
