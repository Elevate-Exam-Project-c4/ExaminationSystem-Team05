using System.Text.Json.Serialization;

namespace exam_system.Features.Analytics.GetAdminAttemptDetail.DTOs;

public class AdminAttemptOptionDetailDto
{
    public Guid OptionId { get; set; }

    public int OrderIndex { get; set; }

    public string Text { get; set; } = string.Empty;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCorrect { get; set; }
}
