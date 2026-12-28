namespace exam_system.Features.Attempts.StartAttempt.DTOs
{
    public sealed record  QuestionDto(Guid QuestionId, string Text, string? Explanation,
    List<OptionDto> Options);
}
