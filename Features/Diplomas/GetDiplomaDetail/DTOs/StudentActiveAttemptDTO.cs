namespace exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;

public record StudentActiveAttemptDTO(
    Guid QuizId,
    Guid AttemptId
);