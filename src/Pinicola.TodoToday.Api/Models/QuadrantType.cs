using System.Text.Json.Serialization;

namespace Pinicola.TodoToday.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter<QuadrantType>))]
public enum QuadrantType
{
    [JsonStringEnumMemberName("urgentImportant")]
    UrgentImportant,
    [JsonStringEnumMemberName("importantNotUrgent")]
    ImportantNotUrgent,
    [JsonStringEnumMemberName("urgentNotImportant")]
    UrgentNotImportant,
    [JsonStringEnumMemberName("notUrgentNotImportant")]
    NotUrgentNotImportant,
    [JsonStringEnumMemberName("inbox")]
    Inbox,
}
