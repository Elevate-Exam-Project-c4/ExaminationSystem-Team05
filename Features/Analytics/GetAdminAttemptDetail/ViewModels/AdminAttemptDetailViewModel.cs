using System.Text.Json.Serialization;

namespace exam_system.Features.Analytics.GetAdminAttemptDetail.ViewModels;

public class AdminAttemptDetailViewModel
{
    public Guid AttemptId { get; set; }

    public Guid StudentId { get; set; }

    public Guid QuizId { get; set; }

    public string QuizTitle { get; set; } = string.Empty;

    public decimal PassScore { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public DateTime Deadline { get; set; }

    public DateTime? SubmittedAt { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? Score { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Passed { get; set; }

    public List<AdminAttemptQuestionDetailViewModel> Questions { get; set; } = new();
}
