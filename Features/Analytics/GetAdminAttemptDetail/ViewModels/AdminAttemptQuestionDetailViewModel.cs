using System.Text.Json.Serialization;

namespace exam_system.Features.Analytics.GetAdminAttemptDetail.ViewModels;

public class AdminAttemptQuestionDetailViewModel
{
    public Guid QuestionId { get; set; }

    public int OrderIndex { get; set; }

    public string Text { get; set; } = string.Empty;

    public Guid? SelectedOptionId { get; set; }

    public DateTime? AnsweredAt { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? CorrectOptionId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCorrect { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Explanation { get; set; }

    public List<AdminAttemptOptionDetailViewModel> Options { get; set; } = new();
}
