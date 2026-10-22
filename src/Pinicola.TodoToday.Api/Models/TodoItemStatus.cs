using System.Text.Json.Serialization;

namespace Pinicola.TodoToday.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter<TodoItemStatus>))]
public enum TodoItemStatus
{
    [JsonStringEnumMemberName("active")]
    Active,
    [JsonStringEnumMemberName("postponed")]
    Postponed,
    [JsonStringEnumMemberName("cancelled")]
    Cancelled,
    [JsonStringEnumMemberName("done")]
    Done,
}
