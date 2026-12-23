using System.Text.Json.Serialization;
using exam_system.Features.Attempts.NavigateQuizQuestions.Enums;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.ViewModels;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record NavigateQuestionViewModel(
    Guid CurrentQuestionId,
    int? ExpectedNavigationVersion,
    [property: JsonConverter(typeof(JsonStringEnumConverter<NavigationAction>))]
    NavigationAction Action,
    int? TargetQuestionNumber = null);
