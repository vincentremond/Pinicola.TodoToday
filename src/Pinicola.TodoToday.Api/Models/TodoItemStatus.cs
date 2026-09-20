using System.Text.Json.Serialization;

namespace Pinicola.TodoToday.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter<TodoItemStatus>))]
public enum TodoItemStatus
{
    Active,
    Postponed,
    Cancelled,
    Done,
}
